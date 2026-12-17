using System.Reflection;
using System.Text.Json;
using Core.Logging;

namespace QuanLyVanTai.BLL.Services
{
    /// <summary>
    /// Cấu hình nguồn kiểm tra phiên bản mới (đọc từ mục "UpdateCheck" trong appsettings.json).
    /// </summary>
    public sealed class UpdateCheckOptions
    {
        public const string DefaultVersionSourceUrl =
            "https://raw.githubusercontent.com/BTL-LTTQ/QuanLyVanTai/main/version.json";

        /// <summary>
        /// Bật/tắt tự động kiểm tra phiên bản mới khi khởi động ứng dụng.
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// URL HTTP/HTTPS hoặc đường dẫn file JSON chứa thông tin phiên bản mới nhất.
        /// Có thể ghi đè qua biến môi trường QLVT_UPDATE_SOURCE khi kiểm thử.
        /// </summary>
        public string? VersionSource { get; set; } = DefaultVersionSourceUrl;

        /// <summary>
        /// Thời gian chờ tối đa (giây) để không làm chậm hay treo ứng dụng khi mạng yếu.
        /// </summary>
        public int TimeoutSeconds { get; set; } = 4;
    }

    /// <summary>
    /// Kết quả kiểm tra phiên bản mới của ứng dụng.
    /// </summary>
    public sealed class UpdateCheckResult
    {
        public bool IsUpdateAvailable { get; init; }
        public string CurrentVersionText { get; init; } = "1.0.0";
        public string? LatestVersionText { get; init; }
        public Version? CurrentVersion { get; init; }
        public Version? LatestVersion { get; init; }
        public string? ReleaseNotes { get; init; }
        public string? DownloadUrl { get; init; }
        public string? DiagnosticMessage { get; init; }

        /// <summary>
        /// Tạo nội dung thông báo thân thiện hiển thị cho người dùng khi có phiên bản mới.
        /// </summary>
        public string BuildUserNotificationMessage()
        {
            var lines = new List<string>
            {
                $"Đã có phiên bản mới của Hệ Thống Quản Lý Vận Tải!",
                string.Empty,
                $"• Phiên bản hiện tại: v{CurrentVersionText}",
                $"• Phiên bản mới nhất: v{LatestVersionText}"
            };

            if (!string.IsNullOrWhiteSpace(ReleaseNotes))
            {
                lines.Add(string.Empty);
                lines.Add($"Nội dung cập nhật:\n{ReleaseNotes.Trim()}");
            }

            if (!string.IsNullOrWhiteSpace(DownloadUrl))
            {
                lines.Add(string.Empty);
                lines.Add($"Nguồn tải bản mới: {DownloadUrl.Trim()}");
            }

            return string.Join(Environment.NewLine, lines);
        }
    }

    /// <summary>
    /// Dịch vụ kiểm tra phiên bản mới chạy nền (hỗ trợ nguồn URL JSON hoặc đường dẫn file JSON cục bộ/mạng LAN).
    /// Mọi lỗi mạng, timeout hoặc cấu hình đều được xử lý im lặng và ghi log, không bao giờ chặn luồng khởi động.
    /// </summary>
    public sealed class UpdateCheckService
    {
        public const string EnvironmentSourceOverrideKey = "QLVT_UPDATE_SOURCE";

        private static readonly HttpClient SharedHttpClient = CreateDefaultHttpClient();
        private readonly HttpClient _httpClient;

        public UpdateCheckService(HttpClient? httpClient = null)
        {
            _httpClient = httpClient ?? SharedHttpClient;
        }

        private static HttpClient CreateDefaultHttpClient()
        {
            var client = new HttpClient
            {
                Timeout = Timeout.InfiniteTimeSpan
            };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("QuanLyVanTai-UpdateChecker/1.2");
            return client;
        }

        /// <summary>
        /// Đọc phiên bản hiện tại từ assembly đầu vào (ưu tiên InformationalVersion / AssemblyVersion).
        /// </summary>
        public static string GetCurrentApplicationVersion(Assembly? entryAssembly = null)
        {
            var asm = entryAssembly ?? Assembly.GetEntryAssembly() ?? typeof(UpdateCheckService).Assembly;

            var infoAttr = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
            if (!string.IsNullOrWhiteSpace(infoAttr))
            {
                return CleanDisplayVersion(infoAttr);
            }

            var fileAttr = asm.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version;
            if (!string.IsNullOrWhiteSpace(fileAttr))
            {
                return CleanDisplayVersion(fileAttr);
            }

            return asm.GetName().Version?.ToString(3) ?? "1.0.0";
        }

