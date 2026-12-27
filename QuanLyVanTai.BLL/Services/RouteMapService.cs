using System.Collections.Concurrent;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Core.Helpers;
using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Exceptions;
using QuanLyVanTai.DAL;
using QuanLyVanTai.DAL.Models;

namespace QuanLyVanTai.BLL.Services
{
    /// <summary>
    /// Service nghiệp vụ xử lý dữ liệu Bản đồ số, tọa độ GPS các trạm dừng (kèm tự động Geocoding + Cache),
    /// gom cụm marker (clustering) và sinh mã hiển thị Map API (WebView2).
    /// </summary>
    public class RouteMapService
    {
        private const string NominatimEndpoint = "https://nominatim.openstreetmap.org/search";
        private static readonly TimeSpan DefaultGeocodeTimeout = TimeSpan.FromSeconds(5);

        private static readonly HttpClient SharedHttpClient = CreateDefaultHttpClient();
        private static readonly ConcurrentDictionary<string, (double Latitude, double Longitude)> SharedGeocodeCache
            = new(StringComparer.OrdinalIgnoreCase);

        private readonly Func<AppDbContext> _contextFactory;
        private readonly HttpClient _httpClient;
        private readonly TimeSpan _geocodeTimeout;
        private readonly ConcurrentDictionary<string, (double Latitude, double Longitude)> _geocodeCache;

        public RouteMapService(
            Func<AppDbContext>? contextFactory = null,
            HttpClient? httpClient = null,
            TimeSpan? geocodeTimeout = null)
        {
            _contextFactory = contextFactory ?? (() => new AppDbContext());
            _httpClient = httpClient ?? SharedHttpClient;
            _geocodeTimeout = geocodeTimeout.HasValue && geocodeTimeout.Value > TimeSpan.Zero
                ? geocodeTimeout.Value
                : DefaultGeocodeTimeout;

            // Khi inject HttpClient riêng (ví dụ trong unit test), dùng bộ nhớ đệm cô lập để không ảnh hưởng chéo giữa các test song song
            _geocodeCache = httpClient != null
                ? new ConcurrentDictionary<string, (double Latitude, double Longitude)>(StringComparer.OrdinalIgnoreCase)
                : SharedGeocodeCache;
        }

        private static HttpClient CreateDefaultHttpClient()
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.UserAgent.ParseAdd("QuanLyVanTai-DesktopApp/1.0 (+https://github.com/BTL-LTTQ/QuanLyVanTai)");
            client.DefaultRequestHeaders.AcceptLanguage.ParseAdd("vi-VN,vi;q=0.9,en;q=0.8");
            return client;
        }

        private AppDbContext CreateContext() => _contextFactory();

        /// <summary>Số lượng địa chỉ đã được lưu trong bộ nhớ đệm Geocoding của instance hiện hành.</summary>
        public int CachedGeocodeCount => _geocodeCache.Count;

