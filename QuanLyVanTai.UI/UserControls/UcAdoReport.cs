using Core.Configs;
using Core.DTOs;
using Core.Helpers;
using Core.Logging;
using Core.Security;
using FontAwesome.Sharp;
using Microsoft.Extensions.Configuration;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL.Repositories;

namespace QuanLyVanTai.UI.UserControls
{
    /// <summary>
    /// UserControl "Báo cáo doanh thu (ADO.NET)" — minh họa truy vấn bằng
    /// <b>ADO.NET thuần</b> (SqlCommand / SqlDataReader / SqlDataAdapter)
    /// để đối chiếu với EF Core theo yêu cầu Chương 7.
    /// </summary>
    public partial class UcAdoReport : UserControl
    {
        private readonly IReportAdoService _reportService;
        private CancellationTokenSource _cts = new();

        // ─────────────────────────────────────────────────────────────────────
        //  Constructor — lấy connection string từ appsettings.json
        // ─────────────────────────────────────────────────────────────────────
        public UcAdoReport()
        {
            InitializeComponent();

            // Designer guard
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime || DesignMode)
                return;

            SetupUi();

            // Đọc connection string giống Program.cs
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            string connStr = DpapiProtector.Resolve(
                config.GetConnectionString("DefaultConnection")
                ?? "Server=.;Database=QuanLyVanTaiDb;Trusted_Connection=True;TrustServerCertificate=True;");

            // Khởi tạo theo dependency chain: Repository → Service
            var repo    = new ReportAdoRepository(connStr);
            _reportService = new ReportAdoService(repo);

            // Preset: 12 tháng gần nhất
            dtpFrom.Value = DateTime.Today.AddMonths(-11).AddDays(1 - DateTime.Today.Day); // đầu tháng -11
            dtpTo.Value   = DateTime.Today;

            _ = LoadReportAsync();
        }

        private void SetupUi()
        {
            this.Font = ThemeConfig.MainFont;
            this.BackColor = ThemeConfig.BackgroundColor;

            ThemeConfig.StyleButton(btnLoad, ButtonRole.Primary, IconChar.Search);
            ThemeConfig.StyleButton(btnCancelLoad, ButtonRole.Danger, IconChar.Stop);
            btnCancelLoad.Enabled = false;
            btnCancelLoad.Click += (_, _) => _cts.Cancel();
            ThemeConfig.StyleDataGridView(dgvMonthly, rowHeight: 34, headerHeight: 38);
            ThemeConfig.StyleDataGridView(dgvRoutes, rowHeight: 34, headerHeight: 38);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // SplitterDistance/MinSize chỉ đặt được khi SplitContainer đã có kích thước thật,
            // nếu đặt trong InitializeComponent sẽ ném InvalidOperationException.
            int width = splitMain.Width;
            if (width <= 0)
                return;

            int target = Math.Min(420, width / 2);
            int minSize = Math.Min(280, Math.Max(20, target - 40));

            splitMain.Panel1MinSize = minSize;
            splitMain.Panel2MinSize = minSize;
            splitMain.SplitterDistance = Math.Clamp(target, minSize, Math.Max(minSize, width - minSize - splitMain.SplitterWidth));
        }

        // ─────────────────────────────────────────────────────────────────────
        //  Sự kiện bộ lọc
        // ─────────────────────────────────────────────────────────────────────
        private async void BtnLoad_Click(object sender, EventArgs e)
            => await LoadReportAsync();

        // ─────────────────────────────────────────────────────────────────────
        //  Nạp dữ liệu — async, có ProgressBar, không đóng băng UI
        // ─────────────────────────────────────────────────────────────────────
        private static readonly TimeSpan ReportTimeout = TimeSpan.FromSeconds(60);

