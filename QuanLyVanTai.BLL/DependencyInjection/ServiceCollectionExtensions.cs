using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL;
using QuanLyVanTai.DAL.Repositories;

namespace QuanLyVanTai.BLL.DependencyInjection
{
    /// <summary>
    /// Đăng ký toàn bộ repository (DAL) và service (BLL) vào DI container.
    /// UI chỉ phụ thuộc vào interface, không tự khởi tạo tầng dữ liệu.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddQuanLyVanTaiServices(
            this IServiceCollection services,
            string connectionString,
            AiChatbotConfig? chatbotConfig = null,
            EmailSettingsDto? emailSettings = null)
        {
            ArgumentNullException.ThrowIfNull(services);
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string không được để trống.", nameof(connectionString));

            services.AddSingleton(_ =>
            {
                var builder = new DbContextOptionsBuilder<AppDbContext>();
                builder.UseSqlServer(connectionString);
                return builder.Options;
            });
            services.AddTransient(sp => new AppDbContext(sp.GetRequiredService<DbContextOptions<AppDbContext>>()));
            services.AddTransient<Func<AppDbContext>>(sp => () => sp.GetRequiredService<AppDbContext>());

            AddRepositories(services, connectionString);
            AddServices(services, chatbotConfig, emailSettings);
            return services;
        }

        private static void AddRepositories(IServiceCollection services, string connectionString)
        {
            services.AddTransient<IRouteRepository>(sp => new RouteRepository(sp.GetRequiredService<AppDbContext>()));
            services.AddTransient<IScheduleRepository>(sp => new ScheduleRepository(sp.GetRequiredService<AppDbContext>()));
            services.AddTransient<IStationRepository>(sp => new StationRepository(sp.GetRequiredService<AppDbContext>()));
            services.AddTransient<IVehicleRepository>(sp => new VehicleRepository(sp.GetRequiredService<AppDbContext>()));
            services.AddTransient<IDriverRepository>(sp => new DriverRepository(sp.GetRequiredService<AppDbContext>()));
            services.AddTransient<IReportAdoRepository>(_ => new ReportAdoRepository(connectionString));
        }

        private static void AddServices(
            IServiceCollection services,
            AiChatbotConfig? chatbotConfig,
            EmailSettingsDto? emailSettings)
        {
            // Các service có interface nghiệp vụ
            services.AddTransient<INotificationHistoryService>(sp =>
                new NotificationHistoryService(() => sp.GetRequiredService<AppDbContext>()));
            services.AddTransient<ISmsSenderService>(sp =>
                new SmsSenderService(
                    SmsSenderService.LoadSettings(),
                    null,
                    sp.GetRequiredService<INotificationHistoryService>()));
            services.AddTransient<IEmailService>(sp =>
                new EmailService(
                    emailSettings ?? EmailService.LoadSettings(),
                    sp.GetRequiredService<INotificationHistoryService>()));
            services.AddTransient<IAuthService>(sp =>
                new AuthService(
                    sp.GetRequiredService<AppDbContext>(),
                    sp.GetRequiredService<IEmailService>(),
                    sp.GetRequiredService<ISmsSenderService>()));
            services.AddTransient<IDashboardService>(sp => new DashboardService(() => sp.GetRequiredService<AppDbContext>()));
            services.AddTransient<IReportAdoService>(sp => new ReportAdoService(sp.GetRequiredService<IReportAdoRepository>()));
            services.AddTransient<IAiChatbotService>(_ =>
                new AiChatbotService(chatbotConfig ?? new AiChatbotConfig { Provider = "Gemini", ApiKey = "offline" }));

            // Hai cổng thanh toán cùng implement IPaymentGatewayService -> phân biệt bằng key
            services.AddKeyedSingleton("VNPay", (_, _) =>
            {
                var config = new VnPayConfig();
                return HttpClientHelper.GetSharedGatewayHelper("VNPay", config.QueryUrl);
            });
            services.AddKeyedSingleton("MoMo", (_, _) =>
            {
                var config = new MoMoConfig();
                return HttpClientHelper.GetSharedGatewayHelper("MoMo", config.BaseUrl);
            });
            services.AddKeyedTransient<IPaymentGatewayService>("VNPay", (sp, _) =>
                new VnPayGatewayService(
                    new VnPayConfig(),
                    null,
                    sp.GetRequiredKeyedService<HttpClientHelper>("VNPay")));
            services.AddKeyedTransient<IPaymentGatewayService>("MoMo", (sp, _) =>
                new MoMoGatewayService(
                    new MoMoConfig(),
                    null,
                    sp.GetRequiredKeyedService<HttpClientHelper>("MoMo")));

            // Các service nghiệp vụ cụ thể
            services.AddTransient<AccountService>();
            services.AddTransient<AuditLogService>(sp => new AuditLogService(sp.GetRequiredService<AppDbContext>()));
            services.AddTransient<CustomerBookingService>(sp => new CustomerBookingService(sp.GetRequiredService<AppDbContext>()));
            services.AddTransient<PassengerCheckInService>(sp => new PassengerCheckInService(sp.GetRequiredService<AppDbContext>()));
            services.AddTransient<PaymentService>(sp => new PaymentService(sp.GetRequiredService<AppDbContext>()));
            services.AddTransient<PermissionService>(sp => new PermissionService(sp.GetRequiredService<AppDbContext>()));
            services.AddTransient<PromotionService>();
            services.AddTransient<RevenueReportPdfExportService>();
            services.AddTransient<RouteExcelService>();
            services.AddTransient<RouteJsonExportService>(sp =>
                new RouteJsonExportService(sp.GetRequiredService<RouteManagementService>()));
            services.AddTransient<RouteManagementService>(sp => new RouteManagementService(sp.GetRequiredService<AppDbContext>()));
            services.AddTransient<RouteMapService>(sp =>
                new RouteMapService(() => sp.GetRequiredService<AppDbContext>()));
            services.AddTransient<ScheduleService>(sp => new ScheduleService(sp.GetRequiredService<AppDbContext>()));
            services.AddTransient<SeatMapService>();
            services.AddTransient<StationManagementService>();
            services.AddTransient<TicketPdfExportService>();
            services.AddTransient<TicketService>(sp => new TicketService(sp.GetRequiredService<AppDbContext>()));
            services.AddTransient<VehicleManagementService>();
        }
    }
}