        /// <summary>
        /// Chuẩn hóa chuỗi phiên bản (ví dụ "v1.2.0+abc123" hoặc "1.2.0.0") về đối tượng Version 4 thành phần
        /// để phép so sánh 1.2.0 và 1.2.0.0 luôn cho kết quả bằng nhau chính xác.
        /// </summary>
        public static bool TryNormalizeVersion(string? rawVersion, out Version normalized, out string displayVersion)
        {
            normalized = new Version(0, 0, 0, 0);
            displayVersion = string.Empty;

            if (string.IsNullOrWhiteSpace(rawVersion))
                return false;

            string cleaned = CleanDisplayVersion(rawVersion);
            if (string.IsNullOrWhiteSpace(cleaned))
                return false;

            string numericPart = cleaned;
            int dashIdx = numericPart.IndexOf('-');
            if (dashIdx > 0)
            {
                numericPart = numericPart[..dashIdx];
            }

            var segments = numericPart.Split('.', StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length < 2 || segments.Length > 4)
                return false;

            int[] values = new int[4];
            for (int i = 0; i < segments.Length; i++)
            {
                if (!int.TryParse(segments[i], out int parsed) || parsed < 0)
                    return false;
                values[i] = parsed;
            }

            normalized = new Version(values[0], values[1], values[2], values[3]);
            displayVersion = values[3] > 0
                ? $"{values[0]}.{values[1]}.{values[2]}.{values[3]}"
                : $"{values[0]}.{values[1]}.{values[2]}";
            return true;
        }

        private static string CleanDisplayVersion(string rawVersion)
        {
            string trimmed = rawVersion.Trim();
            if (trimmed.StartsWith('v') || trimmed.StartsWith('V'))
            {
                trimmed = trimmed[1..].Trim();
            }

            int plusIdx = trimmed.IndexOf('+');
            if (plusIdx > 0)
            {
                trimmed = trimmed[..plusIdx];
            }

            return trimmed;
        }

        /// <summary>
        /// Kiểm tra phiên bản mới bất đồng bộ với timeout ngắn, không ném ngoại lệ ra ngoài.
        /// </summary>
        public async Task<UpdateCheckResult> CheckForUpdateAsync(
            string? currentVersionString = null,
            UpdateCheckOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            options ??= new UpdateCheckOptions();
            string rawCurrent = string.IsNullOrWhiteSpace(currentVersionString)
                ? GetCurrentApplicationVersion()
                : currentVersionString;

            if (!TryNormalizeVersion(rawCurrent, out var currentVersion, out string currentDisplay))
            {
                currentVersion = new Version(1, 0, 0, 0);
                currentDisplay = "1.0.0";
            }

            if (!options.Enabled)
            {
                return new UpdateCheckResult
                {
                    IsUpdateAvailable = false,
                    CurrentVersion = currentVersion,
                    CurrentVersionText = currentDisplay,
                    DiagnosticMessage = "Tính năng tự kiểm tra phiên bản đang tắt trong cấu hình."
                };
            }

            string? envOverride = Environment.GetEnvironmentVariable(EnvironmentSourceOverrideKey);
            string? source = !string.IsNullOrWhiteSpace(envOverride)
                ? envOverride.Trim()
                : options.VersionSource?.Trim();

            if (string.IsNullOrWhiteSpace(source))
            {
                return new UpdateCheckResult
                {
                    IsUpdateAvailable = false,
                    CurrentVersion = currentVersion,
                    CurrentVersionText = currentDisplay,
                    DiagnosticMessage = "Chưa cấu hình nguồn kiểm tra phiên bản (UpdateCheck:VersionSource)."
                };
            }

            int timeoutSec = Math.Clamp(options.TimeoutSeconds <= 0 ? 4 : options.TimeoutSeconds, 1, 15);
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(timeoutSec));

