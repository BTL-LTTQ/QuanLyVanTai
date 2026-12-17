using Core.Helpers;
using Core.Logging;
using Core.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuanLyVanTai.BLL.DependencyInjection;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL;
using QuanLyVanTai.UI.Forms;
using QuanLyVanTai.UI.Utils;

namespace QuanLyVanTai.UI
{
    internal static class Program
    {
        private static readonly string[][] SensitiveConfigPaths =
        [
            ["ConnectionStrings", "DefaultConnection"],
            ["PaymentGateways", "VNPay", "HashSecret"],
            ["PaymentGateways", "MoMo", "AccessKey"],
            ["PaymentGateways", "MoMo", "SecretKey"],
            ["AiChatbot", "ApiKey"],
            ["AiChatbot", "OpenAI", "ApiKey"]
        ];

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // 0. Tùy chọn bảo mật: mã hóa / giải mã các giá trị nhạy cảm trong appsettings.json bằng DPAPI
            //    Chạy: QuanLyVanTai.UI.exe --protect-config | --unprotect-config
            if (TryHandleConfigProtection(args))
                return;

            // 1. Đọc appsettings.json để lấy đường dẫn thư mục Log
            var bootstrapConfig = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
                .Build();

            string logDir = bootstrapConfig["Logging:LogDirectory"] ?? "Logs";
            if (!Path.IsPathRooted(logDir))
                logDir = Path.Combine(AppContext.BaseDirectory, logDir);

            // 2. Khởi tạo Serilog ghi log hệ thống tự động vào file và console
            LoggerService.Initialize(logDir);

