/* ============================================================================
   Database/QuanLyVanTai_Data.sql
   Kịch bản RESET SẠCH dữ liệu nghiệp vụ rồi NẠP BỘ DỮ LIỆU LỚN (tái lập được).

   - GIỮ NGUYÊN: Accounts, RolePermissions, __EFMigrationsHistory.
   - XÓA SẠCH rồi NẠP LẠI (trong 1 transaction, lỗi/vi phạm ràng buộc sẽ rollback toàn bộ):
       Stations, Routes, RouteStations, Vehicles, Drivers, Promotions,
       Schedules, DriverAssignments, Tickets, PaymentTransactions,
       NotificationHistories, AuditLogs.
   - Chạy an toàn nhiều lần: mỗi lần chạy tạo lại dữ liệu theo ngày chạy thực tế.
   - Giờ nghiệp vụ dùng múi giờ Việt Nam (UTC+7) cố định, không phụ thuộc
     timezone của máy chủ SQL (Azure SQL luôn là UTC).
   - LƯU Ý: lịch trình dùng CreatedBy = 'SeedSQL' (KHÔNG dùng 'System') để
     DatabaseSeeder lúc mở ứng dụng không xóa các chuyến này.
   - Tài khoản mặc định (PBKDF2 HMAC-SHA256, 100.000 vòng lặp):
       • quanly    / quanly123     (Quản lý)
       • nhanvien  / nhanvien123   (Nhân viên bán vé)
       • khachhang / khachhang123  (Khách hàng)

   Thứ tự chạy:
     1. Database/QuanLyVanTaiDb.sql   (tạo lược đồ bảng + __EFMigrationsHistory)
     2. Database/QuanLyVanTai_Data.sql (script này)
   Chạy dòng lệnh:
     sqlcmd -S . -d QuanLyVanTaiDb -E -C -f 65001 -i Database/QuanLyVanTai_Data.sql
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

-- Giờ địa phương Việt Nam (UTC+7) tính độc lập với timezone của máy chủ SQL
-- (Azure SQL luôn chạy UTC, nên không thể dùng GETDATE() làm giờ local).
DECLARE @NowUtc   DATETIME2(0) = CAST(SYSUTCDATETIME() AS DATETIME2(0));
DECLARE @NowLocal DATETIME2(0) = CAST(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'SE Asia Standard Time' AS DATETIME2(0));
DECLARE @Today    DATETIME2(0) = CAST(CAST(@NowLocal AS DATE) AS DATETIME2(0));
DECLARE @OffMin   INT = DATEDIFF(MINUTE, @NowUtc, @NowLocal); -- 420 phút (UTC+7)
DECLARE @TurnaroundMin INT = 60; -- Thời gian quay đầu/nghỉ tối thiểu giữa 2 chuyến của cùng xe hoặc cùng tài xế

BEGIN TRY
    BEGIN TRANSACTION;

    -- ========================================================================
    -- 1. TÀI KHOẢN MẪU (Accounts) — chỉ thêm nếu chưa có, KHÔNG xóa tài khoản cũ
    -- ========================================================================
    IF NOT EXISTS (SELECT 1 FROM [Accounts] WHERE [Username] = N'quanly' OR [Email] = N'quanly@vantai.com')
    BEGIN
        INSERT INTO [Accounts]
            ([Username], [PasswordHash], [PasswordSalt], [FullName], [Email], [PhoneNumber],
             [Role], [Status], [FailedLoginAttempts], [IsDeleted], [CreatedAt], [CreatedBy])
        VALUES
            (N'quanly',
             N'nkCDe2JgquW7II1AloN0t7erpvLAJb810kKSrBIut7U=',
             N'OVTLBbFfH6hO1/MCkJSwRw==',
             N'Nguyễn Văn Quản Lý',
             N'quanly@vantai.com',
             N'0977777777',
             N'Quản lý',
             N'Active',
             0, 0, GETUTCDATE(), N'System');
    END;

    IF NOT EXISTS (SELECT 1 FROM [Accounts] WHERE [Username] = N'nhanvien' OR [Email] = N'banve@vantai.com')
    BEGIN
        INSERT INTO [Accounts]
            ([Username], [PasswordHash], [PasswordSalt], [FullName], [Email], [PhoneNumber],
             [Role], [Status], [FailedLoginAttempts], [IsDeleted], [CreatedAt], [CreatedBy])
        VALUES
            (N'nhanvien',
             N'AGEiu4PWTLtphI94XUjgv+CbSkBe7pGsckS3Y4OyrvU=',
             N'Rz9m1NguF0fsxiWbmOIXpA==',
             N'Trần Thị Bán Vé',
             N'banve@vantai.com',
             N'0966666666',
             N'Nhân viên bán vé',
             N'Active',
             0, 0, GETUTCDATE(), N'System');
    END;

    IF NOT EXISTS (SELECT 1 FROM [Accounts] WHERE [Username] = N'khachhang' OR [Email] = N'khachhang@vantai.com')
    BEGIN
        INSERT INTO [Accounts]
            ([Username], [PasswordHash], [PasswordSalt], [FullName], [Email], [PhoneNumber],
             [Role], [Status], [FailedLoginAttempts], [IsDeleted], [CreatedAt], [CreatedBy])
        VALUES
            (N'khachhang',
             N'NvqX9zUw7+B6vgvh09md38LUaLzJesCrgM8U018KnGQ=',
             N'UUxWVEtoYWNoSGFuZ1NsdA==',
             N'Khách Hàng Mẫu',
             N'khachhang@vantai.com',
             N'0912345678',
             N'Khách hàng',
             N'Active',
             0, 0, GETUTCDATE(), N'System');
    END;

    -- ========================================================================
    -- 2. MA TRẬN PHÂN QUYỀN (RolePermissions) — đảm bảo đủ quyền cho Quản lý & Nhân viên
    -- ========================================================================
    DECLARE @Permissions TABLE (
        [RoleName]  NVARCHAR(50),
        [MenuCode]  NVARCHAR(50),
        [MenuName]  NVARCHAR(100),
        [CanView]   BIT,
        [CanAdd]    BIT,
        [CanEdit]   BIT,
        [CanDelete] BIT,
        [CanExport] BIT
    );

    INSERT INTO @Permissions VALUES
        (N'Quản lý', N'TuyenXe',        N'Quản lý Tuyến xe',   1, 1, 1, 1, 1),
        (N'Quản lý', N'LichTrinh',      N'Điều độ Lịch trình', 1, 1, 1, 1, 1),
        (N'Quản lý', N'TramDung',       N'Quản lý Trạm dừng',  1, 1, 1, 1, 1),
        (N'Quản lý', N'PhuongTien',     N'Quản lý Phương tiện',1, 1, 1, 1, 1),
        (N'Quản lý', N'NhanSu',         N'Quản lý Nhân sự',    1, 1, 1, 1, 1),
        (N'Quản lý', N'GiaVe',          N'Bảng giá vé',        1, 1, 1, 1, 1),
        (N'Quản lý', N'QuanLyVe',       N'Quản lý Vé xe',      1, 1, 1, 1, 1),
        (N'Quản lý', N'KhuyenMai',      N'Quản lý Khuyến mãi', 1, 1, 1, 1, 1),
        (N'Quản lý', N'PhanQuyen',      N'Quản lý Phân quyền', 1, 1, 1, 1, 1),
        (N'Quản lý', N'NhatKyHoatDong', N'Nhật ký hoạt động',  1, 1, 1, 1, 1),
        (N'Nhân viên bán vé', N'TuyenXe',        N'Quản lý Tuyến xe',   1, 0, 0, 0, 0),
        (N'Nhân viên bán vé', N'LichTrinh',      N'Điều độ Lịch trình', 0, 0, 0, 0, 0),
        (N'Nhân viên bán vé', N'TramDung',       N'Quản lý Trạm dừng',  0, 0, 0, 0, 0),
        (N'Nhân viên bán vé', N'PhuongTien',     N'Quản lý Phương tiện',0, 0, 0, 0, 0),
        (N'Nhân viên bán vé', N'NhanSu',         N'Quản lý Nhân sự',    0, 0, 0, 0, 0),
        (N'Nhân viên bán vé', N'GiaVe',          N'Bảng giá vé',        1, 0, 0, 0, 1),
        (N'Nhân viên bán vé', N'QuanLyVe',       N'Quản lý Vé xe',      1, 1, 1, 0, 1),
        (N'Nhân viên bán vé', N'KhuyenMai',      N'Quản lý Khuyến mãi', 1, 0, 0, 0, 0),
        (N'Nhân viên bán vé', N'PhanQuyen',      N'Quản lý Phân quyền', 0, 0, 0, 0, 0),
        (N'Nhân viên bán vé', N'NhatKyHoatDong', N'Nhật ký hoạt động',  0, 0, 0, 0, 0);

    INSERT INTO [RolePermissions]
        ([RoleName], [MenuCode], [MenuName], [CanView], [CanAdd], [CanEdit], [CanDelete], [CanExport], [UpdatedAt])
    SELECT p.[RoleName], p.[MenuCode], p.[MenuName], p.[CanView], p.[CanAdd], p.[CanEdit], p.[CanDelete], p.[CanExport], GETUTCDATE()
    FROM @Permissions p
    WHERE NOT EXISTS (
        SELECT 1 FROM [RolePermissions] rp
        WHERE rp.[RoleName] = p.[RoleName] AND rp.[MenuCode] = p.[MenuCode]
    );

    -- ========================================================================
    -- 3. RESET SẠCH DỮ LIỆU NGHIỆP VỤ (giữ Accounts / RolePermissions / lịch sử Migration)
    -- ========================================================================
    DELETE FROM [NotificationHistories];
    DELETE FROM [PaymentTransactions];
    DELETE FROM [DriverAssignments];
    DELETE FROM [Tickets];
    DELETE FROM [Schedules];
    DELETE FROM [Promotions];
    DELETE FROM [AuditLogs];
    DELETE FROM [RouteStations];
    DELETE FROM [Vehicles];
    DELETE FROM [Routes];
    DELETE FROM [Drivers];
    DELETE FROM [Stations];

    DBCC CHECKIDENT ('NotificationHistories', RESEED, 0) WITH NO_INFOMSGS;
    DBCC CHECKIDENT ('PaymentTransactions',   RESEED, 0) WITH NO_INFOMSGS;
    DBCC CHECKIDENT ('DriverAssignments',     RESEED, 0) WITH NO_INFOMSGS;
    DBCC CHECKIDENT ('Tickets',               RESEED, 0) WITH NO_INFOMSGS;
    DBCC CHECKIDENT ('Schedules',             RESEED, 0) WITH NO_INFOMSGS;
    DBCC CHECKIDENT ('Promotions',            RESEED, 0) WITH NO_INFOMSGS;
    DBCC CHECKIDENT ('AuditLogs',             RESEED, 0) WITH NO_INFOMSGS;
    DBCC CHECKIDENT ('Vehicles',              RESEED, 0) WITH NO_INFOMSGS;
    DBCC CHECKIDENT ('Routes',                RESEED, 0) WITH NO_INFOMSGS;
    DBCC CHECKIDENT ('Drivers',               RESEED, 0) WITH NO_INFOMSGS;
    DBCC CHECKIDENT ('Stations',              RESEED, 0) WITH NO_INFOMSGS;

    -- ========================================================================
    -- 4. TRẠM DỪNG / BẾN XE KÈM TỌA ĐỘ GPS (22 trạm)
    --    (12 mã đầu trùng bộ mã DatabaseSeeder để không bị thêm trùng lúc mở app)
    -- ========================================================================
    DECLARE @Stations TABLE (
        [StationCode] NVARCHAR(20) PRIMARY KEY,
        [StationName] NVARCHAR(100),
        [Address]     NVARCHAR(255),
        [City]        NVARCHAR(100),
        [Latitude]    FLOAT,
        [Longitude]   FLOAT
    );

    INSERT INTO @Stations VALUES
        (N'BX-MYDINH',    N'Bến xe Mỹ Đình',                   N'Số 20 Phạm Hùng, Nam Từ Liêm',      N'Hà Nội',             21.028511, 105.778330),
        (N'BX-GIAPBAT',   N'Bến xe Giáp Bát',                  N'Km6 Giải Phóng, Hoàng Mai',         N'Hà Nội',             20.979882, 105.843702),
        (N'BX-HAIHAI',    N'Trạm dừng Hải Dương (Cao tốc 5B)', N'Gia Lộc, Hải Dương',                N'Hải Dương',          20.884500, 106.321400),
        (N'BX-NIEMNGHIA', N'Bến xe Niệm Nghĩa',                N'Trần Nguyên Hãn, Lê Chân',          N'Hải Phòng',          20.849310, 106.671510),
        (N'BX-VINH',      N'Bến xe Trung tâm TP. Vinh',        N'Số 77 Lê Lợi, TP. Vinh',            N'Nghệ An',            18.679585, 105.681335),
        (N'BX-HUE',       N'Bến xe Phía Nam Huế',              N'97 An Dương Vương, TP. Huế',        N'Thừa Thiên Huế',     16.443512, 107.599182),
        (N'BX-DANANG',    N'Bến xe Trung tâm Đà Nẵng',         N'Tôn Đức Thắng, Liên Chiểu',         N'Đà Nẵng',            16.059424, 108.172459),
        (N'BX-NHATRANG',  N'Bến xe Phía Nam Nha Trang',        N'Km 6 đường 23/10, Vĩnh Trung',      N'Khánh Hòa',          12.241520, 109.155820),
        (N'BX-DALAT',     N'Bến xe Liên tỉnh Đà Lạt',          N'Số 1 Tô Hiến Thành, P.3',           N'Lâm Đồng',           11.925528, 108.444747),
        (N'BX-DAUGIAY',   N'Trạm dừng nghỉ Dầu Giây',          N'Ngã 3 Dầu Giây, Thống Nhất',        N'Đồng Nai',           10.931215, 107.126430),
        (N'BX-MIENDONG',  N'Bến xe Miền Đông mới',             N'501 Hoàng Hữu Nam, TP. Thủ Đức',    N'TP. Hồ Chí Minh',    10.875630, 106.815520),
        (N'BX-VUNGTAU',   N'Bến xe TP. Vũng Tàu',              N'192 Nam Kỳ Khởi Nghĩa, Thắng Tam',  N'Bà Rịa - Vũng Tàu',  10.355600, 107.084300),
        (N'BX-MIENTAY',   N'Bến xe Miền Tây',                  N'395 Kinh Dương Vương, An Lạc',      N'TP. Hồ Chí Minh',    10.742500, 106.618000),
        (N'BX-QUYNHON',   N'Bến xe Quy Nhơn',                  N'01 Lê Hồng Phong, TP. Quy Nhơn',    N'Bình Định',          13.782900, 109.223200),
        (N'BX-BMT',       N'Bến xe Liên tỉnh Đắk Lắk',         N'01 Nguyễn Chí Thanh, Buôn Ma Thuột',N'Đắk Lắk',            12.666700, 108.050000),
        (N'BX-PLEIKU',    N'Bến xe Pleiku',                    N'01 Lê Thánh Tông, TP. Pleiku',      N'Gia Lai',            13.983300, 108.000000),
        (N'BX-NINHBINH',  N'Bến xe Ninh Bình',                 N'01 Lê Đại Hành, TP. Ninh Bình',     N'Ninh Bình',          20.253900, 105.975000),
        (N'BX-THANHHOA',  N'Bến xe Thanh Hóa',                 N'01 Bà Triệu, TP. Thanh Hóa',        N'Thanh Hóa',          19.806700, 105.785200),
        (N'BX-HALONG',    N'Bến xe Bãi Cháy',                  N'01 Bãi Cháy, TP. Hạ Long',          N'Quảng Ninh',         20.953000, 107.045000),
        (N'BX-PHANTHIET', N'Bến xe Phan Thiết',                N'01 Lê Hồng Phong, TP. Phan Thiết',  N'Bình Thuận',         10.933300, 108.100000),
        (N'BX-CANTHO',    N'Bến xe Trung tâm Cần Thơ',         N'01 Nguyễn Văn Linh, Ninh Kiều',     N'Cần Thơ',            10.033300, 105.783300),
        (N'BX-RACHGIA',   N'Bến xe Rạch Giá',                  N'01 Lạc Hồng, TP. Rạch Giá',         N'Kiên Giang',         10.016700, 105.083300);

    INSERT INTO [Stations]
        ([StationCode], [StationName], [Address], [City], [Status], [Latitude], [Longitude], [IsDeleted], [CreatedAt], [CreatedBy])
    SELECT s.[StationCode], s.[StationName], s.[Address], s.[City], N'Active', s.[Latitude], s.[Longitude], 0, @NowUtc, N'SeedSQL'
    FROM @Stations s;

    -- ========================================================================
    -- 5. TUYẾN XE (17 tuyến: 16 đang hoạt động + 1 tạm ngừng) & TRẠM DỪNG TRÊN TUYẾN
    -- ========================================================================
    DECLARE @Routes TABLE (
        [RouteCode]      NVARCHAR(20) PRIMARY KEY,
        [RouteName]      NVARCHAR(150),
        [DistanceKm]     DECIMAL(8,2),
        [EstimatedHours] DECIMAL(4,2),
        [BasePrice]      DECIMAL(18,2),
        [Status]         NVARCHAR(30)
    );

    INSERT INTO @Routes VALUES
        (N'HN-DN-01', N'Hà Nội - Đà Nẵng (Cao tốc Bắc Nam)',     760.00, 14.50, 380000.00, N'Active'),
        (N'HN-SG-01', N'Hà Nội - TP. Hồ Chí Minh (Xuyên Việt)', 1720.00, 32.00, 750000.00, N'Active'),
        (N'SG-DL-01', N'TP. Hồ Chí Minh - Đà Lạt',                305.00,  6.50, 280000.00, N'Active'),
        (N'HN-HP-01', N'Hà Nội - Hải Phòng (Cao tốc 5B)',         120.00,  1.80, 120000.00, N'Active'),
        (N'SG-VT-01', N'TP. Hồ Chí Minh - Vũng Tàu',               95.00,  2.00, 150000.00, N'Active'),
        (N'HN-TH-01', N'Hà Nội - Thanh Hóa',                      160.00,  3.00, 160000.00, N'Active'),
        (N'HN-NB-01', N'Hà Nội - Ninh Bình',                       95.00,  1.80, 130000.00, N'Active'),
        (N'HN-HL-01', N'Hà Nội - Hạ Long',                        165.00,  3.00, 180000.00, N'Active'),
        (N'DN-HUE-01',N'Đà Nẵng - Huế',                           100.00,  2.20, 140000.00, N'Active'),
        (N'DN-NT-01', N'Đà Nẵng - Nha Trang',                     530.00, 10.50, 320000.00, N'Active'),
        (N'NT-DL-01', N'Nha Trang - Đà Lạt',                      135.00,  3.50, 160000.00, N'Active'),
        (N'SG-NT-01', N'TP. Hồ Chí Minh - Nha Trang',             430.00,  8.50, 290000.00, N'Active'),
        (N'SG-PT-01', N'TP. Hồ Chí Minh - Phan Thiết',            180.00,  4.00, 170000.00, N'Active'),
        (N'SG-CT-01', N'TP. Hồ Chí Minh - Cần Thơ',               170.00,  3.80, 160000.00, N'Active'),
        (N'SG-RG-01', N'TP. Hồ Chí Minh - Rạch Giá',              250.00,  5.50, 220000.00, N'Active'),
        (N'CT-RG-01', N'Cần Thơ - Rạch Giá',                       75.00,  1.80, 110000.00, N'Active'),
        (N'DN-PL-01', N'Đà Nẵng - Pleiku (tạm ngừng khai thác)',  320.00,  7.00, 240000.00, N'Suspended');

    INSERT INTO [Routes]
        ([RouteCode], [RouteName], [DistanceKm], [EstimatedHours], [BasePrice], [Status], [IsDeleted], [CreatedAt], [CreatedBy])
    SELECT r.[RouteCode], r.[RouteName], r.[DistanceKm], r.[EstimatedHours], r.[BasePrice], r.[Status], 0, @NowUtc, N'SeedSQL'
    FROM @Routes r;

    DECLARE @RouteStations TABLE (
        [RouteCode]   NVARCHAR(20),
        [StationCode] NVARCHAR(20),
        PRIMARY KEY ([RouteCode], [StationCode])
    );

    INSERT INTO @RouteStations VALUES
        (N'HN-DN-01', N'BX-MYDINH'),   (N'HN-DN-01', N'BX-GIAPBAT'), (N'HN-DN-01', N'BX-VINH'),     (N'HN-DN-01', N'BX-HUE'),     (N'HN-DN-01', N'BX-DANANG'),
        (N'HN-SG-01', N'BX-MYDINH'),   (N'HN-SG-01', N'BX-GIAPBAT'), (N'HN-SG-01', N'BX-VINH'),     (N'HN-SG-01', N'BX-DANANG'),  (N'HN-SG-01', N'BX-NHATRANG'), (N'HN-SG-01', N'BX-MIENDONG'),
        (N'SG-DL-01', N'BX-MIENDONG'), (N'SG-DL-01', N'BX-DAUGIAY'), (N'SG-DL-01', N'BX-DALAT'),
        (N'HN-HP-01', N'BX-MYDINH'),   (N'HN-HP-01', N'BX-GIAPBAT'), (N'HN-HP-01', N'BX-HAIHAI'),   (N'HN-HP-01', N'BX-NIEMNGHIA'),
        (N'SG-VT-01', N'BX-MIENDONG'), (N'SG-VT-01', N'BX-DAUGIAY'), (N'SG-VT-01', N'BX-VUNGTAU'),
        (N'HN-TH-01', N'BX-MYDINH'),   (N'HN-TH-01', N'BX-GIAPBAT'), (N'HN-TH-01', N'BX-THANHHOA'),
        (N'HN-NB-01', N'BX-MYDINH'),   (N'HN-NB-01', N'BX-GIAPBAT'), (N'HN-NB-01', N'BX-NINHBINH'),
        (N'HN-HL-01', N'BX-MYDINH'),   (N'HN-HL-01', N'BX-GIAPBAT'), (N'HN-HL-01', N'BX-HALONG'),
        (N'DN-HUE-01',N'BX-DANANG'),   (N'DN-HUE-01',N'BX-HUE'),
        (N'DN-NT-01', N'BX-DANANG'),   (N'DN-NT-01', N'BX-QUYNHON'), (N'DN-NT-01', N'BX-NHATRANG'),
        (N'NT-DL-01', N'BX-NHATRANG'), (N'NT-DL-01', N'BX-DALAT'),
        (N'SG-NT-01', N'BX-MIENDONG'), (N'SG-NT-01', N'BX-PHANTHIET'),(N'SG-NT-01', N'BX-NHATRANG'),
        (N'SG-PT-01', N'BX-MIENDONG'), (N'SG-PT-01', N'BX-PHANTHIET'),
        (N'SG-CT-01', N'BX-MIENTAY'),  (N'SG-CT-01', N'BX-MIENDONG'),(N'SG-CT-01', N'BX-CANTHO'),
        (N'SG-RG-01', N'BX-MIENTAY'),  (N'SG-RG-01', N'BX-CANTHO'),  (N'SG-RG-01', N'BX-RACHGIA'),
        (N'CT-RG-01', N'BX-CANTHO'),   (N'CT-RG-01', N'BX-RACHGIA'),
        (N'DN-PL-01', N'BX-DANANG'),   (N'DN-PL-01', N'BX-PLEIKU');

    INSERT INTO [RouteStations] ([RoutesId], [StationsId])
    SELECT r.[Id], s.[Id]
    FROM @RouteStations rs
    INNER JOIN [Routes] r   ON r.[RouteCode]   = rs.[RouteCode]
    INNER JOIN [Stations] s ON s.[StationCode] = rs.[StationCode];

    -- ========================================================================
    -- 6. PHƯƠNG TIỆN (23 xe) — loại xe & số chỗ khớp VehicleTypeCatalog
    --    5 biển số đầu là bộ biển số DatabaseSeeder dùng khi mở ứng dụng
    -- ========================================================================
    DECLARE @Vehicles TABLE (
        [LicensePlate] NVARCHAR(20) PRIMARY KEY,
        [VehicleType]  NVARCHAR(50),
        [Manufacturer] NVARCHAR(50),
        [TotalSeats]   INT,
        [Status]       NVARCHAR(30),
        [RouteCode]    NVARCHAR(20) NULL
    );

    INSERT INTO @Vehicles VALUES
        (N'29B-123.45', N'Giường nằm 22 chỗ + WC', N'Thaco Mobihome',    22, N'Ready',       N'HN-HP-01'),
        (N'29B-678.90', N'Giường nằm 24 chỗ',      N'Hyundai Universe',  24, N'Ready',       N'HN-SG-01'),
        (N'43B-555.88', N'Giường nằm 32 chỗ + WC', N'Thaco Mobihome',    32, N'Ready',       N'HN-DN-01'),
        (N'51B-999.66', N'Giường nằm 34 chỗ',      N'Ford Transit',      34, N'Ready',       N'SG-VT-01'),
        (N'49B-222.33', N'Giường nằm 34 chỗ',      N'Hyundai Tracomeco', 34, N'Ready',       N'SG-DL-01'),
        (N'29B-210.01', N'Giường nằm 22 chỗ + WC', N'Thaco Mobihome',    22, N'Ready',       N'HN-DN-01'),
        (N'29B-210.02', N'Giường nằm 24 chỗ',      N'Samco',             24, N'Ready',       N'HN-TH-01'),
        (N'29B-210.03', N'Giường nằm 32 chỗ + WC', N'Thaco Mobihome',    32, N'Ready',       N'HN-NB-01'),
        (N'29B-210.04', N'Giường nằm 34 chỗ',      N'Hyundai County',    34, N'Ready',       N'HN-HL-01'),
        (N'29B-210.05', N'Giường nằm 24 chỗ',      N'Ford Transit',      24, N'InTransit',   N'HN-HP-01'),
        (N'30F-110.01', N'Giường nằm 32 chỗ + WC', N'Hyundai Tracomeco', 32, N'Ready',       N'HN-DN-01'),
        (N'30F-110.02', N'Giường nằm 22 chỗ + WC', N'Ford Transit',      22, N'Ready',       N'HN-HL-01'),
        (N'43B-666.01', N'Giường nằm 24 chỗ',      N'Thaco Mobihome',    24, N'Ready',       N'DN-NT-01'),
        (N'43B-666.02', N'Giường nằm 34 chỗ',      N'Samco',             34, N'Ready',       N'DN-HUE-01'),
        (N'43B-666.03', N'Giường nằm 32 chỗ + WC', N'Thaco Mobihome',    32, N'Ready',       N'DN-NT-01'),
        (N'51B-888.01', N'Giường nằm 22 chỗ + WC', N'Hyundai Tracomeco', 22, N'InTransit',   N'SG-NT-01'),
        (N'51B-888.02', N'Giường nằm 24 chỗ',      N'Thaco Mobihome',    24, N'Ready',       N'SG-CT-01'),
        (N'51B-888.03', N'Giường nằm 32 chỗ + WC', N'Hyundai County',    32, N'Ready',       N'SG-PT-01'),
        (N'51B-888.04', N'Giường nằm 34 chỗ',      N'Ford Transit',      34, N'Ready',       N'SG-RG-01'),
        (N'49B-333.01', N'Giường nằm 24 chỗ',      N'Hyundai Universe',  24, N'Ready',       N'NT-DL-01'),
        (N'65B-777.01', N'Giường nằm 22 chỗ + WC', N'Samco',             22, N'Maintenance', N'CT-RG-01'),
        (N'65B-777.02', N'Giường nằm 32 chỗ + WC', N'Samco',             32, N'Ready',       N'CT-RG-01'),
        -- Xe thứ 2 của tuyến HN-SG (chạy 32 giờ): 2 xe luân phiên để ngày nào cũng có chuyến HN-SG
        (N'29B-678.91', N'Giường nằm 24 chỗ',      N'Hyundai Universe',  24, N'Ready',       N'HN-SG-01');

    INSERT INTO [Vehicles]
        ([LicensePlate], [VehicleType], [Manufacturer], [TotalSeats], [Status], [RouteId], [IsDeleted], [CreatedAt], [CreatedBy])
    SELECT v.[LicensePlate], v.[VehicleType], v.[Manufacturer], v.[TotalSeats], v.[Status], r.[Id], 0, @NowUtc, N'SeedSQL'
    FROM @Vehicles v
    LEFT JOIN [Routes] r ON r.[RouteCode] = v.[RouteCode];

    -- ========================================================================
    -- 7. ĐỘI NGŨ TÀI XẾ (32 tài xế: 30 Active + 2 OnLeave)
    --    Đủ tài xế Active để phủ 67 chuyến/ngày x 14 ngày mà không tài xế nào bị xếp chồng giờ
    -- ========================================================================
    DECLARE @Drivers TABLE (
        [DriverCode]        NVARCHAR(20) PRIMARY KEY,
        [FullName]          NVARCHAR(100),
        [PhoneNumber]       NVARCHAR(15),
        [LicenseNumber]     NVARCHAR(20),
        [LicenseClass]      NVARCHAR(5),
        [LicenseExpiryDate] DATE,
        [Status]            NVARCHAR(20)
    );

    INSERT INTO @Drivers VALUES
        (N'TX-001', N'Nguyễn Văn Hùng', N'0901234567', N'012345678901', N'E', '2030-12-31', N'Active'),
        (N'TX-002', N'Trần Minh Tâm',   N'0912345678', N'012345678902', N'D', '2029-06-30', N'Active'),
        (N'TX-003', N'Lê Quang Dũng',   N'0923456789', N'012345678903', N'D', '2028-03-15', N'Active'),
        (N'TX-004', N'Phạm Văn Sơn',    N'0934567890', N'012345678904', N'E', '2031-09-20', N'Active'),
        (N'TX-005', N'Hoàng Đức Long',  N'0945678901', N'012345678905', N'C', '2027-11-01', N'OnLeave'),
        (N'TX-006', N'Võ Thành Công',   N'0946789012', N'012345678906', N'D', '2030-05-12', N'Active'),
        (N'TX-007', N'Nguyễn Đình Phúc',N'0957890123', N'012345678907', N'E', '2029-10-08', N'Active'),
        (N'TX-008', N'Trần Quốc Việt',  N'0968901234', N'012345678908', N'D', '2028-12-20', N'Active'),
        (N'TX-009', N'Lê Văn Thắng',    N'0979012345', N'012345678909', N'C', '2029-04-18', N'Active'),
        (N'TX-010', N'Phạm Minh Tuấn',  N'0980123456', N'012345678910', N'E', '2030-08-25', N'Active'),
        (N'TX-011', N'Hoàng Văn Nam',   N'0991234567', N'012345678911', N'D', '2029-01-30', N'Active'),
        (N'TX-012', N'Bùi Xuân Trường', N'0902345678', N'012345678912', N'C', '2028-07-14', N'Active'),
        (N'TX-013', N'Đặng Quốc Huy',   N'0913456789', N'012345678913', N'D', '2029-09-05', N'OnLeave'),
        (N'TX-014', N'Nguyễn Bá Khánh', N'0924567890', N'012345678914', N'E', '2031-03-22', N'Active'),
        (N'TX-015', N'Lê Hồng Quân',     N'0935678901', N'012345678915', N'D', '2030-06-10', N'Active'),
        (N'TX-016', N'Nguyễn Thành Long',N'0936789012', N'012345678916', N'E', '2031-01-15', N'Active'),
        (N'TX-017', N'Đỗ Minh Khôi',     N'0937890123', N'012345678917', N'D', '2029-08-22', N'Active'),
        (N'TX-018', N'Vũ Đức Thịnh',     N'0938901234', N'012345678918', N'C', '2028-10-05', N'Active'),
        (N'TX-019', N'Ngô Văn Kiên',     N'0939012345', N'012345678919', N'E', '2030-11-30', N'Active'),
        (N'TX-020', N'Trịnh Công Lý',    N'0940123456', N'012345678920', N'D', '2029-02-14', N'Active'),
        (N'TX-021', N'Phan Thanh Tùng',  N'0941234567', N'012345678921', N'D', '2029-07-19', N'Active'),
        (N'TX-022', N'Hồ Sỹ Phú',        N'0942345678', N'012345678922', N'E', '2031-05-08', N'Active'),
        (N'TX-023', N'Đào Văn Thành',    N'0943456789', N'012345678923', N'C', '2028-04-27', N'Active'),
        (N'TX-024', N'Dương Minh Quang', N'0944567890', N'012345678924', N'D', '2030-03-03', N'Active'),
        (N'TX-025', N'Nguyễn Văn Bình',   N'0351234501', N'012345678925', N'D', '2029-05-12', N'Active'),
        (N'TX-026', N'Trần Hữu Nghĩa',    N'0351234502', N'012345678926', N'E', '2030-09-18', N'Active'),
        (N'TX-027', N'Lê Minh Đức',       N'0351234503', N'012345678927', N'D', '2029-11-07', N'Active'),
        (N'TX-028', N'Phạm Quốc Bảo',     N'0351234504', N'012345678928', N'C', '2028-08-21', N'Active'),
        (N'TX-029', N'Võ Văn Lâm',        N'0351234505', N'012345678929', N'D', '2030-01-26', N'Active'),
        (N'TX-030', N'Hoàng Gia Huy',     N'0351234506', N'012345678930', N'E', '2031-04-14', N'Active'),
        (N'TX-031', N'Bùi Thanh Hải',     N'0351234507', N'012345678931', N'D', '2029-03-09', N'Active'),
        (N'TX-032', N'Đỗ Quang Vinh',     N'0351234508', N'012345678932', N'C', '2028-06-30', N'Active');

    INSERT INTO [Drivers]
        ([DriverCode], [FullName], [PhoneNumber], [LicenseNumber], [LicenseClass], [LicenseExpiryDate], [Status], [IsDeleted], [CreatedAt], [CreatedBy])
    SELECT d.[DriverCode], d.[FullName], d.[PhoneNumber], d.[LicenseNumber], d.[LicenseClass],
           CAST(d.[LicenseExpiryDate] AS DATETIME2(0)), d.[Status], 0, @NowUtc, N'SeedSQL'
    FROM @Drivers d;

    -- ========================================================================
    -- 8. KHUYẾN MÃI (8 chương trình) — DiscountType đúng chuẩn "Giảm giá %" / "Giảm giá tiền"
    --    4 mã TET2026 / VIP10 / GIAM50K / CHAOBANMOI trùng dữ liệu DatabaseInitializer
    -- ========================================================================
    INSERT INTO [Promotions]
        ([Code], [Name], [DiscountType], [DiscountValue], [StartDate], [EndDate], [Status],
         [MaxDiscount], [MinSubTotal], [IsDeleted], [CreatedAt], [CreatedBy])
    VALUES
        (N'TET2026',    N'Giảm 20% vé Tết',                        N'Giảm giá %',    N'20%',    DATEFROMPARTS(2026, 12, 1),  DATEFROMPARTS(2027, 2, 28),  N'Đang áp dụng', 300000.00, NULL,      0, @NowUtc, N'SeedSQL'),
        (N'VIP10',      N'Khách hàng thân thiết - Giảm 10%',       N'Giảm giá %',    N'10%',    DATEFROMPARTS(2026, 1, 1),   DATEFROMPARTS(2027, 12, 31), N'Đang áp dụng', NULL,      NULL,      0, @NowUtc, N'SeedSQL'),
        (N'GIAM50K',    N'Giảm trực tiếp 50.000 VNĐ',              N'Giảm giá tiền', N'50.000', DATEFROMPARTS(2026, 1, 1),   DATEFROMPARTS(2027, 12, 31), N'Đang áp dụng', NULL,      150000.00, 0, @NowUtc, N'SeedSQL'),
        (N'CHAOBANMOI', N'Chào bạn mới - Giảm 15%',                N'Giảm giá %',    N'15%',    DATEFROMPARTS(2026, 1, 1),   DATEFROMPARTS(2027, 12, 31), N'Đang áp dụng', NULL,      NULL,      0, @NowUtc, N'SeedSQL'),
        (N'HE2026',     N'Ưu đãi hè 2026 - Giảm 15%',             N'Giảm giá %',    N'15%',    DATEFROMPARTS(2026, 5, 15),  DATEFROMPARTS(2026, 8, 31),  N'Đã kết thúc',  150000.00, 200000.00, 0, @NowUtc, N'SeedSQL'),
        (N'THU2026',    N'Khuyến mãi thu 2026 - Giảm 30.000đ',     N'Giảm giá tiền', N'30.000', DATEFROMPARTS(2026, 9, 1),   DATEFROMPARTS(2026, 11, 30), N'Đã kết thúc',  NULL,      150000.00, 0, @NowUtc, N'SeedSQL'),
        (N'GIAM100K',   N'Giảm 100.000đ tuyến xuyên Việt',         N'Giảm giá tiền', N'100.000',DATEADD(DAY, -10, @Today), DATEADD(DAY, 45, @Today),    N'Đang áp dụng', NULL,      750000.00, 0, @NowUtc, N'SeedSQL'),
        (N'CUOITUAN5',  N'Cuối tuần vui - Giảm 5%',                N'Giảm giá %',    N'5%',     DATEADD(DAY, -30, @Today), DATEADD(DAY, 60, @Today),    N'Đang áp dụng', 50000.00,  NULL,      0, @NowUtc, N'SeedSQL');

    -- ========================================================================
    -- 9. LỊCH TRÌNH (Schedules):
    --    • Quá khứ: 11 tháng trước (6 ngày/tháng x 6 chuyến) + tháng hiện tại + 6 ngày gần nhất
    --    • Hôm nay + 14 ngày tới: MẪU CHẠY CỐ ĐỊNH MỖI NGÀY (@DailyTemplate) — ngày nào cũng
    --      đúng 67 chuyến theo mẫu (tuyến ngắn chạy 3–11 chuyến/ngày, tuyến dài
    --      1–4 chuyến/ngày, cùng giờ); trạng thái hôm nay tính theo giờ chạy thực tế.
    --      DatabaseSeeder lúc mở app tự bơm bù các ngày mới theo cùng mẫu này
    --      nên không cần thêm lịch thủ công
    --    • KHÔNG xếp chồng giờ: xe chỉ nhận chuyến kế tiếp khi chuyến trước đã đến + 60 phút
    --      quay đầu, đồng thời né các cửa sổ chuyến SCH- của DatabaseSeeder (@BusyWindows)
    --    • Mã lịch trình: SCHD-yyyyMMdd-VV / SCHD-yyyyMMdd-RouteCode-HHmm (khác tiền tố SCH-)
    -- ========================================================================
    CREATE TABLE #ActiveVehicles (
        VIdx           INT PRIMARY KEY,
        VehicleId      INT,
        LicensePlate   NVARCHAR(20),
        VehicleType    NVARCHAR(50),
        TotalSeats     INT,
        RouteId        INT,
        RouteCode      NVARCHAR(20),
        EstimatedHours DECIMAL(4,2),
        BasePrice      DECIMAL(18,2)
    );

    INSERT INTO #ActiveVehicles
    SELECT ROW_NUMBER() OVER (ORDER BY v.[Id]),
           v.[Id], v.[LicensePlate], v.[VehicleType], v.[TotalSeats],
           r.[Id], r.[RouteCode], r.[EstimatedHours], r.[BasePrice]
    FROM [Vehicles] v
    INNER JOIN [Routes] r ON r.[Id] = v.[RouteId]
    WHERE v.[IsDeleted] = 0 AND v.[Status] <> N'Maintenance'
      AND r.[IsDeleted] = 0 AND r.[Status] = N'Active';

    -- 7 chuyến DatabaseSeeder tự tạo lúc mở app (khớp BuildSchedule/Assign trong
    -- QuanLyVanTai.DAL/DatabaseSeeder.cs): mỗi chuyến chiếm xe trong khoảng [StartTime, EndTime].
    -- Seed phải né các cửa sổ này — nếu chỉ né theo "trùng ngày" thì các chuyến dài
    -- (vd HN-SG 32 giờ) vẫn chồng giờ với chuyến SCH- hôm trước/hôm sau.
    DECLARE @BusyWindows TABLE (
        LicensePlate NVARCHAR(20),
        StartTime    DATETIME2(0),
        EndTime      DATETIME2(0),
        PRIMARY KEY (LicensePlate, StartTime)
    );

    INSERT INTO @BusyWindows (LicensePlate, StartTime, EndTime)
    SELECT w.LicensePlate,
           w.StartTime,
           DATEADD(MINUTE, CAST(r.EstimatedHours * 60 AS INT), w.StartTime)
    FROM (VALUES
        (N'29B-123.45', DATEADD(HOUR, 7,  DATEADD(DAY, -1, @Today))),   -- SCH-{today-1}-001 HN-HP-01
        (N'51B-999.66', DATEADD(HOUR, 13, DATEADD(DAY, -1, @Today))),   -- SCH-{today-1}-002 SG-VT-01
        (N'43B-555.88', DATEADD(HOUR, -3, @NowLocal)),                  -- SCH-{today}-001 HN-DN-01 đang chạy
        (N'29B-678.90', DATEADD(HOUR, 20, @Today)),                     -- SCH-{today}-002 HN-SG-01
        (N'51B-999.66', DATEADD(HOUR, 8,  @Today)),                     -- SCH-{today}-003 SG-VT-01
        (N'49B-222.33', DATEADD(HOUR, 22, @Today)),                     -- SCH-{today}-004 SG-DL-01
        (N'29B-123.45', DATEADD(HOUR, 6,  DATEADD(DAY, 2, @Today)))     -- SCH-{today+2}-001 HN-HP-01
    ) w(LicensePlate, StartTime)
    INNER JOIN [Vehicles] v ON v.[LicensePlate] = w.LicensePlate
    INNER JOIN [Routes] r ON r.[Id] = v.[RouteId];

    CREATE TABLE #Trips (
        Seq           INT IDENTITY(1,1) PRIMARY KEY,
        ScheduleCode  NVARCHAR(30) NOT NULL,
        LicensePlate  NVARCHAR(20) NOT NULL,
        TripDate      DATE NOT NULL,
        DepartureTime DATETIME2(0) NOT NULL
    );

    -- 9a. Ngày quá khứ: 6 ngày mẫu/tháng x 11 tháng trước + tháng hiện tại + 6 ngày gần nhất
    DECLARE @PastDays TABLE (TripDate DATE PRIMARY KEY);
    DECLARE @MonthStart DATE = DATEFROMPARTS(YEAR(@Today), MONTH(@Today), 1);
    DECLARE @m INT = 1;
    DECLARE @ms DATE;

    WHILE @m <= 11
    BEGIN
        SET @ms = DATEADD(MONTH, -@m, @MonthStart);
        INSERT INTO @PastDays (TripDate)
        SELECT DATEADD(DAY, d.DayNum - 1, @ms)
        FROM (VALUES (3),(8),(13),(18),(23),(28)) d(DayNum)
        WHERE DATEADD(DAY, d.DayNum - 1, @ms) < CAST(@Today AS DATE)
          AND NOT EXISTS (SELECT 1 FROM @PastDays p WHERE p.TripDate = DATEADD(DAY, d.DayNum - 1, @ms));
        SET @m += 1;
    END;

    INSERT INTO @PastDays (TripDate)
    SELECT DATEADD(DAY, d.DayNum - 1, @MonthStart)
    FROM (VALUES (3),(8),(13),(18),(23),(28)) d(DayNum)
    WHERE DATEADD(DAY, d.DayNum - 1, @MonthStart) < CAST(@Today AS DATE)
      AND NOT EXISTS (SELECT 1 FROM @PastDays p WHERE p.TripDate = DATEADD(DAY, d.DayNum - 1, @MonthStart));

    INSERT INTO @PastDays (TripDate)
    SELECT CAST(DATEADD(DAY, -d.n, @Today) AS DATE)
    FROM (VALUES (1),(2),(3),(4),(5),(6)) d(n)
    WHERE NOT EXISTS (SELECT 1 FROM @PastDays p WHERE p.TripDate = CAST(DATEADD(DAY, -d.n, @Today) AS DATE));

    DECLARE @dayIdx INT = 1;
    DECLARE @dayCount INT = (SELECT COUNT(*) FROM @PastDays);
    DECLARE @pd DATE;
    DECLARE @baseIdx INT;
    DECLARE @activeVehCount INT = (SELECT COUNT(*) FROM #ActiveVehicles);

    WHILE @dayIdx <= @dayCount
    BEGIN
        SELECT @pd = x.TripDate
        FROM (SELECT TripDate, ROW_NUMBER() OVER (ORDER BY TripDate) AS rn FROM @PastDays) x
        WHERE x.rn = @dayIdx;

        SET @baseIdx = (DAY(@pd) + MONTH(@pd) * 2 + YEAR(@pd)) % @activeVehCount;

        INSERT INTO #Trips (ScheduleCode, LicensePlate, TripDate, DepartureTime)
        SELECT CONCAT(N'SCHD-', FORMAT(@pd, 'yyyyMMdd'), N'-', RIGHT(N'00' + CAST(v.VIdx AS NVARCHAR(2)), 2)),
               v.LicensePlate,
               @pd,
               cand.Dep
        FROM (VALUES (0),(1),(2),(3),(4),(5)) k(k)
        INNER JOIN #ActiveVehicles v ON v.VIdx = ((@baseIdx + k.k * 2) % @activeVehCount) + 1
        CROSS APPLY (SELECT DATEADD(HOUR, CASE k.k WHEN 0 THEN 6 WHEN 1 THEN 8 WHEN 2 THEN 10 WHEN 3 THEN 13 WHEN 4 THEN 16 ELSE 20 END,
                                    CAST(@pd AS DATETIME2(0))) AS Dep) cand
        WHERE NOT EXISTS (
            -- Xe phải rảnh: chuyến trước của chính xe này đã đến + quay đầu xong
            SELECT 1 FROM #Trips t
            INNER JOIN #ActiveVehicles tv ON tv.LicensePlate = t.LicensePlate
            WHERE t.LicensePlate = v.LicensePlate
              AND DATEADD(MINUTE, @TurnaroundMin, DATEADD(MINUTE, CAST(tv.EstimatedHours * 60 AS INT), t.DepartureTime)) > cand.Dep
        )
        AND NOT EXISTS (
            -- Không chồng giờ với cửa sổ chuyến SCH- của DatabaseSeeder (cả 2 chiều)
            SELECT 1 FROM @BusyWindows bw
            WHERE bw.LicensePlate = v.LicensePlate
              AND cand.Dep < DATEADD(MINUTE, @TurnaroundMin, bw.EndTime)
              AND bw.StartTime < DATEADD(MINUTE, @TurnaroundMin, DATEADD(MINUTE, CAST(v.EstimatedHours * 60 AS INT), cand.Dep))
        );

        SET @dayIdx += 1;
    END;

    -- 9b. Hôm nay + 14 ngày tới: MẪU CHẠY CỐ ĐỊNH MỖI NGÀY (@DailyTemplate) — ngày nào cũng
    --     giống nhau: mỗi tuyến Active chạy nhiều chuyến/tuần suất cố định (67 chuyến/ngày).
    --     Mỗi chuyến lấy xe ĐẦU TIÊN còn rảnh của tuyến đó; xe thứ 2/3 của tuyến chỉ
    --     nhảy vào khi xe đầu đang kẹt chuyến trước chưa kịp quay đầu.
    --     Mỗi chuyến được nạp LẦN LƯỢT theo giờ để chuyến sau thấy được chuyến trước
    --     cùng ngày/cùng xe trong #Trips.
    --     DatabaseSeeder.cs dùng ĐÚNG mẫu này để tự bơm bù các ngày mới khi mở app
    --     (mã TPL-yyyyMMdd-RouteCode-HHmm, CreatedBy = DailyTemplate).
    DECLARE @DailyTemplate TABLE (
        RouteCode    NVARCHAR(20) NOT NULL,
        DepartHour   INT NOT NULL,
        DepartMinute INT NOT NULL,
        PRIMARY KEY (RouteCode, DepartHour, DepartMinute)
    );

    INSERT INTO @DailyTemplate (RouteCode, DepartHour, DepartMinute)
    VALUES
        (N'SG-PT-01',   0, 0),
        (N'DN-NT-01',   5, 0),
        (N'HN-HL-01',   5, 0),
        (N'SG-VT-01',   5, 0),
        (N'CT-RG-01',   5, 30),
        (N'HN-DN-01',   5, 30),
        (N'HN-HP-01',   5, 30),
        (N'SG-NT-01',   5, 30),
        (N'HN-TH-01',   6, 0),
        (N'HN-HP-01',   7, 0),
        (N'HN-NB-01',   7, 0),
        (N'NT-DL-01',   7, 0),
        (N'SG-PT-01',   7, 0),
        (N'SG-DL-01',   7, 0),
        (N'SG-RG-01',   7, 0),
        (N'DN-HUE-01',  8, 0),
        (N'HN-HL-01',   8, 0),
        (N'SG-CT-01',   8, 0),
        (N'SG-VT-01',   8, 0),
        (N'DN-NT-01',   8, 30),
        (N'HN-HP-01',   8, 30),
        (N'CT-RG-01',   9, 0),
        (N'HN-DN-01',   9, 0),
        (N'HN-HL-01',  10, 0),
        (N'HN-HP-01',  10, 0),
        (N'HN-NB-01',  10, 0),
        (N'HN-HP-01',  11, 30),
        (N'CT-RG-01',  13, 0),
        (N'HN-HL-01',  13, 0),
        (N'HN-NB-01',  13, 0),
        (N'HN-TH-01',  13, 0),
        (N'NT-DL-01',  13, 0),
        (N'SG-CT-01',  13, 0),
        (N'SG-PT-01',  13, 0),
        (N'SG-VT-01',  13, 0),
        (N'DN-HUE-01', 13, 30),
        (N'HN-HL-01',  14, 0),
        (N'HN-HP-01',  14, 0),
        (N'HN-HP-01',  14, 30),
        (N'SG-DL-01',  14, 30),
        (N'SG-RG-01',  15, 0),
        (N'DN-NT-01',  16, 30),
        (N'HN-NB-01',  16, 30),
        (N'DN-HUE-01', 17, 0),
        (N'HN-HP-01',  17, 0),
        (N'CT-RG-01',  17, 30),
        (N'HN-HL-01',  17, 30),
        (N'HN-TH-01',  17, 30),
        (N'SG-VT-01',  17, 30),
        (N'HN-HL-01',  18, 0),
        (N'HN-HP-01',  18, 0),
        (N'NT-DL-01',  18, 0),
        (N'SG-CT-01',  18, 15),
        (N'SG-PT-01',  19, 0),
        (N'HN-NB-01',  19, 30),
        (N'DN-NT-01',  20, 0),
        (N'HN-DN-01',  20, 0),
        (N'HN-SG-01',  20, 0),
        (N'SG-NT-01',  20, 0),
        (N'CT-RG-01',  20, 30),
        (N'DN-HUE-01', 21, 0),
        (N'HN-HP-01',  21, 0),
        (N'HN-HL-01',  21, 30),
        (N'HN-TH-01',  22, 0),
        (N'SG-DL-01',  22, 0),
        (N'HN-HP-01',  22, 30),
        (N'CT-RG-01',  23, 30);

    DECLARE @futureDay INT = 0;
    DECLARE @slotNo INT, @slotTotal INT = (SELECT COUNT(*) FROM @DailyTemplate);
    DECLARE @fd DATE;
    DECLARE @tplRoute NVARCHAR(20), @tplHour INT, @tplMinute INT;

    WHILE @futureDay <= 14
    BEGIN
        SET @fd = CAST(DATEADD(DAY, @futureDay, @Today) AS DATE);
        SET @slotNo = 1;

        WHILE @slotNo <= @slotTotal
        BEGIN
            SELECT @tplRoute = t.RouteCode, @tplHour = t.DepartHour, @tplMinute = t.DepartMinute
            FROM (
                SELECT RouteCode, DepartHour, DepartMinute,
                       ROW_NUMBER() OVER (ORDER BY DepartHour, DepartMinute, RouteCode) AS rn
                FROM @DailyTemplate
            ) t
            WHERE t.rn = @slotNo;

            INSERT INTO #Trips (ScheduleCode, LicensePlate, TripDate, DepartureTime)
            SELECT x.ScheduleCode, x.LicensePlate, x.TripDate, x.DepartureTime
            FROM (
                SELECT CONCAT(N'SCHD-', FORMAT(@fd, 'yyyyMMdd'), N'-', v.RouteCode, N'-',
                              RIGHT(N'0' + CAST(@tplHour AS NVARCHAR(2)), 2),
                              RIGHT(N'0' + CAST(@tplMinute AS NVARCHAR(2)), 2)) AS ScheduleCode,
                       v.LicensePlate,
                       @fd AS TripDate,
                       cand.Dep AS DepartureTime,
                       ROW_NUMBER() OVER (ORDER BY v.VIdx) AS PickNo
                FROM #ActiveVehicles v
                CROSS APPLY (SELECT DATEADD(MINUTE, @tplHour * 60 + @tplMinute, CAST(@fd AS DATETIME2(0))) AS Dep) cand
                WHERE v.RouteCode = @tplRoute
                  AND NOT EXISTS (
                      -- Xe phải rảnh: chuyến trước của chính xe này đã đến + quay đầu xong
                      SELECT 1 FROM #Trips t
                      INNER JOIN #ActiveVehicles tv ON tv.LicensePlate = t.LicensePlate
                      WHERE t.LicensePlate = v.LicensePlate
                        AND DATEADD(MINUTE, @TurnaroundMin, DATEADD(MINUTE, CAST(tv.EstimatedHours * 60 AS INT), t.DepartureTime)) > cand.Dep
                  )
                  AND NOT EXISTS (
                      -- Không chồng giờ với cửa sổ chuyến SCH- của DatabaseSeeder (cả 2 chiều)
                      SELECT 1 FROM @BusyWindows bw
                      WHERE bw.LicensePlate = v.LicensePlate
                        AND cand.Dep < DATEADD(MINUTE, @TurnaroundMin, bw.EndTime)
                        AND bw.StartTime < DATEADD(MINUTE, @TurnaroundMin, DATEADD(MINUTE, CAST(v.EstimatedHours * 60 AS INT), cand.Dep))
                  )
            ) x
            WHERE x.PickNo = 1;

            SET @slotNo += 1;
        END;

        SET @futureDay += 1;
    END;

    INSERT INTO [Schedules]
        ([ScheduleCode], [RouteId], [VehicleId], [DepartureTime], [EstimatedArrivalTime], [ActualArrivalTime],
         [Status], [Notes], [IsDeleted], [CreatedAt], [CreatedBy])
    SELECT t.ScheduleCode,
           v.RouteId,
           v.VehicleId,
           t.DepartureTime,
           arr.ArrivalTime,
           CASE WHEN arr.ArrivalTime <= @NowLocal
                THEN DATEADD(MINUTE, 5 + (t.Seq % 16), arr.ArrivalTime)
                ELSE NULL END,
           CASE WHEN t.DepartureTime <= @NowLocal AND arr.ArrivalTime <= @NowLocal THEN N'Completed'
                WHEN t.DepartureTime <= @NowLocal THEN N'InProgress'
                ELSE N'Scheduled' END,
           CASE WHEN t.Seq % 9 = 0 THEN N'Chuyến cuối tuần đông khách'
                WHEN t.Seq % 7 = 0 THEN N'Chạy tuyến cao tốc'
                ELSE NULL END,
           0,
           CASE WHEN DATEADD(HOUR, -(2 + t.Seq % 9), t.DepartureTime) <= DATEADD(MINUTE, -@OffMin, @NowUtc)
                THEN DATEADD(MINUTE, -@OffMin, DATEADD(HOUR, -(2 + t.Seq % 9), t.DepartureTime))
                ELSE DATEADD(MINUTE, -((t.Seq * 17) % 10080), @NowUtc) END,
           N'SeedSQL'
    FROM #Trips t
    INNER JOIN #ActiveVehicles v ON v.LicensePlate = t.LicensePlate
    CROSS APPLY (SELECT DATEADD(MINUTE, CAST(v.EstimatedHours * 60 AS INT), t.DepartureTime) AS ArrivalTime) arr;

    -- Bảng điều phối dùng chung cho phân công tài xế & sinh vé
    CREATE TABLE #SchedData (
        Seq            INT PRIMARY KEY,
        ScheduleId     INT,
        VehicleId      INT,
        RouteId        INT,
        VehicleType    NVARCHAR(50),
        TotalSeats     INT,
        BasePrice      DECIMAL(18,2),
        EstimatedHours DECIMAL(4,2),
        DepartureTime  DATETIME2(0)
    );

    INSERT INTO #SchedData
    SELECT t.Seq, s.[Id], v.VehicleId, v.RouteId, v.VehicleType, v.TotalSeats, v.BasePrice, v.EstimatedHours, t.DepartureTime
    FROM #Trips t
    INNER JOIN #ActiveVehicles v ON v.LicensePlate = t.LicensePlate
    INNER JOIN [Schedules] s ON s.ScheduleCode = t.ScheduleCode;

    -- ========================================================================
    -- 10. PHÂN CÔNG TÀI XẾ (lái chính + lái phụ cho tuyến dài/chuyến đêm)
    --     Duyệt lịch trình theo giờ khởi hành tăng dần; mỗi chuyến chọn tài xế
    --     Active đang rảnh (chuyến trước kết thúc cách >= @TurnaroundMin phút,
    --     không vướng chuyến SCH- của DatabaseSeeder), xoay vòng công bằng.
    --     Lái phụ chỉ gán cho tuyến dài (>= 6 giờ) hoặc chuyến đêm (>= 20h).
    -- ========================================================================
    CREATE TABLE #SeedDrivers (
        DIdx      INT PRIMARY KEY,
        DriverId  INT,
        DriverCode NVARCHAR(20)
    );

    INSERT INTO #SeedDrivers
    SELECT ROW_NUMBER() OVER (ORDER BY d.DriverCode), d.[Id], d.DriverCode
    FROM [Drivers] d
    WHERE d.[IsDeleted] = 0 AND d.[Status] = N'Active';

    DECLARE @drvCount INT = (SELECT COUNT(*) FROM #SeedDrivers);

    -- Cửa sổ bận của tài xế do các chuyến SCH- mà DatabaseSeeder tạo lúc mở app
    -- (khớp các dòng Assign(...) trong QuanLyVanTai.DAL/DatabaseSeeder.cs)
    CREATE TABLE #SeededDriverBusy (
        DriverId  INT,
        StartTime DATETIME2(0),
        EndTime   DATETIME2(0)
    );

    INSERT INTO #SeededDriverBusy (DriverId, StartTime, EndTime)
    SELECT d.DriverId, w.StartTime,
           DATEADD(MINUTE, CAST(r.EstimatedHours * 60 AS INT), w.StartTime)
    FROM (VALUES
        (N'TX-001', N'29B-123.45', DATEADD(HOUR, 7,  DATEADD(DAY, -1, @Today))),
        (N'TX-002', N'29B-123.45', DATEADD(HOUR, 7,  DATEADD(DAY, -1, @Today))),
        (N'TX-003', N'51B-999.66', DATEADD(HOUR, 13, DATEADD(DAY, -1, @Today))),
        (N'TX-004', N'43B-555.88', DATEADD(HOUR, -3, @NowLocal)),
        (N'TX-001', N'29B-678.90', DATEADD(HOUR, 20, @Today)),
        (N'TX-003', N'29B-678.90', DATEADD(HOUR, 20, @Today)),
        (N'TX-002', N'51B-999.66', DATEADD(HOUR, 8,  @Today)),
        (N'TX-002', N'49B-222.33', DATEADD(HOUR, 22, @Today)),
        (N'TX-002', N'29B-123.45', DATEADD(HOUR, 6,  DATEADD(DAY, 2, @Today)))
    ) w(DriverCode, LicensePlate, StartTime)
    INNER JOIN #SeedDrivers d ON d.DriverCode = w.DriverCode
    INNER JOIN [Vehicles] v ON v.[LicensePlate] = w.LicensePlate
    INNER JOIN [Routes] r ON r.[Id] = v.[RouteId];

    CREATE TABLE #DriverBusy (
        DriverId  INT PRIMARY KEY,
        BusyUntil DATETIME2(0) NULL
    );

    INSERT INTO #DriverBusy (DriverId, BusyUntil)
    SELECT DriverId, NULL FROM #SeedDrivers;

    CREATE TABLE #SchedOrder (
        OrderNo        INT PRIMARY KEY,
        ScheduleId     INT,
        DepartureTime  DATETIME2(0),
        EstimatedHours DECIMAL(4,2)
    );

    INSERT INTO #SchedOrder (OrderNo, ScheduleId, DepartureTime, EstimatedHours)
    SELECT ROW_NUMBER() OVER (ORDER BY sd.DepartureTime, sd.Seq), sd.ScheduleId, sd.DepartureTime, sd.EstimatedHours
    FROM #SchedData sd;

    CREATE TABLE #Assignments (
        ScheduleId INT,
        DriverId   INT,
        Role       NVARCHAR(20)
    );

    DECLARE @oSchedId INT, @oDep DATETIME2(0), @oArr DATETIME2(0), @oHours DECIMAL(4,2);
    DECLARE @pickDriver INT, @pickIdx INT, @nextRank INT = 1;
    DECLARE @secDriver INT, @secIdx INT;
    DECLARE @r INT, @needSecondary BIT;
    DECLARE @orderNo INT = 1, @orderCount INT = (SELECT COUNT(*) FROM #SchedOrder);

    WHILE @orderNo <= @orderCount
    BEGIN
        SELECT @oSchedId = so.ScheduleId, @oDep = so.DepartureTime, @oHours = so.EstimatedHours,
               @oArr = DATEADD(MINUTE, CAST(so.EstimatedHours * 60 AS INT), so.DepartureTime)
        FROM #SchedOrder so
        WHERE so.OrderNo = @orderNo;

        SET @needSecondary = CASE WHEN @oHours >= 6 OR DATEPART(HOUR, @oDep) >= 20 THEN 1 ELSE 0 END;

        -- 1) Lái chính: tài xế rảnh đầu tiên theo vòng xoay
        SET @pickDriver = NULL;
        SET @pickIdx = NULL;
        SET @r = 0;
        WHILE @r < @drvCount AND @pickDriver IS NULL
        BEGIN
            SELECT TOP (1) @pickDriver = d.DriverId, @pickIdx = d.DIdx
            FROM #SeedDrivers d
            INNER JOIN #DriverBusy b ON b.DriverId = d.DriverId
            WHERE d.DIdx = ((@nextRank - 1 + @r) % @drvCount) + 1
              AND (b.BusyUntil IS NULL OR DATEADD(MINUTE, @TurnaroundMin, b.BusyUntil) <= @oDep)
              AND NOT EXISTS (
                  SELECT 1 FROM #SeededDriverBusy sb
                  WHERE sb.DriverId = d.DriverId
                    AND @oDep < DATEADD(MINUTE, @TurnaroundMin, sb.EndTime)
                    AND sb.StartTime < DATEADD(MINUTE, @TurnaroundMin, @oArr)
              );
            SET @r += 1;
        END;

        IF @pickDriver IS NOT NULL
        BEGIN
            INSERT INTO #Assignments (ScheduleId, DriverId, Role) VALUES (@oSchedId, @pickDriver, N'Primary');
            UPDATE #DriverBusy SET BusyUntil = @oArr WHERE DriverId = @pickDriver;
            SET @nextRank = (@pickIdx % @drvCount) + 1;

            -- 2) Lái phụ: người kế tiếp đang rảnh (lái chính vừa bị đánh dấu bận nên tự loại)
            IF @needSecondary = 1
            BEGIN
                SET @secDriver = NULL;
                SET @secIdx = NULL;
                SET @r = 0;
                WHILE @r < @drvCount AND @secDriver IS NULL
                BEGIN
                    SELECT TOP (1) @secDriver = d.DriverId, @secIdx = d.DIdx
                    FROM #SeedDrivers d
                    INNER JOIN #DriverBusy b ON b.DriverId = d.DriverId
                    WHERE d.DIdx = ((@nextRank - 1 + @r) % @drvCount) + 1
                      AND (b.BusyUntil IS NULL OR DATEADD(MINUTE, @TurnaroundMin, b.BusyUntil) <= @oDep)
                      AND NOT EXISTS (
                          SELECT 1 FROM #SeededDriverBusy sb
                          WHERE sb.DriverId = d.DriverId
                            AND @oDep < DATEADD(MINUTE, @TurnaroundMin, sb.EndTime)
                            AND sb.StartTime < DATEADD(MINUTE, @TurnaroundMin, @oArr)
                      );
                    SET @r += 1;
                END;

                IF @secDriver IS NOT NULL
                BEGIN
                    INSERT INTO #Assignments (ScheduleId, DriverId, Role) VALUES (@oSchedId, @secDriver, N'Secondary');
                    UPDATE #DriverBusy SET BusyUntil = @oArr WHERE DriverId = @secDriver;
                    SET @nextRank = (@secIdx % @drvCount) + 1;
                END;
            END;
        END;

        SET @orderNo += 1;
    END;

    INSERT INTO [DriverAssignments] ([ScheduleId], [DriverId], [Role], [AssignmentStatus], [Notes], [CreatedAt], [CreatedBy])
    SELECT a.ScheduleId, a.DriverId, a.Role, N'Assigned',
           CASE WHEN a.Role = N'Secondary' THEN N'Tăng cường cho tuyến dài/chuyến đêm' ELSE NULL END,
           @NowUtc, N'SeedSQL'
    FROM #Assignments a;

    -- ========================================================================
    -- 11. VÉ XE (Tickets) — ~8.500 vé trải đều quá khứ / hôm nay / 14 ngày tới
    --     Quy tắc chống xung đột:
    --       • Ghế sinh theo công thức ((Seq*7 + k*5) % TotalSeats) + 1 → không trùng ghế
    --         trên cùng chuyến (bước nhảy 5 nguyên tố cùng 22/24/32/34)
    --       • Ghế đúng định dạng sơ đồ từng loại xe: giường nằm 24 chỗ dùng P01..P24;
    --         các loại 22+WC, 32+WC, 34 dùng A01../B01.. (mỗi tầng TotalSeats/2 giường)
    --       • Trạng thái vé khớp mốc giờ chạy thực tế lúc nạp:
    --           Quá khứ  → Paid/Completed, hủy ~9% → Refunded/Cancelled
    --           Hôm nay đã chạy → Paid/Boarded (có UpdatedAt để Check-in thống kê được)
    --           Hôm nay/tương lai chưa chạy → Paid/Booked, một phần Pending/Booked
    -- ========================================================================
    CREATE TABLE #Customers (
        Idx      INT PRIMARY KEY,
        FullName NVARCHAR(100),
        Phone    NVARCHAR(15),
        Email    NVARCHAR(100)
    );

    INSERT INTO #Customers VALUES
        (1,  N'Nguyễn Văn An',    N'0901111222', N'an.nguyen@example.com'),
        (2,  N'Trần Thị Mai',     N'0902222333', N'mai.tran@example.com'),
        (3,  N'Lê Hoàng Long',    N'0903333444', N'long.le@example.com'),
        (4,  N'Phạm Thị Hương',   N'0904444555', N'huong.pham@example.com'),
        (5,  N'Đặng Minh Quân',   N'0905555666', N'quan.dang@example.com'),
        (6,  N'Vũ Hải Đăng',      N'0906666777', N'dang.vu@example.com'),
        (7,  N'Bùi Thu Thảo',     N'0907777888', N'thao.bui@example.com'),
        (8,  N'Ngô Đức Trọng',    N'0908888999', N'trong.ngo@example.com'),
        (9,  N'Hoàng Kim Ngân',   N'0911222333', N'ngan.hoang@example.com'),
        (10, N'Đỗ Quốc Bảo',      N'0912333444', N'bao.do@example.com'),
        (11, N'Trịnh Phương Ly',  N'0913444555', N'ly.trinh@example.com'),
        (12, N'Mai Tiến Dũng',    N'0914555666', N'dung.mai@example.com'),
        (13, N'Dương Ngọc Ánh',   N'0915666777', N'anh.duong@example.com'),
        (14, N'Lý Tuấn Kiệt',     N'0916777888', N'kiet.ly@example.com'),
        (15, N'Phan Văn Hậu',     N'0917888999', N'hau.phan@example.com'),
        (16, N'Tạ Bích Loan',     N'0918999000', N'loan.ta@example.com'),
        (17, N'Vương Đình Huệ',   N'0919111222', N'hue.vuong@example.com'),
        (18, N'Cao Bá Quát',      N'0921222333', N'quat.cao@example.com'),
        (19, N'Hà Thu Trang',     N'0922333444', N'trang.ha@example.com'),
        (20, N'Trương Mỹ Linh',   N'0923444555', N'linh.truong@example.com'),
        (21, N'Nguyễn Thành Đạt', N'0924555666', N'dat.nguyen@example.com'),
        (22, N'Trần Ngọc Hân',    N'0925666777', N'han.tran@example.com'),
        (23, N'Lê Minh Châu',     N'0926777888', N'chau.le@example.com'),
        (24, N'Phạm Gia Huy',     N'0927888999', N'huy.pham@example.com');

    DECLARE @CustomerAccountId INT = (SELECT TOP 1 [Id] FROM [Accounts] WHERE [Username] = N'khachhang');

    CREATE TABLE #TicketsRaw (
        TicketSeq      INT IDENTITY(1,1) PRIMARY KEY,
        ScheduleId     INT,
        RouteId        INT,
        VehicleId      INT,
        DepartureTime  DATETIME2(0),
        SeatNumber     NVARCHAR(10),
        Price          DECIMAL(18,2),
        PaymentStatus  NVARCHAR(30),
        TicketStatus   NVARCHAR(30),
        CustomerName   NVARCHAR(100),
        CustomerPhone  NVARCHAR(15),
        CustomerEmail  NVARCHAR(100),
        AccountId      INT NULL,
        CreatedAtUtc   DATETIME2(0),
        UpdatedAtUtc   DATETIME2(0) NULL,
        UpdatedBy      NVARCHAR(50) NULL
    );

    ;WITH Nums AS (
        SELECT 1 AS k UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4
        UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8
    ),
    Base AS (
        SELECT sd.*,
               n.k,
               CASE WHEN sd.DepartureTime < @Today THEN 5 + (sd.Seq % 4)
                    WHEN sd.DepartureTime < DATEADD(DAY, 1, @Today) THEN 6 + (sd.Seq % 3)
                    ELSE 4 + (sd.Seq % 4) END AS TicketCount,
               ((sd.Seq * 7 + n.k * 5) % sd.TotalSeats) + 1 AS SeatIdx
        FROM #SchedData sd
        CROSS JOIN Nums n
    ),
    Calc AS (
        SELECT b.*,
               CASE WHEN b.VehicleType = N'Giường nằm 24 chỗ'
                      THEN CONCAT(N'P', RIGHT(N'0' + CAST(b.SeatIdx AS NVARCHAR(2)), 2))
                    WHEN b.VehicleType IN (N'Giường nằm 22 chỗ + WC', N'Giường nằm 32 chỗ + WC', N'Giường nằm 34 chỗ')
                      THEN CONCAT(CASE WHEN b.SeatIdx <= (b.TotalSeats / 2) THEN N'A' ELSE N'B' END,
                                  RIGHT(N'0' + CAST(CASE WHEN b.SeatIdx <= (b.TotalSeats / 2) THEN b.SeatIdx ELSE b.SeatIdx - (b.TotalSeats / 2) END AS NVARCHAR(2)), 2))
                    ELSE RIGHT(N'0' + CAST(b.SeatIdx AS NVARCHAR(2)), 2)
               END AS SeatNumber,
               CASE WHEN (b.Seq * 13 + b.k * 7) % 11 = 0 THEN 1 ELSE 0 END AS IsCancelled,
               CASE WHEN (b.Seq + b.k * 3) % 8 = 0 THEN 1 ELSE 0 END AS IsPending,
               2 + ((b.Seq * 3 + b.k * 7) % 70) AS LeadHours
        FROM Base b
        WHERE b.k <= b.TicketCount
    ),
    Decided AS (
        SELECT c.*,
               CASE
                   WHEN c.IsCancelled = 1 THEN N'Cancelled'
                   WHEN c.DepartureTime < @Today THEN N'Completed'
                   WHEN c.DepartureTime <= @NowLocal THEN N'Boarded'
                   ELSE N'Booked'
               END AS FinalTicketStatus,
               CASE
                   WHEN c.IsCancelled = 1 THEN N'Refunded'
                   WHEN c.DepartureTime < @Today OR c.DepartureTime <= @NowLocal THEN N'Paid'
                   WHEN c.IsPending = 1 THEN N'Pending'
                   ELSE N'Paid'
               END AS FinalPaymentStatus,
               CASE WHEN (c.Seq + c.k) % 7 = 0 THEN 1 ELSE 0 END AS IsAccountOwner
        FROM Calc c
    )
    INSERT INTO #TicketsRaw
        (ScheduleId, RouteId, VehicleId, DepartureTime, SeatNumber, Price, PaymentStatus, TicketStatus,
         CustomerName, CustomerPhone, CustomerEmail, AccountId, CreatedAtUtc, UpdatedAtUtc, UpdatedBy)
    SELECT d.ScheduleId, d.RouteId, d.VehicleId, d.DepartureTime, d.SeatNumber, d.BasePrice,
           d.FinalPaymentStatus, d.FinalTicketStatus,
           CASE WHEN d.IsAccountOwner = 1 THEN N'Khách Hàng Mẫu' ELSE cu.FullName END,
           CASE WHEN d.IsAccountOwner = 1 THEN N'0912345678' ELSE cu.Phone END,
           CASE WHEN d.IsAccountOwner = 1 THEN N'khachhang@vantai.com' ELSE cu.Email END,
           CASE WHEN d.IsAccountOwner = 1 THEN @CustomerAccountId ELSE NULL END,
           CASE WHEN DATEADD(HOUR, -d.LeadHours, d.DepartureTime) <= DATEADD(MINUTE, -@OffMin, @NowUtc)
                THEN DATEADD(MINUTE, -@OffMin, DATEADD(HOUR, -d.LeadHours, d.DepartureTime))
                ELSE DATEADD(MINUTE, -((d.Seq * 11 + d.k * 13) % 2880), @NowUtc) END,
           CASE WHEN d.FinalTicketStatus = N'Boarded'
                THEN DATEADD(MINUTE, -@OffMin, DATEADD(MINUTE, -(15 + (d.k * 3) % 20), d.DepartureTime))
                ELSE NULL END,
           CASE WHEN d.FinalTicketStatus = N'Boarded' THEN N'nhanvien' ELSE NULL END
    FROM Decided d
    INNER JOIN #Customers cu ON cu.Idx = ((d.Seq * 5 + d.k * 3) % 24) + 1;

    INSERT INTO [Tickets]
        ([TicketCode], [CustomerName], [CustomerPhone], [CustomerEmail], [SeatNumber], [Price], [DepartureTime],
         [PaymentStatus], [TicketStatus], [CreatedAt], [CreatedBy], [RouteId], [VehicleId], [AccountId],
         [IsDeleted], [UpdatedAt], [UpdatedBy])
    SELECT CONCAT(N'VE', RIGHT(N'0000000' + CAST(TicketSeq AS NVARCHAR(10)), 7)),
           CustomerName, CustomerPhone, CustomerEmail, SeatNumber, Price, DepartureTime,
           PaymentStatus, TicketStatus, CreatedAtUtc, N'SeedSQL', RouteId, VehicleId, AccountId,
           0, UpdatedAtUtc, UpdatedBy
    FROM #TicketsRaw;

    -- ========================================================================
    -- 12. GIAO DỊCH THANH TOÁN (PaymentTransactions) — 1 giao dịch/vé đã thanh toán/hoàn tiền
    -- ========================================================================
    INSERT INTO [PaymentTransactions]
        ([TransactionCode], [OrderCode], [Gateway], [PaymentMethod], [Amount], [Status],
         [OrderInfo], [ResponseCode], [TransactionDate], [RawCallbackData], [TicketId],
         [CreatedAt], [CreatedBy])
    SELECT CONCAT(N'TXN-', t.TicketCode),
           CONCAT(N'ORD-', t.TicketCode),
           g.Gateway,
           pm.PaymentMethod,
           t.Price,
           CASE WHEN t.PaymentStatus = N'Refunded' THEN N'Refunded' ELSE N'Paid' END,
           CONCAT(N'Thanh toán vé ', t.TicketCode, N' - ', r.RouteName),
           N'00',
           DATEADD(MINUTE, @OffMin, t.CreatedAt),
           NULL,
           t.[Id],
           t.CreatedAt,
           CASE WHEN g.Gateway = N'Cash' THEN N'nhanvien' ELSE N'System_Gateway' END
    FROM [Tickets] t
    INNER JOIN [Routes] r ON r.[Id] = t.RouteId
    CROSS APPLY (SELECT CASE t.[Id] % 3 WHEN 0 THEN N'VNPay' WHEN 1 THEN N'MoMo' ELSE N'Cash' END AS Gateway) g
    CROSS APPLY (SELECT CASE g.Gateway WHEN N'VNPay' THEN N'VNPay QR' WHEN N'MoMo' THEN N'Ví MoMo' ELSE N'Tiền mặt tại quầy' END AS PaymentMethod) pm
    WHERE t.PaymentStatus IN (N'Paid', N'Refunded');

    -- ========================================================================
    -- 13. LỊCH SỬ GỬI THÔNG BÁO (NotificationHistories) — Email/SMS cho ~50% vé
    -- ========================================================================
    INSERT INTO [NotificationHistories]
        ([Channel], [Recipient], [Subject], [ContentSummary], [Status], [ErrorMessage], [Provider], [SentAt])
    SELECT ch.Channel,
           rc.Recipient,
           CONCAT(N'Xác nhận đặt vé ', t.TicketCode),
           CONCAT(N'Vé ', t.TicketCode, N' - ', r.RouteName, N' - Khởi hành ', FORMAT(t.DepartureTime, 'dd/MM/yyyy HH:mm'), N' - Ghế ', t.SeatNumber),
           CASE WHEN t.[Id] % 41 = 0 THEN N'Failed' ELSE N'Success' END,
           CASE WHEN t.[Id] % 41 = 0 THEN N'Hết thời gian chờ kết nối máy chủ gửi tin' ELSE NULL END,
           CASE WHEN ch.Channel = N'Email' THEN N'SMTP' ELSE N'SMS Simulator' END,
           LEAST(DATEADD(MINUTE, 1 + (t.[Id] % 4), t.CreatedAt), @NowUtc)
    FROM [Tickets] t
    INNER JOIN [Routes] r ON r.[Id] = t.RouteId
    CROSS APPLY (SELECT CASE WHEN t.CustomerEmail IS NOT NULL AND (t.[Id] % 3) <> 0 THEN N'Email' ELSE N'SMS' END AS Channel) ch
    CROSS APPLY (SELECT CASE WHEN ch.Channel = N'Email' THEN t.CustomerEmail ELSE t.CustomerPhone END AS Recipient) rc
    WHERE t.[Id] % 2 = 1;

    -- ========================================================================
    -- 14. NHẬT KÝ HOẠT ĐỘNG MẪU (AuditLogs) — 180 bản ghi trong 60 ngày gần nhất
    -- ========================================================================
    ;WITH N AS (
        SELECT TOP (180) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
        FROM sys.all_objects
    )
    INSERT INTO [AuditLogs]
        ([UserId], [Username], [Role], [Action], [EntityName], [RecordId], [OldValues], [NewValues],
         [IpAddress], [Timestamp], [Details])
    SELECT a.[Id],
           CASE x.Acc WHEN 0 THEN N'quanly' WHEN 1 THEN N'nhanvien' ELSE N'khachhang' END,
           CASE x.Acc WHEN 0 THEN N'Quản lý' WHEN 1 THEN N'Nhân viên bán vé' ELSE N'Khách hàng' END,
           CHOOSE(1 + (n.n % 6), N'Thêm mới', N'Cập nhật', N'Xóa', N'Thanh toán', N'Check-in', N'Đăng nhập'),
           CHOOSE(1 + (n.n % 6), N'Vé xe', N'Lịch trình', N'Tuyến xe', N'Phương tiện', N'Khuyến mãi', N'Tài khoản'),
           CAST(1000 + n.n * 7 AS NVARCHAR(50)),
           NULL,
           CONCAT(N'Bản ghi mẫu #', 1000 + n.n * 7, N' (dữ liệu SeedSQL)'),
           CONCAT(N'192.168.1.', 10 + (n.n % 40)),
           DATEADD(MINUTE, -((n.n * 97) % (60 * 1440)), @NowUtc),
           N'Ghi nhận hoạt động mẫu phục vụ báo cáo nhật ký hệ thống'
    FROM N n
    CROSS APPLY (SELECT n.n % 3 AS Acc) x
    LEFT JOIN [Accounts] a ON a.Username = CASE x.Acc WHEN 0 THEN N'quanly' WHEN 1 THEN N'nhanvien' ELSE N'khachhang' END;

    -- ========================================================================
    -- 15. KIỂM TRA TOÀN VẸN DỮ LIỆU — vi phạm bất kỳ điều kiện nào sẽ rollback toàn bộ
    -- ========================================================================
    IF EXISTS (
        SELECT 1 FROM [Tickets] t
        WHERE t.[IsDeleted] = 0 AND t.[TicketStatus] <> N'Cancelled'
        GROUP BY t.[VehicleId], CAST(t.[DepartureTime] AS DATE), DATEPART(HOUR, t.[DepartureTime]), UPPER(LTRIM(RTRIM(t.[SeatNumber])))
        HAVING COUNT(*) > 1)
        THROW 51000, N'Xung đột: trùng số ghế trên cùng xe/chuyến (vé chưa hủy).', 1;

    IF EXISTS (
        SELECT 1 FROM [Schedules] s
        WHERE s.[IsDeleted] = 0
        GROUP BY s.[VehicleId], s.[DepartureTime]
        HAVING COUNT(*) > 1)
        THROW 51000, N'Xung đột: một xe có 2 lịch trình trùng giờ khởi hành.', 1;

    IF EXISTS (
        SELECT 1 FROM [Schedules] a
        INNER JOIN [Routes] ra ON ra.[Id] = a.[RouteId]
        INNER JOIN [Schedules] b ON b.[VehicleId] = a.[VehicleId] AND b.[Id] <> a.[Id]
        WHERE a.[IsDeleted] = 0 AND b.[IsDeleted] = 0
          AND b.[DepartureTime] > a.[DepartureTime]
          AND b.[DepartureTime] < DATEADD(MINUTE, @TurnaroundMin, DATEADD(MINUTE, CAST(ra.[EstimatedHours] * 60 AS INT), a.[DepartureTime])))
        THROW 51000, N'Xung đột: một xe có 2 lịch trình chồng giờ (kể cả thời gian quay đầu).', 1;

    IF EXISTS (
        SELECT 1 FROM [Schedules] s
        WHERE s.[IsDeleted] = 0 AND s.[CreatedBy] = N'SeedSQL'
          AND NOT EXISTS (SELECT 1 FROM [DriverAssignments] da WHERE da.[ScheduleId] = s.[Id] AND da.[Role] = N'Primary'))
        THROW 51000, N'Lỗi: có lịch trình seed chưa được phân công lái chính.', 1;

    IF EXISTS (
        SELECT 1 FROM [DriverAssignments] a1
        INNER JOIN [Schedules] s1 ON s1.[Id] = a1.[ScheduleId] AND s1.[IsDeleted] = 0 AND a1.[AssignmentStatus] <> N'Cancelled'
        INNER JOIN [Routes] r1 ON r1.[Id] = s1.[RouteId]
        INNER JOIN [DriverAssignments] a2 ON a2.[DriverId] = a1.[DriverId] AND a2.[Id] <> a1.[Id] AND a2.[AssignmentStatus] <> N'Cancelled'
        INNER JOIN [Schedules] s2 ON s2.[Id] = a2.[ScheduleId] AND s2.[IsDeleted] = 0
        WHERE s2.[DepartureTime] > s1.[DepartureTime]
          AND s2.[DepartureTime] < DATEADD(MINUTE, @TurnaroundMin, DATEADD(MINUTE, CAST(r1.[EstimatedHours] * 60 AS INT), s1.[DepartureTime])))
        THROW 51000, N'Xung đột: một tài xế bị phân công 2 chuyến chồng giờ (kể cả thời gian nghỉ).', 1;

    IF EXISTS (SELECT 1 FROM [Schedules] WHERE [CreatedBy] = N'System')
        THROW 51000, N'Lỗi: lịch trình seed đang dùng CreatedBy = System (sẽ bị DatabaseSeeder xóa khi mở app).', 1;

    IF EXISTS (
        SELECT 1 FROM [Tickets]
        WHERE [PaymentStatus] NOT IN (N'Pending', N'Paid', N'Refunded')
           OR [TicketStatus] NOT IN (N'Booked', N'Boarded', N'Completed', N'Cancelled'))
        THROW 51000, N'Lỗi: vé có trạng thái thanh toán/trạng thái vé ngoài bộ giá trị hợp lệ.', 1;

    IF EXISTS (
        SELECT 1 FROM [Tickets]
        WHERE [TicketStatus] = N'Cancelled' AND [PaymentStatus] <> N'Refunded'
           OR [TicketStatus] = N'Boarded' AND ([PaymentStatus] <> N'Paid' OR CAST([DepartureTime] AS DATE) <> CAST(@Today AS DATE)))
        THROW 51000, N'Lỗi: trạng thái vé không nhất quán (Cancelled/Boarded).', 1;

    IF EXISTS (
        SELECT 1 FROM [Schedules]
        WHERE [Status] NOT IN (N'Scheduled', N'InProgress', N'Completed', N'Cancelled', N'Delayed'))
        THROW 51000, N'Lỗi: lịch trình có trạng thái ngoài bộ giá trị hợp lệ.', 1;

    IF EXISTS (
        SELECT 1 FROM [Promotions]
        WHERE [DiscountType] NOT IN (N'Giảm giá %', N'Giảm giá tiền')
           OR [Status] NOT IN (N'Đang áp dụng', N'Đã kết thúc'))
        THROW 51000, N'Lỗi: khuyến mãi dùng loại giảm giá/trạng thái không đúng chuẩn.', 1;

    IF EXISTS (
        SELECT 1 FROM [Vehicles] v
        WHERE v.[IsDeleted] = 0
          AND NOT EXISTS (
              SELECT 1 FROM (VALUES
                  (N'Giường nằm 22 chỗ + WC', 22), (N'Giường nằm 24 chỗ', 24),
                  (N'Giường nằm 32 chỗ + WC', 32), (N'Giường nằm 34 chỗ', 34)
              ) c(VehicleType, TotalSeats)
              WHERE c.VehicleType = v.[VehicleType] AND c.TotalSeats = v.[TotalSeats]))
        THROW 51000, N'Lỗi: phương tiện có loại xe/số chỗ không khớp VehicleTypeCatalog.', 1;

    IF EXISTS (
        SELECT 1 FROM [Routes] r
        WHERE r.[IsDeleted] = 0 AND r.[Status] = N'Active'
          AND NOT EXISTS (SELECT 1 FROM [Vehicles] v WHERE v.[RouteId] = r.[Id] AND v.[IsDeleted] = 0))
        THROW 51000, N'Lỗi: có tuyến đang hoạt động nhưng chưa gán phương tiện.', 1;

    IF EXISTS (
        SELECT 1 FROM [Tickets] t
        INNER JOIN [Vehicles] v ON v.[Id] = t.[VehicleId]
        WHERE v.[RouteId] IS NULL OR v.[RouteId] <> t.[RouteId])
        THROW 51000, N'Xung đột: vé ghi tuyến khác tuyến phụ trách của xe.', 1;

    IF EXISTS (
        SELECT 1 FROM [Schedules] s
        INNER JOIN [Vehicles] v ON v.[Id] = s.[VehicleId]
        WHERE v.[RouteId] IS NULL OR v.[RouteId] <> s.[RouteId])
        THROW 51000, N'Xung đột: lịch trình ghi tuyến khác tuyến phụ trách của xe.', 1;

    IF EXISTS (
        SELECT 1 FROM [Tickets] t
        INNER JOIN [Vehicles] v ON v.[Id] = t.[VehicleId]
        WHERE NOT (
            (v.[VehicleType] = N'Giường nằm 24 chỗ'
                AND t.SeatNumber LIKE N'P[0-9][0-9]'
                AND TRY_CAST(SUBSTRING(t.SeatNumber, 2, 2) AS INT) BETWEEN 1 AND 24)
            OR (v.[VehicleType] IN (N'Giường nằm 22 chỗ + WC', N'Giường nằm 32 chỗ + WC', N'Giường nằm 34 chỗ')
                AND LEFT(t.SeatNumber, 1) IN (N'A', N'B')
                AND TRY_CAST(SUBSTRING(t.SeatNumber, 2, 2) AS INT) BETWEEN 1 AND (v.TotalSeats / 2))
        ))
        THROW 51000, N'Lỗi: vé có số ghế không hợp lệ với sơ đồ ghế của loại xe.', 1;

    IF (SELECT COUNT(*) FROM [Tickets]) < 1000
        THROW 51000, N'Lỗi: số vé seed quá ít (yêu cầu >= 1000).', 1;

    IF EXISTS (
        SELECT 1 FROM [Routes] r
        WHERE r.[IsDeleted] = 0 AND r.[Status] = N'Active'
          AND NOT EXISTS (
              SELECT 1 FROM [Schedules] s
              WHERE s.[RouteId] = r.[Id] AND s.[IsDeleted] = 0 AND s.[Status] = N'Scheduled'
                AND s.[DepartureTime] >= @NowLocal
                AND s.[DepartureTime] < DATEADD(DAY, 8, @Today)))
        THROW 51000, N'Lỗi: có tuyến đang hoạt động nhưng không có chuyến Scheduled trong 7 ngày tới.', 1;

    -- Chỉ bắt buộc có vé đã check-in hôm nay khi đã có chuyến hôm nay khởi hành
    -- (chạy script lúc 00:00–05:59 thì chưa chuyến nào chạy nên không thể có vé Boarded)
    IF EXISTS (
            SELECT 1 FROM [Schedules] s
            WHERE s.[IsDeleted] = 0 AND s.[DepartureTime] >= @Today AND s.[DepartureTime] <= @NowLocal)
       AND NOT EXISTS (SELECT 1 FROM [Tickets] WHERE [TicketStatus] = N'Boarded' AND [PaymentStatus] = N'Paid')
        THROW 51000, N'Lỗi: không có vé đã check-in hôm nay để thống kê/kiểm thử FrmPassengerCheckIn.', 1;

    COMMIT TRANSACTION;

    -- ========================================================================
    -- 16. TỔNG KẾT SAU KHI NẠP
    -- ========================================================================
    SELECT N'Stations' AS [Table], COUNT(*) AS [Rows] FROM [Stations]
    UNION ALL SELECT N'Routes', COUNT(*) FROM [Routes]
    UNION ALL SELECT N'RouteStations', COUNT(*) FROM [RouteStations]
    UNION ALL SELECT N'Vehicles', COUNT(*) FROM [Vehicles]
    UNION ALL SELECT N'Drivers', COUNT(*) FROM [Drivers]
    UNION ALL SELECT N'Promotions', COUNT(*) FROM [Promotions]
    UNION ALL SELECT N'Schedules', COUNT(*) FROM [Schedules]
    UNION ALL SELECT N'DriverAssignments', COUNT(*) FROM [DriverAssignments]
    UNION ALL SELECT N'Tickets', COUNT(*) FROM [Tickets]
    UNION ALL SELECT N'PaymentTransactions', COUNT(*) FROM [PaymentTransactions]
    UNION ALL SELECT N'NotificationHistories', COUNT(*) FROM [NotificationHistories]
    UNION ALL SELECT N'AuditLogs', COUNT(*) FROM [AuditLogs];

    SELECT t.[TicketStatus], t.[PaymentStatus], COUNT(*) AS [Rows]
    FROM [Tickets] t
    GROUP BY t.[TicketStatus], t.[PaymentStatus]
    ORDER BY t.[TicketStatus], t.[PaymentStatus];

    SELECT s.[Status], COUNT(*) AS [Schedules]
    FROM [Schedules] s
    GROUP BY s.[Status]
    ORDER BY s.[Status];

    PRINT N'Nạp dữ liệu lớn QuanLyVanTai_Data.sql hoàn tất: dữ liệu cũ đã reset sạch, không phát hiện xung đột.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    DECLARE @ErrMsg NVARCHAR(2048) = ERROR_MESSAGE();
    DECLARE @ErrLine INT = ERROR_LINE();
    RAISERROR(N'[QuanLyVanTai_Data.sql] THẤT BẠI (đã rollback toàn bộ, dữ liệu cũ được giữ nguyên): %s (dòng %d)', 16, 1, @ErrMsg, @ErrLine);
END CATCH;
GO