        /// <summary>
        /// Lấy danh sách toàn bộ tuyến xe đang hoạt động kèm trạm dừng để hiển thị trên bản đồ.
        /// </summary>
        public async Task<List<RouteListDto>> GetActiveRoutesWithStationsAsync()
        {
            try
            {
                using var db = CreateContext();
                var routes = await db.Routes
                    .Include(r => r.Stations)
                    .Include(r => r.Vehicles)
                    .Where(r => r.Status == "Active")
                    .OrderBy(r => r.RouteName)
                    .AsNoTracking()
                    .ToListAsync();

                return routes.Select(r => new RouteListDto
                {
                    Id = r.Id,
                    RouteCode = r.RouteCode,
                    RouteName = r.RouteName,
                    DistanceKm = r.DistanceKm,
                    EstimatedHours = r.EstimatedHours,
                    BasePrice = r.BasePrice,
                    Status = r.Status,
                    StationCount = r.Stations.Count,
                    StationNames = string.Join(" ➔ ", r.Stations.Select(s => s.StationName)),
                    VehicleCount = r.Vehicles.Count,
                    CreatedAt = r.CreatedAt,
                    CreatedBy = r.CreatedBy
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Route", "GetActiveRoutesWithStationsAsync", ex);
            }
        }

        /// <summary>
        /// Lấy thông tin chi tiết một tuyến xe kèm tọa độ GPS các trạm dừng theo thứ tự hành trình di chuyển.
        /// Ưu tiên tọa độ có sẵn trong CSDL; tự động gọi Geocoding async (có timeout + cache) cho trạm thiếu tọa độ.
        /// </summary>
        public async Task<RouteMapDto?> GetRouteMapDataAsync(int routeId, CancellationToken cancellationToken = default)
        {
            Route? route;
            try
            {
                using var db = CreateContext();
                route = await db.Routes
                    .Include(r => r.Stations)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(r => r.Id == routeId, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Route", "GetRouteMapDataAsync", ex);
            }

            if (route == null) return null;

            var resolvedStations = new List<Station>(route.Stations.Count);
            var geocodedStationIds = new HashSet<int>();
            var unresolvedStations = new List<UnresolvedRouteStationDto>();
            bool hadNetworkOrTimeoutError = false;

            foreach (var station in route.Stations)
            {
                if (IsValidCoordinate(station.Latitude, station.Longitude))
                {
                    resolvedStations.Add(station);
                    continue;
                }

                var geocodeResult = await TryGeocodeStationAsync(station, cancellationToken);
                if (geocodeResult.Coordinates.HasValue)
                {
                    // Tạo bản sao AsNoTracking có gắn tọa độ vừa geocode để sắp xếp theo hành trình mà không làm bẩn entity gốc
                    resolvedStations.Add(new Station
                    {
                        Id = station.Id,
                        StationCode = station.StationCode,
                        StationName = station.StationName,
                        Address = station.Address,
                        City = station.City,
                        Status = station.Status,
                        Latitude = geocodeResult.Coordinates.Value.Latitude,
                        Longitude = geocodeResult.Coordinates.Value.Longitude
                    });
                    geocodedStationIds.Add(station.Id);
                }
                else
                {
                    if (geocodeResult.IsNetworkOrTimeoutError)
                        hadNetworkOrTimeoutError = true;

                    unresolvedStations.Add(new UnresolvedRouteStationDto
                    {
                        StationId = station.Id,
                        StationCode = station.StationCode,
                        StationName = station.StationName,
                        Address = station.Address,
                        City = station.City,
                        FailureReason = geocodeResult.FailureReason ?? "Không tìm thấy tọa độ GPS phù hợp."
                    });
                }
            }

            // Sắp xếp trạm dừng theo hướng di chuyển của tuyến
            var orderedStations = OrderStationsForRoute(route.RouteCode, resolvedStations);

            var mapDto = new RouteMapDto
            {
                RouteId = route.Id,
                RouteCode = route.RouteCode,
                RouteName = route.RouteName,
                DistanceKm = route.DistanceKm,
                EstimatedHours = route.EstimatedHours,
                BasePrice = route.BasePrice,
                Status = route.Status,
                GeocodedStationCount = geocodedStationIds.Count,
                MissingCoordinateCount = unresolvedStations.Count,
                UnresolvedStations = unresolvedStations
            };

            if (unresolvedStations.Count > 0)
            {
                string names = string.Join(", ", unresolvedStations.Select(u => u.StationName));
                mapDto.GeocodingWarning = hadNetworkOrTimeoutError
                    ? $"Không thể tự động tra cứu tọa độ cho {unresolvedStations.Count} trạm ({names}) do lỗi mạng/timeout."
                    : $"Có {unresolvedStations.Count} trạm chưa xác định được tọa độ GPS ({names}).";
            }

            for (int i = 0; i < orderedStations.Count; i++)
            {
                var st = orderedStations[i];
                mapDto.Stations.Add(new RouteStationMapPointDto
                {
                    StationId = st.Id,
                    StationCode = st.StationCode,
                    StationName = st.StationName,
                    Address = st.Address,
                    City = st.City,
                    Latitude = st.Latitude!.Value,
                    Longitude = st.Longitude!.Value,
                    StopOrder = i + 1,
                    IsDeparture = i == 0,
                    IsDestination = i == orderedStations.Count - 1 && orderedStations.Count > 1,
                    IsGeocoded = geocodedStationIds.Contains(st.Id)
                });
            }

            return mapDto;
        }

        /// <summary>
        /// Tra cứu tọa độ GPS theo chuỗi địa chỉ qua API công khai (OpenStreetMap Nominatim),
        /// có cache theo địa chỉ chuẩn hóa và giới hạn thời gian chờ (timeout).
        /// </summary>
        public async Task<(double Latitude, double Longitude)?> GeocodeAddressAsync(
            string? addressQuery,
            CancellationToken cancellationToken = default)
        {
            var outcome = await GeocodeAddressInternalAsync(addressQuery, cancellationToken);
            return outcome.Coordinates;
        }

        private async Task<GeocodeOutcome> TryGeocodeStationAsync(Station station, CancellationToken cancellationToken)
        {
            string primaryQuery = BuildStationGeocodeQuery(station, preferAddress: true);
            if (string.IsNullOrWhiteSpace(primaryQuery))
            {
                return new GeocodeOutcome(null, false, "Trạm thiếu cả địa chỉ và tên trạm để tra cứu tọa độ.");
            }

            var primaryOutcome = await GeocodeAddressInternalAsync(primaryQuery, cancellationToken);
            if (primaryOutcome.Coordinates.HasValue || primaryOutcome.IsNetworkOrTimeoutError)
            {
                return primaryOutcome;
            }

            // Nếu tìm theo địa chỉ chi tiết không ra kết quả, thử fallback theo Tên bến xe + Tỉnh/TP
            string fallbackQuery = BuildStationGeocodeQuery(station, preferAddress: false);
            if (!string.IsNullOrWhiteSpace(fallbackQuery) &&
                !string.Equals(NormalizeCacheKey(primaryQuery), NormalizeCacheKey(fallbackQuery), StringComparison.OrdinalIgnoreCase))
            {
                var fallbackOutcome = await GeocodeAddressInternalAsync(fallbackQuery, cancellationToken);
                if (fallbackOutcome.Coordinates.HasValue || fallbackOutcome.IsNetworkOrTimeoutError)
                {
                    return fallbackOutcome;
                }
            }

            return primaryOutcome;
        }

        private async Task<GeocodeOutcome> GeocodeAddressInternalAsync(string? rawQuery, CancellationToken cancellationToken)
        {
            string cacheKey = NormalizeCacheKey(rawQuery);
            if (string.IsNullOrEmpty(cacheKey))
                return new GeocodeOutcome(null, false, "Chuỗi địa chỉ tra cứu rỗng.");

            if (_geocodeCache.TryGetValue(cacheKey, out var cached))
                return new GeocodeOutcome(cached, false, null);

            string url = $"{NominatimEndpoint}?format=json&limit=1&countrycodes=vn&q={Uri.EscapeDataString(rawQuery!.Trim())}";

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(_geocodeTimeout);

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                if (!_httpClient.DefaultRequestHeaders.UserAgent.Any())
                {
                    request.Headers.UserAgent.ParseAdd("QuanLyVanTai-DesktopApp/1.0");
                }

                using HttpResponseMessage response = await _httpClient.SendAsync(
                    request, HttpCompletionOption.ResponseContentRead, timeoutCts.Token);

                if (!response.IsSuccessStatusCode)
                {
                    return new GeocodeOutcome(
                        null,
                        IsNetworkOrTimeoutError: true,
                        $"Dịch vụ geocoding trả về mã lỗi HTTP {(int)response.StatusCode}.");
                }

                string json = await response.Content.ReadAsStringAsync(timeoutCts.Token);
                if (string.IsNullOrWhiteSpace(json))
                    return new GeocodeOutcome(null, false, "Phản hồi geocoding rỗng.");

                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0)
                    return new GeocodeOutcome(null, false, "Không tìm thấy tọa độ cho địa chỉ đã cung cấp.");

                JsonElement first = doc.RootElement[0];
                if (TryExtractLatLon(first, out double lat, out double lon))
                {
                    var coords = (lat, lon);
                    _geocodeCache[cacheKey] = coords;
                    return new GeocodeOutcome(coords, false, null);
                }

                return new GeocodeOutcome(null, false, "Tọa độ trả về từ dịch vụ geocoding không hợp lệ.");
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return new GeocodeOutcome(null, IsNetworkOrTimeoutError: true, "Hết thời gian chờ (timeout) khi tra cứu tọa độ GPS.");
            }
            catch (HttpRequestException ex)
            {
                return new GeocodeOutcome(null, IsNetworkOrTimeoutError: true, $"Lỗi kết nối mạng khi geocoding: {ex.Message}");
            }
            catch (JsonException)
            {
                return new GeocodeOutcome(null, false, "Dữ liệu phản hồi từ dịch vụ geocoding không đúng định dạng JSON.");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                return new GeocodeOutcome(null, IsNetworkOrTimeoutError: true, $"Lỗi không xác định khi geocoding: {ex.Message}");
            }
        }

        private static bool TryExtractLatLon(JsonElement element, out double lat, out double lon)
        {
            lat = 0;
            lon = 0;

            if (!TryReadDoubleProperty(element, "lat", out lat))
                return false;

            if (!TryReadDoubleProperty(element, "lon", out lon) && !TryReadDoubleProperty(element, "lng", out lon))
                return false;

            return IsValidCoordinate(lat, lon);
        }

        private static bool TryReadDoubleProperty(JsonElement element, string propName, out double value)
        {
            value = 0;
            if (!element.TryGetProperty(propName, out JsonElement prop))
                return false;

            if (prop.ValueKind == JsonValueKind.Number)
                return prop.TryGetDouble(out value);

            if (prop.ValueKind == JsonValueKind.String)
            {
                return double.TryParse(
                    prop.GetString(),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out value);
            }

            return false;
        }

        private static bool IsValidCoordinate(double? latitude, double? longitude)
        {
            if (!latitude.HasValue || !longitude.HasValue)
                return false;

            double lat = latitude.Value;
            double lon = longitude.Value;
            return !double.IsNaN(lat) && !double.IsInfinity(lat) &&
                   !double.IsNaN(lon) && !double.IsInfinity(lon) &&
                   lat >= -90.0 && lat <= 90.0 &&
                   lon >= -180.0 && lon <= 180.0;
        }

        public static string BuildStationGeocodeQuery(Station station, bool preferAddress = true)
        {
            ArgumentNullException.ThrowIfNull(station);

            string primaryPart = preferAddress && !string.IsNullOrWhiteSpace(station.Address)
                ? station.Address.Trim()
                : (!string.IsNullOrWhiteSpace(station.StationName) ? station.StationName.Trim() : station.Address?.Trim() ?? string.Empty);

            string cityPart = station.City?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(primaryPart) && string.IsNullOrWhiteSpace(cityPart))
                return string.Empty;

            var parts = new List<string>(3);
            if (!string.IsNullOrWhiteSpace(primaryPart))
                parts.Add(primaryPart);
            if (!string.IsNullOrWhiteSpace(cityPart) &&
                !primaryPart.Contains(cityPart, StringComparison.OrdinalIgnoreCase))
            {
                parts.Add(cityPart);
            }
            parts.Add("Việt Nam");

            return string.Join(", ", parts);
        }

