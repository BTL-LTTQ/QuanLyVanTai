namespace QuanLyVanTai.BLL.DTOs
{
    /// <summary>
    /// DTO chứa thông tin đầy đủ để hiển thị lộ trình trên Bản đồ số (Map API / WebView2).
    /// </summary>
    public class RouteMapDto
    {
        public int RouteId { get; set; }
        public string RouteCode { get; set; } = string.Empty;
        public string RouteName { get; set; } = string.Empty;
        public decimal DistanceKm { get; set; }
        public decimal EstimatedHours { get; set; }
        public decimal BasePrice { get; set; }
        public string Status { get; set; } = "Active";

        /// <summary>Số trạm thuộc tuyến nhưng chưa có tọa độ GPS nên không hiển thị trên bản đồ.</summary>
        public int MissingCoordinateCount { get; set; }

        /// <summary>Số trạm thiếu GPS trong CSDL nhưng đã được tự động bổ sung tọa độ qua Geocoding.</summary>
        public int GeocodedStationCount { get; set; }

        /// <summary>Thông điệp cảnh báo thân thiện (nếu có trạm không thể geocode do lỗi mạng hoặc thiếu địa chỉ).</summary>
        public string? GeocodingWarning { get; set; }

        /// <summary>Danh sách các trạm không xác định được tọa độ GPS (để UI hiển thị cảnh báo mà không làm hỏng bản đồ).</summary>
        public List<UnresolvedRouteStationDto> UnresolvedStations { get; set; } = new();

        /// <summary>
        /// Danh sách các trạm dừng được sắp xếp tuần tự theo hành trình từ điểm xuất phát đến đích.
        /// </summary>
        public List<RouteStationMapPointDto> Stations { get; set; } = new();

        public RouteStationMapPointDto? DepartureStation => Stations.FirstOrDefault();
        public RouteStationMapPointDto? DestinationStation => Stations.Count > 1 ? Stations.LastOrDefault() : null;
    }

    /// <summary>
    /// Tọa độ và thông tin hiển thị của một trạm dừng / điểm đón trên bản đồ.
    /// </summary>
    public class RouteStationMapPointDto
    {
        public int StationId { get; set; }
        public string StationCode { get; set; } = string.Empty;
        public string StationName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public int StopOrder { get; set; }
        public bool IsDeparture { get; set; }
        public bool IsDestination { get; set; }

        /// <summary>Đánh dấu tọa độ được suy ra tự động từ dịch vụ Geocoding (thay vì có sẵn trong CSDL).</summary>
        public bool IsGeocoded { get; set; }

        public string DisplayText => $"{StopOrder}. {StationName} ({City})";
    }

    /// <summary>
    /// Thông tin trạm dừng thiếu tọa độ GPS và không thể geocode thành công.
    /// </summary>
    public class UnresolvedRouteStationDto
    {
        public int StationId { get; set; }
        public string StationCode { get; set; } = string.Empty;
        public string StationName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string FailureReason { get; set; } = string.Empty;
    }

    /// <summary>
    /// Nhóm cụm trạm dừng gần nhau theo bán kính địa lý (phục vụ kiểm thử và gom cụm dữ liệu bản đồ).
    /// </summary>
    public class StationClusterGroupDto
    {
        public double CenterLatitude { get; set; }
        public double CenterLongitude { get; set; }
        public List<RouteStationMapPointDto> Stations { get; set; } = new();
        public int Count => Stations.Count;
        public bool IsCluster => Stations.Count > 1;
    }
}