        private async Task LoadReportAsync()
        {
            // Hủy request cũ nếu đang chạy
            _cts.Cancel();
            _cts = new CancellationTokenSource();
            var userCts = _cts;
            var ct = userCts.Token;

            SetLoadingState(true);

            // Timeout: nếu truy vấn chạy quá lâu sẽ tự hủy mềm qua CancellationToken
            using var timeoutCts = new CancellationTokenSource(ReportTimeout);
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(ct, timeoutCts.Token);
            var linkedToken = linkedCts.Token;

            try
            {
                var from = dtpFrom.Value.Date;
                var to   = dtpTo.Value.Date;

                if (from > to)
                {
                    MessageBox.Show("Ngày bắt đầu phải nhỏ hơn ngày kết thúc.",
                        "Lỗi bộ lọc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Gọi 3 phương thức ADO.NET song song (có thể hủy hoặc hết thời gian chờ)
                var monthlyTask = _reportService.GetMonthlyRevenueAsync(from, to, linkedToken);
                var routeTask   = _reportService.GetRevenueByRouteAsync(from, to, linkedToken);
                var totalTask   = _reportService.GetTotalRevenueAsync(from, to, linkedToken);

                await Task.WhenAll(monthlyTask, routeTask, totalTask);

                if (linkedToken.IsCancellationRequested) return;

                var monthly = await monthlyTask;
                var routes  = await routeTask;
                decimal total = await totalTask;

                // ── Binding vào DataGridView ──────────────────────────────────────

                // Bảng 1: doanh thu theo tháng
                dgvMonthly.DataSource = monthly.Select(m => new
                {
                    m.MonthLabel,
                    DoanhThu  = m.Revenue.ToString("N0") + " ₫",
                    SoVe      = m.TicketCount,
                    TrungBinh = m.TicketCount > 0
                                ? (m.Revenue / m.TicketCount).ToString("N0") + " ₫"
                                : "—"
                }).ToList();

                // Bảng 2: doanh thu theo tuyến
                dgvRoutes.DataSource = routes.Select(r => new
                {
                    r.RouteCode,
                    r.RouteName,
                    DoanhThu = r.Revenue.ToString("N0") + " ₫",
                    SoVe     = r.TicketCount
                }).ToList();

                // Tiêu đề cột: DataSource là anonymous type nên phải dịch thủ công
                dgvMonthly.Columns["MonthLabel"]!.HeaderText = UiTranslator.Translate("Tháng");
                dgvMonthly.Columns["DoanhThu"]!.HeaderText = UiTranslator.Translate("Doanh thu");
                dgvMonthly.Columns["SoVe"]!.HeaderText = UiTranslator.Translate("Số vé");
                dgvMonthly.Columns["TrungBinh"]!.HeaderText = UiTranslator.Translate("Trung bình");
                dgvRoutes.Columns["RouteCode"]!.HeaderText = UiTranslator.Translate("Mã tuyến");
                dgvRoutes.Columns["RouteName"]!.HeaderText = UiTranslator.Translate("Tên tuyến");
                dgvRoutes.Columns["DoanhThu"]!.HeaderText = UiTranslator.Translate("Doanh thu");
                dgvRoutes.Columns["SoVe"]!.HeaderText = UiTranslator.Translate("Số vé");

                // Tổng
                lblTotal.Text = string.Format(
                    UiTranslator.Translate("Tổng doanh thu (ADO.NET): {0:N0} ₫"), total);

                // Ghi chú kỹ thuật
                lblNote.Text = string.Format(
                    UiTranslator.Translate("✅  Truy vấn bằng SqlCommand + SqlDataReader (doanh thu tháng) và SqlDataAdapter + DataTable (theo tuyến). Khoảng: {0} → {1}. Cập nhật lúc {2}."),
                    from.ToString("dd/MM/yyyy"), to.ToString("dd/MM/yyyy"), DateTime.Now.ToString("HH:mm:ss"));
            }
            catch (OperationCanceledException)
            {
                if (timeoutCts.IsCancellationRequested && !userCts.IsCancellationRequested)
                {
                    LoggerService.Warning("Truy vấn báo cáo ADO.NET bị hủy do quá thời gian chờ {Seconds} giây.", ReportTimeout.TotalSeconds);
                    lblNote.Text = string.Format(
                        UiTranslator.Translate("⏱️ Truy vấn đã bị hủy do quá thời gian chờ ({0} giây). Hãy thu hẹp khoảng ngày và thử lại."),
                        ReportTimeout.TotalSeconds);
                }
                else
                {
                    lblNote.Text = UiTranslator.Translate("⏹️ Đã hủy truy vấn theo yêu cầu.");
                }
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi truy vấn báo cáo ADO.NET.");
                MessageBox.Show($"Lỗi truy vấn ADO.NET:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblNote.Text = $"❌ Lỗi: {ex.Message}";
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void SetLoadingState(bool loading)
        {
            progressBar.Visible    = loading;
            btnLoad.Enabled        = !loading;
            btnCancelLoad.Enabled  = loading;
            dtpFrom.Enabled        = !loading;
            dtpTo.Enabled          = !loading;
        }
    }
}
