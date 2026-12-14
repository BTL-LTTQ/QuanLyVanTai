using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Core.Interfaces;
using Core.Security;
using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.DAL.Models;

namespace QuanLyVanTai.DAL
{
    public class AppDbContext : DbContext
    {
        // =================================================================
        // Salt cố định (deterministic) dùng cho seed data mặc định.
        // KHÔNG dùng cho tài khoản thực — tài khoản thực dùng salt ngẫu nhiên.
        // Chuỗi base64 dưới đây = SHA256("QuanLyVanTai_SeedSalt_2026") lấy 16 bytes đầu
        // =================================================================
        private const string SeedSaltAdmin    = "seed_salt_admin_v1_2026==";
        private const string SeedSaltManager  = "seed_salt_qly_v1_2026===";
        private const string SeedSaltStaff    = "seed_salt_nv_v1_2026====";

        /// <summary>
        /// Băm mật khẩu bằng PBKDF2 SHA-256 với salt cố định để dùng trong seed data.
        /// Hàm này chỉ được gọi tại compile-time (static initializer) để tạo giá trị cố định.
        /// </summary>
        private static (string hash, string salt) HashSeedPassword(string password, string fixedSaltBase64)
        {
            // Đảm bảo fixedSaltBase64 là valid base64 đúng độ dài (16 bytes = 24 chars base64)
            // Dùng UTF8 bytes của chuỗi salt cố định làm key material thay vì base64 decode
            // để tránh padding issue
            byte[] saltBytes = SHA256.HashData(Encoding.UTF8.GetBytes(fixedSaltBase64)).Take(16).ToArray();
            string normalizedSalt = Convert.ToBase64String(saltBytes);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password: Encoding.UTF8.GetBytes(password),
                salt: saltBytes,
                iterations: 100_000,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: 32
            );
            return (Convert.ToBase64String(hash), normalizedSalt);
        }

        // Pre-compute hash + salt cho 3 tài khoản seed (static = chỉ tính 1 lần)
        private static readonly (string Hash, string Salt) _adminCred    = HashSeedPassword("admin123",    SeedSaltAdmin);
        private static readonly (string Hash, string Salt) _managerCred  = HashSeedPassword("quanly123",   SeedSaltManager);
        private static readonly (string Hash, string Salt) _staffCred    = HashSeedPassword("nhanvien123", SeedSaltStaff);

        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Khai báo các DbSet
        public virtual DbSet<Account> Accounts { get; set; } = null!;
        public virtual DbSet<Vehicle> Vehicles { get; set; } = null!;
        public virtual DbSet<Station> Stations { get; set; } = null!;
        public virtual DbSet<Route> Routes { get; set; } = null!;
        public virtual DbSet<Ticket> Tickets { get; set; } = null!;
        public virtual DbSet<AuditLog> AuditLogs { get; set; } = null!;
        public virtual DbSet<RolePermission> RolePermissions { get; set; } = null!;
        public virtual DbSet<PaymentTransaction> PaymentTransactions { get; set; } = null!;
        public virtual DbSet<Promotion> Promotions { get; set; } = null!;

        // ── Scheduling & Driver Assignment ────────────────────────────────────
        public virtual DbSet<Driver> Drivers { get; set; } = null!;
        public virtual DbSet<Schedule> Schedules { get; set; } = null!;
        public virtual DbSet<DriverAssignment> DriverAssignments { get; set; } = null!;

        // Chuỗi kết nối mặc định, chỉ dùng khi không đọc được appsettings.json
        // (ví dụ khi chạy Migration từ Package Manager Console hoặc .NET CLI)
        private const string FallbackConnectionString =
            "Server=.;Database=QuanLyVanTaiDb;Trusted_Connection=True;TrustServerCertificate=True;";

        private static string? _resolvedConnectionString;

