using System.Net;
using System.Net.Http;
using System.Text;
using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL;
using QuanLyVanTai.DAL.Models;
using QuanLyVanTai.Tests.Helpers;

namespace QuanLyVanTai.Tests.BLL
{
    public class RouteMapServiceTests
    {
        [Fact]
        public async Task GetActiveRoutesWithStationsAsync_ReturnsActiveRoutesWithStationSummary()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            using (var db = TestDbContextFactory.Create(dbName))
            {
                var r1 = new Route
                {
                    RouteCode = "HN-DN-01",
                    RouteName = "Hà Nội - Đà Nẵng",
                    DistanceKm = 760m,
                    EstimatedHours = 14.5m,
                    BasePrice = 380000m,
                    Status = "Active"
                };
                var r2 = new Route
                {
                    RouteCode = "HN-SG-01",
                    RouteName = "Hà Nội - Sài Gòn",
                    DistanceKm = 1720m,
                    EstimatedHours = 32m,
                    BasePrice = 750000m,
                    Status = "Suspended"
                };
                var st1 = new Station { StationCode = "BX-MD", StationName = "Mỹ Đình", Address = "Phạm Hùng", City = "Hà Nội", Status = "Active", Latitude = 21.028, Longitude = 105.778 };
                var st2 = new Station { StationCode = "BX-DN", StationName = "Đà Nẵng", Address = "Tôn Đức Thắng", City = "Đà Nẵng", Status = "Active", Latitude = 16.059, Longitude = 108.172 };

                r1.Stations.Add(st1);
                r1.Stations.Add(st2);

                db.Routes.AddRange(r1, r2);
                db.Stations.AddRange(st1, st2);
                await db.SaveChangesAsync();
            }

            var service = new RouteMapService(() => TestDbContextFactory.Create(dbName));

            // Act
            var routes = await service.GetActiveRoutesWithStationsAsync();

            // Assert
            Assert.Single(routes);
            var activeRoute = routes.First();
            Assert.Equal("HN-DN-01", activeRoute.RouteCode);
            Assert.Equal(2, activeRoute.StationCount);
            Assert.Contains("Mỹ Đình", activeRoute.StationNames);
            Assert.Contains("Đà Nẵng", activeRoute.StationNames);
        }

        [Fact]
        public async Task GetRouteMapDataAsync_OrdersStationsAndMarksDepartureAndDestination()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            int routeId = 0;
            using (var db = TestDbContextFactory.Create(dbName))
            {
                var route = new Route
                {
                    RouteCode = "HN-DN-01",
                    RouteName = "Hà Nội - Đà Nẵng",
                    DistanceKm = 760m,
                    EstimatedHours = 14.5m,
                    BasePrice = 380000m,
                    Status = "Active"
                };

                // Trạm dừng không theo thứ tự vĩ độ
                var stDaNang = new Station { StationCode = "BX-DN", StationName = "Đà Nẵng", Address = "Tôn Đức Thắng", City = "Đà Nẵng", Status = "Active", Latitude = 16.059, Longitude = 108.172 };
                var stMyDinh = new Station { StationCode = "BX-MD", StationName = "Mỹ Đình", Address = "Phạm Hùng", City = "Hà Nội", Status = "Active", Latitude = 21.028, Longitude = 105.778 };
                var stVinh = new Station { StationCode = "BX-VH", StationName = "Vinh", Address = "Lê Lợi", City = "Nghệ An", Status = "Active", Latitude = 18.679, Longitude = 105.681 };

                route.Stations.Add(stDaNang);
                route.Stations.Add(stMyDinh);
                route.Stations.Add(stVinh);

                db.Routes.Add(route);
                await db.SaveChangesAsync();
                routeId = route.Id;
            }

            var service = new RouteMapService(() => TestDbContextFactory.Create(dbName));

            // Act
            var mapDto = await service.GetRouteMapDataAsync(routeId);

            // Assert
            Assert.NotNull(mapDto);
            Assert.Equal(3, mapDto.Stations.Count);

            // Tuyến HN-DN được sắp xếp từ Bắc vào Nam (vĩ độ giảm dần): Mỹ Đình -> Vinh -> Đà Nẵng
            Assert.Equal("BX-MD", mapDto.Stations[0].StationCode);
            Assert.True(mapDto.Stations[0].IsDeparture);
            Assert.False(mapDto.Stations[0].IsDestination);
            Assert.Equal(1, mapDto.Stations[0].StopOrder);

