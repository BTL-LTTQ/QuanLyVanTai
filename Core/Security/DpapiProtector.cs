using System.Security.Cryptography;
using System.Text;

namespace Core.Security
{
    /// <summary>
    /// Mã hóa / giải mã cấu hình nhạy cảm bằng Windows DPAPI (phạm vi CurrentUser).
    /// Giá trị đã mã hóa có tiền tố "ENC:" và được lưu dạng chuỗi Base64.
    /// </summary>
    public static class DpapiProtector
    {
        public const string Prefix = "ENC:";
        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("QuanLyVanTai.DPAPI.v1");

        public static bool IsProtected(string? value) =>
            !string.IsNullOrEmpty(value) && value.StartsWith(Prefix, StringComparison.Ordinal);

        public static string Protect(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentException("Giá trị cần mã hóa không được rỗng.", nameof(plainText));

            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] cipherBytes = ProtectedData.Protect(plainBytes, Entropy, DataProtectionScope.CurrentUser);
            return Prefix + Convert.ToBase64String(cipherBytes);
        }

        public static string Unprotect(string protectedText)
        {
            if (!IsProtected(protectedText))
                return protectedText;

            byte[] cipherBytes = Convert.FromBase64String(protectedText[Prefix.Length..]);
            byte[] plainBytes = ProtectedData.Unprotect(cipherBytes, Entropy, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(plainBytes);
        }

        /// <summary>
        /// Trả về giá trị gốc nếu chuỗi ở dạng rõ, hoặc giải mã nếu có tiền tố "ENC:".
        /// </summary>
        public static string Resolve(string value) => IsProtected(value) ? Unprotect(value) : value;
    }
}