        /// <summary>
        /// Đọc chuỗi kết nối "DefaultConnection" từ appsettings.json để DbContext luôn dùng
        /// đúng cấu hình như tầng UI, tránh việc Migration tạo bảng ở một database nhưng
        /// ứng dụng lại kết nối sang database khác.
        /// </summary>
        private static string ResolveConnectionString()
        {
            if (_resolvedConnectionString is not null)
                return _resolvedConnectionString;

            try
            {
                string configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (File.Exists(configPath))
                {
                    using var document = JsonDocument.Parse(File.ReadAllText(configPath));
                    if (document.RootElement.TryGetProperty("ConnectionStrings", out var section) &&
                        section.TryGetProperty("DefaultConnection", out var value) &&
                        value.GetString() is { Length: > 0 } connectionString)
                    {
                        // Giải mã DPAPI nếu chuỗi kết nối được lưu ở dạng "ENC:..."
                        return _resolvedConnectionString = DpapiProtector.Resolve(connectionString);
                    }
                }
            }
            catch
            {
                // Không đọc được file cấu hình -> dùng chuỗi kết nối mặc định bên dưới
            }

            return _resolvedConnectionString = FallbackConnectionString;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Dùng thống nhất một nguồn cấu hình duy nhất là appsettings.json
                optionsBuilder.UseSqlServer(ResolveConnectionString());
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==========================================
            // 1. Cấu hình bảng Account & Global Query Filter
            // ==========================================
            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique().HasFilter("[Email] IS NOT NULL");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.HasQueryFilter(e => !e.IsDeleted);

                // Seed data tài khoản mặc định — mật khẩu đã được băm PBKDF2 SHA-256 + salt
                // Mật khẩu mặc định: admin=admin123 | quanly=quanly123 | nhanvien=nhanvien123
                entity.HasData(
                    new Account
                    {
                        Id = 1,
                        Username = "admin",
                        PasswordHash = _adminCred.Hash,
                        PasswordSalt = _adminCred.Salt,
                        FullName = "Quản trị hệ thống",
                        Email = "admin@vantai.com",
                        PhoneNumber = "0988888888",
                        Role = SystemRoles.Admin,
                        Status = "Active",
                        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                        CreatedBy = "System"
                    },
                    new Account
                    {
                        Id = 2,
                        Username = "quanly",
                        PasswordHash = _managerCred.Hash,
                        PasswordSalt = _managerCred.Salt,
                        FullName = "Nguyễn Văn Quản Lý",
                        Email = "quanly@vantai.com",
                        PhoneNumber = "0977777777",
                        Role = SystemRoles.Manager,
                        Status = "Active",
                        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                        CreatedBy = "System"
                    },
                    new Account
                    {
                        Id = 3,
                        Username = "nhanvien",
                        PasswordHash = _staffCred.Hash,
                        PasswordSalt = _staffCred.Salt,
                        FullName = "Trần Thị Bán Vé",
                        Email = "banve@vantai.com",
                        PhoneNumber = "0966666666",
                        Role = SystemRoles.TicketStaff,
                        Status = "Active",
                        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                        CreatedBy = "System"
                    }
                );
            });

            // ==========================================
            // 2. Cấu hình bảng Vehicle & Quan hệ với Route
            // ==========================================
            modelBuilder.Entity<Vehicle>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.LicensePlate).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.HasQueryFilter(e => !e.IsDeleted);

                entity.HasOne(v => v.Route)
                      .WithMany(r => r.Vehicles)
                      .HasForeignKey(v => v.RouteId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // ==========================================
            // 3. Cấu hình bảng Station
            // ==========================================
            modelBuilder.Entity<Station>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.StationCode).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.HasQueryFilter(e => !e.IsDeleted);
            });

            // ==========================================
            // 4. Cấu hình bảng Route & Quan hệ N-N với Station
            // ==========================================
            modelBuilder.Entity<Route>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.RouteCode).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.HasQueryFilter(e => !e.IsDeleted);

                // Quan hệ N - N giữa Tuyến xe và Trạm dừng
                entity.HasMany(r => r.Stations)
                      .WithMany(s => s.Routes)
                      .UsingEntity(j => j.ToTable("RouteStations"));
            });

            // ==========================================
            // 5. Cấu hình bảng Ticket & Các quan hệ 1-N
            // ==========================================
            modelBuilder.Entity<Ticket>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.TicketCode).IsUnique();
                entity.HasIndex(e => e.CustomerPhone);
                entity.HasIndex(e => e.DepartureTime);
                entity.Property(e => e.CustomerEmail).HasMaxLength(100);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.HasQueryFilter(e => !e.IsDeleted);

                entity.HasOne(t => t.Route)
                      .WithMany(r => r.Tickets)
                      .HasForeignKey(t => t.RouteId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.Vehicle)
                      .WithMany(v => v.Tickets)
                      .HasForeignKey(t => t.VehicleId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.Account)
                      .WithMany(a => a.Tickets)
                      .HasForeignKey(t => t.AccountId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // ==========================================
            // 5b. Cấu hình bảng PaymentTransaction
            // ==========================================
            modelBuilder.Entity<PaymentTransaction>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.TransactionCode);
                entity.HasIndex(e => e.OrderCode);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");

                entity.HasOne(p => p.Ticket)
                      .WithMany()
                      .HasForeignKey(p => p.TicketId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // ==========================================
            // 5c. Cấu hình bảng Promotion
            // ==========================================
            modelBuilder.Entity<Promotion>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Code).IsUnique().HasFilter("[Code] IS NOT NULL");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.HasQueryFilter(e => !e.IsDeleted);
            });

            // ==========================================
            // 6. Cấu hình bảng RolePermission & Seed Data
            // ==========================================
            modelBuilder.Entity<RolePermission>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.RoleName, e.MenuCode }).IsUnique();

                // Seed permissions
                var seedData = new List<RolePermission>();
                int permId = 1;

                // 1. Quản trị viên (Toàn quyền mọi chức năng)
                foreach (var menu in SystemMenus.AllMenus)
                {
                    seedData.Add(new RolePermission
                    {
                        Id = permId++,
                        RoleName = SystemRoles.Admin,
                        MenuCode = menu.Code,
                        MenuName = menu.Name,
                        CanView = true,
                        CanAdd = true,
                        CanEdit = true,
                        CanDelete = true,
                        CanExport = true,
                        UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                    });
                }

                // 2. Quản lý
                foreach (var menu in SystemMenus.AllMenus)
                {
                    bool isSystemMenu = menu.Code == SystemMenus.Permission || menu.Code == SystemMenus.AuditLog;
                    seedData.Add(new RolePermission
                    {
                        Id = permId++,
                        RoleName = SystemRoles.Manager,
                        MenuCode = menu.Code,
                        MenuName = menu.Name,
                        CanView = true,
                        CanAdd = !isSystemMenu,
                        CanEdit = !isSystemMenu,
                        CanDelete = false, // Quản lý không được xóa dữ liệu
                        CanExport = true,
                        UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                    });
                }

                // 3. Nhân viên bán vé
                foreach (var menu in SystemMenus.AllMenus)
                {
                    bool isTicketRelated = menu.Code == SystemMenus.Ticket
                        || menu.Code == SystemMenus.TicketFare
                        || menu.Code == SystemMenus.Route
                        || menu.Code == SystemMenus.Promotion;
                    bool isTicketMenu = menu.Code == SystemMenus.Ticket;
                    bool isFareMenu = menu.Code == SystemMenus.TicketFare;
                    seedData.Add(new RolePermission
                    {
                        Id = permId++,
                        RoleName = SystemRoles.TicketStaff,
                        MenuCode = menu.Code,
                        MenuName = menu.Name,
                        CanView = isTicketRelated,
                        CanAdd = isTicketMenu,
                        CanEdit = isTicketMenu,
                        CanDelete = false,
                        CanExport = isTicketMenu || isFareMenu,
                        UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                    });
                }

                entity.HasData(seedData);
            });

            // ==========================================
            // 7. Cấu hình bảng AuditLog
            // ==========================================
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Timestamp);
                entity.HasIndex(e => e.Username);
                entity.HasIndex(e => e.EntityName);
            });

            // ==========================================
            // 8. Cấu hình Driver
            // ==========================================
            modelBuilder.Entity<Driver>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.DriverCode).IsUnique();
                entity.HasIndex(e => e.LicenseNumber).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.HasQueryFilter(e => !e.IsDeleted);
            });

            // ==========================================
            // 9. Cấu hình Schedule
            // ==========================================
            modelBuilder.Entity<Schedule>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.ScheduleCode).IsUnique();
                entity.HasIndex(e => e.RecurrenceGroupId);
                // Index tăng tốc conflict query (VehicleId + khoảng thời gian)
                entity.HasIndex(e => new { e.VehicleId, e.DepartureTime });
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.HasQueryFilter(e => !e.IsDeleted);

                entity.HasOne(s => s.Route)
                      .WithMany()
                      .HasForeignKey(s => s.RouteId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.Vehicle)
                      .WithMany()
                      .HasForeignKey(s => s.VehicleId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ==========================================
            // 10. Cấu hình DriverAssignment
            // ==========================================
            modelBuilder.Entity<DriverAssignment>(entity =>
            {
                entity.HasKey(e => e.Id);
                // Mỗi tài xế chỉ có 1 vai trò (Primary/Secondary) trên 1 chuyến
                entity.HasIndex(e => new { e.ScheduleId, e.DriverId, e.Role }).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");

                entity.HasOne(a => a.Schedule)
                      .WithMany(s => s.DriverAssignments)
                      .HasForeignKey(a => a.ScheduleId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(a => a.Driver)
                      .WithMany(d => d.Assignments)
                      .HasForeignKey(a => a.DriverId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }

        // ========================================================
        // Tự động xử lý IAuditable, ISoftDelete và Ghi Audit Trail
        // ========================================================
        public override int SaveChanges()
        {
            ApplyAuditAndSoftDelete();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAuditAndSoftDelete();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyAuditAndSoftDelete()
        {
            string currentUser = UserSession.CurrentUsername;
            string currentRole = UserSession.CurrentRole;
            string currentIp = UserSession.CurrentIpAddress;
            DateTime now = DateTime.UtcNow;

            var entries = ChangeTracker.Entries().ToList();
            var auditEntries = new List<AuditLog>();

            foreach (var entry in entries)
            {
                // Bỏ qua bảng AuditLog để tránh lặp vô tận
                if (entry.Entity is AuditLog)
                    continue;

                // 1. Xử lý IAuditable
                if (entry.Entity is IAuditable auditable)
                {
                    if (entry.State == EntityState.Added)
                    {
                        auditable.CreatedAt = now;
                        if (string.IsNullOrWhiteSpace(auditable.CreatedBy))
                        {
                            auditable.CreatedBy = currentUser;
                        }
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        auditable.UpdatedAt = now;
                        var updatedByProp = entry.Property(nameof(IAuditable.UpdatedBy));
                        if (!updatedByProp.IsModified || string.IsNullOrWhiteSpace(auditable.UpdatedBy))
                        {
                            auditable.UpdatedBy = currentUser;
                        }
                    }
                }

                // 2. Xử lý ISoftDelete khi xóa
                if (entry.Entity is ISoftDelete softDelete && entry.State == EntityState.Deleted)
                {
                    entry.State = EntityState.Modified;
                    softDelete.IsDeleted = true;
                    softDelete.DeletedAt = now;
                    softDelete.DeletedBy = currentUser;
                }

                // 3. Tự động ghi nhận lịch sử chỉnh sửa dữ liệu vào AuditLog
                if (entry.State == EntityState.Added || entry.State == EntityState.Modified || entry.State == EntityState.Deleted)
                {
                    string entityName = entry.Entity.GetType().Name;
                    string action = entry.State switch
                    {
                        EntityState.Added => "Thêm",
                        EntityState.Modified => (entry.Entity is ISoftDelete sd && sd.IsDeleted) ? "Xóa mềm" : "Sửa",
                        EntityState.Deleted => "Xóa cứng",
                        _ => entry.State.ToString()
                    };

                    string? recordId = null;
                    var keyProperty = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey());
                    if (keyProperty != null)
                    {
                        recordId = keyProperty.CurrentValue?.ToString();
                    }

                    var oldDict = new Dictionary<string, object?>();
                    var newDict = new Dictionary<string, object?>();

                    foreach (var prop in entry.Properties)
                    {
                        if (prop.Metadata.IsPrimaryKey() || prop.Metadata.Name == "PasswordHash")
                            continue;

                        if (entry.State == EntityState.Modified && prop.IsModified)
                        {
                            oldDict[prop.Metadata.Name] = prop.OriginalValue;
                            newDict[prop.Metadata.Name] = prop.CurrentValue;
                        }
                        else if (entry.State == EntityState.Added)
                        {
                            newDict[prop.Metadata.Name] = prop.CurrentValue;
                        }
                        else if (entry.State == EntityState.Deleted)
                        {
                            oldDict[prop.Metadata.Name] = prop.OriginalValue;
                        }
                    }

                    if (oldDict.Count > 0 || newDict.Count > 0)
                    {
                        auditEntries.Add(new AuditLog
                        {
                            UserId = UserSession.CurrentUserId,
                            Username = currentUser,
                            Role = currentRole,
                            Action = action,
                            EntityName = entityName,
                            RecordId = recordId,
                            OldValues = oldDict.Count > 0 ? JsonSerializer.Serialize(oldDict) : null,
                            NewValues = newDict.Count > 0 ? JsonSerializer.Serialize(newDict) : null,
                            IpAddress = currentIp,
                            Timestamp = now,
                            Details = $"Người dùng [{currentUser}] thực hiện [{action}] trên [{entityName}] ID #{recordId ?? "Mới"}"
                        });
                    }
                }
            }

            if (auditEntries.Count > 0)
            {
                AuditLogs.AddRange(auditEntries);
            }
        }
    }
}