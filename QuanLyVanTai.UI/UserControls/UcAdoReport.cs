using Core.Configs;
using Core.DTOs;
using Core.Helpers;
using Core.Logging;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.UI.Utils;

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
        private List<MonthlyRevenueDto>? _lastMonthly;
        private List<RouteRevenueAdoDto>? _lastRoutes;
        private decimal _lastTotal;
        private DateTime _lastFrom;
        private DateTime _lastTo;
        private DateTime _lastUpdatedAt;

        // ─────────────────────────────────────────────────────────────────────
        //  Constructor — resolve service từ DI container (Repository → Service)
        // ─────────────────────────────────────────────────────────────────────
        public UcAdoReport()
        {
            InitializeComponent();

            // Designer guard
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime || DesignMode)
            {
                _reportService = null!;
                return;
            }

            SetupUi();

            _reportService = AppServices.GetRequiredService<IReportAdoService>();

            CultureHelper.CultureChanged += OnCultureChanged;
            Disposed += (_, _) => CultureHelper.CultureChanged -= OnCultureChanged;

            // Preset: 12 tháng gần nhất
            dtpFrom.Value = DateTime.Today.AddMonths(-11).AddDays(1 - DateTime.Today.Day); // đầu tháng -11
            dtpTo.Value   = DateTime.Today;

            _ = LoadReportAsync();
        }

        private void OnCultureChanged()
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(OnCultureChanged));
                return;
            }

            if (_lastMonthly != null && _lastRoutes != null)
                BindReportData();
        }

        private void SetupUi()
        {
            this.Font = ThemeConfig.MainFont;
            this.BackColor = ThemeConfig.BackgroundColor;

            ThemeConfig.StyleButton(btnLoad, ButtonRole.Primary, IconChar.Search);
            ThemeConfig.StyleButton(btnRefresh, ButtonRole.Secondary, IconChar.Rotate);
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

        private async void BtnRefresh_Click(object sender, EventArgs e)
            => await LoadReportAsync();

        // ─────────────────────────────────────────────────────────────────────
        //  Nạp dữ liệu — async, có ProgressBar, không đóng băng UI
        // ─────────────────────────────────────────────────────────────────────
        private async Task LoadReportAsync()
        {
            SetLoadingState(true);

            try
            {
                var from = dtpFrom.Value.Date;
                var to   = dtpTo.Value.Date;

                if (from > to)
                {
                    MessageBox.Show(UiTranslator.Translate("Ngày bắt đầu phải nhỏ hơn ngày kết thúc."),
                        UiTranslator.Translate("Lỗi bộ lọc"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Gọi 3 phương thức ADO.NET song song
                var monthlyTask = _reportService.GetMonthlyRevenueAsync(from, to);
                var routeTask   = _reportService.GetRevenueByRouteAsync(from, to);
                var totalTask   = _reportService.GetTotalRevenueAsync(from, to);

                await Task.WhenAll(monthlyTask, routeTask, totalTask);

                _lastMonthly = await monthlyTask;
                _lastRoutes  = await routeTask;
                _lastTotal   = await totalTask;
                _lastFrom    = from;
                _lastTo      = to;
                _lastUpdatedAt = DateTime.Now;

                BindReportData();
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi truy vấn báo cáo ADO.NET.");
                MessageBox.Show(string.Format(UiTranslator.Translate("Lỗi truy vấn ADO.NET:\n{0}"), ex.Message),
                    UiTranslator.Translate("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblNote.Text = string.Format(UiTranslator.Translate("❌ Lỗi: {0}"), ex.Message);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void BindReportData()
        {
            if (_lastMonthly == null || _lastRoutes == null)
                return;

            // Bảng 1: doanh thu theo tháng
            dgvMonthly.DataSource = _lastMonthly.Select(m => new
            {
                MonthLabel = LocalizeMonthLabel(m.MonthLabel),
                DoanhThu  = m.Revenue.ToString("N0") + " ₫",
                SoVe      = m.TicketCount,
                TrungBinh = m.TicketCount > 0
                            ? (m.Revenue / m.TicketCount).ToString("N0") + " ₫"
                            : "—"
            }).ToList();

            // Bảng 2: doanh thu theo tuyến
            dgvRoutes.DataSource = _lastRoutes.Select(r => new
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
            dgvMonthly.Columns["MonthLabel"]!.FillWeight = 128;
            dgvMonthly.Columns["DoanhThu"]!.FillWeight = 115;
            dgvMonthly.Columns["SoVe"]!.FillWeight = 62;
            dgvMonthly.Columns["TrungBinh"]!.FillWeight = 105;

            dgvRoutes.Columns["RouteCode"]!.HeaderText = UiTranslator.Translate("Mã tuyến");
            dgvRoutes.Columns["RouteName"]!.HeaderText = UiTranslator.Translate("Tên tuyến");
            dgvRoutes.Columns["DoanhThu"]!.HeaderText = UiTranslator.Translate("Doanh thu");
            dgvRoutes.Columns["SoVe"]!.HeaderText = UiTranslator.Translate("Số vé");
            dgvRoutes.Columns["RouteCode"]!.FillWeight = 82;
            dgvRoutes.Columns["RouteName"]!.FillWeight = 158;
            dgvRoutes.Columns["DoanhThu"]!.FillWeight = 100;
            dgvRoutes.Columns["SoVe"]!.FillWeight = 60;

            // Tổng
            lblTotal.Text = string.Format(
                UiTranslator.Translate("Tổng doanh thu (ADO.NET): {0:N0} ₫"), _lastTotal);

            // Ghi chú kỹ thuật
            lblNote.Text = string.Format(
                UiTranslator.Translate("✅  Truy vấn bằng SqlCommand + SqlDataReader (doanh thu tháng) và SqlDataAdapter + DataTable (theo tuyến). Khoảng: {0} → {1}. Cập nhật lúc {2}."),
                _lastFrom.ToString("dd/MM/yyyy"), _lastTo.ToString("dd/MM/yyyy"), _lastUpdatedAt.ToString("HH:mm:ss"));
        }

        private static string LocalizeMonthLabel(string label)
        {
            const string prefix = "Tháng ";
            return label.StartsWith(prefix, StringComparison.Ordinal)
                ? string.Format(UiTranslator.Translate("Tháng {0}"), label[prefix.Length..])
                : label;
        }

        private void SetLoadingState(bool loading)
        {
            progressBar.Visible    = loading;
            btnLoad.Enabled        = !loading;
            btnRefresh.Enabled     = !loading;
            dtpFrom.Enabled        = !loading;
            dtpTo.Enabled          = !loading;
        }
    }
}
