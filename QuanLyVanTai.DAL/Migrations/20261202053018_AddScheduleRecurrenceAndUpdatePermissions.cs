using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuanLyVanTai.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddScheduleRecurrenceAndUpdatePermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RecurrenceDays",
                table: "Schedules",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecurrenceGroupId",
                table: "Schedules",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Schedules_RecurrenceGroupId",
                table: "Schedules",
                column: "RecurrenceGroupId");

            // Xóa bộ seed RolePermissions cũ (30 dòng gồm DichVu) và dòng DichVu (nếu có) trước khi nạp lại 27 dòng mới
            // để tránh xung đột unique index (RoleName, MenuCode) khi dịch chuyển Id.
            migrationBuilder.Sql("DELETE FROM [RolePermissions] WHERE [Id] BETWEEN 1 AND 30 OR [MenuCode] = N'DichVu';");

            var seedTime = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            migrationBuilder.Sql("SET IDENTITY_INSERT [RolePermissions] ON;");
            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "Id", "CanAdd", "CanDelete", "CanEdit", "CanExport", "CanView", "MenuCode", "MenuName", "RoleName", "UpdatedAt" },
                values: new object[,]
                {
                    { 1,  true,  true,  true,  true,  true,  "TuyenXe",       "Quản lý Tuyến xe",     "Quản trị viên",     seedTime },
                    { 2,  true,  true,  true,  true,  true,  "LichTrinh",     "Điều độ Lịch trình",   "Quản trị viên",     seedTime },
                    { 3,  true,  true,  true,  true,  true,  "TramDung",      "Quản lý Trạm dừng",    "Quản trị viên",     seedTime },
                    { 4,  true,  true,  true,  true,  true,  "PhuongTien",    "Quản lý Phương tiện",  "Quản trị viên",     seedTime },
                    { 5,  true,  true,  true,  true,  true,  "NhanSu",        "Quản lý Nhân sự",      "Quản trị viên",     seedTime },
                    { 6,  true,  true,  true,  true,  true,  "GiaVe",         "Quản lý Vé xe",        "Quản trị viên",     seedTime },
                    { 7,  true,  true,  true,  true,  true,  "KhuyenMai",     "Quản lý Khuyến mãi",   "Quản trị viên",     seedTime },
                    { 8,  true,  true,  true,  true,  true,  "PhanQuyen",     "Quản lý Phân quyền",   "Quản trị viên",     seedTime },
                    { 9,  true,  true,  true,  true,  true,  "NhatKyHoatDong", "Nhật ký hoạt động",   "Quản trị viên",     seedTime },

                    { 10, true,  false, true,  true,  true,  "TuyenXe",       "Quản lý Tuyến xe",     "Quản lý",           seedTime },
                    { 11, true,  false, true,  true,  true,  "LichTrinh",     "Điều độ Lịch trình",   "Quản lý",           seedTime },
                    { 12, true,  false, true,  true,  true,  "TramDung",      "Quản lý Trạm dừng",    "Quản lý",           seedTime },
                    { 13, true,  false, true,  true,  true,  "PhuongTien",    "Quản lý Phương tiện",  "Quản lý",           seedTime },
                    { 14, true,  false, true,  true,  true,  "NhanSu",        "Quản lý Nhân sự",      "Quản lý",           seedTime },
                    { 15, true,  false, true,  true,  true,  "GiaVe",         "Quản lý Vé xe",        "Quản lý",           seedTime },
                    { 16, true,  false, true,  true,  true,  "KhuyenMai",     "Quản lý Khuyến mãi",   "Quản lý",           seedTime },
                    { 17, false, false, false, true,  true,  "PhanQuyen",     "Quản lý Phân quyền",   "Quản lý",           seedTime },
                    { 18, false, false, false, true,  true,  "NhatKyHoatDong", "Nhật ký hoạt động",   "Quản lý",           seedTime },

                    { 19, false, false, false, false, true,  "TuyenXe",       "Quản lý Tuyến xe",     "Nhân viên bán vé",  seedTime },
                    { 20, false, false, false, false, false, "LichTrinh",     "Điều độ Lịch trình",   "Nhân viên bán vé",  seedTime },
                    { 21, false, false, false, false, false, "TramDung",      "Quản lý Trạm dừng",    "Nhân viên bán vé",  seedTime },
                    { 22, false, false, false, false, false, "PhuongTien",    "Quản lý Phương tiện",  "Nhân viên bán vé",  seedTime },
                    { 23, false, false, false, false, false, "NhanSu",        "Quản lý Nhân sự",      "Nhân viên bán vé",  seedTime },
                    { 24, true,  false, true,  true,  true,  "GiaVe",         "Quản lý Vé xe",        "Nhân viên bán vé",  seedTime },
                    { 25, false, false, false, false, true,  "KhuyenMai",     "Quản lý Khuyến mãi",   "Nhân viên bán vé",  seedTime },
                    { 26, false, false, false, false, false, "PhanQuyen",     "Quản lý Phân quyền",   "Nhân viên bán vé",  seedTime },
                    { 27, false, false, false, false, false, "NhatKyHoatDong", "Nhật ký hoạt động",   "Nhân viên bán vé",  seedTime }
                });
            migrationBuilder.Sql("SET IDENTITY_INSERT [RolePermissions] OFF;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Schedules_RecurrenceGroupId",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "RecurrenceDays",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "RecurrenceGroupId",
                table: "Schedules");

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "MenuCode", "MenuName" },
                values: new object[] { "DichVu", "Quản lý Dịch vụ" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "MenuCode", "MenuName" },
                values: new object[] { "GiaVe", "Quản lý Giá vé" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "MenuCode", "MenuName" },
                values: new object[] { "KhuyenMai", "Quản lý Khuyến mãi" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "MenuCode", "MenuName" },
                values: new object[] { "PhanQuyen", "Quản lý Phân quyền" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CanDelete", "MenuCode", "MenuName", "RoleName" },
                values: new object[] { true, "NhatKyHoatDong", "Nhật ký hoạt động", "Quản trị viên" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "MenuCode", "MenuName" },
                values: new object[] { "TuyenXe", "Quản lý Tuyến xe" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "MenuCode", "MenuName" },
                values: new object[] { "LichTrinh", "Điều độ Lịch trình" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "MenuCode", "MenuName" },
                values: new object[] { "TramDung", "Quản lý Trạm dừng" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "MenuCode", "MenuName" },
                values: new object[] { "PhuongTien", "Quản lý Phương tiện" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "MenuCode", "MenuName" },
                values: new object[] { "NhanSu", "Quản lý Nhân sự" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "MenuCode", "MenuName" },
                values: new object[] { "DichVu", "Quản lý Dịch vụ" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CanAdd", "CanEdit", "MenuCode", "MenuName" },
                values: new object[] { true, true, "GiaVe", "Quản lý Giá vé" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CanAdd", "CanEdit", "MenuCode", "MenuName" },
                values: new object[] { true, true, "KhuyenMai", "Quản lý Khuyến mãi" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CanExport", "MenuCode", "MenuName", "RoleName" },
                values: new object[] { true, "PhanQuyen", "Quản lý Phân quyền", "Quản lý" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CanExport", "CanView", "MenuCode", "MenuName", "RoleName" },
                values: new object[] { true, true, "NhatKyHoatDong", "Nhật ký hoạt động", "Quản lý" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CanView", "MenuCode", "MenuName" },
                values: new object[] { true, "TuyenXe", "Quản lý Tuyến xe" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "MenuCode", "MenuName" },
                values: new object[] { "LichTrinh", "Điều độ Lịch trình" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "MenuCode", "MenuName" },
                values: new object[] { "TramDung", "Quản lý Trạm dừng" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CanAdd", "CanEdit", "CanExport", "CanView", "MenuCode", "MenuName" },
                values: new object[] { false, false, false, false, "PhuongTien", "Quản lý Phương tiện" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CanView", "MenuCode", "MenuName" },
                values: new object[] { false, "NhanSu", "Quản lý Nhân sự" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "MenuCode", "MenuName" },
                values: new object[] { "DichVu", "Quản lý Dịch vụ" });

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CanAdd", "CanView", "MenuCode", "MenuName" },
                values: new object[] { true, true, "GiaVe", "Quản lý Giá vé" });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "Id", "CanAdd", "CanDelete", "CanEdit", "CanExport", "CanView", "MenuCode", "MenuName", "RoleName", "UpdatedAt" },
                values: new object[,]
                {
                    { 28, false, false, false, false, true, "KhuyenMai", "Quản lý Khuyến mãi", "Nhân viên bán vé", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 29, false, false, false, false, false, "PhanQuyen", "Quản lý Phân quyền", "Nhân viên bán vé", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 30, false, false, false, false, false, "NhatKyHoatDong", "Nhật ký hoạt động", "Nhân viên bán vé", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });
        }
    }
}