            try
            {
                // 2. Thiết lập Windows Forms và Cơ chế bắt lỗi toàn cục (Global Exception Handler)
                ApplicationConfiguration.Initialize();
                GlobalExceptionHandler.Initialize();

                LoggerService.Info("Đang khởi động ứng dụng Quản Lý Vận Tải...");

                // 3. Nạp tùy chọn ngôn ngữ đã lưu của người dùng (Part 3)
                var prefs = SessionManager.LoadPreferences();
                if (!string.IsNullOrEmpty(prefs.Language))
                {
                    CultureHelper.SetCulture(prefs.Language, savePreference: false);
                }

                // Dịch toàn bộ giao diện theo ngôn ngữ đang chọn
                UiTranslator.Initialize();

                // 4. Đọc file appsettings.json
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                // Lấy Connection String (tự động giải mã DPAPI nếu giá trị có tiền tố "ENC:")
                var rawConnectionString = configuration.GetConnectionString("DefaultConnection");
                if (string.IsNullOrWhiteSpace(rawConnectionString))
                    throw new InvalidOperationException("Thiếu cấu hình ConnectionStrings:DefaultConnection trong appsettings.json.");

                var connectionString = DpapiProtector.Resolve(rawConnectionString);

                // Cấu hình Entity Framework Core sử dụng SQL Server
                var options = new DbContextOptionsBuilder<AppDbContext>()
                    .UseSqlServer(connectionString)
                    .Options;

                // Áp dụng Migration để tạo Database và toàn bộ bảng nếu chưa có.
                // Chỉ dùng duy nhất cơ chế Migration (không trộn với EnsureCreated) để lịch sử
                // __EFMigrationsHistory luôn được ghi nhận và các bảng mới luôn được tạo.
                try
                {
                    using (var db = new AppDbContext(options))
                    {
                        var pendingMigrations = db.Database.GetPendingMigrations().ToList();
                        if (pendingMigrations.Count > 0)
                        {
                            LoggerService.Info(
                                "Phát hiện {Count} bản cập nhật lược đồ CSDL (Migration) cần áp dụng cho v{Version}: {Migrations}",
                                pendingMigrations.Count,
                                UpdateCheckService.GetCurrentApplicationVersion(typeof(Program).Assembly),
                                string.Join(", ", pendingMigrations));
                        }

                        db.Database.Migrate();

                        var appliedMigrations = db.Database.GetAppliedMigrations().ToList();
                        LoggerService.Info(
                            "Đồng bộ Migration hoàn tất ({AppliedCount} migration đã áp dụng; bản hiện hành: {LatestMigration}).",
                            appliedMigrations.Count,
                            appliedMigrations.LastOrDefault() ?? "None");

                        DatabaseSeeder.SeedSampleData(db);
                    }

                    LoggerService.Info("Kết nối và cập nhật cơ sở dữ liệu thành công.");
                }
                catch (Exception ex)
                {
                    LoggerService.Error(ex, "Lỗi khi khởi tạo hoặc kết nối CSDL SQL Server.");

                    MessageBox.Show(
                        $"Không thể khởi tạo hoặc kết nối CSDL SQL Server:\n{ex.Message}\n\nVui lòng kiểm tra lại chuỗi kết nối trong appsettings.json và đảm bảo SQL Server đang chạy.",
                        "Lỗi Cơ Sở Dữ Liệu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                // 5. Cấu hình DI container: đăng ký Repository (DAL) + Service (BLL)
                var services = new ServiceCollection();
                services.AddQuanLyVanTaiServices(connectionString, ConfigReader.GetAiChatbotConfig());
                using var serviceProvider = services.BuildServiceProvider();
                AppServices.Initialize(serviceProvider);

                // 6. Vòng lặp xác thực người dùng (Login -> Main -> Logout -> Login)
                bool updateCheckStarted = false;
                while (true)
                {
                    using (var authForm = new FrmAuth())
                    {
                        if (!updateCheckStarted)
                        {
                            updateCheckStarted = true;
                            authForm.Shown += (_, _) => StartBackgroundUpdateCheck(configuration);
                        }

                        var authResult = authForm.ShowDialog();
                        if (authResult != DialogResult.OK)
                        {
                            // Người dùng đóng form đăng nhập mà không xác thực thành công -> Thoát ứng dụng
                            break;
                        }
                    }

                    // Nếu đăng nhập thành công -> Mở FormMain
                    if (SessionManager.IsLoggedIn)
                    {
                        LoggerService.Info("Người dùng [{Username}] ({Role}) đã đăng nhập vào hệ thống.", 
                            SessionManager.CurrentUser?.Username ?? "Guest", 
                            SessionManager.CurrentUser?.Role ?? "Unknown");

                        string role = SessionManager.CurrentUser?.Role ?? string.Empty;

                        // Khách hàng: Mở FormMain_KhachHang (đặt vé, lịch sử vé của tôi)
                        if (string.Equals(role, SystemRoles.Customer, StringComparison.OrdinalIgnoreCase) ||
                            role.Contains("khách hàng", StringComparison.OrdinalIgnoreCase))
                        {
                            Application.Run(new FormMain_KhachHang());
                        }
                        // Nhân viên bán vé: Mở FormMain_NhanVien (bán vé quầy, quản lý vé, check-in QR)
                        else if (string.Equals(role, SystemRoles.TicketStaff, StringComparison.OrdinalIgnoreCase) ||
                                 role.Contains("bán vé", StringComparison.OrdinalIgnoreCase))
                        {
                            Application.Run(new FormMain_NhanVien());
                        }
                        else
                        {
                            // Quản lý: Mở FormMain (toàn quyền theo phân quyền)
                            Application.Run(new FormMain());
                        }

                        // Khi FormMain đóng:
                        // Nếu session đã bị xóa (do người dùng bấm Đăng xuất) -> quay lại mở FrmAuth
                        // Nếu session vẫn còn (người dùng bấm nút X tắt ứng dụng) -> thoát vòng lặp
                        if (SessionManager.IsLoggedIn)
                        {
                            break;
                        }
                    }
                    else
                    {
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerService.Fatal(ex, "Ngoại lệ nghiêm trọng chưa được xử lý tại điểm vào Main()");
                MessageBox.Show(
                    $"Ứng dụng gặp sự cố nghiêm trọng:\n{ex.Message}\nChi tiết đã được ghi vào file log.",
                    "Lỗi Nghiêm Trọng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Đảm bảo đẩy toàn bộ log xuống đĩa trước khi tiến trình tắt hoàn toàn
                LoggerService.CloseAndFlush();
            }
        }

        /// <summary>
        /// Xử lý tham số dòng lệnh --protect-config / --unprotect-config:
        /// mã hóa (hoặc giải mã) chuỗi kết nối và các khóa thanh toán/AI trong appsettings.json bằng Windows DPAPI.
        /// </summary>
        private static bool TryHandleConfigProtection(string[] args)
        {
            bool protect = args.Any(a => a.Equals("--protect-config", StringComparison.OrdinalIgnoreCase));
            bool unprotect = args.Any(a => a.Equals("--unprotect-config", StringComparison.OrdinalIgnoreCase));
            if (!protect && !unprotect)
                return false;

            string configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            try
            {
                var root = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(configPath))?.AsObject()
                    ?? throw new InvalidOperationException("Không đọc được appsettings.json.");

                foreach (var path in SensitiveConfigPaths)
                {
                    if (!TryGetConfigValue(root, path, out var parent, out var key))
                        continue;

                    string? current = parent![key!]?.GetValue<string>();
                    if (string.IsNullOrWhiteSpace(current))
                        continue;

                    if (protect)
                    {
                        if (current.StartsWith("YOUR_", StringComparison.OrdinalIgnoreCase))
                            continue;
                        if (!DpapiProtector.IsProtected(current))
                            parent[key!] = DpapiProtector.Protect(current);
                    }
                    else if (DpapiProtector.IsProtected(current))
                    {
                        parent[key!] = DpapiProtector.Unprotect(current);
                    }
                }

                File.WriteAllText(configPath, root.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
                string message = protect
                    ? "Đã mã hóa chuỗi kết nối và các khóa thanh toán/AI bằng Windows DPAPI (CurrentUser)."
                    : "Đã giải mã chuỗi kết nối và các khóa thanh toán/AI về dạng rõ.";
                MessageBox.Show(message + "\n\nFile: " + configPath,
                    "Cấu hình bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xử lý bảo mật cấu hình:\n" + ex.Message, "Lỗi cấu hình",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return true;
        }

        private static bool TryGetConfigValue(
            System.Text.Json.Nodes.JsonObject root,
            string[] path,
            out System.Text.Json.Nodes.JsonObject? parent,
            out string? key)
        {
            System.Text.Json.Nodes.JsonObject current = root;
            for (int i = 0; i < path.Length - 1; i++)
            {
                if (current[path[i]] is not System.Text.Json.Nodes.JsonObject next)
                {
                    parent = null;
                    key = null;
                    return false;
                }
                current = next;
            }

            parent = current;
            key = path[^1];
            return current.ContainsKey(key);
        }

        /// <summary>
        /// Kiểm tra phiên bản mới chạy nền sau khi màn hình đăng nhập đã hiển thị,
        /// tuyệt đối không làm chậm khởi động và chỉ thông báo khi có bản mới hơn.
        /// </summary>
        private static void StartBackgroundUpdateCheck(IConfiguration configuration)
        {
            _ = RunBackgroundUpdateCheckAsync(configuration);
        }

        private static async Task RunBackgroundUpdateCheckAsync(IConfiguration configuration)
        {
            try
            {
                var section = configuration.GetSection("UpdateCheck");
                bool enabled = !bool.TryParse(section["Enabled"], out bool parsedEnabled) || parsedEnabled;
                int timeoutSeconds = int.TryParse(section["TimeoutSeconds"], out int parsedTimeout) && parsedTimeout > 0
                    ? parsedTimeout
                    : 4;
                string? source = section["VersionSource"] ?? section["VersionUrl"];
                if (string.IsNullOrWhiteSpace(source))
                {
                    source = UpdateCheckOptions.DefaultVersionSourceUrl;
                }

                var options = new UpdateCheckOptions
                {
                    Enabled = enabled,
                    VersionSource = source,
                    TimeoutSeconds = timeoutSeconds
                };

                string currentAppVersion = UpdateCheckService.GetCurrentApplicationVersion(typeof(Program).Assembly);
                var result = await Task.Run(() => new UpdateCheckService().CheckForUpdateAsync(currentAppVersion, options))
                    .ConfigureAwait(false);

                if (!result.IsUpdateAvailable)
                    return;

                var targetForm = Application.OpenForms
                    .Cast<Form>()
                    .FirstOrDefault(f => f.IsHandleCreated && !f.IsDisposed);

                if (targetForm == null)
                    return;

                targetForm.BeginInvoke(new Action(() =>
                {
                    if (targetForm.IsDisposed)
                        return;

                    MessageBox.Show(
                        targetForm,
                        result.BuildUserNotificationMessage(),
                        "Thông Báo Cập Nhật Phiên Bản Mới",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }));
            }
            catch (Exception ex)
            {
                LoggerService.Info("Bỏ qua kiểm tra phiên bản mới chạy nền: {Reason}", ex.Message);
            }
        }
    }
}