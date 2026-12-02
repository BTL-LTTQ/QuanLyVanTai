namespace Core.Security
{
    public enum PermissionAction
    {
        View,
        Add,
        Edit,
        Delete,
        Export,
        Approve
    }

    public static class SystemRoles
    {
        public const string Admin = "Quản trị viên";
        public const string Manager = "Quản lý";
        public const string TicketStaff = "Nhân viên bán vé";
        public const string Customer = "Khách hàng";

        public static readonly string[] AllRoles = [Admin, Manager, TicketStaff, Customer];
    }

    public static class SystemMenus
    {
        public const string Route = "TuyenXe";
        public const string Schedule = "LichTrinh";
        public const string Station = "TramDung";
        public const string Vehicle = "PhuongTien";
        public const string Staff = "NhanSu";
        public const string TicketFare = "GiaVe";
        public const string Ticket = "QuanLyVe";
        public const string Promotion = "KhuyenMai";
        public const string Permission = "PhanQuyen";
        public const string AuditLog = "NhatKyHoatDong";

        public static readonly (string Code, string Name)[] AllMenus =
        [
            (Route, "Quản lý Tuyến xe"),
            (Schedule, "Điều độ Lịch trình"),
            (Station, "Quản lý Trạm dừng"),
            (Vehicle, "Quản lý Phương tiện"),
            (Staff, "Quản lý Nhân sự"),
            (TicketFare, "Bảng giá vé"),
            (Ticket, "Quản lý Vé xe"),
            (Promotion, "Quản lý Khuyến mãi"),
            (Permission, "Quản lý Phân quyền"),
            (AuditLog, "Nhật ký hoạt động")
        ];
    }
}
