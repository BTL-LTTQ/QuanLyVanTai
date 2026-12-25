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
            new() { Name = "Giường nằm 22 chỗ + WC", TotalSeats = 22, LayoutType = VehicleLayoutType.Sleeper22WC },
            new() { Name = "Giường nằm 24 chỗ", TotalSeats = 24, LayoutType = VehicleLayoutType.Sleeper24 },
            new() { Name = "Giường nằm 32 chỗ + WC", TotalSeats = 32, LayoutType = VehicleLayoutType.Sleeper32WC },
            new() { Name = "Giường nằm 34 chỗ", TotalSeats = 34, LayoutType = VehicleLayoutType.Sleeper34 }
        };

        public static VehicleTypeInfo? FindByName(string? name)
            => string.IsNullOrWhiteSpace(name)
                ? null
                : All.FirstOrDefault(t => string.Equals(t.Name, name.Trim(), StringComparison.OrdinalIgnoreCase));

        public static VehicleTypeInfo? FindBySeats(int totalSeats)
            => All.FirstOrDefault(t => t.TotalSeats == totalSeats);
    }
}
