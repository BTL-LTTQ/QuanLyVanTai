IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE TABLE [Accounts] (
        [Id] int NOT NULL IDENTITY,
        [Username] nvarchar(50) NOT NULL,
        [PasswordHash] nvarchar(255) NOT NULL,
        [FullName] nvarchar(100) NOT NULL,
        [Email] nvarchar(100) NULL,
        [PhoneNumber] nvarchar(15) NULL,
        [Role] nvarchar(30) NOT NULL,
        [Status] nvarchar(30) NOT NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
        CONSTRAINT [PK_Accounts] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE TABLE [Routes] (
        [Id] int NOT NULL IDENTITY,
        [RouteCode] nvarchar(20) NOT NULL,
        [RouteName] nvarchar(150) NOT NULL,
        [DistanceKm] decimal(8,2) NOT NULL,
        [EstimatedHours] decimal(4,2) NOT NULL,
        [BasePrice] decimal(18,2) NOT NULL,
        [Status] nvarchar(30) NOT NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
        CONSTRAINT [PK_Routes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE TABLE [Stations] (
        [Id] int NOT NULL IDENTITY,
        [StationCode] nvarchar(20) NOT NULL,
        [StationName] nvarchar(100) NOT NULL,
        [Address] nvarchar(255) NOT NULL,
        [City] nvarchar(100) NOT NULL,
        [Status] nvarchar(30) NOT NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
        CONSTRAINT [PK_Stations] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE TABLE [Vehicles] (
        [Id] int NOT NULL IDENTITY,
        [LicensePlate] nvarchar(20) NOT NULL,
        [VehicleType] nvarchar(50) NOT NULL,
        [TotalSeats] int NOT NULL,
        [Manufacturer] nvarchar(50) NULL,
        [Status] nvarchar(30) NOT NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
        CONSTRAINT [PK_Vehicles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE TABLE [RouteStations] (
        [RoutesId] int NOT NULL,
        [StationsId] int NOT NULL,
        CONSTRAINT [PK_RouteStations] PRIMARY KEY ([RoutesId], [StationsId]),
        CONSTRAINT [FK_RouteStations_Routes_RoutesId] FOREIGN KEY ([RoutesId]) REFERENCES [Routes] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_RouteStations_Stations_StationsId] FOREIGN KEY ([StationsId]) REFERENCES [Stations] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE TABLE [Tickets] (
        [Id] int NOT NULL IDENTITY,
        [TicketCode] nvarchar(30) NOT NULL,
        [CustomerName] nvarchar(100) NOT NULL,
        [CustomerPhone] nvarchar(15) NOT NULL,
        [SeatNumber] nvarchar(10) NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [DepartureTime] datetime2 NOT NULL,
        [PaymentStatus] nvarchar(30) NOT NULL,
        [TicketStatus] nvarchar(30) NOT NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
        [RouteId] int NOT NULL,
        [VehicleId] int NOT NULL,
        [AccountId] int NULL,
        CONSTRAINT [PK_Tickets] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Tickets_Accounts_AccountId] FOREIGN KEY ([AccountId]) REFERENCES [Accounts] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_Tickets_Routes_RouteId] FOREIGN KEY ([RouteId]) REFERENCES [Routes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Tickets_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [Vehicles] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Accounts_Email] ON [Accounts] ([Email]) WHERE [Email] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Accounts_Username] ON [Accounts] ([Username]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Routes_RouteCode] ON [Routes] ([RouteCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RouteStations_StationsId] ON [RouteStations] ([StationsId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Stations_StationCode] ON [Stations] ([StationCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Tickets_AccountId] ON [Tickets] ([AccountId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Tickets_CustomerPhone] ON [Tickets] ([CustomerPhone]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Tickets_DepartureTime] ON [Tickets] ([DepartureTime]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Tickets_RouteId] ON [Tickets] ([RouteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Tickets_TicketCode] ON [Tickets] ([TicketCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Tickets_VehicleId] ON [Tickets] ([VehicleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Vehicles_LicensePlate] ON [Vehicles] ([LicensePlate]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926080256_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260926080256_InitialCreate', N'10.0.12');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926081400_SeedAdminAccount'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Email', N'FullName', N'PasswordHash', N'PhoneNumber', N'Role', N'Status', N'Username') AND [object_id] = OBJECT_ID(N'[Accounts]'))
        SET IDENTITY_INSERT [Accounts] ON;
    EXEC(N'INSERT INTO [Accounts] ([Id], [CreatedAt], [Email], [FullName], [PasswordHash], [PhoneNumber], [Role], [Status], [Username])
    VALUES (1, ''2026-01-01T00:00:00.0000000Z'', N''admin@vantai.com'', N''Quản trị hệ thống'', N''admin123'', N''0988888888'', N''Admin'', N''Active'', N''admin'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Email', N'FullName', N'PasswordHash', N'PhoneNumber', N'Role', N'Status', N'Username') AND [object_id] = OBJECT_ID(N'[Accounts]'))
        SET IDENTITY_INSERT [Accounts] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260926081400_SeedAdminAccount'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260926081400_SeedAdminAccount', N'10.0.12');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261004121656_AddAuthSecurityFields'
)
BEGIN
    ALTER TABLE [Accounts] ADD [FailedLoginAttempts] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261004121656_AddAuthSecurityFields'
)
BEGIN
    ALTER TABLE [Accounts] ADD [LockoutEndTime] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261004121656_AddAuthSecurityFields'
)
BEGIN
    ALTER TABLE [Accounts] ADD [PasswordSalt] nvarchar(255) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261004121656_AddAuthSecurityFields'
)
BEGIN
    ALTER TABLE [Accounts] ADD [ResetToken] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261004121656_AddAuthSecurityFields'
)
BEGIN
    ALTER TABLE [Accounts] ADD [ResetTokenExpiry] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261004121656_AddAuthSecurityFields'
)
BEGIN
    ALTER TABLE [Accounts] ADD [SecurityAnswerHash] nvarchar(255) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261004121656_AddAuthSecurityFields'
)
BEGIN
    ALTER TABLE [Accounts] ADD [SecurityQuestion] nvarchar(255) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261004121656_AddAuthSecurityFields'
)
BEGIN
    EXEC(N'UPDATE [Accounts] SET [FailedLoginAttempts] = 0, [LockoutEndTime] = NULL, [PasswordSalt] = NULL, [ResetToken] = NULL, [ResetTokenExpiry] = NULL, [SecurityAnswerHash] = NULL, [SecurityQuestion] = NULL
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261004121656_AddAuthSecurityFields'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261004121656_AddAuthSecurityFields', N'10.0.12');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Vehicles] ADD [CreatedBy] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Vehicles] ADD [DeletedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Vehicles] ADD [DeletedBy] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Vehicles] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Vehicles] ADD [RouteId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Vehicles] ADD [UpdatedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Vehicles] ADD [UpdatedBy] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Tickets] ADD [CreatedBy] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Tickets] ADD [DeletedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Tickets] ADD [DeletedBy] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Tickets] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Tickets] ADD [UpdatedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Tickets] ADD [UpdatedBy] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Stations] ADD [CreatedBy] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Stations] ADD [DeletedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Stations] ADD [DeletedBy] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Stations] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Stations] ADD [UpdatedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Stations] ADD [UpdatedBy] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Routes] ADD [CreatedBy] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Routes] ADD [DeletedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Routes] ADD [DeletedBy] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Routes] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Routes] ADD [UpdatedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Routes] ADD [UpdatedBy] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Accounts] ADD [CreatedBy] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Accounts] ADD [DeletedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Accounts] ADD [DeletedBy] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Accounts] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Accounts] ADD [UpdatedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Accounts] ADD [UpdatedBy] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    CREATE TABLE [AuditLogs] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NULL,
        [Username] nvarchar(50) NOT NULL,
        [Role] nvarchar(50) NOT NULL,
        [Action] nvarchar(50) NOT NULL,
        [EntityName] nvarchar(100) NOT NULL,
        [RecordId] nvarchar(50) NULL,
        [OldValues] nvarchar(max) NULL,
        [NewValues] nvarchar(max) NULL,
        [IpAddress] nvarchar(50) NOT NULL,
        [Timestamp] datetime2 NOT NULL,
        [Details] nvarchar(500) NULL,
        CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    CREATE TABLE [RolePermissions] (
        [Id] int NOT NULL IDENTITY,
        [RoleName] nvarchar(50) NOT NULL,
        [MenuCode] nvarchar(50) NOT NULL,
        [MenuName] nvarchar(100) NOT NULL,
        [CanView] bit NOT NULL,
        [CanAdd] bit NOT NULL,
        [CanEdit] bit NOT NULL,
        [CanDelete] bit NOT NULL,
        [CanExport] bit NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_RolePermissions] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    EXEC(N'UPDATE [Accounts] SET [CreatedBy] = N''System'', [DeletedAt] = NULL, [DeletedBy] = NULL, [IsDeleted] = CAST(0 AS bit), [Role] = N''Quản trị viên'', [UpdatedAt] = NULL, [UpdatedBy] = NULL
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'DeletedAt', N'DeletedBy', N'Email', N'FailedLoginAttempts', N'FullName', N'IsDeleted', N'LockoutEndTime', N'PasswordHash', N'PasswordSalt', N'PhoneNumber', N'ResetToken', N'ResetTokenExpiry', N'Role', N'SecurityAnswerHash', N'SecurityQuestion', N'Status', N'UpdatedAt', N'UpdatedBy', N'Username') AND [object_id] = OBJECT_ID(N'[Accounts]'))
        SET IDENTITY_INSERT [Accounts] ON;
    EXEC(N'INSERT INTO [Accounts] ([Id], [CreatedAt], [CreatedBy], [DeletedAt], [DeletedBy], [Email], [FailedLoginAttempts], [FullName], [IsDeleted], [LockoutEndTime], [PasswordHash], [PasswordSalt], [PhoneNumber], [ResetToken], [ResetTokenExpiry], [Role], [SecurityAnswerHash], [SecurityQuestion], [Status], [UpdatedAt], [UpdatedBy], [Username])
    VALUES (2, ''2026-01-01T00:00:00.0000000Z'', N''System'', NULL, NULL, N''quanly@vantai.com'', 0, N''Nguyễn Văn Quản Lý'', CAST(0 AS bit), NULL, N''quanly123'', NULL, N''0977777777'', NULL, NULL, N''Quản lý'', NULL, NULL, N''Active'', NULL, NULL, N''quanly''),
    (3, ''2026-01-01T00:00:00.0000000Z'', N''System'', NULL, NULL, N''banve@vantai.com'', 0, N''Trần Thị Bán Vé'', CAST(0 AS bit), NULL, N''nhanvien123'', NULL, N''0966666666'', NULL, NULL, N''Nhân viên bán vé'', NULL, NULL, N''Active'', NULL, NULL, N''nhanvien'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedBy', N'DeletedAt', N'DeletedBy', N'Email', N'FailedLoginAttempts', N'FullName', N'IsDeleted', N'LockoutEndTime', N'PasswordHash', N'PasswordSalt', N'PhoneNumber', N'ResetToken', N'ResetTokenExpiry', N'Role', N'SecurityAnswerHash', N'SecurityQuestion', N'Status', N'UpdatedAt', N'UpdatedBy', N'Username') AND [object_id] = OBJECT_ID(N'[Accounts]'))
        SET IDENTITY_INSERT [Accounts] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanAdd', N'CanDelete', N'CanEdit', N'CanExport', N'CanView', N'MenuCode', N'MenuName', N'RoleName', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[RolePermissions]'))
        SET IDENTITY_INSERT [RolePermissions] ON;
    EXEC(N'INSERT INTO [RolePermissions] ([Id], [CanAdd], [CanDelete], [CanEdit], [CanExport], [CanView], [MenuCode], [MenuName], [RoleName], [UpdatedAt])
    VALUES (1, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''TuyenXe'', N''Quản lý Tuyến xe'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (2, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''TramDung'', N''Quản lý Trạm dừng'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (3, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''PhuongTien'', N''Quản lý Phương tiện'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (4, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''NhanSu'', N''Quản lý Nhân sự'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (5, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''GiaVe'', N''Quản lý Giá vé'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (6, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''KhuyenMai'', N''Quản lý Khuyến mãi'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (7, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''PhanQuyen'', N''Quản lý Phân quyền'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (8, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''NhatKyHoatDong'', N''Nhật ký hoạt động'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (9, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''TuyenXe'', N''Quản lý Tuyến xe'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (10, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''TramDung'', N''Quản lý Trạm dừng'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (11, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''PhuongTien'', N''Quản lý Phương tiện'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (12, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''NhanSu'', N''Quản lý Nhân sự'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (13, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''GiaVe'', N''Quản lý Giá vé'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (14, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''KhuyenMai'', N''Quản lý Khuyến mãi'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (15, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''PhanQuyen'', N''Quản lý Phân quyền'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (16, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''NhatKyHoatDong'', N''Nhật ký hoạt động'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (17, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), N''TuyenXe'', N''Quản lý Tuyến xe'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (18, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''TramDung'', N''Quản lý Trạm dừng'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (19, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''PhuongTien'', N''Quản lý Phương tiện'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (20, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''NhanSu'', N''Quản lý Nhân sự'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (21, CAST(1 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), N''GiaVe'', N''Quản lý Giá vé'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (22, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), N''KhuyenMai'', N''Quản lý Khuyến mãi'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (23, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''PhanQuyen'', N''Quản lý Phân quyền'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (24, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''NhatKyHoatDong'', N''Nhật ký hoạt động'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanAdd', N'CanDelete', N'CanEdit', N'CanExport', N'CanView', N'MenuCode', N'MenuName', N'RoleName', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[RolePermissions]'))
        SET IDENTITY_INSERT [RolePermissions] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    CREATE INDEX [IX_Vehicles_RouteId] ON [Vehicles] ([RouteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_EntityName] ON [AuditLogs] ([EntityName]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_Timestamp] ON [AuditLogs] ([Timestamp]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_Username] ON [AuditLogs] ([Username]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RolePermissions_RoleName_MenuCode] ON [RolePermissions] ([RoleName], [MenuCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    ALTER TABLE [Vehicles] ADD CONSTRAINT [FK_Vehicles_Routes_RouteId] FOREIGN KEY ([RouteId]) REFERENCES [Routes] ([Id]) ON DELETE SET NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007021023_AddAuditColumnsToAccount'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261007021023_AddAuditColumnsToAccount', N'10.0.12');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [Accounts] SET [PasswordHash] = N''Eh0EyUW4L77LZu1zqhZjCKrQG550Omv/Gz104EX92Zk='', [PasswordSalt] = N''ijqwgl6CHPohVYAzWSP3sQ==''
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [Accounts] SET [PasswordHash] = N''nkCDe2JgquW7II1AloN0t7erpvLAJb810kKSrBIut7U='', [PasswordSalt] = N''OVTLBbFfH6hO1/MCkJSwRw==''
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [Accounts] SET [PasswordHash] = N''AGEiu4PWTLtphI94XUjgv+CbSkBe7pGsckS3Y4OyrvU='', [PasswordSalt] = N''Rz9m1NguF0fsxiWbmOIXpA==''
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''DichVu'', [MenuName] = N''Quản lý Dịch vụ''
    WHERE [Id] = 5;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''GiaVe'', [MenuName] = N''Quản lý Giá vé''
    WHERE [Id] = 6;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''KhuyenMai'', [MenuName] = N''Quản lý Khuyến mãi''
    WHERE [Id] = 7;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''PhanQuyen'', [MenuName] = N''Quản lý Phân quyền''
    WHERE [Id] = 8;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanDelete] = CAST(1 AS bit), [MenuCode] = N''NhatKyHoatDong'', [MenuName] = N''Nhật ký hoạt động'', [RoleName] = N''Quản trị viên''
    WHERE [Id] = 9;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''TuyenXe'', [MenuName] = N''Quản lý Tuyến xe''
    WHERE [Id] = 10;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''TramDung'', [MenuName] = N''Quản lý Trạm dừng''
    WHERE [Id] = 11;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''PhuongTien'', [MenuName] = N''Quản lý Phương tiện''
    WHERE [Id] = 12;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''NhanSu'', [MenuName] = N''Quản lý Nhân sự''
    WHERE [Id] = 13;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''DichVu'', [MenuName] = N''Quản lý Dịch vụ''
    WHERE [Id] = 14;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanAdd] = CAST(1 AS bit), [CanEdit] = CAST(1 AS bit), [MenuCode] = N''GiaVe'', [MenuName] = N''Quản lý Giá vé''
    WHERE [Id] = 15;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanAdd] = CAST(1 AS bit), [CanEdit] = CAST(1 AS bit), [MenuCode] = N''KhuyenMai'', [MenuName] = N''Quản lý Khuyến mãi''
    WHERE [Id] = 16;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanExport] = CAST(1 AS bit), [MenuCode] = N''PhanQuyen'', [MenuName] = N''Quản lý Phân quyền'', [RoleName] = N''Quản lý''
    WHERE [Id] = 17;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanExport] = CAST(1 AS bit), [CanView] = CAST(1 AS bit), [MenuCode] = N''NhatKyHoatDong'', [MenuName] = N''Nhật ký hoạt động'', [RoleName] = N''Quản lý''
    WHERE [Id] = 18;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanView] = CAST(1 AS bit), [MenuCode] = N''TuyenXe'', [MenuName] = N''Quản lý Tuyến xe''
    WHERE [Id] = 19;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''TramDung'', [MenuName] = N''Quản lý Trạm dừng''
    WHERE [Id] = 20;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanAdd] = CAST(0 AS bit), [CanView] = CAST(0 AS bit), [MenuCode] = N''PhuongTien'', [MenuName] = N''Quản lý Phương tiện''
    WHERE [Id] = 21;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanView] = CAST(0 AS bit), [MenuCode] = N''NhanSu'', [MenuName] = N''Quản lý Nhân sự''
    WHERE [Id] = 22;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''DichVu'', [MenuName] = N''Quản lý Dịch vụ''
    WHERE [Id] = 23;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanAdd] = CAST(1 AS bit), [CanView] = CAST(1 AS bit), [MenuCode] = N''GiaVe'', [MenuName] = N''Quản lý Giá vé''
    WHERE [Id] = 24;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanAdd', N'CanDelete', N'CanEdit', N'CanExport', N'CanView', N'MenuCode', N'MenuName', N'RoleName', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[RolePermissions]'))
        SET IDENTITY_INSERT [RolePermissions] ON;
    EXEC(N'INSERT INTO [RolePermissions] ([Id], [CanAdd], [CanDelete], [CanEdit], [CanExport], [CanView], [MenuCode], [MenuName], [RoleName], [UpdatedAt])
    VALUES (25, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), N''KhuyenMai'', N''Quản lý Khuyến mãi'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (26, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''PhanQuyen'', N''Quản lý Phân quyền'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (27, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''NhatKyHoatDong'', N''Nhật ký hoạt động'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanAdd', N'CanDelete', N'CanEdit', N'CanExport', N'CanView', N'MenuCode', N'MenuName', N'RoleName', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[RolePermissions]'))
        SET IDENTITY_INSERT [RolePermissions] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261008065227_FixSeedPasswordHash'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261008065227_FixSeedPasswordHash', N'10.0.12');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261011051822_GopCodeThanhVienMoi'
)
BEGIN
    CREATE TABLE [Drivers] (
        [Id] int NOT NULL IDENTITY,
        [DriverCode] nvarchar(20) NOT NULL,
        [FullName] nvarchar(100) NOT NULL,
        [PhoneNumber] nvarchar(15) NULL,
        [LicenseNumber] nvarchar(20) NOT NULL,
        [LicenseClass] nvarchar(5) NOT NULL,
        [LicenseExpiryDate] datetime2 NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
        [CreatedBy] nvarchar(50) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(50) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(50) NULL,
        CONSTRAINT [PK_Drivers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261011051822_GopCodeThanhVienMoi'
)
BEGIN
    CREATE TABLE [Schedules] (
        [Id] int NOT NULL IDENTITY,
        [ScheduleCode] nvarchar(30) NOT NULL,
        [RouteId] int NOT NULL,
        [VehicleId] int NOT NULL,
        [DepartureTime] datetime2 NOT NULL,
        [EstimatedArrivalTime] datetime2 NOT NULL,
        [ActualArrivalTime] datetime2 NULL,
        [Status] nvarchar(20) NOT NULL,
        [Notes] nvarchar(500) NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
        [CreatedBy] nvarchar(50) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(50) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(50) NULL,
        CONSTRAINT [PK_Schedules] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Schedules_Routes_RouteId] FOREIGN KEY ([RouteId]) REFERENCES [Routes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Schedules_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [Vehicles] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261011051822_GopCodeThanhVienMoi'
)
BEGIN
    CREATE TABLE [DriverAssignments] (
        [Id] int NOT NULL IDENTITY,
        [ScheduleId] int NOT NULL,
        [DriverId] int NOT NULL,
        [Role] nvarchar(20) NOT NULL,
        [AssignmentStatus] nvarchar(20) NOT NULL,
        [Notes] nvarchar(300) NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
        [CreatedBy] nvarchar(50) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(50) NULL,
        CONSTRAINT [PK_DriverAssignments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DriverAssignments_Drivers_DriverId] FOREIGN KEY ([DriverId]) REFERENCES [Drivers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DriverAssignments_Schedules_ScheduleId] FOREIGN KEY ([ScheduleId]) REFERENCES [Schedules] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261011051822_GopCodeThanhVienMoi'
)
BEGIN
    CREATE INDEX [IX_DriverAssignments_DriverId] ON [DriverAssignments] ([DriverId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261011051822_GopCodeThanhVienMoi'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DriverAssignments_ScheduleId_DriverId_Role] ON [DriverAssignments] ([ScheduleId], [DriverId], [Role]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261011051822_GopCodeThanhVienMoi'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Drivers_DriverCode] ON [Drivers] ([DriverCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261011051822_GopCodeThanhVienMoi'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Drivers_LicenseNumber] ON [Drivers] ([LicenseNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261011051822_GopCodeThanhVienMoi'
)
BEGIN
    CREATE INDEX [IX_Schedules_RouteId] ON [Schedules] ([RouteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261011051822_GopCodeThanhVienMoi'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Schedules_ScheduleCode] ON [Schedules] ([ScheduleCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261011051822_GopCodeThanhVienMoi'
)
BEGIN
    CREATE INDEX [IX_Schedules_VehicleId_DepartureTime] ON [Schedules] ([VehicleId], [DepartureTime]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261011051822_GopCodeThanhVienMoi'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261011051822_GopCodeThanhVienMoi', N'10.0.12');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''LichTrinh'', [MenuName] = N''Điều độ Lịch trình''
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''TramDung'', [MenuName] = N''Quản lý Trạm dừng''
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''PhuongTien'', [MenuName] = N''Quản lý Phương tiện''
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''NhanSu'', [MenuName] = N''Quản lý Nhân sự''
    WHERE [Id] = 5;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''DichVu'', [MenuName] = N''Quản lý Dịch vụ''
    WHERE [Id] = 6;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''GiaVe'', [MenuName] = N''Quản lý Giá vé''
    WHERE [Id] = 7;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''KhuyenMai'', [MenuName] = N''Quản lý Khuyến mãi''
    WHERE [Id] = 8;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''PhanQuyen'', [MenuName] = N''Quản lý Phân quyền''
    WHERE [Id] = 9;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanDelete] = CAST(1 AS bit), [MenuCode] = N''NhatKyHoatDong'', [MenuName] = N''Nhật ký hoạt động'', [RoleName] = N''Quản trị viên''
    WHERE [Id] = 10;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''TuyenXe'', [MenuName] = N''Quản lý Tuyến xe''
    WHERE [Id] = 11;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''LichTrinh'', [MenuName] = N''Điều độ Lịch trình''
    WHERE [Id] = 12;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''TramDung'', [MenuName] = N''Quản lý Trạm dừng''
    WHERE [Id] = 13;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''PhuongTien'', [MenuName] = N''Quản lý Phương tiện''
    WHERE [Id] = 14;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''NhanSu'', [MenuName] = N''Quản lý Nhân sự''
    WHERE [Id] = 15;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''DichVu'', [MenuName] = N''Quản lý Dịch vụ''
    WHERE [Id] = 16;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanAdd] = CAST(1 AS bit), [CanEdit] = CAST(1 AS bit), [MenuCode] = N''GiaVe'', [MenuName] = N''Quản lý Giá vé''
    WHERE [Id] = 17;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanAdd] = CAST(1 AS bit), [CanEdit] = CAST(1 AS bit), [MenuCode] = N''KhuyenMai'', [MenuName] = N''Quản lý Khuyến mãi''
    WHERE [Id] = 18;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanExport] = CAST(1 AS bit), [MenuCode] = N''PhanQuyen'', [MenuName] = N''Quản lý Phân quyền'', [RoleName] = N''Quản lý''
    WHERE [Id] = 19;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanExport] = CAST(1 AS bit), [CanView] = CAST(1 AS bit), [MenuCode] = N''NhatKyHoatDong'', [MenuName] = N''Nhật ký hoạt động'', [RoleName] = N''Quản lý''
    WHERE [Id] = 20;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanView] = CAST(1 AS bit), [MenuCode] = N''TuyenXe'', [MenuName] = N''Quản lý Tuyến xe''
    WHERE [Id] = 21;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''LichTrinh'', [MenuName] = N''Điều độ Lịch trình''
    WHERE [Id] = 22;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''TramDung'', [MenuName] = N''Quản lý Trạm dừng''
    WHERE [Id] = 23;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanAdd] = CAST(0 AS bit), [CanView] = CAST(0 AS bit), [MenuCode] = N''PhuongTien'', [MenuName] = N''Quản lý Phương tiện''
    WHERE [Id] = 24;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanView] = CAST(0 AS bit), [MenuCode] = N''NhanSu'', [MenuName] = N''Quản lý Nhân sự''
    WHERE [Id] = 25;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [MenuCode] = N''DichVu'', [MenuName] = N''Quản lý Dịch vụ''
    WHERE [Id] = 26;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanAdd] = CAST(1 AS bit), [CanView] = CAST(1 AS bit), [MenuCode] = N''GiaVe'', [MenuName] = N''Quản lý Giá vé''
    WHERE [Id] = 27;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanAdd', N'CanDelete', N'CanEdit', N'CanExport', N'CanView', N'MenuCode', N'MenuName', N'RoleName', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[RolePermissions]'))
        SET IDENTITY_INSERT [RolePermissions] ON;
    EXEC(N'INSERT INTO [RolePermissions] ([Id], [CanAdd], [CanDelete], [CanEdit], [CanExport], [CanView], [MenuCode], [MenuName], [RoleName], [UpdatedAt])
    VALUES (28, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), N''KhuyenMai'', N''Quản lý Khuyến mãi'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (29, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''PhanQuyen'', N''Quản lý Phân quyền'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (30, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''NhatKyHoatDong'', N''Nhật ký hoạt động'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanAdd', N'CanDelete', N'CanEdit', N'CanExport', N'CanView', N'MenuCode', N'MenuName', N'RoleName', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[RolePermissions]'))
        SET IDENTITY_INSERT [RolePermissions] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015153600_AddScheduleMenuPermission'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261015153600_AddScheduleMenuPermission', N'10.0.12');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017161014_AddCoordinatesToStation'
)
BEGIN
    ALTER TABLE [Stations] ADD [Latitude] float NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017161014_AddCoordinatesToStation'
)
BEGIN
    ALTER TABLE [Stations] ADD [Longitude] float NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017161014_AddCoordinatesToStation'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261017161014_AddCoordinatesToStation', N'10.0.12');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017164713_AddPaymentTransactions'
)
BEGIN
    CREATE TABLE [PaymentTransactions] (
        [Id] int NOT NULL IDENTITY,
        [TransactionCode] nvarchar(50) NOT NULL,
        [OrderCode] nvarchar(50) NOT NULL,
        [Gateway] nvarchar(30) NOT NULL,
        [PaymentMethod] nvarchar(50) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Status] nvarchar(30) NOT NULL,
        [OrderInfo] nvarchar(255) NULL,
        [ResponseCode] nvarchar(20) NULL,
        [TransactionDate] datetime2 NOT NULL,
        [RawCallbackData] nvarchar(max) NULL,
        [TicketId] int NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
        [CreatedBy] nvarchar(50) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(50) NULL,
        CONSTRAINT [PK_PaymentTransactions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PaymentTransactions_Tickets_TicketId] FOREIGN KEY ([TicketId]) REFERENCES [Tickets] ([Id]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017164713_AddPaymentTransactions'
)
BEGIN
    CREATE INDEX [IX_PaymentTransactions_OrderCode] ON [PaymentTransactions] ([OrderCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017164713_AddPaymentTransactions'
)
BEGIN
    CREATE INDEX [IX_PaymentTransactions_TicketId] ON [PaymentTransactions] ([TicketId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017164713_AddPaymentTransactions'
)
BEGIN
    CREATE INDEX [IX_PaymentTransactions_TransactionCode] ON [PaymentTransactions] ([TransactionCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261017164713_AddPaymentTransactions'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261017164713_AddPaymentTransactions', N'10.0.12');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018155255_AddCustomerEmailToTicket'
)
BEGIN
    ALTER TABLE [Tickets] ADD [CustomerEmail] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261018155255_AddCustomerEmailToTicket'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261018155255_AddCustomerEmailToTicket', N'10.0.12');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202053018_AddScheduleRecurrenceAndUpdatePermissions'
)
BEGIN
    ALTER TABLE [Schedules] ADD [RecurrenceDays] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202053018_AddScheduleRecurrenceAndUpdatePermissions'
)
BEGIN
    ALTER TABLE [Schedules] ADD [RecurrenceGroupId] nvarchar(40) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202053018_AddScheduleRecurrenceAndUpdatePermissions'
)
BEGIN
    CREATE INDEX [IX_Schedules_RecurrenceGroupId] ON [Schedules] ([RecurrenceGroupId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202053018_AddScheduleRecurrenceAndUpdatePermissions'
)
BEGIN
    DELETE FROM [RolePermissions] WHERE [Id] BETWEEN 1 AND 30 OR [MenuCode] = N'DichVu';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202053018_AddScheduleRecurrenceAndUpdatePermissions'
)
BEGIN
    SET IDENTITY_INSERT [RolePermissions] ON;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202053018_AddScheduleRecurrenceAndUpdatePermissions'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanAdd', N'CanDelete', N'CanEdit', N'CanExport', N'CanView', N'MenuCode', N'MenuName', N'RoleName', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[RolePermissions]'))
        SET IDENTITY_INSERT [RolePermissions] ON;
    EXEC(N'INSERT INTO [RolePermissions] ([Id], [CanAdd], [CanDelete], [CanEdit], [CanExport], [CanView], [MenuCode], [MenuName], [RoleName], [UpdatedAt])
    VALUES (1, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''TuyenXe'', N''Quản lý Tuyến xe'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (2, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''LichTrinh'', N''Điều độ Lịch trình'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (3, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''TramDung'', N''Quản lý Trạm dừng'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (4, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''PhuongTien'', N''Quản lý Phương tiện'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (5, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''NhanSu'', N''Quản lý Nhân sự'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (6, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''GiaVe'', N''Quản lý Vé xe'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (7, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''KhuyenMai'', N''Quản lý Khuyến mãi'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (8, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''PhanQuyen'', N''Quản lý Phân quyền'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (9, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''NhatKyHoatDong'', N''Nhật ký hoạt động'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (10, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''TuyenXe'', N''Quản lý Tuyến xe'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (11, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''LichTrinh'', N''Điều độ Lịch trình'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (12, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''TramDung'', N''Quản lý Trạm dừng'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (13, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''PhuongTien'', N''Quản lý Phương tiện'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (14, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''NhanSu'', N''Quản lý Nhân sự'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (15, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''GiaVe'', N''Quản lý Vé xe'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (16, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''KhuyenMai'', N''Quản lý Khuyến mãi'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (17, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''PhanQuyen'', N''Quản lý Phân quyền'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (18, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''NhatKyHoatDong'', N''Nhật ký hoạt động'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (19, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), N''TuyenXe'', N''Quản lý Tuyến xe'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (20, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''LichTrinh'', N''Điều độ Lịch trình'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (21, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''TramDung'', N''Quản lý Trạm dừng'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (22, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''PhuongTien'', N''Quản lý Phương tiện'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (23, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''NhanSu'', N''Quản lý Nhân sự'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (24, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''GiaVe'', N''Quản lý Vé xe'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (25, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), N''KhuyenMai'', N''Quản lý Khuyến mãi'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (26, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''PhanQuyen'', N''Quản lý Phân quyền'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (27, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''NhatKyHoatDong'', N''Nhật ký hoạt động'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanAdd', N'CanDelete', N'CanEdit', N'CanExport', N'CanView', N'MenuCode', N'MenuName', N'RoleName', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[RolePermissions]'))
        SET IDENTITY_INSERT [RolePermissions] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202053018_AddScheduleRecurrenceAndUpdatePermissions'
)
BEGIN
    SET IDENTITY_INSERT [RolePermissions] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202053018_AddScheduleRecurrenceAndUpdatePermissions'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261202053018_AddScheduleRecurrenceAndUpdatePermissions', N'10.0.12');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202171827_SplitTicketFareAndTicketManagement'
)
BEGIN
    DELETE FROM [RolePermissions] WHERE [Id] BETWEEN 1 AND 30 OR [MenuCode] IN (N'GiaVe', N'QuanLyVe');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202171827_SplitTicketFareAndTicketManagement'
)
BEGIN
    SET IDENTITY_INSERT [RolePermissions] ON;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202171827_SplitTicketFareAndTicketManagement'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanAdd', N'CanDelete', N'CanEdit', N'CanExport', N'CanView', N'MenuCode', N'MenuName', N'RoleName', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[RolePermissions]'))
        SET IDENTITY_INSERT [RolePermissions] ON;
    EXEC(N'INSERT INTO [RolePermissions] ([Id], [CanAdd], [CanDelete], [CanEdit], [CanExport], [CanView], [MenuCode], [MenuName], [RoleName], [UpdatedAt])
    VALUES (1, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''TuyenXe'', N''Quản lý Tuyến xe'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (2, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''LichTrinh'', N''Điều độ Lịch trình'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (3, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''TramDung'', N''Quản lý Trạm dừng'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (4, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''PhuongTien'', N''Quản lý Phương tiện'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (5, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''NhanSu'', N''Quản lý Nhân sự'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (6, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''GiaVe'', N''Bảng giá vé'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (7, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''QuanLyVe'', N''Quản lý Vé xe'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (8, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''KhuyenMai'', N''Quản lý Khuyến mãi'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (9, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''PhanQuyen'', N''Quản lý Phân quyền'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (10, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''NhatKyHoatDong'', N''Nhật ký hoạt động'', N''Quản trị viên'', ''2026-01-01T00:00:00.0000000Z''),
    (11, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''TuyenXe'', N''Quản lý Tuyến xe'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (12, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''LichTrinh'', N''Điều độ Lịch trình'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (13, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''TramDung'', N''Quản lý Trạm dừng'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (14, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''PhuongTien'', N''Quản lý Phương tiện'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (15, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''NhanSu'', N''Quản lý Nhân sự'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (16, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''GiaVe'', N''Bảng giá vé'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (17, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''QuanLyVe'', N''Quản lý Vé xe'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (18, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''KhuyenMai'', N''Quản lý Khuyến mãi'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (19, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''PhanQuyen'', N''Quản lý Phân quyền'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (20, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''NhatKyHoatDong'', N''Nhật ký hoạt động'', N''Quản lý'', ''2026-01-01T00:00:00.0000000Z''),
    (21, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), N''TuyenXe'', N''Quản lý Tuyến xe'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (22, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''LichTrinh'', N''Điều độ Lịch trình'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (23, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''TramDung'', N''Quản lý Trạm dừng'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (24, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''PhuongTien'', N''Quản lý Phương tiện'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (25, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''NhanSu'', N''Quản lý Nhân sự'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (26, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''GiaVe'', N''Bảng giá vé'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (27, CAST(1 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), N''QuanLyVe'', N''Quản lý Vé xe'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (28, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), N''KhuyenMai'', N''Quản lý Khuyến mãi'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (29, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''PhanQuyen'', N''Quản lý Phân quyền'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z''),
    (30, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''NhatKyHoatDong'', N''Nhật ký hoạt động'', N''Nhân viên bán vé'', ''2026-01-01T00:00:00.0000000Z'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanAdd', N'CanDelete', N'CanEdit', N'CanExport', N'CanView', N'MenuCode', N'MenuName', N'RoleName', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[RolePermissions]'))
        SET IDENTITY_INSERT [RolePermissions] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202171827_SplitTicketFareAndTicketManagement'
)
BEGIN
    SET IDENTITY_INSERT [RolePermissions] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202171827_SplitTicketFareAndTicketManagement'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261202171827_SplitTicketFareAndTicketManagement', N'10.0.12');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208234709_AddPromotionTable'
)
BEGIN
    CREATE TABLE [Promotions] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(150) NOT NULL,
        [DiscountType] nvarchar(30) NOT NULL,
        [DiscountValue] nvarchar(30) NOT NULL,
        [StartDate] datetime2 NOT NULL,
        [EndDate] datetime2 NOT NULL,
        [Status] nvarchar(30) NOT NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
        [CreatedBy] nvarchar(50) NULL,
        [UpdatedAt] datetime2 NULL,
        [UpdatedBy] nvarchar(50) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(50) NULL,
        CONSTRAINT [PK_Promotions] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208234709_AddPromotionTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261208234709_AddPromotionTable', N'10.0.12');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209001920_AddPromotionCodeAndLimits'
)
BEGIN
    ALTER TABLE [Promotions] ADD [Code] nvarchar(30) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209001920_AddPromotionCodeAndLimits'
)
BEGIN
    ALTER TABLE [Promotions] ADD [MaxDiscount] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209001920_AddPromotionCodeAndLimits'
)
BEGIN
    ALTER TABLE [Promotions] ADD [MinSubTotal] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209001920_AddPromotionCodeAndLimits'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Promotions_Code] ON [Promotions] ([Code]) WHERE [Code] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209001920_AddPromotionCodeAndLimits'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261209001920_AddPromotionCodeAndLimits', N'10.0.12');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    UPDATE [Accounts] SET [Role] = N'Quản lý' WHERE [Role] = N'Quản trị viên';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'DELETE FROM [Accounts]
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'DELETE FROM [RolePermissions]
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'DELETE FROM [RolePermissions]
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'DELETE FROM [RolePermissions]
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'DELETE FROM [RolePermissions]
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'DELETE FROM [RolePermissions]
    WHERE [Id] = 5;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'DELETE FROM [RolePermissions]
    WHERE [Id] = 6;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'DELETE FROM [RolePermissions]
    WHERE [Id] = 7;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'DELETE FROM [RolePermissions]
    WHERE [Id] = 8;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'DELETE FROM [RolePermissions]
    WHERE [Id] = 9;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'DELETE FROM [RolePermissions]
    WHERE [Id] = 10;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanDelete] = CAST(1 AS bit)
    WHERE [Id] = 11;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanDelete] = CAST(1 AS bit)
    WHERE [Id] = 12;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanDelete] = CAST(1 AS bit)
    WHERE [Id] = 13;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanDelete] = CAST(1 AS bit)
    WHERE [Id] = 14;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanDelete] = CAST(1 AS bit)
    WHERE [Id] = 15;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanDelete] = CAST(1 AS bit)
    WHERE [Id] = 16;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanDelete] = CAST(1 AS bit)
    WHERE [Id] = 17;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanDelete] = CAST(1 AS bit)
    WHERE [Id] = 18;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanAdd] = CAST(1 AS bit), [CanDelete] = CAST(1 AS bit), [CanEdit] = CAST(1 AS bit)
    WHERE [Id] = 19;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    EXEC(N'UPDATE [RolePermissions] SET [CanAdd] = CAST(1 AS bit), [CanDelete] = CAST(1 AS bit), [CanEdit] = CAST(1 AS bit)
    WHERE [Id] = 20;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215110342_MergeAdminIntoManager'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261215110342_MergeAdminIntoManager', N'10.0.12');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217062443_AddNotificationHistory'
)
BEGIN
    CREATE TABLE [NotificationHistories] (
        [Id] int NOT NULL IDENTITY,
        [Channel] nvarchar(20) NOT NULL,
        [Recipient] nvarchar(150) NOT NULL,
        [Subject] nvarchar(200) NULL,
        [ContentSummary] nvarchar(1000) NULL,
        [Status] nvarchar(20) NOT NULL,
        [ErrorMessage] nvarchar(500) NULL,
        [Provider] nvarchar(50) NULL,
        [SentAt] datetime2 NOT NULL DEFAULT (GETUTCDATE()),
        CONSTRAINT [PK_NotificationHistories] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217062443_AddNotificationHistory'
)
BEGIN
    CREATE INDEX [IX_NotificationHistories_Channel] ON [NotificationHistories] ([Channel]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217062443_AddNotificationHistory'
)
BEGIN
    CREATE INDEX [IX_NotificationHistories_SentAt] ON [NotificationHistories] ([SentAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217062443_AddNotificationHistory'
)
BEGIN
    CREATE INDEX [IX_NotificationHistories_Status] ON [NotificationHistories] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217062443_AddNotificationHistory'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261217062443_AddNotificationHistory', N'10.0.12');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219104141_RemoveSecurityQuestionFields'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Accounts]') AND [c].[name] = N'SecurityAnswerHash');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [Accounts] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [Accounts] DROP COLUMN [SecurityAnswerHash];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219104141_RemoveSecurityQuestionFields'
)
BEGIN
    DECLARE @var1 nvarchar(max);
    SELECT @var1 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Accounts]') AND [c].[name] = N'SecurityQuestion');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Accounts] DROP CONSTRAINT ' + @var1 + ';');
    ALTER TABLE [Accounts] DROP COLUMN [SecurityQuestion];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219104141_RemoveSecurityQuestionFields'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261219104141_RemoveSecurityQuestionFields', N'10.0.12');
END;

COMMIT;
GO

