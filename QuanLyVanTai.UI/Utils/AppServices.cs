using Microsoft.Extensions.DependencyInjection;

namespace QuanLyVanTai.UI.Utils
{
    /// <summary>
    /// Cầu nối để Form/UserControl lấy service từ DI container mà không tự new,
    /// đồng thời giữ constructor không tham số cho Visual Studio Designer.
    /// </summary>
    public static class AppServices
    {
        private static IServiceProvider? _provider;

        public static void Initialize(IServiceProvider provider)
        {
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        }

        public static T GetRequiredService<T>() where T : notnull
        {
            if (_provider == null)
                throw new InvalidOperationException("DI container chưa được khởi tạo trong Program.Main.");

            return _provider.GetRequiredService<T>();
        }
    }
}
