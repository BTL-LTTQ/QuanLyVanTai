using System;

namespace QuanLyVanTai.BLL.DTOs
{
    public enum CheckInStatus
    {
        Success,
        AlreadyBoarded,
        Cancelled,
        Unpaid,
        WrongDate,
        Expired,
        NotFound,
        InvalidQr
    }

    /// <summary>
    /// Kết quả xử lý Check-in hành khách bằng mã QR
    /// </summary>
    public class CheckInResultDto
    {
        public bool Success { get; set; }
        public CheckInStatus Status { get; set; }
        public string Message { get; set; } = string.Empty;
        public int TicketId { get; set; }
        public string TicketCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string RouteName { get; set; } = string.Empty;
        public string VehiclePlate { get; set; } = string.Empty;
        public string SeatNumber { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime CheckInTime { get; set; } = DateTime.Now;
        public string CheckedInBy { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO hiển thị danh sách hành khách đã check-in lên xe trong ca làm việc
    /// </summary>
    public class CheckedInPassengerDto
    {
        public int TicketId { get; set; }
        public string TicketCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string SeatNumber { get; set; } = string.Empty;
        public string RouteName { get; set; } = string.Empty;
        public string VehiclePlate { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime CheckInTime { get; set; }
        public string CheckedInBy { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO thống kê số lượng khách check-in theo từng chuyến trong ngày (Realtime)
    /// </summary>
    public class TripCheckInStatDto
    {
        public int ScheduleId { get; set; }
        public string ScheduleCode { get; set; } = string.Empty;
        public int RouteId { get; set; }
        public string RouteName { get; set; } = string.Empty;
        public int VehicleId { get; set; }
        public string VehiclePlate { get; set; } = string.Empty;
        public DateTime DepartureTime { get; set; }
        public string DepartureTimeText => DepartureTime.ToString("HH:mm dd/MM");
        public string ScheduleStatus { get; set; } = string.Empty;
        public int TotalSeats { get; set; }
        public int PaidTicketsCount { get; set; }
        public int CheckedInCount { get; set; }
        public int PendingCheckInCount => Math.Max(0, PaidTicketsCount - CheckedInCount);
        public string CheckInProgressText => PaidTicketsCount > 0
            ? $"{CheckedInCount}/{PaidTicketsCount} ({(int)Math.Round(CheckedInCount * 100.0 / PaidTicketsCount)}%)"
            : "0/0 (0%)";
    }
}
