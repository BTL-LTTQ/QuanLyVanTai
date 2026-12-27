# Hệ Thống Quản Lý Vận Tải Hành Khách Liên Tỉnh (QuanLyVanTai)

[![Build Status](https://img.shields.io/badge/Build-Passing-brightgreen?logo=githubactions&logoColor=white)](.github/workflows/build.yml)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/Platform-Windows%20Forms%20x64-0078D6?logo=windows&logoColor=white)](#)
[![Version](https://img.shields.io/badge/Version-1.2.0-blue)](version.json)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

> **Đồ án môn học: Lập trình trực quan (LTTQ)**  
> Ứng dụng Desktop **Windows Forms (.NET 10)** quản lý toàn diện hoạt động vận tải hành khách liên tỉnh: điều hành tuyến xe – bến trạm – đội xe – tài xế, điều độ lịch trình chống xung đột, bán vé tại quầy & đặt vé trực tuyến theo sơ đồ ghế trực quan, thanh toán điện tử (VNPay/MoMo), bản đồ lộ trình tương tác (Geocoding + Marker Clustering), trợ lý ảo AI Chatbot, xuất báo cáo Excel/PDF kèm xem trước bản in, phân trang danh sách và bộ cài đặt ClickOnce chuyên nghiệp.

---

## 📑 Mục Lục

1. [Giới Thiệu & Kiến Trúc Hệ Thống](#-1-giới-thiệu--kiến-trúc-hệ-thống)
2. [Công Nghệ & Thư Viện NuGet](#-2-công-nghệ--thư-viện-nuget)
3. [Danh Sách Tính Năng Nổi Bật](#-3-danh-sách-tính-năng-nổi-bật)
4. [Hình Ảnh Giao Diện Thực Tế](#-4-hình-ảnh-giao-diện-thực-tế)
5. [Tài Khoản Mẫu & Phân Quyền (RBAC)](#-5-tài-khoản-mẫu--phân-quyền-rbac)
6. [Hướng Dẫn Cài Đặt Từ Bộ Cài (ClickOnce & Self-Contained)](#-6-hướng-dẫn-cài-đặt-từ-bộ-cài-clickonce--self-contained)
7. [Khởi Tạo Cơ Sở Dữ Liệu Bằng Script SQL](#-7-khởi-tạo-cơ-sở-dữ-liệu-bằng-script-sql)
8. [Cấu Hình `appsettings.json` & Bảo Mật DPAPI](#-8-cấu-hình-appsettingsjson--bảo-mật-dpapi)
9. [Tự Động Kiểm Tra Phiên Bản & Nâng Cấp Migration](#-9-tự-động-kiểm-tra-phiên-bản--nâng-cấp-migration)
10. [Hướng Dẫn Build & Kiểm Thử Dành Cho Nhà Phát Triển](#-10-hướng-dẫn-build--kiểm-thử-dành-cho-nhà-phát-triển)
11. [Xử Lý Lỗi Thường Gặp (Troubleshooting)](#-11-xử-lý-lỗi-thường-gặp-troubleshooting)
12. [Cấu Trúc Thư Mục & Phân Công Nhóm](#-12-cấu-trúc-thư-mục--phân-công-nhóm)

---

## 🏛️ 1. Giới Thiệu & Kiến Trúc Hệ Thống

Dự án được thiết kế theo **Kiến trúc 3 tầng (3-Tier Architecture)** kết hợp **Dependency Injection (`Microsoft.Extensions.DependencyInjection`)**, **Repository Pattern** và tách logic giao diện theo hướng **View-Service** (luồng Đổi mật khẩu có thêm Presenter theo mẫu MVP), đảm bảo **100% Form & UserControl mở trực quan (WYSIWYG)** trong Visual Studio WinForms Designer.

```mermaid
flowchart LR
    subgraph UI["Tầng Giao Diện (QuanLyVanTai.UI)"]
        Forms["Forms & UserControls\n(WinForms Designer + ErrorProvider)"]
        AppSvc["AppServices (DI Locator)\n& GlobalExceptionHandler"]
    end

    subgraph BLL["Tầng Nghiệp Vụ (QuanLyVanTai.BLL)"]
        Services["Business Services & DTOs\n(Booking, Schedule, PDF, Map, AI, UpdateCheck)"]
    end

    subgraph DAL["Tầng Dữ Liệu (QuanLyVanTai.DAL)"]
        EFCore["EF Core 10 (AppDbContext + Migrations)"]
        AdoNet["ADO.NET Thuần (Báo cáo thống kê nhanh)"]
        Repos["Generic & Specific Repositories"]
    end

    subgraph Core["Thư Viện Nền Tảng (Core)"]
        Shared["Security (PBKDF2, DPAPI, RBAC)\nSerilog, Localization (vi/en/ja)"]
    end

    DB[("SQL Server\nQuanLyVanTaiDb")]

    Forms --> AppSvc --> Services
    Services --> Repos --> EFCore --> DB
    Services --> AdoNet --> DB
    UI -.-> Shared
    BLL -.-> Shared
    DAL -.-> Shared
```

| Tầng / Project | Trách nhiệm chính |
| --- | --- |
| **`QuanLyVanTai.UI`** | Giao diện WinForms chuẩn Desktop (`MenuStrip`, `ToolStrip`, `StatusStrip`, `ErrorProvider`), điều hướng đa vai trò (`FormMain`, `FormMain_NhanVien`, `FormMain_KhachHang`), phân trang danh sách 20 dòng/trang, biểu đồ `LiveCharts2`, bản đồ `WebView2`, hộp thoại xem trước khi in `PrintPreviewDialog`. |
| **`QuanLyVanTai.BLL`** | Xử lý quy tắc nghiệp vụ, kiểm tra xung đột lịch trình, tính giá vé/khuyến mãi, kết xuất PDF có logo & mã QR, geocoding bản đồ có bộ nhớ đệm, tích hợp AI Chatbot, thanh toán VNPay/MoMo, gửi Email/SMS và kiểm tra cập nhật phiên bản (`UpdateCheckService`). |
| **`QuanLyVanTai.DAL`** | Quản lý kết nối SQL Server qua `AppDbContext` (EF Core Code-First, 18 bản Migration), truy vấn `ADO.NET` tối ưu hiệu năng cho báo cáo tổng hợp, phân trang phía máy chủ cho lịch trình (`COUNT` + `OFFSET/FETCH`), hệ thống Repository, Soft-Delete (`ISoftDelete`) và Audit (`IAuditable`). |
| **`Core`** | Mã hóa mật khẩu `PBKDF2 HMAC-SHA256` (100.000 vòng lặp), mã hóa cấu hình nhạy cảm bằng `Windows DPAPI`, kiểm soát phiên & phân quyền (`AuthorizationGuard`), ghi log `Serilog`, đa ngôn ngữ (`vi-VN`, `en-US`, `ja-JP`) và bộ helper xuất báo cáo/thao tác lưới. |
| **`QuanLyVanTai.Tests`** | **394 bài kiểm thử đơn vị (xUnit — 393 passed, 1 skipped)** kiểm chứng logic nghiệp vụ, repository, xuất báo cáo PDF, bản đồ geocoding/cluster, khuyến mãi, dashboard, phân trang lịch trình và kiểm tra phiên bản mới. |

---

## 📌 2. Công Nghệ & Thư Viện NuGet

| Nhóm chức năng | Công nghệ / Gói NuGet | Phiên bản |
| --- | --- | --- |
| Nền tảng & Giao diện | C# 14, .NET 10 (`net10.0-windows`), Windows Forms (`PerMonitorV2` High-DPI) | `10.0` |
| Truy cập dữ liệu | `Microsoft.EntityFrameworkCore.SqlServer` (`10.0.12`), `Microsoft.Data.SqlClient` (ADO.NET) | `10.0.12` / `6.1.6` |
| Dependency Injection & Config | `Microsoft.Extensions.DependencyInjection`, `Microsoft.Extensions.Configuration.Json` (+ `FileExtensions`) | `10.0.12` |
| Biểu đồ trực quan | `LiveChartsCore.SkiaSharpView.WinForms` + GDI+ Custom Painting | `2.0.0-rc4.5` |
| Bản đồ tương tác | `Microsoft.Web.WebView2` + Leaflet.js + `Leaflet.markercluster` + Nominatim Geocoding | `1.0.4258.31` |
| Xuất Excel & Mã QR | `ClosedXML` (Nhập/Xuất Excel `.xlsx`), `QRCoder` (Sinh QR vé điện tử) | `0.105.1` / `1.8.0` |
| Quét QR Camera & Icon | `FlashCap` (Chụp ảnh webcam), `ZXing.Net` + `ZXing.Net.Bindings.Windows.Compatibility` (Giải mã QR), `FontAwesome.Sharp` | `1.13.0` / `0.16.11` / `0.16.16` / `6.6.0` |
| Ghi nhật ký hệ thống | `Serilog`, `Serilog.Sinks.File`, `Serilog.Sinks.Console` | `4.4.0` / `7.0.0` / `6.1.1` |
| Kiểm thử tự động | `xunit` (`2.9.3`), `xunit.runner.visualstudio` (`3.1.4`), `Microsoft.NET.Test.Sdk` (`17.14.1`), `Microsoft.EntityFrameworkCore.InMemory` (`10.0.12`) | — |

---

## ✨ 3. Danh Sách Tính Năng Nổi Bật

- **Dashboard Tổng quan & Báo cáo Doanh thu PDF**: Thống kê KPI thời gian thực (doanh thu, số vé bán, tuyến đang khai thác, xe đang hoạt động), biểu đồ doanh thu theo ngày & phân bổ tuyến (legend 20 màu) bằng `LiveCharts2`, chặn khoảng ngày ngược khi lọc/làm mới, **xuất báo cáo PDF đầy đủ vé trong khoảng lọc (không còn cắt ở 500 vé)** có chèn Logo trên header mọi trang và **Xem trước khi in (`PrintDocument` + `PrintPreviewDialog`)** ngay trên giao diện (riêng danh sách giao dịch xem chi tiết từ Dashboard vẫn lấy tối đa 500 dòng gần nhất); hỗ trợ báo cáo **ADO.NET thuần (`UcAdoReport`)** đổi ngôn ngữ `VI/EN/JA` trực tiếp.
- **Phân trang & Tối ưu truy vấn danh sách**: 6 màn quản lý (Tuyến xe, Phương tiện & Trạm dừng, Nhân sự, Điều độ lịch trình, Nhật ký hoạt động) và Lịch sử vé khách hàng chia **20 dòng/trang** với `Trang trước`/`Trang sau` và dòng `Trang X/Y • N bản ghi`; màn Quản lý vé xe cũng phân trang 20 dòng/trang. Màn Điều độ lịch trình phân trang **phía máy chủ** (`COUNT` + `OFFSET/FETCH`, đếm trạng thái bằng `GROUP BY`, lọc từ khóa 2 pha qua tập `Id`) nên vẫn nhanh khi DB có hàng nghìn chuyến. Nút xuất file của các màn Tuyến xe, Phương tiện/Trạm dừng, Nhân sự, Nhật ký hoạt động xuất **toàn bộ dữ liệu đã lọc**, không chỉ trang đang xem.
- **Quản lý Danh mục Vận tải & Khuyến mãi**: Quản lý Tuyến xe (nhập/xuất Excel & JSON kèm thanh tiến trình `ProgressBar` bất đồng bộ, có thể hủy và thông báo thân thiện khi file đang bị khóa), Trạm dừng/Bến xe (kiểm tra ràng buộc tọa độ GPS bằng `ErrorProvider`), Đội xe (4 loại xe giường nằm chuẩn: `22+WC`, `24`, `32+WC`, `34`), Nhân sự/Tài xế và Chương trình Khuyến mãi (validate giá trị giảm chặt chẽ, tự chuyển `Đã kết thúc` khi quá hạn, lưu mã KM trên vé, mỗi mã KM dùng tối đa 1 lần/tài khoản).
- **Điều độ Lịch trình & Phân công Tài xế**: Kiểm tra chồng lấn thời gian chặt chẽ (`StartA < EndB AND EndA > StartB`) cộng thời gian đệm xoay vòng xe (30 phút) và nghỉ ngơi tài xế (15 phút); hỗ trợ tạo lịch chạy định kỳ.
- **Bán vé tại Quầy, Sơ đồ Ghế & Check-in QR**: Chọn ghế trực quan theo trạng thái màu (`SeatMapControl` có hiển thị khu vực `WC`), giữ ghế và chống đặt trùng ghế đồng thời, áp mã khuyến mãi tự động, xuất vé PDF kèm mã QR và quét mã QR check-in hành khách bằng camera (`FlashCap` + `ZXing.Net`).
- **Cổng Khách hàng & Thanh toán Trực tuyến**: Tra cứu chuyến xe, đặt ghế, thanh toán qua **VNPay / MoMo Sandbox** (xác thực chữ ký callback, đối chiếu chính xác `OrderCode`, số tiền và trạng thái), gửi vé điện tử qua Email (`SMTP` / `SendGrid`) và quản lý lịch sử vé cá nhân.
- **Bản đồ Lộ trình Khách hàng (G2)**: Tự động **Geocoding bất đồng bộ** các trạm chưa có tọa độ GPS (có cache theo địa chỉ và chế độ fallback khi mất mạng), **gom cụm trạm dừng (`MarkerCluster`)** theo mức thu phóng, chuyển đổi lớp bản đồ Đường phố / Vệ tinh / Địa hình và **Xuất ảnh bản đồ PNG**.
- **Trợ lý ảo AI Chatbot**: Widget chat nổi thông minh góc dưới màn hình, tích hợp **Google Gemini / OpenAI API** (phản hồi streaming, tự chuyển chế độ hướng dẫn ngoại tuyến khi thiếu khóa/mất mạng) tư vấn tra cứu tuyến xe, giá vé và hướng dẫn nghiệp vụ.
- **Đóng gói, Tự động Cập nhật & Bảo mật**: Bộ cài đặt **ClickOnce** kèm bản chạy độc lập **Single-File**, kiểm tra phiên bản mới chạy nền (`UpdateCheckService`), tự động đồng bộ `EF Core Migration` khi nâng cấp không mất dữ liệu, và mã hóa khóa bí mật trong `appsettings.json` bằng **Windows DPAPI**.

---

## 🖼️ 4. Hình Ảnh Giao Diện Thực Tế

> Ảnh chụp giao diện hiện tại (theme cam) trích từ báo cáo đồ án.

### 4.1. Đăng nhập, Đăng ký & Xác thực OTP Email
![Màn hình Đăng nhập](docs/images/login.png)

![Đăng ký tài khoản khách hàng kèm mã OTP email](docs/images/register-otp.png)

### 4.2. Tổng quan Dashboard Quản lý
![Màn hình Tổng quan Dashboard](docs/images/dashboard.png)

### 4.3. Quản lý Tuyến xe & Điều độ Lịch trình Phân công Tài xế
![Màn hình Quản lý Tuyến xe - Lộ trình](docs/images/manage-route.png)

![Màn hình Điều độ lịch trình phân công tài xế](docs/images/manage-schedule.png)

### 4.4. Đặt vé Trực tuyến & Thanh toán VNPay / MoMo Sandbox
![Màn hình Đặt vé Khách hàng](docs/images/customer-booking.png)

![Cửa sổ thanh toán VNPay / MoMo Sandbox](docs/images/payment-checkout.png)

### 4.5. Vé điện tử PDF (mã QR) & Soát vé QR Check-in
<img src="docs/images/ticket-pdf.png" width="420" alt="Vé điện tử PDF kèm mã QR">

![Màn hình quét mã QR check-in hành khách](docs/images/passenger-checkin.png)

### 4.6. Báo cáo Doanh thu ADO.NET & Xuất Excel
![Báo cáo doanh thu ADO.NET thuần](docs/images/ado-report.png)

![File Excel danh sách tuyến xe](docs/images/route-excel.png)

### 4.7. Phân quyền RBAC & Nhật ký Hoạt động
![Phân quyền hệ thống theo vai trò](docs/images/permission.png)

![Nhật ký hoạt động](docs/images/audit-log.png)

---

## 🔑 5. Tài Khoản Mẫu & Phân Quyền (RBAC)

Hệ thống phân quyền theo **3 vai trò chuẩn** (sau khi hợp nhất vai trò Quản trị viên vào Quản lý):

| Tài khoản | Mật khẩu | Vai trò | Giao diện chính | Quyền hạn |
| --- | --- | --- | --- | --- |
| **`quanly`** | `quanly123` | **Quản lý** | `FormMain` | Toàn quyền quản trị hệ thống: Dashboard, tuyến xe, trạm dừng, phương tiện, lịch trình, nhân sự, giá vé, khuyến mãi, phân quyền RBAC & nhật ký hoạt động (`AuditLogs`). |
| **`nhanvien`** | `nhanvien123` | **Nhân viên bán vé** | `FormMain_NhanVien` | Bán vé tại quầy, tra cứu chuyến & bảng giá, quản lý vé, in vé QR và quét mã QR check-in hành khách. |
| **`khachhang`** | `khachhang123` | **Khách hàng** | `FormMain_KhachHang` | Tra cứu chuyến xe, xem bản đồ lộ trình tương tác, đặt vé & thanh toán trực tuyến, quản lý lịch sử vé cá nhân. |

> **Lưu ý quan trọng:** Tài khoản `admin` ở các phiên bản đầu đã được **xóa và gộp quyền hoàn toàn sang vai trò `Quản lý` (`quanly` / `quanly123`)** thông qua migration `20261215110342_MergeAdminIntoManager`. Toàn bộ mật khẩu được băm an toàn bằng **PBKDF2 HMAC-SHA256** (100.000 vòng lặp + Salt ngẫu nhiên 128-bit).

---

## 📦 6. Hướng Dẫn Cài Đặt Từ Bộ Cài (ClickOnce & Self-Contained)

### 6.1. Yêu cầu môi trường trên máy cài đặt (Máy đích)
- **Hệ điều hành**: Windows 10 (1809+) hoặc Windows 11 (64-bit / `win-x64`).
- **Cơ sở dữ liệu**: Microsoft SQL Server (Developer / Express / LocalDB — khuyến nghị SQL Server 2019/2022).
- **WebView2 Runtime**: Microsoft Edge WebView2 Evergreen Runtime (đã tích hợp sẵn trên Windows 11 và các máy Windows 10 có Microsoft Edge; dùng để hiển thị bản đồ lộ trình).
- **Không cần cài đặt .NET 10 SDK hay Visual Studio** (cả bộ cài ClickOnce và bản Self-Contained đều đã đóng gói kèm .NET 10 Windows Desktop Runtime).

### 6.2. Phương án 1: Đóng gói & Cài đặt bằng Bộ cài ClickOnce (`setup.exe`)
Từ thư mục gốc của repository (trên máy build có .NET 10 SDK và Visual Studio 2022/2026 workload *.NET Desktop Development*), chạy lệnh:

```powershell
powershell -ExecutionPolicy Bypass -File .\publish-installer.ps1
```

Bộ cài đặt được sinh tại `QuanLyVanTai.UI\bin\Release\net10.0-windows\win-x64\app.publish\`:
- `setup.exe` — Trình cài đặt Bootstrapper chuẩn Windows.
- `QuanLyVanTai.UI.application` — Manifest triển khai ClickOnce (phiên bản `1.2.0.0`).
- `Application Files\QuanLyVanTai.UI_1_2_0_0\` — Toàn bộ gói thực thi, runtime `.NET 10` và tệp cấu hình `appsettings.json.deploy`.

**Cách cài đặt trên máy sạch:**
1. Sao chép toàn bộ thư mục `app.publish` sang máy đích.
2. (Tùy chọn) Mở `Application Files\QuanLyVanTai.UI_1_2_0_0\appsettings.json.deploy` để trỏ `DefaultConnection` tới SQL Server của máy đích nếu dùng instance khác `Server=.`.
3. Chạy **`setup.exe`** (hoặc `QuanLyVanTai.UI.application`) → nhấn **Install**. Hệ thống tự động cài đặt ứng dụng, tạo lối tắt **Quản Lý Vận Tải Hành Khách** trên Desktop & Start Menu và khởi chạy ứng dụng.

### 6.3. Phương án 2: Bản chạy độc lập Single-File (`WinX64SelfContained`)
Nếu muốn đóng gói gọn thành **1 file `.exe` duy nhất** không cần qua trình cài đặt:

```powershell
powershell -ExecutionPolicy Bypass -File .\publish.ps1
```
*(Hoặc thêm cờ `-IncludeInstaller` để xuất đồng thời cả bản Single-File lẫn bộ cài ClickOnce).*

Kết quả xuất ra tại `QuanLyVanTai.UI\bin\Release\net10.0-windows\publish\win-x64\` gồm `QuanLyVanTai.UI.exe` (self-contained, nén single-file) và `appsettings.json`. Chỉ cần chép thư mục này sang máy đích, chỉnh `appsettings.json` và chạy trực tiếp `QuanLyVanTai.UI.exe`.

---

## 🗄️ 7. Khởi Tạo Cơ Sở Dữ Liệu Bằng Script SQL

Ứng dụng hỗ trợ **2 cách** khởi tạo CSDL:
1. **Tự động khi chạy app**: Khi mở `QuanLyVanTai.UI.exe`, hệ thống tự động gọi `db.Database.Migrate()` (áp dụng các migration còn thiếu) và `DatabaseSeeder.SeedSampleData(db)` để tạo dữ liệu nền tối thiểu (trạm, tuyến, xe, tài xế mẫu, chuyến demo `SCH-` và bổ sung lịch chạy mẫu `TPL-` cho 14 ngày tới theo các tuyến đang có). Cách này không xóa dữ liệu đang có; muốn có bộ dữ liệu lớn như liệt kê bên dưới thì dùng cách 2.
2. **Chạy thủ công bằng bộ script `.sql` chuẩn** trong thư mục [`Database/`](Database):

| Thứ tự | Tệp Script | Nội dung | Đặc tính |
| --- | --- | --- | --- |
| **Bước 1** | [`Database/QuanLyVanTaiDb.sql`](Database/QuanLyVanTaiDb.sql) | Sinh từ `dotnet ef migrations script --idempotent`, hiện gồm **17 bản Migration** (đến `20261219104141_RemoveSecurityQuestionFields`; còn thiếu bản `20261227103622_AddTicketPromotionCode` nhưng app sẽ tự áp dụng khi mở lần đầu), toàn bộ bảng, khóa ngoại, chỉ mục và bảng lịch sử `__EFMigrationsHistory`. | **Idempotent** — chạy lại nhiều lần không lỗi. |
| **Bước 2** | [`Database/QuanLyVanTai_Data.sql`](Database/QuanLyVanTai_Data.sql) | Thêm 3 tài khoản mẫu (`quanly`, `nhanvien`, `khachhang`) nếu chưa có, bổ sung quyền RBAC còn thiếu cho Quản lý & Nhân viên bán vé, 22 trạm dừng có tọa độ GPS, 17 tuyến xe (16 `Active` + 1 `Suspended`), 23 phương tiện (4 loại giường nằm: `22+WC`, `24`, `32+WC`, `34`), 32 tài xế (30 `Active` + 2 nghỉ phép), 8 chương trình khuyến mãi, lịch trình quá khứ vài tháng gần đây, lịch trình hôm nay + 14 ngày tới theo mẫu cố định (67 chuyến/ngày trên 16 tuyến: tuyến ngắn 3–11 chuyến/ngày, tuyến dài 1–4 chuyến/ngày; một vài khung giờ có thể bị bỏ để né chuyến `SCH-` hoặc chuyến quá giờ quay đầu), dữ liệu thời gian theo múi giờ Việt Nam (`UTC+7`, tương thích cả Azure SQL UTC) và khoảng 8.500 vé mẫu. | Reset sạch dữ liệu nghiệp vụ rồi nạp lại (giữ nguyên `Accounts`, `RolePermissions`, `__EFMigrationsHistory`); có kiểm tra toàn vẹn cuối script, vi phạm sẽ `THROW 51000` và rollback toàn bộ. |

> **Cảnh báo:** `QuanLyVanTai_Data.sql` sẽ **xóa sạch** 12 bảng nghiệp vụ (`Stations`, `Routes`, `RouteStations`, `Vehicles`, `Drivers`, `Promotions`, `Schedules`, `DriverAssignments`, `Tickets`, `PaymentTransactions`, `NotificationHistories`, `AuditLogs`) trước khi nạp lại. Chỉ chạy trên DB local/thử nghiệm — **không chạy trên DB dùng chung hoặc DB đang có dữ liệu thật**.

**Lệnh chạy nhanh bằng `sqlcmd` (hoặc mở trong SSMS và bấm Execute theo thứ tự):**

```powershell
sqlcmd -S . -C -I -Q "IF DB_ID(N'QuanLyVanTaiDb') IS NULL CREATE DATABASE [QuanLyVanTaiDb];"
sqlcmd -S . -C -I -f 65001 -d QuanLyVanTaiDb -i .\Database\QuanLyVanTaiDb.sql
sqlcmd -S . -C -I -f 65001 -d QuanLyVanTaiDb -i .\Database\QuanLyVanTai_Data.sql
```

*(Thay `-S .` bằng `-S .\SQLEXPRESS` hoặc `-S (localdb)\MSSQLLocalDB` tùy instance SQL Server trên máy. Cờ `-I` bật `QUOTED_IDENTIFIER` — bắt buộc với script cấu trúc bảng; `-f 65001` đọc đúng tiếng Việt UTF-8. Script chạy được mọi giờ; riêng khoảng 00:00–05:59 chưa chuyến nào trong ngày khởi hành nên không có vé đã check-in để thống kê. Nếu muốn `QuanLyVanTaiDb.sql` chứa đủ cả bản Migration mới nhất mà chưa cần mở app, sinh lại bằng: `dotnet ef migrations script --idempotent -o .\Database\QuanLyVanTaiDb.sql --project QuanLyVanTai.DAL --startup-project QuanLyVanTai.UI`.)*

---

## ⚙️ 8. Cấu Hình `appsettings.json` & Bảo Mật DPAPI

Tệp cấu hình nằm tại `QuanLyVanTai.UI/appsettings.json` (và được copy cạnh file `.exe` khi build/publish). Tệp này có trong `.gitignore` nhưng hiện vẫn đang được Git theo dõi từ các commit trước — khi clone mới, hãy sao chép từ tệp mẫu [`QuanLyVanTai.UI/appsettings.example.json`](QuanLyVanTai.UI/appsettings.example.json):

```powershell
Copy-Item .\QuanLyVanTai.UI\appsettings.example.json .\QuanLyVanTai.UI\appsettings.json
```

*(Các script `publish.ps1` và `publish-installer.ps1` cũng tự động khởi tạo `appsettings.json` từ `appsettings.example.json` nếu máy chưa có.)*

> **Lưu ý bảo mật:** File mẫu hiện chứa chuỗi kết nối tới CSDL SQL Azure dùng chung của nhóm (có mật khẩu thật). Khi triển khai trên máy khác hãy đổi `DefaultConnection` sang SQL Server cục bộ; tuyệt đối không thêm khóa/mật khẩu thật vào file được commit công khai.

### Các mục cấu hình chính trong `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=QuanLyVanTaiDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "UpdateCheck": {
    "Enabled": true,
    "VersionSource": "https://raw.githubusercontent.com/BTL-LTTQ/QuanLyVanTai/main/version.json",
    "TimeoutSeconds": 4
  },
  "AiChatbot": {
    "Provider": "Gemini",
    "ApiKey": "YOUR_GEMINI_API_KEY_HERE",
    "Model": "gemini-3.5-flash-lite",
    "Temperature": 0.7,
    "OpenAI": {
      "ApiKey": "YOUR_OPENAI_API_KEY_HERE",
      "Model": "gpt-4o-mini"
    }
  },
  "Logging": {
    "LogDirectory": "Logs"
  },
  "PaymentGateways": {
    "CallbackPort": 8888,
    "CallbackBaseUrl": "http://localhost:8888",
    "VNPay": {
      "TmnCode": "YOUR_VNPAY_TMNCODE",
      "HashSecret": "YOUR_VNPAY_HASH_SECRET"
    },
    "MoMo": {
      "PartnerCode": "YOUR_MOMO_PARTNER_CODE",
      "AccessKey": "YOUR_MOMO_ACCESS_KEY",
      "SecretKey": "YOUR_MOMO_SECRET_KEY"
    }
  },
  "EmailSettings": {
    "Provider": "Smtp",
    "Smtp": {
      "Host": "smtp.gmail.com",
      "Port": 587,
      "EnableSsl": true,
      "UserName": "your-email@gmail.com",
      "Password": "YOUR_APP_PASSWORD",
      "FromEmail": "your-email@gmail.com",
      "FromName": "QLVT Bus Lines - Vé Điện Tử"
    }
  },
  "SmsSettings": {
    "Provider": "RestApi",
    "EndpointUrl": "https://api.sms-gateway.example.com/v1/messages",
    "ApiKey": "YOUR_SMS_API_KEY",
    "SenderName": "QLVT_BUS"
  }
}
```

### Mã hóa chuỗi kết nối & khóa bí mật bằng Windows DPAPI
Ứng dụng tích hợp sẵn công cụ mã hóa các trường nhạy cảm bằng **Windows DPAPI (`CurrentUser`)** với tiền tố `ENC:`:
`ConnectionStrings:DefaultConnection`, `PaymentGateways:VNPay:HashSecret`, `PaymentGateways:MoMo:AccessKey`, `PaymentGateways:MoMo:SecretKey`, `AiChatbot:ApiKey`, `AiChatbot:OpenAI:ApiKey`.

```powershell
# Mã hóa toàn bộ chuỗi kết nối & khóa bí mật trong appsettings.json
.\QuanLyVanTai.UI.exe --protect-config

# Giải mã về dạng văn bản rõ khi cần chỉnh sửa
.\QuanLyVanTai.UI.exe --unprotect-config
```

---

## 🔄 9. Tự Động Kiểm Tra Phiên Bản & Nâng Cấp Migration

### 9.1. Tự động kiểm tra phiên bản mới (`UpdateCheckService`)
- Ngay sau khi màn hình đăng nhập hiển thị, `Program.cs` kích hoạt `UpdateCheckService` chạy nền bất đồng bộ (timeout mặc định `4 giây`), **không làm chậm quá trình khởi động hay đăng nhập**.
- `UpdateCheck:VersionSource` hỗ trợ cả **URL HTTP/HTTPS** lẫn **đường dẫn tệp JSON cục bộ/LAN** (định dạng như [`version.json`](version.json) ở gốc repository), hoặc ghi đè nhanh qua biến môi trường `QLVT_UPDATE_SOURCE`.
- **Khi có bản mới hơn** (`latestVersion > currentVersion`): Hiển thị hộp thoại thông báo thân thiện kèm số phiên bản hiện tại, phiên bản mới, ghi chú phát hành và đường dẫn tải về.
- **Khi đang dùng bản mới nhất hoặc mất kết nối mạng**: Tự động bỏ qua trong im lặng, ghi nhận vào file log `Logs/log-YYYYMMDD.txt` và không làm phiền người dùng.

### 9.2. Cơ chế tự cập nhật Migration khi nâng cấp phiên bản
- Ứng dụng sử dụng nhất quán `db.Database.Migrate()` (tuyệt đối không dùng `EnsureCreated()`), đối chiếu bảng `[__EFMigrationsHistory]` mỗi lần khởi động.
- Khi cài đè bản mới lên cơ sở dữ liệu của bản cũ, hệ thống tự động phát hiện danh sách Migration còn thiếu, ghi log chi tiết (`Phát hiện N bản cập nhật lược đồ CSDL...`) và nâng cấp cấu trúc bảng mà **giữ nguyên 100% dữ liệu nghiệp vụ hiện có**.

**Quy trình kiểm chứng nâng cấp từ phiên bản cũ:**
```powershell
# 1. Đưa một DB thử nghiệm về mốc Migration cũ (sau AddPromotionCodeAndLimits)
dotnet ef database update 20261209001920_AddPromotionCodeAndLimits --project QuanLyVanTai.DAL --startup-project QuanLyVanTai.UI

# 2. Khởi chạy ứng dụng bản mới v1.2.0 -> App tự động áp dụng 4 Migration còn thiếu
dotnet run --project QuanLyVanTai.UI -c Release
```
Kiểm tra tệp `Logs/log-*.txt` sẽ thấy log xác nhận áp dụng các migration mới (`MergeAdminIntoManager`, `AddNotificationHistory`, `RemoveSecurityQuestionFields`, `AddTicketPromotionCode`) và đồng bộ hoàn tất trên toàn bộ 18 migration.

---

## 💻 10. Hướng Dẫn Build & Kiểm Thử Dành Cho Nhà Phát Triển

```powershell
# 1. Khôi phục gói NuGet và biên dịch chế độ Release
dotnet build QuanLyVanTai.slnx -c Release

# 2. Chạy toàn bộ bộ kiểm thử đơn vị xUnit (394 tests: 393 passed, 1 skipped)
dotnet test QuanLyVanTai.slnx -c Release

# 3. Chạy ứng dụng trực tiếp từ mã nguồn
dotnet run --project QuanLyVanTai.UI -c Release
```

Workflow CI [`.github/workflows/build.yml`](.github/workflows/build.yml) tự động chạy `restore` → `build Release` → `test` (xuất `.trx`) trên `windows-latest` cho mọi push vào `main`, `feature/**`, `test/**`, `fix/**` và mọi Pull Request vào `main`.

---

## 🛠️ 11. Xử Lý Lỗi Thường Gặp (Troubleshooting)

| Triệu chứng / Thông báo lỗi | Nguyên nhân | Cách khắc phục |
| --- | --- | --- |
| `Không thể khởi tạo hoặc kết nối CSDL SQL Server` / `A network-related or instance-specific error` | Dịch vụ SQL Server chưa chạy hoặc sai tên `Server` trong `appsettings.json`. | Mở **SQL Server Configuration Manager** bật dịch vụ `SQL Server`; kiểm tra lại tên instance (`Server=.`, `Server=.\SQLEXPRESS`, hoặc `Server=(localdb)\MSSQLLocalDB`). |
| `A connection was successfully established with the server, but then an error occurred during the login process (SSL Provider)` | Driver `Microsoft.Data.SqlClient` mặc định bật `Encrypt=True` với chứng chỉ tự ký local. | Đảm bảo trong `DefaultConnection` có tham số `TrustServerCertificate=True;`. |
| Đăng nhập tài khoản `admin` báo *Tài khoản không tồn tại* | Vai trò Quản trị viên cũ đã được gộp vào vai trò **Quản lý**. | Sử dụng tài khoản **`quanly`** / mật khẩu **`quanly123`**. |
| Khung Bản đồ lộ trình trắng hoặc báo thiếu WebView2 | Máy Windows 10 cũ chưa có **Microsoft Edge WebView2 Runtime**. | Cài đặt [Microsoft Edge WebView2 Evergreen Runtime](https://developer.microsoft.com/en-us/microsoft-edge/webview2/) từ Microsoft. |
| AI Chatbot phản hồi ở chế độ hướng dẫn ngoại tuyến | Chưa điền khóa API thật vào `AiChatbot:ApiKey` (hoặc khóa hết hạn/quota). | Thay `YOUR_GEMINI_API_KEY_HERE` trong `appsettings.json` bằng Gemini API Key hợp lệ (hoặc chuyển `Provider` sang `OpenAI` và điền `OpenAI:ApiKey`). |
| Giải mã cấu hình `ENC:...` thất bại khi chép `appsettings.json` sang máy khác | DPAPI mã hóa theo khóa bảo mật của từng tài khoản Windows (`CurrentUser`). | Chạy `QuanLyVanTai.UI.exe --unprotect-config` trước khi chép sang máy mới, sau đó chạy `--protect-config` trên máy đích. |

---

## 🗂️ 12. Cấu Trúc Thư Mục & Phân Công Nhóm

### 12.1. Cấu trúc thư mục dự án

```text
QuanLyVanTai/
├── Core/                                  # Thư viện nền tảng dùng chung
│   ├── Configs/                           # ThemeConfig (bảng màu, typography chuẩn)
│   ├── DTOs/                              # DTO dùng chung
│   ├── Helpers/                           # SecurityHelper (PBKDF2), CultureHelper, UiTranslator, DataExportHelper, DataGridViewHighlightHelper, SessionManager
│   ├── Interfaces/                        # IAuditable, ISoftDelete
│   ├── Logging/                           # LoggerService (Serilog Console + Rolling File)
│   ├── Resources/                         # AppResources (vi/en/ja .resx) + UiText.en/ja.json
│   └── Security/                          # AuthorizationGuard, DpapiProtector, UserSession, Enums
│
├── QuanLyVanTai.DAL/                      # Tầng truy cập dữ liệu (Data Access Layer)
│   ├── Migrations/                        # 18 bản EF Core Code-First Migrations
│   ├── Models/                            # Các thực thể CSDL (Account, Route, Station, Vehicle, Ticket, Schedule...)
│   ├── Repositories/                      # BaseRepository & các Repository chuyên biệt + truy vấn ADO.NET / phân trang phía máy chủ
│   ├── AppDbContext.cs                    # Cấu hình Fluent API & Seed dữ liệu nền
│   └── DatabaseSeeder.cs                  # Khởi tạo dữ liệu mẫu an toàn khi chạy lần đầu
│
├── QuanLyVanTai.BLL/                      # Tầng xử lý nghiệp vụ (Business Logic Layer)
│   ├── DependencyInjection/               # Đăng ký DI Container (ServiceCollectionExtensions)
│   ├── DTOs/                              # Các đối tượng truyền tải dữ liệu giữa UI và BLL
│   ├── Exceptions/                        # Hệ thống ngoại lệ nghiệp vụ
│   └── Services/                          # Dịch vụ nghiệp vụ, PDF, Excel/JSON, Map, Chatbot, Payment, Email/SMS, UpdateCheck
│
├── QuanLyVanTai.UI/                       # Tầng giao diện người dùng (Presentation Layer - WinForms)
│   ├── Components/                        # SeatMapControl, AuthControls, RoundedInputHost, RoundedStyle, TripCardControl
│   ├── Forms/                             # FrmAuth, FormMain, FormMain_NhanVien, FormMain_KhachHang, FrmPaymentCheckout, AppServices...
│   ├── Images/                            # Biểu tượng & Logo ứng dụng (app.ico, bus.png...)
│   ├── Presenters/                        # ChangePasswordPresenter / IChangePasswordView (MVP)
│   ├── Properties/PublishProfiles/        # WinX64SelfContained.pubxml & ClickOnceProfile.pubxml
│   ├── UserControls/                      # Các phân hệ chức năng (UcDashboard, UcManageVehicleAndStation, UcManageSchedule, UcCustomerRouteMap...)
│   ├── Utils/                             # ConfigReader, DetailLayoutHelper, FileDialogHelper, GlobalExceptionHandler, TrayNotificationService
│   ├── Program.cs                         # Điểm vào ứng dụng, Auto-Migration, DPAPI CLI & Hook UpdateCheckService
│   └── appsettings.example.json           # Tệp cấu hình mẫu
│
├── QuanLyVanTai.Tests/                    # Dự án kiểm thử đơn vị (xUnit - 394 tests: BLL, DAL, Helpers, UI)
├── Database/                              # Bộ kịch bản SQL khởi tạo DB sạch (Idempotent)
│   ├── QuanLyVanTaiDb.sql                 # Script cấu trúc bảng & __EFMigrationsHistory
│   └── QuanLyVanTai_Data.sql              # Script dữ liệu mẫu chuẩn
├── docs/images/                           # Ảnh chụp màn hình thực tế của ứng dụng
├── publish.ps1                            # Script đóng gói bản chạy độc lập Single-File (win-x64)
├── publish-installer.ps1                  # Script đóng gói bộ cài đặt ClickOnce (setup.exe)
├── version.json                           # Manifest phiên bản phục vụ UpdateCheckService
└── QuanLyVanTai.slnx                      # Tệp Solution .NET 10
```

### 12.2. Phân công thực hiện nhóm

| STT | Họ và tên | Nội dung công việc | Nhận xét | Đóng góp |
| :---: | --- | --- | --- | :---: |
| 1 | **Ngô Thanh Tiến** | Khảo sát nghiệp vụ, phân tích và thiết kế hệ thống; khởi tạo solution, kiến trúc ba lớp và DbContext EF Core; CRUD danh mục, lập lịch trình và phân công nhân sự; nhập/xuất Excel; gộp vai trò, phân quyền, đa ngôn ngữ; script SQL và dữ liệu mẫu; điều phối nhóm, tích hợp nhánh và kiểm thử tổng thể. | Hoàn thành toàn bộ các hạng mục | 20% |
| 2 | **Nguyễn Ngọc Tiên** | Thiết kế thực thể, ánh xạ Fluent API và migration sinh cơ sở dữ liệu; xây dựng dữ liệu mẫu ban đầu (tài khoản, tuyến, trạm, xe, chuyến, khuyến mãi, vé) phục vụ kiểm thử; giao diện khách hàng, vẽ sơ đồ ghế GDI+; xử lý đặt vé, tính tiền và kiểm tra dữ liệu; xuất vé điện tử PDF kèm mã QR; kiểm thử các luồng chức năng và viết báo cáo đồ án. | Hoàn thành đầy đủ nhiệm vụ | 20% |
| 3 | **Nguyễn Thanh Huy** | Giao diện đăng nhập, đăng ký và kiểm tra nhập liệu (`ErrorProvider`); hạ tầng đa ngôn ngữ; logging, xử lý ngoại lệ toàn cục; đổi mật khẩu, hồ sơ cá nhân; AI Chatbot Gemini phản hồi dạng streaming; chuẩn hóa HTTP client cho VNPay/MoMo (`BaseAddress`, retry, caching); SMS OTP, thông báo system tray, lưu lịch sử gửi; kiểm thử nhóm chức năng danh mục và điều độ. | Hoàn thành đầy đủ nhiệm vụ | 20% |
| 4 | **Bùi Hữu Hùng** | Giao diện quản lý Tuyến xe, Phương tiện – Trạm dừng, Nhân sự và Giá vé/Khuyến mãi; Dashboard biểu đồ doanh thu (`LiveCharts2`); bộ lọc tìm kiếm đa tiêu chí; check-in hành khách bằng quét mã QR; kiểm tra nhập liệu Chuyến xe, Vé, Nhân sự; kiểm thử quản lý vé, bán vé quầy, sơ đồ ghế, giữ chỗ và QR Check-in. | Hoàn thành đầy đủ nhiệm vụ | 20% |
| 5 | **Trần Minh Huấn** | Form Main, màu sắc – font chữ – icon và Base Form; thanh toán VNPay/MoMo sandbox; bản đồ lộ trình (geocoding, cluster marker, xuất ảnh); gửi vé điện tử qua email SMTP; PDF báo cáo doanh thu có logo và xem trước bản in; bộ cài ClickOnce/MSIX, tự kiểm tra phiên bản, migration tự động và README; kiểm thử Dashboard, Khuyến mãi, Báo cáo và xuất PDF/Excel/JSON. | Hoàn thành đầy đủ nhiệm vụ | 20% |
| | | **Tổng cộng** | | **100%** |

---

## 📄 Giấy Phép (License)

Dự án được phát hành theo giấy phép [MIT License](LICENSE) phục vụ mục đích học tập và nghiên cứu môn **Lập trình trực quan**.
