/* ============================================================================
   Database/QuanLyVanTai_Data.sql
   Kịch bản nạp dữ liệu mẫu chuẩn (Idempotent — an toàn khi chạy lặp nhiều lần)
   Thứ tự chạy:
     1. Database/QuanLyVanTaiDb.sql      (khởi tạo lược đồ bảng + __EFMigrationsHistory)
     2. Database/QuanLyVanTai_Data.sql   (nạp tài khoản mẫu, phân quyền, trạm GPS, tuyến,
                                          phương tiện, tài xế, lịch trình, khuyến mãi, vé mẫu)
   Tài khoản mặc định (PBKDF2 HMAC-SHA256, 100.000 vòng lặp):
     • quanly    / quanly123     (Quản lý — toàn quyền hệ thống; thay thế tài khoản admin cũ)
     • nhanvien  / nhanvien123   (Nhân viên bán vé)
     • khachhang / khachhang123  (Khách hàng)
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- ============================================================================
-- 1. TÀI KHOẢN MẪU (Accounts) — 3 vai trò chuẩn sau khi gộp Quản trị viên -> Quản lý
-- ============================================================================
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

-- ============================================================================
-- 2. MA TRẬN PHÂN QUYỀN (RolePermissions) — đảm bảo đủ quyền cho Quản lý & Nhân viên
-- ============================================================================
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

-- ============================================================================
-- 3. TRẠM DỪNG / BẾN XE KÈM TỌA ĐỘ GPS (Stations)
-- ============================================================================
DECLARE @Stations TABLE (
    [StationCode] NVARCHAR(20),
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
    (N'BX-VUNGTAU',   N'Bến xe TP. Vũng Tàu',              N'192 Nam Kỳ Khởi Nghĩa, Thắng Tam',  N'Bà Rịa - Vũng Tàu',  10.355600, 107.084300);

INSERT INTO [Stations]
    ([StationCode], [StationName], [Address], [City], [Status], [Latitude], [Longitude], [IsDeleted], [CreatedAt], [CreatedBy])
SELECT s.[StationCode], s.[StationName], s.[Address], s.[City], N'Active', s.[Latitude], s.[Longitude], 0, GETDATE(), N'System'
FROM @Stations s
WHERE NOT EXISTS (
    SELECT 1 FROM [Stations] existing WHERE existing.[StationCode] = s.[StationCode]
);

UPDATE st
SET st.[Latitude] = src.[Latitude],
    st.[Longitude] = src.[Longitude]
FROM [Stations] st
INNER JOIN @Stations src ON st.[StationCode] = src.[StationCode]
WHERE st.[Latitude] IS NULL OR st.[Longitude] IS NULL;

-- ============================================================================
-- 4. TUYẾN XE LIÊN TỈNH (Routes) & LIÊN KẾT TRẠM DỪNG (RouteStations)
-- ============================================================================
DECLARE @Routes TABLE (
    [RouteCode]      NVARCHAR(20),
    [RouteName]      NVARCHAR(150),
    [DistanceKm]     DECIMAL(8,2),
    [EstimatedHours] DECIMAL(4,2),
    [BasePrice]      DECIMAL(18,2)
);

INSERT INTO @Routes VALUES
    (N'HN-DN-01', N'Hà Nội - Đà Nẵng (Cao tốc Bắc Nam)',      760.00, 14.50, 380000.00),
    (N'HN-SG-01', N'Hà Nội - TP. Hồ Chí Minh (Xuyên Việt)',  1720.00, 32.00, 750000.00),
    (N'SG-DL-01', N'TP. Hồ Chí Minh - Đà Lạt',                305.00,  6.50, 280000.00),
    (N'HN-HP-01', N'Hà Nội - Hải Phòng (Cao tốc 5B)',         120.00,  1.80, 120000.00),
    (N'SG-VT-01', N'TP. Hồ Chí Minh - Vũng Tàu',               95.00,  2.00, 150000.00);

INSERT INTO [Routes]
    ([RouteCode], [RouteName], [DistanceKm], [EstimatedHours], [BasePrice], [Status], [IsDeleted], [CreatedAt], [CreatedBy])
SELECT r.[RouteCode], r.[RouteName], r.[DistanceKm], r.[EstimatedHours], r.[BasePrice], N'Active', 0, GETDATE(), N'System'
FROM @Routes r
WHERE NOT EXISTS (
    SELECT 1 FROM [Routes] existing WHERE existing.[RouteCode] = r.[RouteCode]
);

DECLARE @RouteStationPairs TABLE (
    [RouteCode]   NVARCHAR(20),
    [StationCode] NVARCHAR(20)
);

INSERT INTO @RouteStationPairs VALUES
    (N'HN-DN-01', N'BX-MYDINH'),   (N'HN-DN-01', N'BX-GIAPBAT'), (N'HN-DN-01', N'BX-VINH'),     (N'HN-DN-01', N'BX-HUE'),     (N'HN-DN-01', N'BX-DANANG'),
    (N'HN-SG-01', N'BX-MYDINH'),   (N'HN-SG-01', N'BX-GIAPBAT'), (N'HN-SG-01', N'BX-VINH'),     (N'HN-SG-01', N'BX-DANANG'),  (N'HN-SG-01', N'BX-NHATRANG'), (N'HN-SG-01', N'BX-MIENDONG'),
    (N'SG-DL-01', N'BX-MIENDONG'), (N'SG-DL-01', N'BX-DAUGIAY'), (N'SG-DL-01', N'BX-DALAT'),
    (N'HN-HP-01', N'BX-MYDINH'),   (N'HN-HP-01', N'BX-GIAPBAT'), (N'HN-HP-01', N'BX-HAIHAI'),   (N'HN-HP-01', N'BX-NIEMNGHIA'),
    (N'SG-VT-01', N'BX-MIENDONG'), (N'SG-VT-01', N'BX-DAUGIAY'), (N'SG-VT-01', N'BX-VUNGTAU');

INSERT INTO [RouteStations] ([RoutesId], [StationsId])
SELECT r.[Id], s.[Id]
FROM @RouteStationPairs pair
INNER JOIN [Routes] r   ON r.[RouteCode]   = pair.[RouteCode]
INNER JOIN [Stations] s ON s.[StationCode] = pair.[StationCode]
WHERE NOT EXISTS (
    SELECT 1 FROM [RouteStations] rs
    WHERE rs.[RoutesId] = r.[Id] AND rs.[StationsId] = s.[Id]
);

-- ============================================================================
-- 5. PHƯƠNG TIỆN VẬN TẢI (Vehicles)
-- ============================================================================
DECLARE @Vehicles TABLE (
    [LicensePlate] NVARCHAR(20),
    [VehicleType]  NVARCHAR(50),
    [Manufacturer] NVARCHAR(50),
    [TotalSeats]   INT,
    [RouteCode]    NVARCHAR(20)
);

INSERT INTO @Vehicles VALUES
    (N'29B-123.45', N'Giường nằm 36 chỗ',      N'Thaco Mobihome', 36, N'HN-HP-01'),
    (N'29B-678.90', N'Limousine VIP 22 phòng', N'Hyundai Universe',22, N'HN-SG-01'),
    (N'43B-555.88', N'Giường nằm 40 chỗ',      N'Thaco Mobihome', 40, N'HN-DN-01'),
    (N'51B-999.66', N'Limousine VIP 24 phòng', N'Ford Transit',   24, N'SG-VT-01'),
    (N'49B-222.33', N'Giường nằm 34 chỗ',      N'Hyundai Tracomeco',34,N'SG-DL-01');

INSERT INTO [Vehicles]
    ([LicensePlate], [VehicleType], [Manufacturer], [TotalSeats], [Status], [RouteId], [IsDeleted], [CreatedAt], [CreatedBy])
SELECT v.[LicensePlate], v.[VehicleType], v.[Manufacturer], v.[TotalSeats], N'Ready', r.[Id], 0, GETDATE(), N'System'
FROM @Vehicles v
LEFT JOIN [Routes] r ON r.[RouteCode] = v.[RouteCode]
WHERE NOT EXISTS (
    SELECT 1 FROM [Vehicles] existing WHERE existing.[LicensePlate] = v.[LicensePlate]
);

-- ============================================================================
-- 6. ĐỘI NGŨ TÀI XẾ (Drivers)
-- ============================================================================
DECLARE @Drivers TABLE (
    [DriverCode]        NVARCHAR(20),
    [FullName]          NVARCHAR(100),
    [PhoneNumber]       NVARCHAR(15),
    [LicenseNumber]     NVARCHAR(20),
    [LicenseClass]      NVARCHAR(5),
    [LicenseExpiryDate] DATETIME2,
    [Status]            NVARCHAR(20)
);

INSERT INTO @Drivers VALUES
    (N'TX-001', N'Nguyễn Văn Hùng', N'0901234567', N'012345678901', N'E', '2030-12-31', N'Active'),
    (N'TX-002', N'Trần Minh Tâm',   N'0912345678', N'012345678902', N'D', '2029-06-30', N'Active'),
    (N'TX-003', N'Lê Quang Dũng',   N'0923456789', N'012345678903', N'D', '2028-03-15', N'Active'),
    (N'TX-004', N'Phạm Văn Sơn',    N'0934567890', N'012345678904', N'E', '2031-09-20', N'Active'),
    (N'TX-005', N'Hoàng Đức Long',  N'0945678901', N'012345678905', N'C', '2027-11-01', N'OnLeave');

INSERT INTO [Drivers]
    ([DriverCode], [FullName], [PhoneNumber], [LicenseNumber], [LicenseClass], [LicenseExpiryDate], [Status], [IsDeleted], [CreatedAt], [CreatedBy])
SELECT d.[DriverCode], d.[FullName], d.[PhoneNumber], d.[LicenseNumber], d.[LicenseClass], d.[LicenseExpiryDate], d.[Status], 0, GETDATE(), N'System'
FROM @Drivers d
WHERE NOT EXISTS (
    SELECT 1 FROM [Drivers] existing
    WHERE existing.[DriverCode] = d.[DriverCode] OR existing.[LicenseNumber] = d.[LicenseNumber]
);

-- ============================================================================
-- 7. LỊCH TRÌNH CHUYẾN XE (Schedules) & PHÂN CÔNG TÀI XẾ (DriverAssignments)
-- ============================================================================
DECLARE @Today DATETIME2 = CAST(CAST(GETDATE() AS DATE) AS DATETIME2);

DECLARE @Schedules TABLE (
    [ScheduleCode]         NVARCHAR(30),
    [RouteCode]            NVARCHAR(20),
    [LicensePlate]         NVARCHAR(20),
    [DepartureTime]        DATETIME2,
    [EstimatedArrivalTime] DATETIME2,
    [ActualArrivalTime]    DATETIME2 NULL,
    [Status]               NVARCHAR(20),
    [Notes]                NVARCHAR(500)
);

INSERT INTO @Schedules VALUES
    (N'SCH-SEED-001', N'HN-HP-01', N'29B-123.45', DATEADD(HOUR,  7, DATEADD(DAY, -1, @Today)), DATEADD(MINUTE, 528, DATEADD(DAY, -1, @Today)), DATEADD(MINUTE, 540, DATEADD(DAY, -1, @Today)), N'Completed',  N'Chuyến hoàn thành đúng giờ'),
    (N'SCH-SEED-002', N'SG-VT-01', N'51B-999.66', DATEADD(HOUR, 13, DATEADD(DAY, -1, @Today)), DATEADD(HOUR,   15,  DATEADD(DAY, -1, @Today)), DATEADD(MINUTE, 910, DATEADD(DAY, -1, @Today)), N'Completed',  N'Chuyến hoàn thành'),
    (N'SCH-SEED-003', N'HN-DN-01', N'43B-555.88', DATEADD(HOUR, 14, @Today),                   DATEADD(MINUTE, 1710,@Today),                   NULL,                                           N'Scheduled',  N'Chuyến chiều đi Đà Nẵng'),
    (N'SCH-SEED-004', N'HN-SG-01', N'29B-678.90', DATEADD(HOUR, 20, @Today),                   DATEADD(HOUR,   52,  @Today),                   NULL,                                           N'Scheduled',  N'Chuyến xuyên Việt tối nay'),
    (N'SCH-SEED-005', N'SG-DL-01', N'49B-222.33', DATEADD(HOUR, 22, @Today),                   DATEADD(MINUTE, 1710,@Today),                   NULL,                                           N'Scheduled',  N'Chuyến đêm đi Đà Lạt'),
    (N'SCH-SEED-006', N'HN-HP-01', N'29B-123.45', DATEADD(HOUR,  8, DATEADD(DAY,  1, @Today)), DATEADD(MINUTE, 588, DATEADD(DAY,  1, @Today)), NULL,                                           N'Scheduled',  N'Chuyến sáng ngày mai đi Hải Phòng');

INSERT INTO [Schedules]
    ([ScheduleCode], [RouteId], [VehicleId], [DepartureTime], [EstimatedArrivalTime], [ActualArrivalTime], [Status], [Notes], [IsDeleted], [CreatedAt], [CreatedBy])
SELECT s.[ScheduleCode], r.[Id], v.[Id], s.[DepartureTime], s.[EstimatedArrivalTime], s.[ActualArrivalTime], s.[Status], s.[Notes], 0, GETDATE(), N'SeedSql'
FROM @Schedules s
INNER JOIN [Routes] r   ON r.[RouteCode]    = s.[RouteCode]
INNER JOIN [Vehicles] v ON v.[LicensePlate] = s.[LicensePlate]
WHERE NOT EXISTS (
    SELECT 1 FROM [Schedules] existing WHERE existing.[ScheduleCode] = s.[ScheduleCode]
);

DECLARE @Assignments TABLE (
    [ScheduleCode] NVARCHAR(30),
    [DriverCode]   NVARCHAR(20),
    [Role]         NVARCHAR(20)
);

INSERT INTO @Assignments VALUES
    (N'SCH-SEED-001', N'TX-001', N'Primary'),
    (N'SCH-SEED-001', N'TX-002', N'Secondary'),
    (N'SCH-SEED-002', N'TX-003', N'Primary'),
    (N'SCH-SEED-003', N'TX-004', N'Primary'),
    (N'SCH-SEED-004', N'TX-001', N'Primary'),
    (N'SCH-SEED-004', N'TX-003', N'Secondary'),
    (N'SCH-SEED-005', N'TX-002', N'Primary'),
    (N'SCH-SEED-006', N'TX-004', N'Primary');

INSERT INTO [DriverAssignments]
    ([ScheduleId], [DriverId], [Role], [AssignmentStatus], [CreatedAt], [CreatedBy])
SELECT sch.[Id], drv.[Id], a.[Role], N'Assigned', GETDATE(), N'SeedSql'
FROM @Assignments a
INNER JOIN [Schedules] sch ON sch.[ScheduleCode] = a.[ScheduleCode]
INNER JOIN [Drivers] drv   ON drv.[DriverCode]   = a.[DriverCode]
WHERE NOT EXISTS (
    SELECT 1 FROM [DriverAssignments] existing
    WHERE existing.[ScheduleId] = sch.[Id]
      AND existing.[DriverId]   = drv.[Id]
      AND existing.[Role]       = a.[Role]
);

-- ============================================================================
-- 8. CHƯƠNG TRÌNH KHUYẾN MÃI MẪU (Promotions)
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM [Promotions] WHERE [Code] = N'GIAM10PT')
BEGIN
    INSERT INTO [Promotions]
        ([Code], [Name], [DiscountType], [DiscountValue], [MinSubTotal], [MaxDiscount],
         [StartDate], [EndDate], [Status], [IsDeleted], [CreatedAt], [CreatedBy])
    VALUES
        (N'GIAM10PT', N'Ưu đãi đặt vé trực tuyến 10%', N'Phần trăm (%)', N'10', 200000.00, 100000.00,
         DATEADD(DAY, -30, @Today), DATEADD(DAY, 90, @Today), N'Đang áp dụng', 0, GETDATE(), N'System');
END;

IF NOT EXISTS (SELECT 1 FROM [Promotions] WHERE [Code] = N'GIAM50K')
BEGIN
    INSERT INTO [Promotions]
        ([Code], [Name], [DiscountType], [DiscountValue], [MinSubTotal], [MaxDiscount],
         [StartDate], [EndDate], [Status], [IsDeleted], [CreatedAt], [CreatedBy])
    VALUES
        (N'GIAM50K', N'Giảm ngay 50.000đ tuyến đường dài', N'Số tiền cố định (VNĐ)', N'50000', 500000.00, 50000.00,
         DATEADD(DAY, -15, @Today), DATEADD(DAY, 60, @Today), N'Đang áp dụng', 0, GETDATE(), N'System');
END;

-- ============================================================================
-- 9. VÉ XE MẪU & GIAO DỊCH THANH TOÁN (Tickets & PaymentTransactions)
-- ============================================================================
DECLARE @CustomerAccountId INT = (SELECT TOP 1 [Id] FROM [Accounts] WHERE [Username] = N'khachhang');

DECLARE @Tickets TABLE (
    [TicketCode]    NVARCHAR(30),
    [CustomerName]  NVARCHAR(100),
    [CustomerPhone] NVARCHAR(15),
    [CustomerEmail] NVARCHAR(100),
    [SeatNumber]    NVARCHAR(10),
    [Price]         DECIMAL(18,2),
    [DepartureTime] DATETIME2,
    [PaymentStatus] NVARCHAR(30),
    [TicketStatus]  NVARCHAR(30),
    [RouteCode]     NVARCHAR(20),
    [LicensePlate]  NVARCHAR(20),
    [CreatedOffset] INT
);

INSERT INTO @Tickets VALUES
    (N'VE-SEED-001', N'Khách Hàng Mẫu',  N'0912345678', N'khachhang@vantai.com', N'A01', 380000.00, DATEADD(HOUR, 14, @Today),                   N'Paid', N'Confirmed', N'HN-DN-01', N'43B-555.88', -2),
    (N'VE-SEED-002', N'Lê Thị Mai Anh',  N'0987654321', N'maianh@example.com',   N'A02', 380000.00, DATEADD(HOUR, 14, @Today),                   N'Paid', N'Confirmed', N'HN-DN-01', N'43B-555.88', -2),
    (N'VE-SEED-003', N'Phạm Quốc Bảo',   N'0933112233', N'quocbao@example.com',  N'B01', 750000.00, DATEADD(HOUR, 20, @Today),                   N'Paid', N'Confirmed', N'HN-SG-01', N'29B-678.90', -1),
    (N'VE-SEED-004', N'Đỗ Hoàng Nam',    N'0977889900', N'hoangnam@example.com', N'A05', 280000.00, DATEADD(HOUR, 22, @Today),                   N'Paid', N'Confirmed', N'SG-DL-01', N'49B-222.33', -1),
    (N'VE-SEED-005', N'Vũ Thu Trang',    N'0909556677', N'thutrang@example.com', N'C03', 120000.00, DATEADD(HOUR,  7, DATEADD(DAY, -1, @Today)), N'Paid', N'Completed', N'HN-HP-01', N'29B-123.45',  0),
    (N'VE-SEED-006', N'Khách Hàng Mẫu',  N'0912345678', N'khachhang@vantai.com', N'B04', 150000.00, DATEADD(HOUR, 13, DATEADD(DAY, -1, @Today)), N'Paid', N'Completed', N'SG-VT-01', N'51B-999.66',  0);

INSERT INTO [Tickets]
    ([TicketCode], [CustomerName], [CustomerPhone], [CustomerEmail], [SeatNumber], [Price],
     [DepartureTime], [PaymentStatus], [TicketStatus], [RouteId], [VehicleId], [AccountId],
     [IsDeleted], [CreatedAt], [CreatedBy])
SELECT t.[TicketCode], t.[CustomerName], t.[CustomerPhone], t.[CustomerEmail], t.[SeatNumber], t.[Price],
       t.[DepartureTime], t.[PaymentStatus], t.[TicketStatus], r.[Id], v.[Id], @CustomerAccountId,
       0, DATEADD(DAY, t.[CreatedOffset], GETDATE()), N'SeedSql'
FROM @Tickets t
INNER JOIN [Routes] r   ON r.[RouteCode]    = t.[RouteCode]
INNER JOIN [Vehicles] v ON v.[LicensePlate] = t.[LicensePlate]
WHERE NOT EXISTS (
    SELECT 1 FROM [Tickets] existing WHERE existing.[TicketCode] = t.[TicketCode]
);

INSERT INTO [PaymentTransactions]
    ([OrderCode], [TransactionCode], [TicketId], [Gateway], [PaymentMethod], [Amount],
     [Status], [ResponseCode], [OrderInfo], [TransactionDate], [CreatedAt], [CreatedBy])
SELECT
    CONCAT(N'ORD-', tk.[TicketCode]),
    CONCAT(N'TXN-', tk.[TicketCode]),
    tk.[Id],
    N'VNPay',
    N'QR Banking',
    tk.[Price],
    N'Success',
    N'00',
    CONCAT(N'Thanh toán vé ', tk.[TicketCode]),
    tk.[CreatedAt],
    tk.[CreatedAt],
    N'SeedSql'
FROM [Tickets] tk
WHERE tk.[TicketCode] LIKE N'VE-SEED-%'
  AND NOT EXISTS (
      SELECT 1 FROM [PaymentTransactions] pt
      WHERE pt.[TransactionCode] = CONCAT(N'TXN-', tk.[TicketCode])
  );

COMMIT TRANSACTION;
PRINT N'Nạp dữ liệu mẫu QuanLyVanTai_Data.sql hoàn tất (Idempotent).';
GO