            Assert.Equal("BX-VH", mapDto.Stations[1].StationCode);
            Assert.False(mapDto.Stations[1].IsDeparture);
            Assert.False(mapDto.Stations[1].IsDestination);
            Assert.Equal(2, mapDto.Stations[1].StopOrder);

            Assert.Equal("BX-DN", mapDto.Stations[2].StationCode);
            Assert.False(mapDto.Stations[2].IsDeparture);
            Assert.True(mapDto.Stations[2].IsDestination);
            Assert.Equal(3, mapDto.Stations[2].StopOrder);

            Assert.NotNull(mapDto.DepartureStation);
            Assert.Equal("BX-MD", mapDto.DepartureStation.StationCode);
            Assert.NotNull(mapDto.DestinationStation);
            Assert.Equal("BX-DN", mapDto.DestinationStation.StationCode);
        }

        [Fact]
        public void GenerateInteractiveMapHtml_ContainsLeafletAndCoordinates()
        {
            // Arrange
            var service = new RouteMapService();
            var route = new RouteMapDto
            {
                RouteId = 1,
                RouteCode = "HN-DN-01",
                RouteName = "Hà Nội - Đà Nẵng",
                DistanceKm = 760m,
                EstimatedHours = 14.5m,
                BasePrice = 380000m,
                Stations = new List<RouteStationMapPointDto>
                {
                    new RouteStationMapPointDto { StationId = 1, StationCode = "BX-MD", StationName = "Mỹ Đình", Address = "Phạm Hùng", City = "Hà Nội", Latitude = 21.028511, Longitude = 105.778330, StopOrder = 1, IsDeparture = true },
                    new RouteStationMapPointDto { StationId = 2, StationCode = "BX-DN", StationName = "Đà Nẵng", Address = "Tôn Đức Thắng", City = "Đà Nẵng", Latitude = 16.059424, Longitude = 108.172459, StopOrder = 2, IsDestination = true }
                }
            };

            // Act
            string html = service.GenerateInteractiveMapHtml(route);

            // Assert
            Assert.Contains("leaflet.js", html);
            Assert.Contains("HN-DN-01", html);
            Assert.Contains("21.028511", html);
            Assert.Contains("108.172459", html);
            Assert.Contains("L.polyline", html);
            Assert.Contains("chrome.webview.postMessage", html);
        }

        [Fact]
        public void GetGoogleMapsDirectionsUrl_GeneratesValidGoogleMapsUrl()
        {
            // Arrange
            var service = new RouteMapService();
            var route = new RouteMapDto
            {
                RouteId = 1,
                RouteCode = "HN-DN-01",
                RouteName = "Hà Nội - Đà Nẵng",
                Stations = new List<RouteStationMapPointDto>
                {
                    new RouteStationMapPointDto { StationId = 1, Latitude = 21.028, Longitude = 105.778, StopOrder = 1, IsDeparture = true },
                    new RouteStationMapPointDto { StationId = 2, Latitude = 18.679, Longitude = 105.681, StopOrder = 2 },
                    new RouteStationMapPointDto { StationId = 3, Latitude = 16.059, Longitude = 108.172, StopOrder = 3, IsDestination = true }
                }
            };

            // Act
            string url = service.GetGoogleMapsDirectionsUrl(route);

            // Assert
            Assert.StartsWith("https://www.google.com/maps/dir/", url);
            Assert.Contains("origin=21.028,105.778", url);
            Assert.Contains("destination=16.059,108.172", url);
            Assert.Contains("waypoints=", url);
            Assert.Contains("travelmode=driving", url);
        }

        [Fact]
        public void DatabaseSeeder_SeedsStationCoordinatesAndRouteLinks()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var db = TestDbContextFactory.Create(dbName))
            {
                DatabaseSeeder.SeedSampleData(db);

                var stationsWithCoords = db.Stations.Where(s => s.Latitude != null && s.Longitude != null).ToList();
                Assert.True(stationsWithCoords.Count >= 6);

                var routesWithStations = db.Routes.Include(r => r.Stations).Where(r => r.Stations.Any()).ToList();
                Assert.True(routesWithStations.Count >= 5);
            }
        }

        // ── G2: Geocoding, Address Cache, Network Fallback & Clustering ──────

        [Fact]
        public async Task GetRouteMapDataAsync_WhenAllStationsHaveDbCoordinates_DoesNotCallGeocodingApi()
        {
            var dbName = Guid.NewGuid().ToString();
            int routeId;
            using (var db = TestDbContextFactory.Create(dbName))
            {
                var route = new Route
                {
                    RouteCode = "HN-HP-01",
                    RouteName = "Hà Nội - Hải Phòng",
                    DistanceKm = 120m,
                    EstimatedHours = 2.5m,
                    BasePrice = 150000m,
                    Status = "Active"
                };
                route.Stations.Add(new Station
                {
                    StationCode = "BX-GL",
                    StationName = "Bến xe Gia Lâm",
                    Address = "Số 9 Ngô Gia Khảm",
                    City = "Hà Nội",
                    Status = "Active",
                    Latitude = 21.0481,
                    Longitude = 105.8783
                });
                route.Stations.Add(new Station
                {
                    StationCode = "BX-NI",
                    StationName = "Bến xe Niệm Nghĩa",
                    Address = "275 Trần Nguyên Hãn",
                    City = "Hải Phòng",
                    Status = "Active",
                    Latitude = 20.8449,
                    Longitude = 106.6660
                });
                db.Routes.Add(route);
                await db.SaveChangesAsync();
                routeId = route.Id;
            }

            var handler = new FakeGeocodeHttpMessageHandler(_ =>
                throw new InvalidOperationException("Không được gọi HTTP khi trạm đã có đủ tọa độ trong DB!"));
            using var httpClient = new HttpClient(handler);
            var service = new RouteMapService(() => TestDbContextFactory.Create(dbName), httpClient);

            var mapDto = await service.GetRouteMapDataAsync(routeId);

            Assert.NotNull(mapDto);
            Assert.Equal(0, handler.CallCount);
            Assert.Equal(2, mapDto!.Stations.Count);
            Assert.Equal(0, mapDto.GeocodedStationCount);
            Assert.Equal(0, mapDto.MissingCoordinateCount);
            Assert.All(mapDto.Stations, s => Assert.False(s.IsGeocoded));
        }

        [Fact]
        public async Task GetRouteMapDataAsync_MissingStationCoordinates_GeocodesViaHttpClientAndCachesByAddress()
        {
            var dbName = Guid.NewGuid().ToString();
            int routeId;
            using (var db = TestDbContextFactory.Create(dbName))
            {
                var route = new Route
                {
                    RouteCode = "HN-DN-01",
                    RouteName = "Hà Nội - Đà Nẵng",
                    DistanceKm = 760m,
                    EstimatedHours = 14.5m,
                    BasePrice = 380000m,
                    Status = "Active"
                };

                route.Stations.Add(new Station
                {
                    StationCode = "BX-MD",
                    StationName = "Bến xe Mỹ Đình",
                    Address = "20 Phạm Hùng",
                    City = "Hà Nội",
                    Status = "Active",
                    Latitude = 21.0285,
                    Longitude = 105.7783
                });
                // Trạm Vinh bị thiếu tọa độ GPS nhưng có địa chỉ hợp lệ
                route.Stations.Add(new Station
                {
                    StationCode = "BX-VH",
                    StationName = "Bến xe Bắc Vinh",
                    Address = "77 Lê Lợi",
                    City = "Nghệ An",
                    Status = "Active",
                    Latitude = null,
                    Longitude = null
                });
                route.Stations.Add(new Station
                {
                    StationCode = "BX-DN",
                    StationName = "Bến xe Trung tâm Đà Nẵng",
                    Address = "Tôn Đức Thắng",
                    City = "Đà Nẵng",
                    Status = "Active",
                    Latitude = 16.0594,
                    Longitude = 108.1725
                });

                db.Routes.Add(route);
                await db.SaveChangesAsync();
                routeId = route.Id;
            }

            var handler = new FakeGeocodeHttpMessageHandler(_ =>
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        "[{\"lat\":\"18.679585\",\"lon\":\"105.681335\",\"display_name\":\"77 Lê Lợi, Vinh, Nghệ An\"}]",
                        Encoding.UTF8,
                        "application/json")
                });

            using var httpClient = new HttpClient(handler);
            var service = new RouteMapService(() => TestDbContextFactory.Create(dbName), httpClient);

            // Lần gọi thứ 1: gọi HTTP 1 lần duy nhất cho trạm Vinh và lưu cache
            var firstLoad = await service.GetRouteMapDataAsync(routeId);
            Assert.NotNull(firstLoad);
            Assert.Equal(1, handler.CallCount);
            Assert.Equal(1, service.CachedGeocodeCount);
            Assert.Equal(3, firstLoad!.Stations.Count);
            Assert.Equal(1, firstLoad.GeocodedStationCount);
            Assert.Equal(0, firstLoad.MissingCoordinateCount);

            var vinhStation = firstLoad.Stations.Single(s => s.StationCode == "BX-VH");
            Assert.True(vinhStation.IsGeocoded);
            Assert.Equal(18.679585, vinhStation.Latitude, 5);
            Assert.Equal(105.681335, vinhStation.Longitude, 5);
            Assert.Equal(2, vinhStation.StopOrder); // Giữa Mỹ Đình (1) và Đà Nẵng (3)

            // Lần gọi thứ 2 (cùng địa chỉ, khác hoa thường/khoảng trắng): lấy từ cache, không phát sinh thêm request HTTP
            var cachedDirect = await service.GeocodeAddressAsync("  77 LÊ LỢI,   Nghệ An, Việt Nam  ");
            Assert.NotNull(cachedDirect);
            Assert.Equal(1, handler.CallCount);

            var secondLoad = await service.GetRouteMapDataAsync(routeId);
            Assert.NotNull(secondLoad);
            Assert.Equal(1, handler.CallCount);
            Assert.Equal(3, secondLoad!.Stations.Count);
        }

        [Fact]
        public async Task GetRouteMapDataAsync_WhenGeocodingNetworkFailsOrTimesOut_FallsBackGracefullyWithoutCrashing()
        {
            var dbName = Guid.NewGuid().ToString();
            int routeId;
            using (var db = TestDbContextFactory.Create(dbName))
            {
                var route = new Route
                {
                    RouteCode = "HN-DN-01",
                    RouteName = "Hà Nội - Đà Nẵng",
                    DistanceKm = 760m,
                    EstimatedHours = 14.5m,
                    BasePrice = 380000m,
                    Status = "Active"
                };

                route.Stations.Add(new Station
                {
                    StationCode = "BX-MD",
                    StationName = "Bến xe Mỹ Đình",
                    Address = "20 Phạm Hùng",
                    City = "Hà Nội",
                    Status = "Active",
                    Latitude = 21.0285,
                    Longitude = 105.7783
                });
                route.Stations.Add(new Station
                {
                    StationCode = "BX-HUE",
                    StationName = "Bến xe Phía Nam Huế",
                    Address = "97 An Dương Vương",
                    City = "Huế",
                    Status = "Active",
                    Latitude = null,
                    Longitude = null
                });
                route.Stations.Add(new Station
                {
                    StationCode = "BX-DN",
                    StationName = "Bến xe Đà Nẵng",
                    Address = "Tôn Đức Thắng",
                    City = "Đà Nẵng",
                    Status = "Active",
                    Latitude = 16.0594,
                    Longitude = 108.1725
                });

                db.Routes.Add(route);
                await db.SaveChangesAsync();
                routeId = route.Id;
            }

            // 1. Giả lập mất mạng (HttpRequestException)
            var offlineHandler = new FakeGeocodeHttpMessageHandler(_ =>
                throw new HttpRequestException("Simulated offline network failure"));
            using var offlineClient = new HttpClient(offlineHandler);
            var offlineService = new RouteMapService(() => TestDbContextFactory.Create(dbName), offlineClient);

            var offlineMap = await offlineService.GetRouteMapDataAsync(routeId);
            Assert.NotNull(offlineMap);
            Assert.Equal(2, offlineMap!.Stations.Count);
            Assert.Equal(1, offlineMap.MissingCoordinateCount);
            Assert.Single(offlineMap.UnresolvedStations);
            Assert.Equal("BX-HUE", offlineMap.UnresolvedStations[0].StationCode);
            Assert.False(string.IsNullOrWhiteSpace(offlineMap.GeocodingWarning));

            // 2. Giả lập quá thời gian chờ (Timeout)
            var slowHandler = new FakeGeocodeHttpMessageHandler(async (_, token) =>
            {
                await Task.Delay(TimeSpan.FromSeconds(5), token);
                return new HttpResponseMessage(HttpStatusCode.OK);
            });
            using var slowClient = new HttpClient(slowHandler);
            var timeoutService = new RouteMapService(
                () => TestDbContextFactory.Create(dbName),
                slowClient,
                geocodeTimeout: TimeSpan.FromMilliseconds(60));

            var timeoutMap = await timeoutService.GetRouteMapDataAsync(routeId);
            Assert.NotNull(timeoutMap);
            Assert.Equal(2, timeoutMap!.Stations.Count);
            Assert.Equal(1, timeoutMap.MissingCoordinateCount);
            Assert.Contains("timeout", timeoutMap.GeocodingWarning!, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void BuildStationClusters_GroupsNearbyStationsWhenZoomedOutAndSplitsWhenZoomedIn()
        {
            var service = new RouteMapService();
            var stations = new List<RouteStationMapPointDto>
            {
                // Hai bến xe tại Hà Nội cách nhau ~7.5 km
                new() { StationId = 1, StationCode = "BX-MD", StationName = "Mỹ Đình", City = "Hà Nội", Latitude = 21.0285, Longitude = 105.7783, StopOrder = 1, IsDeparture = true },
                new() { StationId = 2, StationCode = "BX-GB", StationName = "Giáp Bát", City = "Hà Nội", Latitude = 20.9803, Longitude = 105.8415, StopOrder = 2 },
                // Bến xe Đà Nẵng ở xa (~600 km)
                new() { StationId = 3, StationCode = "BX-DN", StationName = "Đà Nẵng", City = "Đà Nẵng", Latitude = 16.0594, Longitude = 108.1725, StopOrder = 3, IsDestination = true }
            };

            // Khi thu nhỏ bản đồ (bán kính gom cụm 25 km): 2 trạm Hà Nội gom thành 1 cluster có Count = 2
            var zoomedOutClusters = service.BuildStationClusters(stations, clusterRadiusKm: 25.0);
            Assert.Equal(2, zoomedOutClusters.Count);
            var hanoiCluster = zoomedOutClusters.Single(c => c.IsCluster);
            Assert.Equal(2, hanoiCluster.Count);
            Assert.Contains(hanoiCluster.Stations, s => s.StationCode == "BX-MD");
            Assert.Contains(hanoiCluster.Stations, s => s.StationCode == "BX-GB");

            // Khi phóng to bản đồ (bán kính gom cụm 2 km): tách thành 3 marker độc lập
            var zoomedInClusters = service.BuildStationClusters(stations, clusterRadiusKm: 2.0);
            Assert.Equal(3, zoomedInClusters.Count);
            Assert.All(zoomedInClusters, c => Assert.False(c.IsCluster));
        }

        [Fact]
        public void GenerateInteractiveMapHtml_IncludesMarkerClusterAndFallbackAndNavigationHooks()
        {
            var service = new RouteMapService();
            var route = new RouteMapDto
            {
                RouteId = 1,
                RouteCode = "HN-DN-01",
                RouteName = "Hà Nội - Đà Nẵng",
                DistanceKm = 760m,
                EstimatedHours = 14.5m,
                BasePrice = 380000m,
                Stations = new List<RouteStationMapPointDto>
                {
                    new() { StationId = 1, StationCode = "BX-MD", StationName = "Mỹ Đình", Address = "20 Phạm Hùng", City = "Hà Nội", Latitude = 21.0285, Longitude = 105.7783, StopOrder = 1, IsDeparture = true },
                    new() { StationId = 2, StationCode = "BX-VH", StationName = "Bắc Vinh", Address = "77 Lê Lợi", City = "Nghệ An", Latitude = 18.6796, Longitude = 105.6813, StopOrder = 2, IsGeocoded = true },
                    new() { StationId = 3, StationCode = "BX-DN", StationName = "Đà Nẵng", Address = "Tôn Đức Thắng", City = "Đà Nẵng", Latitude = 16.0594, Longitude = 108.1725, StopOrder = 3, IsDestination = true }
                }
            };

            string html = service.GenerateInteractiveMapHtml(route);

            Assert.Contains("leaflet.markercluster.js", html);
            Assert.Contains("L.markerClusterGroup", html);
            Assert.Contains("refreshFallbackClusters", html);
            Assert.Contains("station-cluster", html);
            Assert.Contains("focusStation", html);
            Assert.Contains("fitRouteBounds", html);
            Assert.Contains("setMapLayer", html);
            Assert.Contains("Geocode", html);
        }

        private sealed class FakeGeocodeHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _responder;
            public int CallCount { get; private set; }

            public FakeGeocodeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> syncResponder)
            {
                _responder = (req, _) => Task.FromResult(syncResponder(req));
            }

            public FakeGeocodeHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> asyncResponder)
            {
                _responder = asyncResponder;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                CallCount++;
                return _responder(request, cancellationToken);
            }
        }
    }
}
