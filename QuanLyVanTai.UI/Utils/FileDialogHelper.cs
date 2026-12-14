using Core.Helpers;

namespace QuanLyVanTai.UI.Utils
{
    /// <summary>
    /// Tiện ích dùng chung cho OpenFileDialog / SaveFileDialog / FolderBrowserDialog:
    /// nhớ thư mục làm việc gần nhất theo từng nghiệp vụ và kiểm tra file trước khi import.
    /// </summary>
    public static class FileDialogHelper
    {
        public static void ApplyLastDirectory(FileDialog dialog, string key)
        {
            string? dir = SessionManager.GetLastDirectory(key);
            if (!string.IsNullOrWhiteSpace(dir) && Directory.Exists(dir))
                dialog.InitialDirectory = dir;
        }

        public static void ApplyLastDirectory(FolderBrowserDialog dialog, string key)
        {
            string? dir = SessionManager.GetLastDirectory(key);
            if (!string.IsNullOrWhiteSpace(dir) && Directory.Exists(dir))
            {
                dialog.InitialDirectory = dir;
                dialog.SelectedPath = dir;
            }
        }

        public static void RememberDirectory(string key, string? fileOrFolderPath)
        {
            if (string.IsNullOrWhiteSpace(fileOrFolderPath))
                return;

            string? dir = File.Exists(fileOrFolderPath)
                ? Path.GetDirectoryName(fileOrFolderPath)
                : Directory.Exists(fileOrFolderPath) ? fileOrFolderPath : Path.GetDirectoryName(fileOrFolderPath);

            if (!string.IsNullOrWhiteSpace(dir))
                SessionManager.SetLastDirectory(key, dir);
        }

        /// <summary>
        /// Kiểm tra file sắp import: tồn tại, đúng phần mở rộng, đọc được và không bị khóa.
        /// Trả về null nếu hợp lệ, ngược lại trả về thông báo lỗi cụ thể cho người dùng.
        /// </summary>
        public static string? ValidateImportFile(string filePath, string allowedExtension = ".xlsx")
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return "Đường dẫn file không hợp lệ.";

            if (!File.Exists(filePath))
                return $"File không tồn tại hoặc đã bị di chuyển:\n{filePath}";

            if (!filePath.EndsWith(allowedExtension, StringComparison.OrdinalIgnoreCase))
                return $"Chỉ hỗ trợ file định dạng {allowedExtension}.\nFile đã chọn: {Path.GetFileName(filePath)}";

            try
            {
                // Mở độc quyền để phát hiện file đang bị chương trình khác (Excel, WPS...) giữ khóa
                using var stream = File.Open(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException)
            {
                return $"File đang được mở hoặc bị khóa bởi chương trình khác (ví dụ Microsoft Excel).\n" +
                       $"Vui lòng đóng file rồi thử lại:\n{Path.GetFileName(filePath)}";
            }
            catch (UnauthorizedAccessException)
            {
                return $"Không có quyền đọc/ghi file:\n{filePath}";
            }

            return null;
        }
    }
}
