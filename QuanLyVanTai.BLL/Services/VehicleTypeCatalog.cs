using QuanLyVanTai.BLL.DTOs;

namespace QuanLyVanTai.BLL.Services
{
    public sealed class VehicleTypeInfo
    {
        public string Name { get; init; } = string.Empty;
        public int TotalSeats { get; init; }
        public VehicleLayoutType LayoutType { get; init; }
    }

    /// <summary>
    /// Danh sách loại xe dùng chung cho combobox quản lý/lọc xe và sơ đồ ghế.
    /// </summary>
    public static class VehicleTypeCatalog
    {
        public static readonly IReadOnlyList<VehicleTypeInfo> All = new List<VehicleTypeInfo>
        {
            new() { Name = "Limousine 9 chỗ", TotalSeats = 9, LayoutType = VehicleLayoutType.Seater9 },
            new() { Name = "Giường nằm 24 chỗ", TotalSeats = 24, LayoutType = VehicleLayoutType.Sleeper24 },
            new() { Name = "Ghế ngồi 28 chỗ", TotalSeats = 28, LayoutType = VehicleLayoutType.Seater28 },
            new() { Name = "Giường nằm 34 chỗ", TotalSeats = 34, LayoutType = VehicleLayoutType.Sleeper34 },
            new() { Name = "Giường nằm 40 chỗ", TotalSeats = 40, LayoutType = VehicleLayoutType.Sleeper40 },
            new() { Name = "Ghế ngồi 45 chỗ", TotalSeats = 45, LayoutType = VehicleLayoutType.Seater45 }
        };

        public static VehicleTypeInfo? FindByName(string? name)
            => string.IsNullOrWhiteSpace(name)
                ? null
                : All.FirstOrDefault(t => string.Equals(t.Name, name.Trim(), StringComparison.OrdinalIgnoreCase));

        public static VehicleTypeInfo? FindBySeats(int totalSeats)
            => All.FirstOrDefault(t => t.TotalSeats == totalSeats);
    }
}
