using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyVanTai.BLL.DependencyInjection;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL;
using QuanLyVanTai.DAL.Models;
using QuanLyVanTai.DAL.Repositories;

namespace QuanLyVanTai.Tests.BLL;

public class DependencyInjectionTests
{
    private const string DummyConnectionString =
        "Server=.;Database=QuanLyVanTai_Test;Trusted_Connection=True;TrustServerCertificate=True;";

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddQuanLyVanTaiServices(DummyConnectionString);
        return services.BuildServiceProvider();
    }

    [Fact]
    public void AddQuanLyVanTaiServices_EmptyConnectionString_Throws()
    {
        var services = new ServiceCollection();
        Assert.Throws<ArgumentException>(() => services.AddQuanLyVanTaiServices("   "));
    }

    [Fact]
    public void Container_ResolvesAllRepositoryInterfaces()
    {
        using var provider = BuildProvider();

        Assert.IsType<RouteRepository>(provider.GetRequiredService<IRouteRepository>());
        Assert.IsType<ScheduleRepository>(provider.GetRequiredService<IScheduleRepository>());
        Assert.IsType<StationRepository>(provider.GetRequiredService<IStationRepository>());
        Assert.IsType<VehicleRepository>(provider.GetRequiredService<IVehicleRepository>());
        Assert.IsType<DriverRepository>(provider.GetRequiredService<IDriverRepository>());
        Assert.IsType<ReportAdoRepository>(provider.GetRequiredService<IReportAdoRepository>());
    }

    [Fact]
    public void Container_ResolvesServiceInterfaces()
    {
        using var provider = BuildProvider();

        Assert.IsType<AuthService>(provider.GetRequiredService<IAuthService>());
        Assert.IsType<DashboardService>(provider.GetRequiredService<IDashboardService>());
        Assert.IsType<ReportAdoService>(provider.GetRequiredService<IReportAdoService>());
        Assert.IsType<EmailService>(provider.GetRequiredService<IEmailService>());
        Assert.IsType<AiChatbotService>(provider.GetRequiredService<IAiChatbotService>());
    }

    [Fact]
    public void Container_ResolvesKeyedPaymentGateways()
    {
        using var provider = BuildProvider();

        Assert.IsType<VnPayGatewayService>(provider.GetRequiredKeyedService<IPaymentGatewayService>("VNPay"));
        Assert.IsType<MoMoGatewayService>(provider.GetRequiredKeyedService<IPaymentGatewayService>("MoMo"));
    }

    [Fact]
    public void Container_ResolvesConcreteBusinessServices()
    {
        using var provider = BuildProvider();

        Assert.IsType<TicketService>(provider.GetRequiredService<TicketService>());
        Assert.IsType<ScheduleService>(provider.GetRequiredService<ScheduleService>());
        Assert.IsType<RouteManagementService>(provider.GetRequiredService<RouteManagementService>());
        Assert.IsType<StationManagementService>(provider.GetRequiredService<StationManagementService>());
        Assert.IsType<VehicleManagementService>(provider.GetRequiredService<VehicleManagementService>());
        Assert.IsType<PromotionService>(provider.GetRequiredService<PromotionService>());
        Assert.IsType<PaymentService>(provider.GetRequiredService<PaymentService>());
        Assert.IsType<RouteMapService>(provider.GetRequiredService<RouteMapService>());
    }

    [Fact]
    public void Container_ResolvesAppDbContextWithConfiguredConnectionString()
    {
        using var provider = BuildProvider();

        using var db = provider.GetRequiredService<AppDbContext>();
        Assert.Contains("QuanLyVanTai_Test", db.Database.GetDbConnection().ConnectionString);
    }

    [Fact]
    public void Container_TransientServicesReturnNewInstances()
    {
        using var provider = BuildProvider();

        var first = provider.GetRequiredService<IRouteRepository>();
        var second = provider.GetRequiredService<IRouteRepository>();

        Assert.NotSame(first, second);
    }
}