        public static string NormalizeCacheKey(string? query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return string.Empty;

            return Regex.Replace(query.Trim(), @"\s+", " ").ToLowerInvariant();
        }

        /// <summary>
        /// Gom cụm danh sách trạm dừng trên lộ trình theo ngưỡng bán kính địa lý (km).
        /// Khi bán kính lớn (tương ứng thu nhỏ bản đồ / zoom xa), các trạm gần nhau gom thành 1 cụm hiển thị số lượng;
        /// khi bán kính nhỏ (phóng to / zoom gần), các cụm tách thành từng marker riêng lẻ.
        /// </summary>
        public List<StationClusterGroupDto> BuildStationClusters(
            IEnumerable<RouteStationMapPointDto> stations,
            double clusterRadiusKm = 15.0)
        {
            ArgumentNullException.ThrowIfNull(stations);
            var source = stations.ToList();
            var clusters = new List<StationClusterGroupDto>();

            if (source.Count == 0)
                return clusters;

            if (clusterRadiusKm <= 0)
            {
                return source.Select(s => new StationClusterGroupDto
                {
                    CenterLatitude = s.Latitude,
                    CenterLongitude = s.Longitude,
                    Stations = new List<RouteStationMapPointDto> { s }
                }).ToList();
            }

            var visited = new bool[source.Count];
            for (int i = 0; i < source.Count; i++)
            {
                if (visited[i]) continue;
                visited[i] = true;

                var members = new List<RouteStationMapPointDto> { source[i] };
                for (int j = i + 1; j < source.Count; j++)
                {
                    if (visited[j]) continue;

                    double distKm = CalculateHaversineDistanceKm(
                        source[i].Latitude, source[i].Longitude,
                        source[j].Latitude, source[j].Longitude);

                    if (distKm <= clusterRadiusKm)
                    {
                        visited[j] = true;
                        members.Add(source[j]);
                    }
                }

                clusters.Add(new StationClusterGroupDto
                {
                    CenterLatitude = members.Average(m => m.Latitude),
                    CenterLongitude = members.Average(m => m.Longitude),
                    Stations = members
                });
            }

            return clusters;
        }

        private static double CalculateHaversineDistanceKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double EarthRadiusKm = 6371.0;
            double dLat = (lat2 - lat1) * Math.PI / 180.0;
            double dLon = (lon2 - lon1) * Math.PI / 180.0;
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return EarthRadiusKm * c;
        }

        private readonly record struct GeocodeOutcome(
            (double Latitude, double Longitude)? Coordinates,
            bool IsNetworkOrTimeoutError,
            string? FailureReason);

        /// <summary>
        /// Sắp xếp các trạm dừng theo chuỗi hành trình di chuyển thực tế.
        /// </summary>
        private static List<Station> OrderStationsForRoute(string routeCode, List<Station> stations)
        {
            if (stations.Count <= 2)
                return stations.OrderByDescending(s => s.Latitude).ToList();

            switch (routeCode)
            {
                case "HN-DN-01":
                case "HN-SG-01":
                case "HN-HP-01":
                    return stations.OrderByDescending(s => s.Latitude).ToList();

                case "SG-VT-01":
                    // TP.HCM -> Dầu Giây -> Vũng Tàu: Dầu Giây nằm bắc hơn Miền Đông nên phải xếp theo tên trạm
                    string[] sgVtOrder = { "BX-MIENDONG", "BX-DAUGIAY", "BX-VUNGTAU" };
                    return stations
                        .OrderBy(s =>
                        {
                            int idx = Array.IndexOf(sgVtOrder, s.StationCode);
                            return idx < 0 ? int.MaxValue : idx;
                        })
                        .ThenByDescending(s => s.Latitude)
                        .ToList();

                case "SG-DL-01":
                    return stations.OrderBy(s => s.Latitude).ToList();
            }

            // Tuyến chưa khai báo hướng: nối chuỗi trạm gần nhau nhất bắt đầu từ trạm cực Bắc
            var remaining = stations.OrderByDescending(s => s.Latitude).ToList();
            var ordered = new List<Station>(remaining.Count) { remaining[0] };
            remaining.RemoveAt(0);

            while (remaining.Count > 0)
            {
                var last = ordered[^1];
                var next = remaining
                    .OrderBy(s => Math.Pow(s.Latitude!.Value - last.Latitude!.Value, 2)
                                + Math.Pow(s.Longitude!.Value - last.Longitude!.Value, 2))
                    .First();
                ordered.Add(next);
                remaining.Remove(next);
            }

            return ordered;
        }

        private static string FormatCoordinate(double latitude, double longitude)
            => string.Create(CultureInfo.InvariantCulture, $"{latitude:0.######},{longitude:0.######}");

        /// <summary>
        /// Sinh URL dẫn sang Google Maps Directions để xem chỉ đường trực tiếp trên trình duyệt hoặc Google Maps App.
        /// </summary>
        public string GetGoogleMapsDirectionsUrl(RouteMapDto route)
        {
            if (route.Stations.Count < 2)
            {
                var single = route.Stations.FirstOrDefault();
                if (single != null)
                {
                    return $"https://www.google.com/maps/search/?api=1&query={FormatCoordinate(single.Latitude, single.Longitude)}";
                }
                return "https://www.google.com/maps";
            }

            var origin = route.Stations.First();
            var destination = route.Stations.Last();

            var waypoints = route.Stations
                .Skip(1)
                .Take(route.Stations.Count - 2)
                .Select(s => FormatCoordinate(s.Latitude, s.Longitude));

            string waypointsParam = waypoints.Any() ? $"&waypoints={Uri.EscapeDataString(string.Join("|", waypoints))}" : "";

            return $"https://www.google.com/maps/dir/?api=1&origin={FormatCoordinate(origin.Latitude, origin.Longitude)}&destination={FormatCoordinate(destination.Latitude, destination.Longitude)}{waypointsParam}&travelmode=driving";
        }

        /// <summary>
        /// Sinh mã HTML5 + CSS3 + Leaflet/OpenStreetMap nhúng trong Microsoft WebView2.
        /// Hỗ trợ chuyển đổi các lớp bản đồ đường phố, vệ tinh, đánh dấu các trạm dừng với badge màu,
        /// vẽ đường polyline nối các trạm, tương tác click 2 chiều với WinForms qua WebMessage.
        /// </summary>
        public string GenerateInteractiveMapHtml(RouteMapDto routeMap)
        {
            var stationsJson = JsonSerializer.Serialize(routeMap.Stations);
            string routeNameEscaped = System.Web.HttpUtility.HtmlEncode(routeMap.RouteName);
            string routeCodeEscaped = System.Web.HttpUtility.HtmlEncode(routeMap.RouteCode);

            string mapTitle = string.Format(UiTranslator.Translate("Bản Đồ Lộ Trình - {0}"), routeCodeEscaped);
            string statStations = string.Format(UiTranslator.Translate("{0} trạm dừng"), routeMap.Stations.Count);
            string statDistance = string.Format(UiTranslator.Translate("{0:N0} km"), routeMap.DistanceKm);
            string statHours = string.Format(UiTranslator.Translate("{0:N1} giờ"), routeMap.EstimatedHours);
            string statPrice = string.Format(UiTranslator.Translate("{0:N0} VNĐ"), routeMap.BasePrice);
            string roleWaypoint = UiTranslator.Translate("Trạm trung gian");
            string roleDeparture = UiTranslator.Translate("Điểm khởi hành");
            string roleDestination = UiTranslator.Translate("Bến đến");
            string stationCodeLabel = UiTranslator.Translate("Mã trạm:");
            string addressLabel = UiTranslator.Translate("Địa chỉ:");

            return $$"""
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>{{mapTitle}}</title>
    <script>
        function notifyHost(type, message) {
            if (window.chrome && window.chrome.webview) {
                window.chrome.webview.postMessage({ type: type, message: message });
            }
        }
        window.addEventListener('error', function () {
            // Chỉ báo khi thư viện Leaflet không tải được; lỗi ảnh tile do handleTileError xử lý riêng
            if (typeof L === 'undefined') {
                notifyHost('mapError', 'Không tải được thư viện bản đồ (cần kết nối Internet).');
            }
        }, true);
    </script>
    <link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css" 
          integrity="sha256-p4NxAoJBhIIN+hmNHrzRCf9tD/miZyoHS5obTRR9BMY=" crossorigin=""/>
    <link rel="stylesheet" href="https://unpkg.com/leaflet.markercluster@1.5.3/dist/MarkerCluster.css" crossorigin=""/>
    <link rel="stylesheet" href="https://unpkg.com/leaflet.markercluster@1.5.3/dist/MarkerCluster.Default.css" crossorigin=""/>
    <script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js" 
            integrity="sha256-20nQCchB9co0qIjJZRGuk2/Z9VM+kNiyxNV1lvTlZBo=" crossorigin=""></script>
    <script src="https://unpkg.com/leaflet.markercluster@1.5.3/dist/leaflet.markercluster.js" crossorigin=""></script>
    <style>
        * {
            box-sizing: border-box;
            margin: 0;
            padding: 0;
            font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif;
        }
        html, body {
            width: 100%;
            height: 100%;
            overflow: hidden;
            background-color: #0f172a;
        }
        #map {
            width: 100%;
            height: 100%;
            z-index: 1;
        }

        /* Banner thông tin nổi trên bản đồ */
        .route-overlay-card {
            position: absolute;
            top: 14px;
            left: 14px;
            z-index: 1000;
            background: rgba(255, 255, 255, 0.95);
            backdrop-filter: blur(8px);
            border-radius: 12px;
            padding: 12px 18px;
            box-shadow: 0 10px 25px -5px rgba(0, 0, 0, 0.2), 0 8px 10px -6px rgba(0, 0, 0, 0.1);
            max-width: 420px;
            border: 1px solid rgba(226, 232, 240, 0.8);
            transition: all 0.2s ease;
        }
        .route-overlay-card:hover {
            box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.25);
        }
        .route-badge {
            display: inline-block;
            background: linear-gradient(135deg, #ea580c, #c2410c);
            color: #ffffff;
            font-size: 11px;
            font-weight: 700;
            letter-spacing: 0.5px;
            padding: 3px 8px;
            border-radius: 6px;
            text-transform: uppercase;
            margin-bottom: 6px;
        }
        .route-title {
            font-size: 15px;
            font-weight: 700;
            color: #0f172a;
            margin-bottom: 6px;
            line-height: 1.3;
        }
        .route-stats {
            display: flex;
            gap: 14px;
            font-size: 12px;
            color: #475569;
            font-weight: 500;
        }
        .route-stats span {
            display: flex;
            align-items: center;
            gap: 4px;
        }

        /* Marker Trạm dừng tùy chỉnh */
        .custom-pin {
            display: flex;
            align-items: center;
            justify-content: center;
            border-radius: 50%;
            color: #ffffff;
            font-weight: bold;
            font-size: 12px;
            box-shadow: 0 4px 10px rgba(0,0,0,0.35);
            border: 2.5px solid #ffffff;
            transition: transform 0.2s ease;
            cursor: pointer;
        }
        .custom-pin:hover {
            transform: scale(1.22);
            z-index: 9999 !important;
        }
        .pin-departure {
            background: linear-gradient(135deg, #10b981, #059669);
            box-shadow: 0 0 16px rgba(16, 185, 129, 0.6);
        }
        .pin-waypoint {
            background: linear-gradient(135deg, #0284c7, #0369a1);
        }
        .pin-destination {
            background: linear-gradient(135deg, #ef4444, #dc2626);
            box-shadow: 0 0 16px rgba(239, 68, 68, 0.6);
        }

        /* Cụm Marker (Marker Cluster Badge) */
        .station-cluster-wrap {
            background: transparent;
            border: none;
        }
        .station-cluster {
            width: 42px;
            height: 42px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            color: #ffffff;
            font-weight: 800;
            font-size: 14px;
            border: 3px solid #ffffff;
            box-shadow: 0 6px 16px rgba(15, 23, 42, 0.35), 0 0 0 5px rgba(234, 88, 12, 0.25);
            cursor: pointer;
            transition: transform 0.2s ease;
        }
        .station-cluster:hover {
            transform: scale(1.12);
        }
        .station-cluster.cluster-sm {
            background: linear-gradient(135deg, #ea580c, #c2410c);
        }
        .station-cluster.cluster-md {
            background: linear-gradient(135deg, #f59e0b, #d97706);
            box-shadow: 0 6px 16px rgba(15, 23, 42, 0.35), 0 0 0 5px rgba(245, 158, 11, 0.28);
        }
        .station-cluster.cluster-lg {
            background: linear-gradient(135deg, #ef4444, #dc2626);
            box-shadow: 0 6px 16px rgba(15, 23, 42, 0.35), 0 0 0 5px rgba(239, 68, 68, 0.28);
        }
        .badge-geo {
            background: #fef3c7;
            color: #92400e;
            margin-left: 4px;
        }

        /* Popup thông tin trạm dừng */
        .leaflet-popup-content-wrapper {
            border-radius: 12px;
            box-shadow: 0 15px 30px rgba(0,0,0,0.25);
            padding: 4px;
        }
        .station-popup {
            padding: 8px 6px;
            min-width: 220px;
        }
        .station-popup-badge {
            display: inline-block;
            font-size: 10px;
            font-weight: 700;
            padding: 2px 7px;
            border-radius: 4px;
            margin-bottom: 6px;
            text-transform: uppercase;
        }
        .badge-dep { background: #dcfce7; color: #166534; }
        .badge-way { background: #e0f2fe; color: #075985; }
        .badge-des { background: #fee2e2; color: #991b1b; }

        .station-popup h4 {
            font-size: 14px;
            font-weight: 700;
            color: #0f172a;
            margin-bottom: 4px;
        }
        .station-popup p {
            font-size: 12px;
            color: #475569;
            margin-bottom: 3px;
            line-height: 1.4;
        }
        .station-popup .coords {
            font-size: 11px;
            color: #64748b;
            font-family: monospace;
            background: #f1f5f9;
            padding: 3px 6px;
            border-radius: 4px;
            margin-top: 6px;
            display: inline-block;
        }

    </style>
</head>
<body>
    <div class="route-overlay-card">
        <span class="route-badge">{{routeCodeEscaped}}</span>
        <div class="route-title">{{routeNameEscaped}}</div>
        <div class="route-stats">
            <span>{{statStations}}</span>
            <span>{{statDistance}}</span>
            <span>{{statHours}}</span>
            <span>{{statPrice}}</span>
        </div>
    </div>

    <div id="map"></div>

    <script>
        const stations = {{stationsJson}};
        const markers = {};

        function escapeHtml(value) {
            return String(value == null ? '' : value).replace(/[&<>"']/g, function (ch) {
                return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[ch];
            });
        }

        // 1. Khởi tạo các lớp bản đồ (Base Layers)
        // OSM chặn request không đúng policy (403 Access blocked) nên dùng Esri World Street Map
        const streetLayer = L.tileLayer('https://server.arcgisonline.com/ArcGIS/rest/services/World_Street_Map/MapServer/tile/{z}/{y}/{x}', {
            maxZoom: 19,
            attribution: 'Tiles &copy; Esri'
        });

        const satelliteLayer = L.tileLayer('https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{z}/{y}/{x}', {
            maxZoom: 19,
            attribution: 'Tiles &copy; Esri'
        });

        // CARTO Voyager nay yêu cầu API key (watermark trong ảnh) nên dùng Esri World Topo Map
        const topoLayer = L.tileLayer('https://server.arcgisonline.com/ArcGIS/rest/services/World_Topo_Map/MapServer/tile/{z}/{y}/{x}', {
            maxZoom: 19,
            attribution: 'Tiles &copy; Esri'
        });

        // 2. Tạo bản đồ với chế độ mặc định
        const map = L.map('map', {
            center: [16.0, 107.5],
            zoom: 6,
            layers: [streetLayer]
        });

        const mapLayers = {
            street: streetLayer,
            satellite: satelliteLayer,
            topo: topoLayer
        };
        let activeLayer = streetLayer;

        let tileErrorNotified = false;
        let pendingTileCount = 0;
        function handleTileError() {
            pendingTileCount = Math.max(0, pendingTileCount - 1);
            if (tileErrorNotified) return;
            tileErrorNotified = true;
            notifyHost('mapError', 'Không tải được ảnh bản đồ. Vui lòng kiểm tra kết nối Internet.');
        }
        Object.values(mapLayers).forEach(layer => {
            layer.on('tileloadstart', () => { pendingTileCount++; });
            layer.on('tileload', () => { pendingTileCount = Math.max(0, pendingTileCount - 1); });
            layer.on('load', () => { pendingTileCount = 0; });
            layer.on('tileerror', handleTileError);
        });

        // 3. Cơ chế Marker Clustering (ưu tiên Leaflet.markercluster CDN, tự động fallback bằng JS thuần nếu CDN lỗi)
        function getClusterRadiusPx(zoom) {
            if (zoom <= 5) return 145;
            if (zoom <= 7) return 95;
            if (zoom <= 10) return 65;
            return 40;
        }

        function buildClusterDivIcon(count) {
            const sizeClass = count >= 10 ? 'cluster-lg' : (count >= 4 ? 'cluster-md' : 'cluster-sm');
            return L.divIcon({
                html: `<div class="station-cluster ${sizeClass}"><span>${count}</span></div>`,
                className: 'station-cluster-wrap',
                iconSize: [42, 42],
                iconAnchor: [21, 21]
            });
        }

        const useNativePluginCluster = (typeof L.markerClusterGroup === 'function');
        const markerClusterLayer = useNativePluginCluster
            ? L.markerClusterGroup({
                maxClusterRadius: getClusterRadiusPx,
                disableClusteringAtZoom: 13,
                spiderfyOnMaxZoom: true,
                showCoverageOnHover: false,
                zoomToBoundsOnClick: true,
                iconCreateFunction: function (cluster) {
                    return buildClusterDivIcon(cluster.getChildCount());
                }
            })
            : L.layerGroup();
        map.addLayer(markerClusterLayer);

        // Fallback gom cụm bằng JS thuần trong trường hợp script Leaflet.markercluster CDN không tải được
        const allStationEntries = [];
        function refreshFallbackClusters() {
            if (useNativePluginCluster) return;
            markerClusterLayer.clearLayers();
            const zoom = map.getZoom();
            if (zoom >= 13 || allStationEntries.length <= 1) {
                allStationEntries.forEach(item => markerClusterLayer.addLayer(item.marker));
                return;
            }

            const radiusPx = getClusterRadiusPx(zoom);
            const used = new Array(allStationEntries.length).fill(false);

            for (let i = 0; i < allStationEntries.length; i++) {
                if (used[i]) continue;
                used[i] = true;
                const seedPt = map.latLngToContainerPoint(allStationEntries[i].latLng);
                const group = [allStationEntries[i]];

                for (let j = i + 1; j < allStationEntries.length; j++) {
                    if (used[j]) continue;
                    const pt = map.latLngToContainerPoint(allStationEntries[j].latLng);
                    if (seedPt.distanceTo(pt) <= radiusPx) {
                        used[j] = true;
                        group.push(allStationEntries[j]);
                    }
                }

                if (group.length === 1) {
                    markerClusterLayer.addLayer(group[0].marker);
                } else {
                    const avgLat = group.reduce((s, x) => s + x.latLng[0], 0) / group.length;
                    const avgLon = group.reduce((s, x) => s + x.latLng[1], 0) / group.length;
                    const clusterMarker = L.marker([avgLat, avgLon], {
                        icon: buildClusterDivIcon(group.length)
                    });
                    clusterMarker.on('click', () => {
                        const bounds = L.latLngBounds(group.map(x => x.latLng));
                        map.flyToBounds(bounds, { padding: [60, 60], maxZoom: 13, duration: 0.8 });
                    });
                    markerClusterLayer.addLayer(clusterMarker);
                }
            }
        }

        if (!useNativePluginCluster) {
            map.on('zoomend moveend', refreshFallbackClusters);
        }

        // 4. Thêm các Marker vào Cluster Layer và đường Polyline kết nối
        const latLngs = [];

        stations.forEach((st, index) => {
            const latLng = [st.Latitude, st.Longitude];
            latLngs.push(latLng);

            // Phân loại pin màu
            let pinClass = "pin-waypoint";
            let badgeClass = "badge-way";
            let roleText = "{{roleWaypoint}}";

            if (st.IsDeparture) {
                pinClass = "pin-departure";
                badgeClass = "badge-dep";
                roleText = "{{roleDeparture}}";
            } else if (st.IsDestination) {
                pinClass = "pin-destination";
                badgeClass = "badge-des";
                roleText = "{{roleDestination}}";
            }

            // Tạo icon HTML
            const pinIcon = L.divIcon({
                className: 'custom-pin-container',
                html: `<div class="custom-pin ${pinClass}" style="width: 32px; height: 32px;">${st.StopOrder}</div>`,
                iconSize: [32, 32],
                iconAnchor: [16, 16],
                popupAnchor: [0, -18]
            });

            const marker = L.marker(latLng, { icon: pinIcon });
            markers[st.StationId] = marker;
            allStationEntries.push({ station: st, latLng: latLng, marker: marker });

            const geoBadge = st.IsGeocoded
                ? `<span class="station-popup-badge badge-geo">Geocode</span>`
                : '';

            // Popup nội dung chi tiết
            const popupContent = `
                <div class="station-popup">
                    <span class="station-popup-badge ${badgeClass}">${roleText}</span>${geoBadge}
                    <h4>${st.StopOrder}. ${escapeHtml(st.StationName)}</h4>
                    <p><strong>{{stationCodeLabel}}</strong> ${escapeHtml(st.StationCode)}</p>
                    <p><strong>{{addressLabel}}</strong> ${escapeHtml(st.Address)}${st.City ? ', ' + escapeHtml(st.City) : ''}</p>
                    <div class="coords">GPS: ${st.Latitude.toFixed(6)}, ${st.Longitude.toFixed(6)}</div>
                </div>
            `;
            marker.bindPopup(popupContent);

            // Bắn sự kiện ngược lại WinForms khi click vào marker
            marker.on('click', () => {
                if (window.chrome && window.chrome.webview) {
                    window.chrome.webview.postMessage({
                        type: 'stationSelected',
                        stationId: st.StationId,
                        order: st.StopOrder,
                        name: st.StationName
                    });
                }
            });

            if (useNativePluginCluster) {
                markerClusterLayer.addLayer(marker);
            }
        });

        // 5. Vẽ đường Polyline lộ trình nối các trạm
        if (latLngs.length > 1) {
            // Lớp viền phát sáng ngoài
            L.polyline(latLngs, {
                color: '#ea580c',
                weight: 8,
                opacity: 0.35,
                lineCap: 'round',
                lineJoin: 'round'
            }).addTo(map);

            // Lớp tim đường chính
            const polyline = L.polyline(latLngs, {
                color: '#c2410c',
                weight: 4,
                opacity: 0.9,
                dashArray: '8, 8',
                lineCap: 'round',
                lineJoin: 'round'
            }).addTo(map);

            // Tự động căn chỉnh màn hình vừa khớp toàn bộ lộ trình (chừa khoảng trên cho thẻ thông tin tuyến)
            map.fitBounds(polyline.getBounds(), { paddingTopLeft: [70, 130], paddingBottomRight: [60, 50] });
        } else if (latLngs.length === 1) {
            map.setView(latLngs[0], 13);
        }

        if (!useNativePluginCluster) {
            refreshFallbackClusters();
        }

        map.whenReady(function () {
            notifyHost('mapReady', 'Bản đồ lộ trình đã sẵn sàng.');
        });

        // 6. Các hàm JavaScript để WinForms C# gọi điều khiển
        function focusStation(stationId) {
            const marker = markers[stationId];
            if (!marker) return;

            if (useNativePluginCluster && typeof markerClusterLayer.zoomToShowLayer === 'function') {
                map.flyTo(marker.getLatLng(), Math.max(map.getZoom(), 14), { duration: 1.0 });
                map.once('moveend', () => {
                    markerClusterLayer.zoomToShowLayer(marker, () => marker.openPopup());
                });
            } else {
                map.flyTo(marker.getLatLng(), 14, { duration: 1.0 });
                map.once('moveend', () => {
                    refreshFallbackClusters();
                    marker.openPopup();
                });
            }
        }

        function fitRouteBounds() {
            if (latLngs.length > 1) {
                map.flyToBounds(L.latLngBounds(latLngs), { paddingTopLeft: [70, 130], paddingBottomRight: [60, 50], duration: 1.0 });
            } else if (latLngs.length === 1) {
                map.flyTo(latLngs[0], 13, { duration: 0.8 });
            }
        }

        function setMapLayer(layerName) {
            const target = mapLayers[layerName] || streetLayer;
            if (target === activeLayer) return;
            pendingTileCount = 0;
            map.removeLayer(activeLayer);
            map.addLayer(target);
            activeLayer = target;
        }

        function areMapTilesReady() {
            return pendingTileCount <= 0;
        }

        function getVisibleClusterCount() {
            return document.querySelectorAll('.station-cluster').length;
        }

        function getVisibleStationMarkerCount() {
            return document.querySelectorAll('.custom-pin').length;
        }
    </script>
</body>
</html>
""";
        }
    }
}