            try
            {
                string jsonPayload = await ReadManifestJsonAsync(source, timeoutCts.Token).ConfigureAwait(false);
                if (string.IsNullOrWhiteSpace(jsonPayload))
                {
                    LoggerService.Info("Kiểm tra phiên bản mới: nguồn [{Source}] trả về rỗng.", source);
                    return new UpdateCheckResult
                    {
                        IsUpdateAvailable = false,
                        CurrentVersion = currentVersion,
                        CurrentVersionText = currentDisplay,
                        DiagnosticMessage = "Nội dung nguồn kiểm tra phiên bản rỗng."
                    };
                }

                if (!TryParseManifest(jsonPayload, out string? latestRaw, out string? releaseNotes, out string? downloadUrl) ||
                    !TryNormalizeVersion(latestRaw, out var latestVersion, out string latestDisplay))
                {
                    LoggerService.Warning("Kiểm tra phiên bản mới: dữ liệu JSON tại [{Source}] không chứa latestVersion hợp lệ.", source);
                    return new UpdateCheckResult
                    {
                        IsUpdateAvailable = false,
                        CurrentVersion = currentVersion,
                        CurrentVersionText = currentDisplay,
                        DiagnosticMessage = "Định dạng JSON phiên bản không hợp lệ."
                    };
                }

                bool hasNewer = latestVersion > currentVersion;
                if (hasNewer)
                {
                    LoggerService.Info(
                        "Phát hiện phiên bản mới v{LatestVersion} (hiện tại v{CurrentVersion}) từ [{Source}].",
                        latestDisplay, currentDisplay, source);
                }
                else
                {
                    LoggerService.Info(
                        "Ứng dụng đang ở phiên bản mới nhất (hiện tại v{CurrentVersion}, nguồn v{LatestVersion}).",
                        currentDisplay, latestDisplay);
                }

                return new UpdateCheckResult
                {
                    IsUpdateAvailable = hasNewer,
                    CurrentVersion = currentVersion,
                    CurrentVersionText = currentDisplay,
                    LatestVersion = latestVersion,
                    LatestVersionText = latestDisplay,
                    ReleaseNotes = releaseNotes,
                    DownloadUrl = downloadUrl,
                    DiagnosticMessage = hasNewer ? "Có phiên bản mới." : "Đang dùng phiên bản mới nhất."
                };
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                LoggerService.Info("Bỏ qua kiểm tra phiên bản mới do quá thời gian chờ ({Timeout}s) tại [{Source}].", timeoutSec, source);
                return new UpdateCheckResult
                {
                    IsUpdateAvailable = false,
                    CurrentVersion = currentVersion,
                    CurrentVersionText = currentDisplay,
                    DiagnosticMessage = $"Quá thời gian chờ ({timeoutSec}s)."
                };
            }
            catch (Exception ex)
            {
                LoggerService.Info("Bỏ qua kiểm tra phiên bản mới từ [{Source}]: {Reason}", source, ex.Message);
                return new UpdateCheckResult
                {
                    IsUpdateAvailable = false,
                    CurrentVersion = currentVersion,
                    CurrentVersionText = currentDisplay,
                    DiagnosticMessage = ex.Message
                };
            }
        }

        private async Task<string> ReadManifestJsonAsync(string source, CancellationToken token)
        {
            if (Uri.TryCreate(source, UriKind.Absolute, out var uri))
            {
                if (uri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) ||
                    uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
                {
                    using var response = await _httpClient
                        .GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, token)
                        .ConfigureAwait(false);
                    response.EnsureSuccessStatusCode();
                    return await response.Content.ReadAsStringAsync(token).ConfigureAwait(false);
                }

                if (uri.Scheme.Equals(Uri.UriSchemeFile, StringComparison.OrdinalIgnoreCase))
                {
                    string filePath = uri.LocalPath;
                    if (!File.Exists(filePath))
                        throw new FileNotFoundException("Không tìm thấy file manifest phiên bản.", filePath);
                    return await File.ReadAllTextAsync(filePath, token).ConfigureAwait(false);
                }
            }

            string resolvedPath = Path.IsPathRooted(source)
                ? source
                : Path.Combine(AppContext.BaseDirectory, source);

            if (!File.Exists(resolvedPath))
                throw new FileNotFoundException("Không tìm thấy file manifest phiên bản.", resolvedPath);

            return await File.ReadAllTextAsync(resolvedPath, token).ConfigureAwait(false);
        }

        private static bool TryParseManifest(
            string json,
            out string? latestVersion,
            out string? releaseNotes,
            out string? downloadUrl)
        {
            latestVersion = null;
            releaseNotes = null;
            downloadUrl = null;

            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return false;

            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                if (prop.Value.ValueKind != JsonValueKind.String)
                    continue;

                if (prop.Name.Equals("latestVersion", StringComparison.OrdinalIgnoreCase) ||
                    prop.Name.Equals("version", StringComparison.OrdinalIgnoreCase))
                {
                    latestVersion ??= prop.Value.GetString();
                }
                else if (prop.Name.Equals("releaseNotes", StringComparison.OrdinalIgnoreCase) ||
                         prop.Name.Equals("notes", StringComparison.OrdinalIgnoreCase))
                {
                    releaseNotes ??= prop.Value.GetString();
                }
                else if (prop.Name.Equals("downloadUrl", StringComparison.OrdinalIgnoreCase) ||
                         prop.Name.Equals("url", StringComparison.OrdinalIgnoreCase))
                {
                    downloadUrl ??= prop.Value.GetString();
                }
            }

            return !string.IsNullOrWhiteSpace(latestVersion);
        }
    }
}
