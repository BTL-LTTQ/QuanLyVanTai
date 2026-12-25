namespace QuanLyVanTai.BLL.DTOs
{
    /// <summary>
    /// Trạng thái của một chỗ ngồi/giường trên sơ đồ
    /// </summary>
    public enum SeatState
    {
        Available,  // Còn trống (cho phép chọn)
        Selected,   // Đang được khách click chọn
        Booked,     // Đã có khách đặt/mua vé
        Holding     // Đang giữ chỗ chờ thanh toán
    }

    /// <summary>
    /// Các dạng layout phương tiện chuẩn
    /// </summary>
    public enum VehicleLayoutType
    {
        Sleeper22WC,   // Giường nằm 22 chỗ + WC (2 tầng, 11 giường/tầng, WC tầng 1)
        Sleeper24,     // Giường nằm 24 chỗ (6 hàng, 2 dãy cabin, 2 tầng)
        Sleeper32WC,   // Giường nằm 32 chỗ + WC (2 tầng, 16 giường/tầng, WC tầng 1)
        Sleeper34      // Giường nằm 34 (hàng giữa lùi xuống 1)
    }

    /// <summary>
    /// Tiện ích cố định trên xe (WC...) vẽ lên sơ đồ nhưng không phải chỗ có thể đặt
    /// </summary>
    public class VehicleFacilityItem
    {
        public string Label { get; set; } = string.Empty;
        public int Floor { get; set; } = 1;
        public int Row { get; set; }
        public int Column { get; set; }
    }

    /// <summary>
    /// DTO đại diện cho một chỗ ngồi trên sơ đồ ghế
    /// </summary>
    public class SeatVisualItem
    {
        public string SeatCode { get; set; } = string.Empty; // Mã chỗ: A01, B02, L01, 01, P01
        public int Floor { get; set; } = 1;                  // 1: Tầng 1 / Tầng dưới, 2: Tầng 2 / Tầng trên
        public int Row { get; set; }                         // Chỉ số hàng (1-indexed)
        public int Column { get; set; }                      // Chỉ số cột (1-indexed)
        public SeatState State { get; set; } = SeatState.Available;
        public decimal PriceModifier { get; set; } = 0;      // Phụ phí ghế VIP (nếu có)
        public decimal FinalPrice { get; set; }              // Giá sau khi tính
        public string Description { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO tổng hợp sơ đồ chỗ ngồi của một chuyến/phương tiện
    /// </summary>
    public class VehicleSeatMapDto
    {
        public int VehicleId { get; set; }
        public string LicensePlate { get; set; } = string.Empty;
        public string VehicleType { get; set; } = string.Empty;
        public int TotalSeats { get; set; }
        public VehicleLayoutType LayoutType { get; set; }
        public int TotalFloors { get; set; } = 1;
        public int RowsPerFloor { get; set; }
        public int ColumnsPerFloor { get; set; }
        public decimal BasePrice { get; set; }
        public List<SeatVisualItem> Seats { get; set; } = new();
        public List<VehicleFacilityItem> Facilities { get; set; } = new();
    }
}
