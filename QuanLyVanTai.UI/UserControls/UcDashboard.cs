using Core.Configs;
using Core.Helpers;
using Core.Logging;
using Core.Security;
using FontAwesome.Sharp;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.SKCharts;
using LiveChartsCore.SkiaSharpView.WinForms;
using LiveChartsCore.Kernel;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.UI.Utils;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyVanTai.UI.UserControls
{
    public partial class UcDashboard : UserControl
    {
        private sealed record DateFilterOption(int Index, string Text);

        private static readonly string[] DatePresetKeys =
        {
            "7 ngày gần nhất",
            "30 ngày gần nhất",
            "Tháng này",
            "Tùy chọn ngày"
        };

        private readonly IDashboardService _dashboardService;
        private readonly RevenueReportPdfExportService _pdfExportService;
        private bool _isGdiMode = false;
        private bool _isUpdatingDateFilterList = false;
        private bool _hasSyncedOnce = false;
        private List<RevenueByDateDto> _dateRevenueData = new();
        private List<RevenueByRouteDto> _routeRevenueData = new();
        private DashboardSummaryDto _summary = new();
        private DateTime _lastFromDate = DateTime.Today.AddDays(-6);
        private DateTime _lastToDate = DateTime.Today;
        private DateTime? _drillDate;
        private int? _drillRouteId;
        private string? _drillRouteCode;
        private string? _drillRouteName;
        private int _drillCount;
        private System.Windows.Forms.Timer? _clockTimer;
        private System.Windows.Forms.Timer? _dateChangeDebounceTimer;
        private Task _pendingLoad = Task.CompletedTask;
        private int _loadVersion;
        private string? _lastLoadError;

        public UcDashboard()
        {
            InitializeComponent();

            // 🛡️ BẢO VỆ: Chặn Visual Studio Designer thực thi kết nối CSDL hoặc gọi Service
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode)
            {
                _dashboardService = null!;
                _pdfExportService = null!;
                return;
            }

            _dashboardService = AppServices.GetRequiredService<IDashboardService>();
            _pdfExportService = AppServices.GetRequiredService<RevenueReportPdfExportService>();
            SetupRuntimeUi();
        }

        private void SetupRuntimeUi()
        {
            this.Font = ThemeConfig.MainFont;
            this.BackColor = ThemeConfig.BackgroundColor;
            this.AutoScroll = true;

            ThemeConfig.StyleButton(btnApplyFilter, ButtonRole.Primary, IconChar.Filter);
            ThemeConfig.StyleButton(btnRefresh, ButtonRole.Secondary, IconChar.Rotate);
            ThemeConfig.StyleButton(btnPrintPreview, ButtonRole.Outline, IconChar.Print);
            ThemeConfig.StyleButton(btnExportPdf, ButtonRole.Outline, IconChar.FilePdf);
            ThemeConfig.StyleButton(btnToggleMode, ButtonRole.Outline, IconChar.ChartLine);
            ThemeConfig.StyleButton(btnExportTimeChart, ButtonRole.Outline, IconChar.FileImage);
            ThemeConfig.StyleButton(btnExportRouteChart, ButtonRole.Outline, IconChar.FileImage);

            ThemeConfig.StyleDataGridView(dgvRecentTransactions, rowHeight: 34, headerHeight: 38, headerFontSize: 9F, cellFontSize: 9F);
            dgvRecentTransactions.CellFormatting += DgvRecentTransactions_CellFormatting;

            // Bật DoubleBuffered chống nhấp nháy cho các canvas GDI+
            EnableDoubleBuffering(pnlTimeChartGdi);
            EnableDoubleBuffering(pnlRouteChartGdi);
            EnableDoubleBuffering(pnlRouteLegend);

            // Đăng ký sự kiện vẽ GDI+
            pnlTimeChartGdi.Paint += PnlTimeChartGdi_Paint;
            pnlTimeChartGdi.Resize += (_, _) => pnlTimeChartGdi.Invalidate();

            pnlRouteChartGdi.Paint += PnlRouteChartGdi_Paint;
            pnlRouteChartGdi.Resize += (_, _) => pnlRouteChartGdi.Invalidate();

            // Chú thích tuyến là panel riêng bên phải (dùng chung cho cả LiveCharts2 và GDI+)
            pnlRouteLegend.Cursor = Cursors.Hand;
            pnlRouteLegend.Paint += PnlRouteLegend_Paint;
            pnlRouteLegend.Resize += (_, _) => pnlRouteLegend.Invalidate();
            pnlRouteLegend.MouseClick += PnlRouteLegend_MouseClick;
            pnlRouteChartContainer.Resize += (_, _) => UpdateRouteLegendLayout();

            // Responsive layout chống đè/tràn chữ khi thu nhỏ cửa sổ hoặc đổi ngôn ngữ
            this.Resize += (_, _) => AdjustResponsiveLayout();
            pnlHeader.Resize += (_, _) => AdjustResponsiveHeader();
            flpStatCards.Resize += (_, _) => AdjustResponsiveStatCards();
            pnlTimeChartWrap.Resize += (_, _) => AdjustResponsiveChartHeader(pnlTimeChartWrap, lblTimeChartTitle, lblTimeChartSub, btnExportTimeChart);
            pnlRouteChartWrap.Resize += (_, _) => AdjustResponsiveChartHeader(pnlRouteChartWrap, lblRouteChartTitle, lblRouteChartSub, btnExportRouteChart);
            pnlTableHeader.Resize += (_, _) => AdjustResponsiveTableHeader();

            // Drill-down: click vào cột/đường/lát biểu đồ hoặc dòng legend để xem chi tiết vé hợp lệ
            pnlTimeChartGdi.MouseClick += PnlTimeChartGdi_MouseClick;
            pnlRouteChartGdi.MouseClick += PnlRouteChartGdi_MouseClick;
            cartesianChartTime.DataPointerDown += (s, points) =>
            {
                if (points is null) return;
                var point = points.FirstOrDefault();
                if (point is null || point.Index < 0 || point.Index >= _dateRevenueData.Count) return;
                var d = _dateRevenueData[point.Index];
                _ = DrillDownByDateAsync(d.Date);
            };
            pieChartRoutes.DataPointerDown += (s, points) =>
            {
                if (points is null || _routeRevenueData.Count == 0 || _routeRevenueData.All(x => x.Revenue <= 0))
                    return;
                var point = points.FirstOrDefault();
                if (point?.Context?.Series is null) return;
                var series = pieChartRoutes.Series?.ToArray() ?? Array.Empty<ISeries>();
                int idx = Array.IndexOf(series, point.Context.Series);
                if (idx < 0 || idx >= _routeRevenueData.Count) return;
                _ = DrillDownByRouteAsync(_routeRevenueData[idx]);
            };

            // Khởi tạo danh sách mốc lọc qua DataSource để không bị mất SelectedIndex khi đổi ngôn ngữ
            RefreshDateFilterOptions(initialIndex: 0);
            cboDateFilter.SelectedIndexChanged += CboDateFilter_SelectedIndexChanged;
            dtpFromDate.ValueChanged += DtpCustomDate_ValueChanged;
            dtpToDate.ValueChanged += DtpCustomDate_ValueChanged;
            btnApplyFilter.Click += async (_, _) => await LoadDashboardDataAsync();
            btnRefresh.Click += async (_, _) => await LoadDashboardDataAsync();
            btnPrintPreview.Click += async (_, _) => await PreviewRevenueReportAsync();
            btnExportPdf.Click += async (_, _) => await ExportRevenueReportPdfAsync();
            btnToggleMode.Click += BtnToggleMode_Click;
            btnExportTimeChart.Click += (_, _) => ExportChartImage(isTimeChart: true);
            btnExportRouteChart.Click += (_, _) => ExportChartImage(isTimeChart: false);

            // Timer đồng hồ thời gian thực ở footer
            _clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _clockTimer.Tick += (_, _) => lblFooterTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            _clockTimer.Start();

            // "Tùy chọn ngày": tự nạp lại khi đổi ngày hợp lệ (debounce 400ms)
            _dateChangeDebounceTimer = new System.Windows.Forms.Timer { Interval = 400 };
            _dateChangeDebounceTimer.Tick += async (_, _) =>
            {
                _dateChangeDebounceTimer.Stop();
                if (dtpFromDate.Value.Date <= dtpToDate.Value.Date)
                {
                    await LoadDashboardDataAsync();
                }
                else
                {
                    lblFooterStatus.Text = UiTranslator.Translate("⚠️ Ngày bắt đầu đang lớn hơn ngày kết thúc — vui lòng chọn lại.");
                    lblFooterStatus.ForeColor = Color.FromArgb(239, 68, 68);
                }
            };

            // Dịch lại các nhãn số liệu + biểu đồ + bố cục khi người dùng đổi ngôn ngữ
            CultureHelper.CultureChanged += HandleCultureChanged;

            UpdateToggleModeButton();
            AdjustResponsiveLayout();

            // Nạp dữ liệu lần đầu
            ApplySelectedDatePreset();
            _ = LoadDashboardDataAsync();
        }

        private void RefreshDateFilterOptions(int? initialIndex = null)
        {
            int selected = initialIndex ?? (cboDateFilter.SelectedIndex >= 0 ? cboDateFilter.SelectedIndex : 0);
            _isUpdatingDateFilterList = true;
            try
            {
                cboDateFilter.DisplayMember = nameof(DateFilterOption.Text);
                cboDateFilter.ValueMember = nameof(DateFilterOption.Index);
                cboDateFilter.DataSource = DatePresetKeys
                    .Select((key, idx) => new DateFilterOption(idx, UiTranslator.Translate(key)))
                    .ToList();
                cboDateFilter.SelectedIndex = Math.Clamp(selected, 0, DatePresetKeys.Length - 1);
            }
            finally
            {
                _isUpdatingDateFilterList = false;
            }
        }

        private void UpdateToggleModeButton()
        {
            btnToggleMode.Text = _isGdiMode
                ? " Chế độ: GDI+ Canvas (Trực tiếp)"
                : " Chế độ: LiveCharts2 (Hiện đại)";
            btnToggleMode.IconChar = _isGdiMode ? IconChar.PaintBrush : IconChar.ChartLine;
            btnToggleMode.IconColor = ThemeConfig.PrimaryColor;
            UiTranslator.Apply(btnToggleMode);
        }

        private static void EnableDoubleBuffering(Control control)
        {
            var prop = typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            prop?.SetValue(control, true, null);
        }

        // =========================================================================
        //  RESPONSIVE LAYOUT (KHÔNG ĐÈ CHỮ KHI THU NHỎ 1024x650 HOẶC ĐỔI VI/EN/JA)
        // =========================================================================
        private void AdjustResponsiveLayout()
        {
            if (IsDisposed || Disposing) return;

            float s = DeviceDpi > 0 ? DeviceDpi / 96f : 1f;
            int minComfortableHeight = (int)(620 * s);
            if (tlpRoot != null && tlpRoot.MinimumSize.Height != minComfortableHeight)
            {
                tlpRoot.MinimumSize = new Size(0, minComfortableHeight);
            }

            AdjustResponsiveHeader();
            AdjustResponsiveFilterButtons();
            AdjustResponsiveStatCards();
            AdjustResponsiveChartHeader(pnlTimeChartWrap, lblTimeChartTitle, lblTimeChartSub, btnExportTimeChart);
            AdjustResponsiveChartHeader(pnlRouteChartWrap, lblRouteChartTitle, lblRouteChartSub, btnExportRouteChart);
            AdjustResponsiveTableHeader();
            UpdateRouteLegendLayout();
        }

        private void AdjustResponsiveHeader()
        {
            if (pnlHeader is null || pnlHeader.ClientSize.Width <= 40) return;
            int maxW = Math.Max(120, pnlHeader.ClientSize.Width - lblDashboardTitle.Left - 20);

            lblDashboardTitle.AutoSize = false;
            lblDashboardTitle.AutoEllipsis = true;
            lblDashboardTitle.Size = new Size(maxW, lblDashboardTitle.Height);

            lblDashboardDate.AutoSize = false;
            lblDashboardDate.AutoEllipsis = true;
            lblDashboardDate.Size = new Size(maxW, lblDashboardDate.Height);
        }

        private void AdjustResponsiveFilterButtons()
        {
            float s = DeviceDpi > 0 ? DeviceDpi / 96f : 1f;

            static void FitButtonWidth(IconButton btn, int minPx, int extraPx, float scale)
            {
                if (btn is null || string.IsNullOrEmpty(btn.Text)) return;
                int textW = TextRenderer.MeasureText(btn.Text, btn.Font).Width;
                int targetW = Math.Max((int)(minPx * scale), textW + (int)(extraPx * scale));
                if (Math.Abs(btn.Width - targetW) > 2)
                {
                    btn.Width = targetW;
                }
            }

            FitButtonWidth(btnApplyFilter, 84, 44, s);
            FitButtonWidth(btnRefresh, 104, 46, s);
            FitButtonWidth(btnPrintPreview, 146, 48, s);
            FitButtonWidth(btnExportPdf, 82, 44, s);
            FitButtonWidth(btnToggleMode, 220, 48, s);
        }

        private void AdjustResponsiveStatCards()
        {
            if (flpStatCards is null || flpStatCards.ClientSize.Width <= 100) return;

            var cards = new[]
            {
                (Panel: pnlCardRevenue, Title: lblCardRevenueTitle, Stat: lblStatRevenue, Sub: lblCardRevenueSub),
                (Panel: pnlCardTickets, Title: lblCardTicketsTitle, Stat: lblStatTickets, Sub: lblCardTicketsSub),
                (Panel: pnlCardRoutes, Title: lblCardRoutesTitle, Stat: lblStatRoutes, Sub: lblCardRoutesSub),
                (Panel: pnlCardVehicles, Title: lblCardVehiclesTitle, Stat: lblStatVehicles, Sub: lblCardVehiclesSub)
            };

            float s = flpStatCards.DeviceDpi > 0 ? flpStatCards.DeviceDpi / 96f : 1f;
            int availW = flpStatCards.ClientSize.Width - flpStatCards.Padding.Horizontal;
            int totalMargins = cards.Sum(c => c.Panel.Margin.Horizontal);
            int rawCardW = (availW - totalMargins - 8) / cards.Length;
            bool fitsFourAcross = rawCardW >= 145;
            flpStatCards.AutoScroll = !fitsFourAcross;
            int cardW = fitsFourAcross ? rawCardW : (int)(185 * s);
            int cardH = Math.Max((int)(74 * s), flpStatCards.ClientSize.Height - flpStatCards.Padding.Vertical - 4);

            flpStatCards.SuspendLayout();
            try
            {
                foreach (var c in cards)
                {
                    c.Panel.Size = new Size(cardW, cardH);
                    int innerLeft = c.Title.Left;
                    int innerW = Math.Max(60, cardW - innerLeft - (int)(8 * s));

                    c.Title.AutoSize = false;
                    c.Title.AutoEllipsis = true;
                    c.Title.Width = innerW;

                    c.Sub.AutoSize = false;
                    c.Sub.AutoEllipsis = true;
                    c.Sub.Width = innerW;

                    FitStatValueLabel(c.Stat, innerW);
                }
            }
            finally
            {
                flpStatCards.ResumeLayout(true);
            }
        }

        private static void FitStatValueLabel(Label statLabel, int maxWidth)
        {
            if (statLabel is null || maxWidth <= 20) return;

            float[] candidateSizes = { 13.5F, 12F, 10.8F, 9.6F, 8.8F };
            string fontFamily = statLabel.Font.FontFamily.Name;
            float chosenSize = candidateSizes[^1];

            foreach (float sz in candidateSizes)
            {
                using var testFont = new Font(fontFamily, sz, FontStyle.Bold);
                int measuredW = TextRenderer.MeasureText(statLabel.Text ?? string.Empty, testFont).Width;
                if (measuredW <= maxWidth)
                {
                    chosenSize = sz;
                    break;
                }
            }

            if (Math.Abs(statLabel.Font.Size - chosenSize) > 0.1F)
            {
                statLabel.Font = new Font(fontFamily, chosenSize, FontStyle.Bold);
            }

            statLabel.AutoSize = false;
            statLabel.AutoEllipsis = true;
            statLabel.Width = maxWidth;
        }

        private static void AdjustResponsiveChartHeader(Panel wrap, Label title, Label sub, IconButton exportBtn)
        {
            if (wrap is null || title is null || sub is null || exportBtn is null) return;
            if (wrap.ClientSize.Width <= 80) return;

            float s = wrap.DeviceDpi > 0 ? wrap.DeviceDpi / 96f : 1f;
            int btnTextW = TextRenderer.MeasureText(exportBtn.Text ?? string.Empty, exportBtn.Font).Width;
            int btnW = Math.Clamp(btnTextW + (int)(38 * s), (int)(108 * s), (int)(168 * s));
            exportBtn.Width = btnW;
            exportBtn.Left = Math.Max(wrap.Padding.Left + 60, wrap.ClientSize.Width - wrap.Padding.Right - btnW);

            int maxLabelW = Math.Max(50, exportBtn.Left - title.Left - (int)(8 * s));

            title.AutoSize = false;
            title.AutoEllipsis = true;
            title.Width = maxLabelW;

            sub.AutoSize = false;
            sub.AutoEllipsis = true;
            sub.Width = maxLabelW;
        }

        private void AdjustResponsiveTableHeader()
        {
            if (pnlTableHeader is null || lblTableTitle is null || lblTableSub is null) return;
            int totalW = pnlTableHeader.ClientSize.Width;
            if (totalW <= 80) return;

            int gap = 16;
            int titleNaturalW = TextRenderer.MeasureText(lblTableTitle.Text ?? string.Empty, lblTableTitle.Font).Width + 6;
            int subNaturalW = TextRenderer.MeasureText(lblTableSub.Text ?? string.Empty, lblTableSub.Font).Width + 6;

            lblTableTitle.AutoSize = false;
            lblTableTitle.AutoEllipsis = true;
            lblTableTitle.TextAlign = ContentAlignment.MiddleLeft;

            if (titleNaturalW + subNaturalW + gap <= totalW)
            {
                lblTableSub.Visible = true;
                lblTableSub.AutoSize = false;
                lblTableSub.AutoEllipsis = true;
                lblTableSub.TextAlign = ContentAlignment.MiddleRight;
                lblTableSub.Bounds = new Rectangle(totalW - subNaturalW, 6, subNaturalW, 22);
                lblTableTitle.Bounds = new Rectangle(0, 4, totalW - subNaturalW - gap, 24);
            }
            else if (totalW >= 760)
            {
                int titleW = Math.Min(titleNaturalW, (int)(totalW * 0.58));
                int subW = Math.Max(120, totalW - titleW - gap);
                lblTableTitle.Bounds = new Rectangle(0, 4, titleW, 24);
                lblTableSub.Visible = true;
                lblTableSub.AutoSize = false;
                lblTableSub.AutoEllipsis = true;
                lblTableSub.TextAlign = ContentAlignment.MiddleRight;
                lblTableSub.Bounds = new Rectangle(titleW + gap, 6, subW, 22);
            }
            else
            {
                lblTableSub.Visible = false;
                lblTableTitle.Bounds = new Rectangle(0, 4, totalW - 4, 24);
            }
        }

        private void CboDateFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isUpdatingDateFilterList || cboDateFilter.SelectedIndex < 0) return;
            ApplySelectedDatePreset();
            // Đổi mốc lọc (7 ngày / 30 ngày / tháng này) thì nạp lại ngay; "Tùy chọn ngày" giữ nguyên ngày cũ nên không cần nạp
            if (cboDateFilter.SelectedIndex != 3)
                _ = LoadDashboardDataAsync();
        }

        private void DtpCustomDate_ValueChanged(object? sender, EventArgs e)
        {
            // Chỉ tự nạp ở "Tùy chọn ngày"; các preset khác gán ngày bằng code nên bỏ qua
            if (_isUpdatingDateFilterList || cboDateFilter.SelectedIndex != 3) return;
            _dateChangeDebounceTimer?.Stop();
            _dateChangeDebounceTimer?.Start();
        }

        private void ApplySelectedDatePreset()
        {
            var today = DateTime.Today;
            switch (cboDateFilter.SelectedIndex)
            {
                case 0: // 7 ngày gần nhất
                    dtpFromDate.Value = today.AddDays(-6);
                    dtpToDate.Value = today;
                    dtpFromDate.Enabled = false;
                    dtpToDate.Enabled = false;
                    break;
                case 1: // 30 ngày gần nhất
                    dtpFromDate.Value = today.AddDays(-29);
                    dtpToDate.Value = today;
                    dtpFromDate.Enabled = false;
                    dtpToDate.Enabled = false;
                    break;
                case 2: // Tháng này
                    dtpFromDate.Value = new DateTime(today.Year, today.Month, 1);
                    dtpToDate.Value = today;
                    dtpFromDate.Enabled = false;
                    dtpToDate.Enabled = false;
                    break;
                case 3: // Tùy chọn ngày
                    dtpFromDate.Enabled = true;
                    dtpToDate.Enabled = true;
                    break;
            }
        }

        private void BtnToggleMode_Click(object? sender, EventArgs e)
        {
            _isGdiMode = !_isGdiMode;
            UpdateToggleModeButton();
            AdjustResponsiveFilterButtons();

            if (_isGdiMode)
            {
                cartesianChartTime.Visible = false;
                pnlTimeChartGdi.Visible = true;

                pieChartRoutes.Visible = false;
                pnlRouteChartGdi.Visible = true;

                pnlTimeChartGdi.Invalidate();
                pnlRouteChartGdi.Invalidate();
            }
            else
            {
                pnlTimeChartGdi.Visible = false;
                cartesianChartTime.Visible = true;

                pnlRouteChartGdi.Visible = false;
                pieChartRoutes.Visible = true;

                RenderLiveChartsTime(_dateRevenueData);
                RenderLiveChartsRoutes(_routeRevenueData);
            }
        }

        // =========================================================================
        //  DATA LOADING & BINDING (ASYNC - PHẢN ÁNH DỮ LIỆU THẬT CSDL)
        // =========================================================================
        public async Task LoadDashboardDataAsync()
        {
            _dateChangeDebounceTimer?.Stop();
            if (dtpFromDate.Value.Date > dtpToDate.Value.Date)
            {
                lblFooterStatus.Text = UiTranslator.Translate("⚠️ Ngày bắt đầu đang lớn hơn ngày kết thúc — vui lòng chọn lại.");
                lblFooterStatus.ForeColor = Color.FromArgb(239, 68, 68);
                MessageBox.Show(
                    UiTranslator.Translate("Ngày bắt đầu không được lớn hơn ngày kết thúc. Vui lòng chọn lại khoảng thời gian hợp lệ."),
                    UiTranslator.Translate("Khoảng thời gian không hợp lệ"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int version = ++_loadVersion;
            var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            _pendingLoad = completion.Task;

            try
            {
                lblFooterStatus.Text = UiTranslator.Translate("⏳ Đang truy vấn và tính toán thống kê giao dịch vé...");
                lblFooterStatus.ForeColor = Color.FromArgb(234, 88, 12);
                btnRefresh.Enabled = false;
                btnApplyFilter.Enabled = false;

                // Bỏ trạng thái drill-down khi tải lại dữ liệu tổng quan
                _drillDate = null;
                _drillRouteId = null;
                _drillRouteCode = null;
                _drillRouteName = null;
                _drillCount = 0;

                DateTime fromDate = dtpFromDate.Value.Date;
                DateTime toDate = dtpToDate.Value.Date;

                // Tác vụ nền truy vấn đồng thời qua DashboardService (BLL)
                var summaryTask = _dashboardService.GetSummaryAsync(fromDate, toDate);
                var dateRevenueTask = _dashboardService.GetRevenueByDateAsync(fromDate, toDate);
                var routeRevenueTask = _dashboardService.GetRevenueByRouteAsync(fromDate, toDate);
                var recentTask = _dashboardService.GetRecentTransactionsAsync(15, fromDate, toDate);

                await Task.WhenAll(summaryTask, dateRevenueTask, routeRevenueTask, recentTask);

                // Đã có lần tải mới hơn (người dùng đổi khoảng ngày) → bỏ kết quả cũ
                if (version != _loadVersion)
                    return;

                var summary = await summaryTask;
                _dateRevenueData = await dateRevenueTask;
                _routeRevenueData = await routeRevenueTask;
                var recentTransactions = await recentTask;

                // Giữ snapshot số liệu để xuất PDF khớp đúng những gì đang hiển thị
                _summary = summary;
                _lastFromDate = fromDate;
                _lastToDate = toDate;
                _lastLoadError = null;
                _hasSyncedOnce = true;

                // 1. Cập nhật Stat Cards (dùng template đã dịch theo ngôn ngữ hiện hành)
                RefreshLocalizedTexts();
                AdjustResponsiveStatCards();

                // 2. Cập nhật Biểu đồ (LiveCharts2 hoặc GDI+)
                UpdateRouteLegendLayout();
                pnlRouteLegend.Invalidate();
                if (!_isGdiMode)
                {
                    RenderLiveChartsTime(_dateRevenueData);
                    RenderLiveChartsRoutes(_routeRevenueData);
                }
                else
                {
                    pnlTimeChartGdi.Invalidate();
                    pnlRouteChartGdi.Invalidate();
                }

                // 3. Cập nhật Bảng giao dịch vé gần đây
                dgvRecentTransactions.DataSource = recentTransactions;

                // 4. Cập nhật Footer
                lblFooterStatus.Text = UiTranslator.Translate("● Đã đồng bộ dữ liệu giao dịch vé thực tế từ CSDL");
                lblFooterStatus.ForeColor = Color.FromArgb(16, 185, 129);
                lblFooterTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            }
            catch (Exception ex)
            {
                if (version == _loadVersion)
                {
                    _lastLoadError = ex.Message;
                    lblFooterStatus.Text = string.Format(
                        UiTranslator.Translate("⚠️ Lỗi nạp số liệu: {0}"), ex.Message);
                    lblFooterStatus.ForeColor = Color.FromArgb(239, 68, 68);
                }
            }
            finally
            {
                if (version == _loadVersion)
                {
                    btnRefresh.Enabled = true;
                    btnApplyFilter.Enabled = true;
                }
                completion.TrySetResult();
            }
        }

        /// <summary>
        /// Đảm bảo dữ liệu thống kê trên Dashboard đồng bộ đúng với khoảng ngày đang chọn
        /// trước khi dựng báo cáo (tránh lệch số liệu nếu người dùng đổi ngày mà chưa bấm Lọc).
        /// </summary>
        private async Task<bool> EnsureReportSnapshotSyncedAsync()
        {
            DateTime selectedFrom = dtpFromDate.Value.Date;
            DateTime selectedTo = dtpToDate.Value.Date;

            if (selectedFrom > selectedTo)
            {
                MessageBox.Show(
                    UiTranslator.Translate("Ngày bắt đầu không được lớn hơn ngày kết thúc. Vui lòng chọn lại khoảng thời gian hợp lệ."),
                    UiTranslator.Translate("Khoảng thời gian không hợp lệ"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            // Chờ lần tải đang chạy (kể cả lần tải đầu lúc mở Dashboard) để không dựng báo cáo từ snapshot trống/cũ
            while (!_pendingLoad.IsCompleted)
                await _pendingLoad;

            if (selectedFrom != _lastFromDate || selectedTo != _lastToDate)
            {
                await LoadDashboardDataAsync();
            }

            // Vẫn lệch nghĩa là lần tải đã lỗi: không dựng báo cáo bằng số liệu của khoảng ngày cũ
            if (selectedFrom != _lastFromDate || selectedTo != _lastToDate)
            {
                MessageBox.Show(
                    $"Không tải được dữ liệu cho khoảng {selectedFrom:dd/MM/yyyy} – {selectedTo:dd/MM/yyyy} nên chưa thể dựng báo cáo."
                    + (string.IsNullOrWhiteSpace(_lastLoadError) ? string.Empty : $"\n\nChi tiết: {_lastLoadError}"),
                    UiTranslator.Translate("Thông báo"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private RevenueReportDto BuildCurrentRevenueReportSnapshot()
        {
            return new RevenueReportDto
            {
                FromDate = _lastFromDate,
                ToDate = _lastToDate,
                GeneratedBy = string.IsNullOrWhiteSpace(UserSession.CurrentFullName)
                    ? UserSession.CurrentUsername
                    : UserSession.CurrentFullName,
                GeneratedAt = DateTime.Now,
                Summary = _summary,
                DailyRevenue = _dateRevenueData.ToList(),
                RouteRevenue = _routeRevenueData.ToList()
            };
        }

        /// <summary>
        /// Tải ảnh logo báo cáo từ thư mục Images/bus.png hoặc resource nhúng trong UcDashboard.resx,
        /// sau đó truyền Bitmap sang tầng BLL (BLL không phụ thuộc trực tiếp vào đường dẫn UI).
        /// </summary>
        private static Bitmap? LoadReportLogoBitmap()
        {
            string baseDir = AppContext.BaseDirectory;
            string? currentDir = baseDir;
            for (int depth = 0; depth < 5 && !string.IsNullOrEmpty(currentDir); depth++)
            {
                string directCandidate = Path.Combine(currentDir, "Images", "bus.png");
                Bitmap? fromDirect = PdfImageDocumentBuilder.TryLoadLogo(directCandidate);
                if (fromDirect != null)
                    return fromDirect;

                string uiProjectCandidate = Path.Combine(currentDir, "QuanLyVanTai.UI", "Images", "bus.png");
                Bitmap? fromUiDir = PdfImageDocumentBuilder.TryLoadLogo(uiProjectCandidate);
                if (fromUiDir != null)
                    return fromUiDir;

                currentDir = Directory.GetParent(currentDir)?.FullName;
            }

            try
            {
                var resources = new ComponentResourceManager(typeof(UcDashboard));
                string? base64 = resources.GetString("ReportLogoPngBase64");
                if (!string.IsNullOrWhiteSpace(base64))
                {
                    byte[] pngBytes = Convert.FromBase64String(base64.Trim());
                    using var ms = new MemoryStream(pngBytes, writable: false);
                    return PdfImageDocumentBuilder.TryLoadLogoFromStream(ms);
                }
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Không đọc được logo báo cáo từ resource nhúng.");
            }

            return null;
        }

        /// <summary>
        /// Xem trước báo cáo doanh thu trước khi in bằng PrintDocument + PrintPreviewDialog,
        /// tái sử dụng cùng pipeline dựng trang có logo của RevenueReportPdfExportService trên Task.Run.
        /// </summary>
        private async Task PreviewRevenueReportAsync()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Route, PermissionAction.Export))
                return;

            if (!await EnsureReportSnapshotSyncedAsync())
                return;

            var report = BuildCurrentRevenueReportSnapshot();

            btnPrintPreview.Enabled = false;
            btnExportPdf.Enabled = false;
            string prevStatus = lblFooterStatus.Text;
            Color prevColor = lblFooterStatus.ForeColor;
            lblFooterStatus.Text = UiTranslator.Translate("⏳ Đang dựng trang xem trước báo cáo doanh thu...");
            lblFooterStatus.ForeColor = Color.FromArgb(234, 88, 12);

            Bitmap? logo = null;
            List<Bitmap>? renderedPages = null;
            try
            {
                logo = LoadReportLogoBitmap();
                renderedPages = await Task.Run(() => _pdfExportService.RenderReportPages(report, logo));

                lblFooterStatus.Text = prevStatus;
                lblFooterStatus.ForeColor = prevColor;

                string docName = $"BaoCaoDoanhThu_{report.FromDate:yyyyMMdd}_{report.ToDate:yyyyMMdd}";
                using PrintDocument printDoc = _pdfExportService.CreatePrintDocument(renderedPages, docName);
                using PrintPreviewDialog previewDialog = new()
                {
                    Document = printDoc,
                    Text = $"Xem trước khi in — Báo cáo doanh thu ({report.FromDate:dd/MM/yyyy} – {report.ToDate:dd/MM/yyyy})",
                    StartPosition = FormStartPosition.CenterParent,
                    ClientSize = new Size(1180, 780),
                    MinimumSize = new Size(900, 600),
                    UseAntiAlias = true,
                    ShowIcon = false
                };
                previewDialog.PrintPreviewControl.AutoZoom = true;
                previewDialog.ShowDialog(FindForm() ?? (IWin32Window)this);
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi mở xem trước báo cáo doanh thu.");
                MessageBox.Show($"Lỗi xem trước báo cáo doanh thu: {ex.Message}", UiTranslator.Translate("Lỗi"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (renderedPages != null)
                {
                    foreach (var bmp in renderedPages)
                        bmp.Dispose();
                }
                logo?.Dispose();
                lblFooterStatus.Text = prevStatus;
                lblFooterStatus.ForeColor = prevColor;
                btnPrintPreview.Enabled = true;
                btnExportPdf.Enabled = true;
            }
        }

        /// <summary>
        /// Xuất báo cáo doanh thu PDF (khổ A4 ngang) đúng theo khoảng thời gian
        /// và số liệu đang hiển thị. Việc render trang + đóng gói PDF chạy trong
        /// Task.Run để không đơ giao diện.
        /// </summary>
        private async Task ExportRevenueReportPdfAsync()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Route, PermissionAction.Export))
                return;

            if (!await EnsureReportSnapshotSyncedAsync())
                return;

            using SaveFileDialog sfd = new()
            {
                Title = "Xuất báo cáo doanh thu ra PDF",
                FileName = $"BaoCaoDoanhThu_{_lastFromDate:yyyyMMdd}_{_lastToDate:yyyyMMdd}",
                Filter = "File PDF (*.pdf)|*.pdf",
                DefaultExt = "pdf"
            };
            FileDialogHelper.ApplyLastDirectory(sfd, "dashboard_pdf");
            if (sfd.ShowDialog() != DialogResult.OK)
                return;
            FileDialogHelper.RememberDirectory("dashboard_pdf", sfd.FileName);

            var report = BuildCurrentRevenueReportSnapshot();

            btnExportPdf.Enabled = false;
            btnPrintPreview.Enabled = false;
            Bitmap? logo = null;
            try
            {
                string filePath = sfd.FileName;
                logo = LoadReportLogoBitmap();
                await Task.Run(() => _pdfExportService.SaveReportPdf(report, filePath, logo));

                DialogResult open = MessageBox.Show(
                    $"Đã xuất báo cáo doanh thu ra file:\n{filePath}\n\nBạn có muốn mở file ngay bây giờ không?",
                    "Xuất PDF thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (open == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = filePath,
                        UseShellExecute = true
                    });
                }
            }
            catch (IOException ex)
            {
                LoggerService.Warning("Không thể ghi file PDF do đang được mở hoặc khóa: {Message}", ex.Message);
                MessageBox.Show(
                    UiTranslator.Translate("Không thể lưu file PDF vì file đang được mở trong ứng dụng khác (ví dụ Acrobat/trình duyệt) hoặc đang bị khóa.\nVui lòng đóng file và thử lại."),
                    UiTranslator.Translate("Không thể ghi file"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                LoggerService.Warning("Không có quyền ghi file PDF: {Message}", ex.Message);
                MessageBox.Show(
                    UiTranslator.Translate("Không có quyền ghi vào thư mục đã chọn.\nVui lòng chọn thư mục khác và thử lại."),
                    UiTranslator.Translate("Không có quyền ghi"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xuất báo cáo PDF: {ex.Message}", UiTranslator.Translate("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                logo?.Dispose();
                btnExportPdf.Enabled = true;
                btnPrintPreview.Enabled = true;
            }
        }

        // =========================================================================
        //  LIVECHARTS2 RENDERING (BIỂU ĐỒ HIỆN ĐẠI ANIMATION & HOVER TOOLTIP)
        // =========================================================================
        private void RenderLiveChartsTime(List<RevenueByDateDto> data)
        {
            if (data == null || data.Count == 0)
            {
                cartesianChartTime.Series = Array.Empty<ISeries>();
                return;
            }

            cartesianChartTime.AnimationsSpeed = data.Count > 60
                ? TimeSpan.Zero
                : TimeSpan.FromMilliseconds(350);
            cartesianChartTime.Series = CreateTimeSeries(data);
            cartesianChartTime.XAxes = CreateTimeXAxes(data);
            cartesianChartTime.YAxes = CreateTimeYAxes(data);
            cartesianChartTime.LegendPosition = LiveChartsCore.Measure.LegendPosition.Bottom;
            cartesianChartTime.LegendTextSize = 11;
            cartesianChartTime.LegendTextPaint = new SolidColorPaint(new SKColor(51, 65, 85));
            cartesianChartTime.TooltipPosition = LiveChartsCore.Measure.TooltipPosition.Top;
        }

        // SkiaSharp không tự fallback font CJK: chữ Nhật sẽ thành ô vuông nếu vẫn vẽ bằng Segoe UI.
        private static string ChartFontFamily =>
            CultureHelper.CurrentCulture.Name.StartsWith("ja", StringComparison.OrdinalIgnoreCase)
                ? "Yu Gothic UI"
                : "Segoe UI";

        // Tên tuyến là dữ liệu tiếng Việt nên biểu đồ tuyến luôn dùng Segoe UI (Yu Gothic UI thiếu dấu tiếng Việt).
        private static SKTypeface RouteChartTypeface()
            => SKTypeface.FromFamilyName("Segoe UI")
                ?? SKFontManager.Default.MatchCharacter('ệ')
                ?? SKTypeface.FromFamilyName(ChartFontFamily)!;

        private static void ApplyChartTypeface()
        {
            var typeface = SKTypeface.FromFamilyName(ChartFontFamily)
                ?? SKFontManager.Default.MatchCharacter('あ');
            if (typeface is null) return;
            LiveCharts.Configure(config => config.HasGlobalSKTypeface(typeface));
        }

        private static ISeries[] CreateTimeSeries(List<RevenueByDateDto> data)
        {
            ApplyChartTypeface();
            var revenues = data.Select(d => (double)d.Revenue).ToArray();
            var ticketCounts = data.Select(d => (double)d.TicketCount).ToArray();
            double maxRevenue = revenues.Length > 0 ? revenues.Max() : 0;

            bool showInlineLabels = data.Count <= 16;
            double geometrySize = data.Count <= 16 ? 8 : (data.Count <= 45 ? 4.5 : 0);
            float lineStrokeWidth = data.Count <= 60 ? 2.5f : 1.6f;
            double maxBarWidth = data.Count <= 16 ? 46 : (data.Count <= 45 ? 20 : 10);

            // Cột khai báo trước để đường xu hướng số vé luôn vẽ đè lên trên (không bị cột che mất);
            // khi khoảng lọc dài (>16 ngày), ẩn nhãn chữ trực tiếp trên cột/điểm để không chồng chữ, giữ nguyên Tooltip.
            return new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = UiTranslator.Translate("Doanh thu (VNĐ)"),
                    Values = revenues,
                    Fill = new SolidColorPaint(new SKColor(16, 185, 129)), // Emerald
                    Stroke = data.Count <= 90 ? new SolidColorPaint(new SKColor(5, 150, 105), 1.2f) : null,
                    MaxBarWidth = maxBarWidth,
                    Rx = data.Count <= 45 ? 4 : 1,
                    Ry = data.Count <= 45 ? 4 : 1,
                    DataLabelsPaint = showInlineLabels ? new SolidColorPaint(SKColors.White) : null,
                    DataLabelsSize = 10.5,
                    DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Start,
                    DataLabelsFormatter = p => !showInlineLabels || p.Model <= 0 || p.Model < maxRevenue * 0.12
                        ? ""
                        : (p.Model >= 1_000_000 ? $"{p.Model / 1_000_000:0.#}tr"
                            : (p.Model >= 1_000 ? $"{p.Model / 1_000:0}k" : $"{p.Model:0}")),
                    YToolTipLabelFormatter = p => string.Format(UiTranslator.Translate("{0:N0} VNĐ"), p.Model),
                    ScalesYAt = 0
                },
                new LineSeries<double>
                {
                    Name = UiTranslator.Translate("Số lượng vé"),
                    Values = ticketCounts,
                    Stroke = new SolidColorPaint(new SKColor(234, 88, 12), lineStrokeWidth), // Orange
                    GeometryStroke = geometrySize > 0 ? new SolidColorPaint(new SKColor(234, 88, 12), 2f) : null,
                    GeometryFill = geometrySize > 0 ? new SolidColorPaint(SKColors.White) : null,
                    GeometrySize = geometrySize,
                    Fill = null,
                    LineSmoothness = data.Count > 60 ? 0 : 0.35,
                    DataLabelsPaint = showInlineLabels ? new SolidColorPaint(new SKColor(154, 52, 18)) : null,
                    DataLabelsSize = 10,
                    DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top,
                    DataLabelsFormatter = p => showInlineLabels && p.Model > 0
                        ? string.Format(UiTranslator.Translate("{0} vé"), p.Model)
                        : "",
                    YToolTipLabelFormatter = p => string.Format(UiTranslator.Translate("{0} vé"), p.Model),
                    ScalesYAt = 1
                }
            };
        }

        private static Axis[] CreateTimeXAxes(List<RevenueByDateDto> data)
        {
            int step = data.Count > 14 ? Math.Max(1, (int)Math.Ceiling(data.Count / 12.0)) : 1;

            return new Axis[]
            {
                new Axis
                {
                    Labeler = value =>
                    {
                        int idx = (int)Math.Round(value);
                        if (idx < 0 || idx >= data.Count || Math.Abs(value - idx) > 0.01)
                            return string.Empty;
                        return idx % step == 0 ? data[idx].DateLabel : string.Empty;
                    },
                    MinStep = step,
                    ForceStepToMin = true,
                    LabelsRotation = 15,
                    TextSize = 11,
                    LabelsPaint = new SolidColorPaint(new SKColor(100, 116, 139))
                }
            };
        }

        /// <summary>Làm tròn lên mốc "đẹp" để trục/biểu đồ có khoảng dư phía trên cho nhãn số liệu.</summary>
        private static double NiceCeil(double value)
        {
            if (value <= 0) return 1;
            double exp = Math.Pow(10, Math.Floor(Math.Log10(value)));
            double f = value / exp;
            double nice = f <= 1 ? 1 : f <= 1.2 ? 1.2 : f <= 1.5 ? 1.5 : f <= 2 ? 2 : f <= 2.5 ? 2.5
                : f <= 3 ? 3 : f <= 4 ? 4 : f <= 5 ? 5 : f <= 6 ? 6 : f <= 8 ? 8 : 10;
            return nice * exp;
        }

        private static string FormatCompactAmount(double value)
        {
            if (value >= 1_000_000) return $"{value / 1_000_000:0.##} tr";
            if (value >= 1_000) return $"{value / 1_000:0.#} k";
            return $"{value:0}";
        }

        private static Axis[] CreateTimeYAxes(List<RevenueByDateDto> data)
        {
            double maxRevenue = data.Count > 0 ? data.Max(d => (double)d.Revenue) : 0;
            double maxTickets = data.Count > 0 ? data.Max(d => (double)d.TicketCount) : 0;

            return new Axis[]
            {
                new Axis
                {
                    Name = UiTranslator.Translate("Doanh thu (VNĐ)"),
                    NamePaint = new SolidColorPaint(new SKColor(16, 185, 129)),
                    NameTextSize = 11,
                    Labeler = FormatCompactAmount,
                    LabelsPaint = new SolidColorPaint(new SKColor(100, 116, 139)),
                    TextSize = 11,
                    MinLimit = 0,
                    MaxLimit = maxRevenue > 0 ? NiceCeil(maxRevenue * 1.18) : 1
                },
                new Axis
                {
                    Name = UiTranslator.Translate("Số vé"),
                    NamePaint = new SolidColorPaint(new SKColor(234, 88, 12)),
                    NameTextSize = 11,
                    Labeler = value => $"{value:0.#}",
                    LabelsPaint = new SolidColorPaint(new SKColor(234, 88, 12)),
                    TextSize = 11,
                    Position = LiveChartsCore.Measure.AxisPosition.End,
                    ShowSeparatorLines = false,
                    MinLimit = 0,
                    MaxLimit = maxTickets > 0 ? NiceCeil(maxTickets * 1.1) : 1
                }
            };
        }

        private void RenderLiveChartsRoutes(List<RevenueByRouteDto> data)
        {
            if (data == null || data.Count == 0)
            {
                pieChartRoutes.Series = Array.Empty<ISeries>();
                return;
            }

            pieChartRoutes.Series = CreateRouteSeries(data);
            pieChartRoutes.InitialRotation = 45;
            // Chú thích tuyến do pnlRouteLegend vẽ (bên phải bánh xe) để legend của LiveCharts không chiếm chỗ.
            pieChartRoutes.LegendPosition = LiveChartsCore.Measure.LegendPosition.Hidden;
            pieChartRoutes.TooltipTextPaint = new SolidColorPaint(new SKColor(30, 41, 59)) { SKTypeface = RouteChartTypeface() };
            pieChartRoutes.TooltipPosition = LiveChartsCore.Measure.TooltipPosition.Top;
        }

        // Bảng màu 20 màu phân biệt cho tối đa 20 tuyến (không lặp màu khi có 16 tuyến như dữ liệu thực tế).
        private static readonly Color[] RouteChartPalette =
        {
            Color.FromArgb(234, 88, 12),   // Cam
            Color.FromArgb(16, 185, 129),  // Xanh lục bảo
            Color.FromArgb(14, 165, 233),  // Xanh da trời
            Color.FromArgb(139, 92, 246),  // Tím
            Color.FromArgb(239, 68, 68),   // Đỏ
            Color.FromArgb(236, 72, 153),  // Hồng
            Color.FromArgb(245, 158, 11),  // Hổ phách
            Color.FromArgb(13, 148, 136),  // Xanh mòng két
            Color.FromArgb(37, 99, 235),   // Xanh dương
            Color.FromArgb(132, 204, 22),  // Xanh chanh
            Color.FromArgb(190, 18, 60),   // Đỏ thắm
            Color.FromArgb(217, 70, 239),  // Hồng tím
            Color.FromArgb(99, 102, 241),  // Chàm
            Color.FromArgb(8, 145, 178),   // Xanh ngọc
            Color.FromArgb(21, 128, 61),   // Xanh lá đậm
            Color.FromArgb(146, 64, 14),   // Nâu
            Color.FromArgb(234, 179, 8),   // Vàng
            Color.FromArgb(71, 85, 105),   // Xám xanh
            Color.FromArgb(162, 28, 175),  // Tím than
            Color.FromArgb(77, 124, 15),   // Ô liu
        };

        // Chọn màu chữ nhãn % tương phản với màu lát: nền sẫm dùng chữ trắng, nền sáng dùng chữ tối.
        private static SKColor RouteSliceLabelColor(Color c)
        {
            static double Linear(byte v)
            {
                double x = v / 255.0;
                return x <= 0.03928 ? x / 12.92 : Math.Pow((x + 0.055) / 1.055, 2.4);
            }

            double lum = 0.2126 * Linear(c.R) + 0.7152 * Linear(c.G) + 0.0722 * Linear(c.B);
            return lum < 0.22 ? new SKColor(255, 255, 255) : new SKColor(30, 41, 59);
        }

        private static ISeries[] CreateRouteSeries(List<RevenueByRouteDto> data)
        {
            ApplyChartTypeface();

            // Khi lọc khoảng không có dữ liệu (fallback 5 tuyến Active có Revenue = 0),
            // vẽ vòng tròn nền xám trung tính thể hiện 0% doanh thu thay vì để khung trống trắng.
            if (data.All(r => r.Revenue <= 0))
            {
                return new ISeries[]
                {
                    new PieSeries<double>
                    {
                        Name = UiTranslator.Translate("0 VNĐ"),
                        Values = new double[] { 1d },
                        Fill = new SolidColorPaint(new SKColor(226, 232, 240)),
                        Stroke = new SolidColorPaint(SKColors.White, 2),
                        InnerRadius = 52,
                        IsHoverable = false,
                        DataLabelsPaint = null
                    }
                };
            }

            var seriesList = new List<ISeries>();
            for (int i = 0; i < data.Count; i++)
            {
                var item = data[i];
                var color = RouteChartPalette[i % RouteChartPalette.Length];
                seriesList.Add(new PieSeries<double>
                {
                    Name = item.RouteName,
                    Values = new double[] { (double)item.Revenue },
                    Fill = new SolidColorPaint(new SKColor(color.R, color.G, color.B)),
                    Stroke = new SolidColorPaint(SKColors.White, 2),
                    // Nhãn % đặt trong lòng miếng để bánh xe chiếm trọn diện tích khung
                    DataLabelsPaint = new SolidColorPaint(RouteSliceLabelColor(color)),
                    DataLabelsSize = 11.5,
                    DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                    DataLabelsFormatter = p => item.Percentage >= 8 ? $"{item.Percentage:0.#}%" : "",
                    ToolTipLabelFormatter = point => string.Format(
                        UiTranslator.Translate("{0} ({1}): {2:N0} VNĐ ({3}%)"),
                        item.RouteCode, item.RouteName, point.Model, item.Percentage)
                });
            }

            return seriesList.ToArray();
        }

        // =========================================================================
        //  DRILL-DOWN: CLICK BIỂU ĐỒ / CHÚ THÍCH → LỌC BẢNG GIAO DỊCH HỢP LỆ
        // =========================================================================
        private Task DrillDownByDateAsync(DateTime date)
            => ExecuteDrillDownAsync(date, null, null, null);

        private Task DrillDownByRouteAsync(RevenueByRouteDto route)
            => ExecuteDrillDownAsync(null, route.RouteId, route.RouteCode, route.RouteName);

        private async Task ExecuteDrillDownAsync(
            DateTime? date,
            int? routeId,
            string? routeCode,
            string? routeName)
        {
            try
            {
                _drillDate = date;
                _drillRouteId = routeId;
                _drillRouteCode = routeCode;
                _drillRouteName = routeName;

                var rows = await _dashboardService.GetTransactionsByFilterAsync(
                    date: date,
                    routeId: routeId,
                    limit: 500,
                    fromDate: _lastFromDate,
                    toDate: _lastToDate);

                _drillCount = rows.Count;
                dgvRecentTransactions.DataSource = rows;
                UpdateDrillDownFooterStatus();
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi tải dữ liệu drill-down từ biểu đồ dashboard.");
                lblFooterStatus.Text = string.Format(
                    UiTranslator.Translate("⚠️ Lỗi tải chi tiết: {0}"), ex.Message);
                lblFooterStatus.ForeColor = Color.FromArgb(239, 68, 68);
            }
        }

        private void UpdateDrillDownFooterStatus()
        {
            string description;
            if (_drillDate.HasValue)
            {
                description = string.Format(
                    UiTranslator.Translate("ngày {0}"),
                    _drillDate.Value.ToString("dd/MM/yyyy"));
            }
            else if (_drillRouteId.HasValue)
            {
                description = string.Format(
                    UiTranslator.Translate("tuyến {0} ({1})"),
                    _drillRouteCode ?? string.Empty,
                    _drillRouteName ?? string.Empty);
            }
            else
            {
                return;
            }

            lblFooterStatus.Text = string.Format(
                UiTranslator.Translate("🔎 Đang xem chi tiết {0}: {1} giao dịch (bấm Làm mới để bỏ lọc)"),
                description, _drillCount);
            lblFooterStatus.ForeColor = Color.FromArgb(234, 88, 12);
        }

        private void PnlTimeChartGdi_MouseClick(object? sender, MouseEventArgs e)
        {
            if (sender is not Panel canvas || _dateRevenueData.Count == 0) return;

            int W = canvas.Width, H = canvas.Height;
            var (PL, PR, PT, PB) = GetTimeChartMargins(canvas.DeviceDpi / 96f);
            int cw = W - PL - PR, ch = H - PT - PB;
            if (cw <= 10 || ch <= 10) return;
            if (e.X < PL || e.X > W - PR || e.Y < PT || e.Y > H - PB) return;

            float step = cw / (float)Math.Max(1, _dateRevenueData.Count);
            int idx = Math.Clamp((int)((e.X - PL) / step), 0, _dateRevenueData.Count - 1);
            var d = _dateRevenueData[idx];
            _ = DrillDownByDateAsync(d.Date);
        }

        private void PnlRouteChartGdi_MouseClick(object? sender, MouseEventArgs e)
        {
            if (sender is not Panel canvas || _routeRevenueData.Count == 0) return;

            decimal total = _routeRevenueData.Sum(r => r.Revenue);
            if (total <= 0) return;

            var pieRect = GetRoutePieRect(canvas);
            if (pieRect.Width <= 30) return;

            float cx = pieRect.X + pieRect.Width / 2f;
            float cy = pieRect.Y + pieRect.Height / 2f;
            float outer = pieRect.Width / 2f;
            float inner = outer * 0.52f;

            float dx = e.X - cx, dy = e.Y - cy;
            float dist = MathF.Sqrt(dx * dx + dy * dy);
            if (dist < inner || dist > outer) return;

            double angle = Math.Atan2(dy, dx) * 180.0 / Math.PI;
            if (angle < 0) angle += 360.0;

            double cursor = 0;
            for (int i = 0; i < _routeRevenueData.Count; i++)
            {
                var r = _routeRevenueData[i];
                double sweep = (double)(r.Revenue / total) * 360.0;
                if (angle >= cursor && angle <= cursor + sweep)
                {
                    _ = DrillDownByRouteAsync(r);
                    return;
                }
                cursor += sweep;
            }
        }

        private void PnlRouteLegend_MouseClick(object? sender, MouseEventArgs e)
        {
            if (sender is not Panel canvas || _routeRevenueData == null || _routeRevenueData.Count == 0)
                return;

            float s = canvas.DeviceDpi / 96f;
            int padX = (int)(RouteLegendPadX * s);
            int padY = (int)(RouteLegendPadY * s);
            int colW = Math.Max(1, (int)(RouteLegendColumnWidth * s));
            int cols = Math.Max(1, canvas.Width / colW);

            using var codeFont = new Font(ChartFontFamily, RouteLegendFontSize, FontStyle.Bold);
            float rowH = codeFont.GetHeight(canvas.DeviceDpi) + 4 * s;
            if (rowH <= 1) return;

            int rows = Math.Max(1, (int)((canvas.Height - 2 * padY) / rowH));
            int slots = cols * rows;
            int count = _routeRevenueData.Count;
            int shown = count <= slots ? count : Math.Max(1, slots - 1);

            if (e.X < padX || e.Y < padY) return;
            int col = (e.X - padX) / colW;
            int row = (int)((e.Y - padY) / rowH);
            if (col < 0 || col >= cols || row < 0 || row >= rows) return;

            int idx = col * rows + row;
            if (idx >= 0 && idx < shown)
            {
                _ = DrillDownByRouteAsync(_routeRevenueData[idx]);
            }
        }

        // =========================================================================
        //  XUẤT ẢNH BIỂU ĐỒ PNG (SkiaSharp off-screen, không phụ thuộc chế độ hiển thị)
        // =========================================================================
        private void ExportChartImage(bool isTimeChart)
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Route, PermissionAction.Export))
                return;

            string prefKey = isTimeChart ? "dashboard_chart_time" : "dashboard_chart_route";
            using SaveFileDialog sfd = new()
            {
                Title = isTimeChart
                    ? "Xuất ảnh biểu đồ doanh thu theo thời gian"
                    : "Xuất ảnh biểu đồ cơ cấu doanh thu theo tuyến",
                FileName = (isTimeChart ? "BieuDo_ThoiGian_" : "BieuDo_Tuyen_") +
                           $"{_lastFromDate:yyyyMMdd}_{_lastToDate:yyyyMMdd}",
                Filter = "File ảnh PNG (*.png)|*.png",
                DefaultExt = "png"
            };
            FileDialogHelper.ApplyLastDirectory(sfd, prefKey);
            if (sfd.ShowDialog() != DialogResult.OK)
                return;
            FileDialogHelper.RememberDirectory(prefKey, sfd.FileName);

            try
            {
                if (isTimeChart)
                {
                    if (_dateRevenueData.Count == 0)
                    {
                        MessageBox.Show("Chưa có dữ liệu để xuất biểu đồ.", UiTranslator.Translate("Thông báo"),
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    var chart = new SKCartesianChart
                    {
                        Series = CreateTimeSeries(_dateRevenueData),
                        XAxes = CreateTimeXAxes(_dateRevenueData),
                        YAxes = CreateTimeYAxes(_dateRevenueData),
                        LegendPosition = LiveChartsCore.Measure.LegendPosition.Bottom,
                        Width = 1200,
                        Height = 700,
                        AnimationsSpeed = TimeSpan.Zero
                    };
                    chart.SaveImage(sfd.FileName, SKEncodedImageFormat.Png, 100);
                }
                else
                {
                    if (_routeRevenueData.Count == 0)
                    {
                        MessageBox.Show("Chưa có dữ liệu để xuất biểu đồ.", UiTranslator.Translate("Thông báo"),
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    var chart = new SKPieChart
                    {
                        Series = CreateRouteSeries(_routeRevenueData),
                        InitialRotation = 45,
                        LegendPosition = LiveChartsCore.Measure.LegendPosition.Bottom,
                        LegendTextPaint = new SolidColorPaint(new SKColor(30, 41, 59)) { SKTypeface = RouteChartTypeface() },
                        Width = 1000,
                        Height = 700,
                        AnimationsSpeed = TimeSpan.Zero
                    };
                    chart.SaveImage(sfd.FileName, SKEncodedImageFormat.Png, 100);
                }

                MessageBox.Show($"Đã xuất ảnh biểu đồ PNG:\n{sfd.FileName}",
                    "Xuất ảnh thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi xuất ảnh biểu đồ PNG.");
                MessageBox.Show($"Lỗi xuất ảnh biểu đồ: {ex.Message}", UiTranslator.Translate("Lỗi"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =========================================================================
        //  GDI+ RENDERING (DOUBLE BUFFERED CANVAS TỰ VẼ - CHỐNG RUNG GIẬT FLICKER)
        // =========================================================================
        private static (int PL, int PR, int PT, int PB) GetTimeChartMargins(float scale) =>
            ((int)(58 * scale), (int)(34 * scale), (int)(28 * scale), (int)(32 * scale));

        private void PnlTimeChartGdi_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel canvas || _dateRevenueData == null || _dateRevenueData.Count == 0) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float s = canvas.DeviceDpi / 96f;
            int W = canvas.Width;
            int H = canvas.Height;
            var (PL, PR, PT, PB) = GetTimeChartMargins(s);
            int cw = W - PL - PR;
            int ch = H - PT - PB;

            if (cw <= 10 || ch <= 10) return;

            decimal dataMaxRev = _dateRevenueData.Max(d => d.Revenue);
            decimal maxRev = dataMaxRev <= 0 ? 1_000_000m : (decimal)NiceCeil((double)dataMaxRev * 1.18);

            int count = _dateRevenueData.Count;
            float step = cw / (float)Math.Max(1, count);
            float barWidth = Math.Max(1.5f, Math.Min(34f * s, step * 0.65f));
            bool showInlineLabels = count <= 16;
            bool showNodes = count <= 45;

            using var axisFont = new Font(ChartFontFamily, 7.8F);
            using var valFont = new Font(ChartFontFamily, 7.2F, FontStyle.Bold);
            using var labelBrush = new SolidBrush(Color.FromArgb(148, 163, 184));
            using var xBrush = new SolidBrush(Color.FromArgb(100, 116, 139));
            using var valBrush = new SolidBrush(Color.FromArgb(30, 41, 59));
            using var ticketAxisBrush = new SolidBrush(Color.FromArgb(234, 88, 12));
            using var ticketLabelBrush = new SolidBrush(Color.FromArgb(154, 52, 18));

            int dataMaxTickets = _dateRevenueData.Max(d => d.TicketCount);
            double maxTickets = dataMaxTickets <= 0 ? 1 : NiceCeil(dataMaxTickets * 1.1);

            // 1. Grid ngang & nhãn Y (trái: doanh thu, phải: số vé)
            using (var gridPen = new Pen(Color.FromArgb(241, 245, 249), 1))
            {
                for (int i = 0; i <= 4; i++)
                {
                    int gy = PT + ch * i / 4;
                    g.DrawLine(gridPen, PL, gy, W - PR, gy);

                    decimal val = maxRev * (4 - i) / 4m;
                    string yLabel = val >= 1_000_000m ? $"{val / 1_000_000m:0.##}tr"
                        : (val >= 1_000m ? $"{val / 1_000m:0.#}k" : $"{val:0}");
                    var ysz = g.MeasureString(yLabel, axisFont);
                    g.DrawString(yLabel, axisFont, labelBrush, PL - ysz.Width - 6 * s, gy - ysz.Height / 2f);

                    string tLabel = $"{maxTickets * (4 - i) / 4:0.#}";
                    var tsz = g.MeasureString(tLabel, axisFont);
                    g.DrawString(tLabel, axisFont, ticketAxisBrush, W - PR + 5 * s, gy - tsz.Height / 2f);
                }
            }

            // 2. Cột Doanh Thu (Bars)
            for (int i = 0; i < count; i++)
            {
                var d = _dateRevenueData[i];
                float cx = PL + step * i + step / 2f;
                float barHeight = (float)(d.Revenue / maxRev) * ch;
                if (barHeight <= 0.5f) continue;

                var rect = new RectangleF(cx - barWidth / 2f, PT + ch - barHeight, barWidth, barHeight);
                using var br = new LinearGradientBrush(rect, Color.FromArgb(16, 185, 129), Color.FromArgb(5, 150, 105), LinearGradientMode.Vertical);
                g.FillRectangle(br, rect);
            }

            // 3. Đường Xu Hướng Số Lượng Vé (vẽ sau cột để cột không che mất đường)
            var points = new List<PointF>(count);
            for (int i = 0; i < count; i++)
            {
                var d = _dateRevenueData[i];
                float cx = PL + step * i + step / 2f;
                float py = PT + ch - (float)(d.TicketCount / maxTickets) * ch;
                points.Add(new PointF(cx, py));
            }

            if (points.Count > 1)
            {
                using var linePen = new Pen(Color.FromArgb(234, 88, 12), count <= 60 ? 2.5f : 1.5f);
                g.DrawLines(linePen, points.ToArray());
            }

            if (showNodes && points.Count > 0)
            {
                float r = (count <= 16 ? 3.5f : 2.5f) * s;
                using var nodeFill = new SolidBrush(Color.White);
                using var nodeBorder = new Pen(Color.FromArgb(234, 88, 12), 2f);
                foreach (var pt in points)
                {
                    g.FillEllipse(nodeFill, pt.X - r, pt.Y - r, r * 2, r * 2);
                    g.DrawEllipse(nodeBorder, pt.X - r, pt.Y - r, r * 2, r * 2);
                }
            }

            // 4. Nhãn giá trị cột + nhãn X (Ngày)
            float maxXLabelW = 0;
            foreach (var item in _dateRevenueData)
                maxXLabelW = Math.Max(maxXLabelW, g.MeasureString(item.DateLabel, axisFont).Width);
            int labelEvery = Math.Max(1, (int)Math.Ceiling((maxXLabelW + 6 * s) / Math.Max(0.1f, step)));

            for (int i = 0; i < count; i++)
            {
                var d = _dateRevenueData[i];
                float cx = PL + step * i + step / 2f;
                float barHeight = (float)(d.Revenue / maxRev) * ch;
                float by = PT + ch - barHeight;

                if (showInlineLabels && barHeight > 0 && d.Revenue >= dataMaxRev * 0.06m)
                {
                    string topLabel = d.Revenue >= 1_000_000m ? $"{d.Revenue / 1_000_000m:0.##}tr"
                        : (d.Revenue >= 1_000m ? $"{d.Revenue / 1_000m:0}k" : $"{d.Revenue:0}");
                    var sz = g.MeasureString(topLabel, valFont);
                    if (barHeight >= sz.Height + 4 * s)
                    {
                        float tx = cx - sz.Width / 2f;
                        float ty = by + (barHeight - sz.Height) / 2f + 1 * s;
                        g.DrawString(topLabel, valFont, valBrush, tx, ty);
                    }
                    else
                    {
                        float tx = Math.Max(2 * s, Math.Min(cx - sz.Width / 2f, W - PR - sz.Width));
                        float ty = Math.Max(2 * s, by - sz.Height - 1 * s);
                        g.DrawString(topLabel, valFont, valBrush, tx, ty);
                    }
                }

                if (i % labelEvery == 0)
                {
                    var xsz = g.MeasureString(d.DateLabel, axisFont);
                    g.DrawString(d.DateLabel, axisFont, xBrush, cx - xsz.Width / 2f, H - PB + 5 * s);
                }
            }

            if (showInlineLabels)
            {
                for (int i = 0; i < points.Count; i++)
                {
                    int tickets = _dateRevenueData[i].TicketCount;
                    if (tickets <= 0) continue;
                    string tLabel = string.Format(UiTranslator.Translate("{0} vé"), tickets);
                    var tsz = g.MeasureString(tLabel, valFont);
                    float tx = Math.Max(2 * s, Math.Min(points[i].X - tsz.Width / 2f, W - PR - tsz.Width));
                    float ty = Math.Max(2 * s, points[i].Y - tsz.Height - 5 * s);
                    g.DrawString(tLabel, valFont, ticketLabelBrush, tx, ty);
                }
            }
        }

        // Bánh xe chiếm trọn vùng vẽ (legend đã tách sang panel pnlRouteLegend bên phải) và canh giữa.
        private static Rectangle GetRoutePieRect(Control canvas)
        {
            float s = canvas.DeviceDpi / 96f;
            int pad = (int)(10 * s);
            int diameter = Math.Min(canvas.Width, canvas.Height) - 2 * pad;
            if (diameter <= 30)
                return Rectangle.Empty;

            int pieX = (canvas.Width - diameter) / 2;
            int pieY = (canvas.Height - diameter) / 2;
            return new Rectangle(pieX, pieY, diameter, diameter);
        }

        // ---- Bố cục & vẽ chú thích tuyến (dùng chung cho LiveCharts2 và GDI+) ----
        private const float RouteLegendFontSize = 8.2F;
        private const int RouteLegendColumnWidth = 160; // px ở 96 DPI
        private const int RouteLegendPadX = 6;          // px ở 96 DPI
        private const int RouteLegendPadY = 6;          // px ở 96 DPI
        private const int RouteLegendRightPad = 4;      // px ở 96 DPI
        private const int RouteLegendDot = 9;           // px ở 96 DPI
        private const int RouteLegendDotGap = 5;        // px ở 96 DPI

        // Tính số dòng mỗi cột, số cột và bề rộng panel legend; gọi khi nạp dữ liệu hoặc khung đổi kích thước.
        private void UpdateRouteLegendLayout()
        {
            if (IsDisposed || Disposing || pnlRouteLegend is null || pnlRouteChartContainer is null) return;

            int count = _routeRevenueData?.Count ?? 0;
            if (count == 0)
            {
                pnlRouteLegend.Visible = false;
                return;
            }
            pnlRouteLegend.Visible = true;

            float s = pnlRouteChartContainer.DeviceDpi / 96f;
            int W = pnlRouteChartContainer.ClientSize.Width;
            int H = pnlRouteChartContainer.ClientSize.Height;
            if (W <= 0 || H <= 0) return;

            int padY = (int)(RouteLegendPadY * s);
            int piePad = (int)(10 * s);
            int colW = (int)(RouteLegendColumnWidth * s);

            using var font = new Font(ChartFontFamily, RouteLegendFontSize, FontStyle.Bold);
            float rowH = font.GetHeight(pnlRouteChartContainer.DeviceDpi) + 4 * s;
            int rows = Math.Max(1, (int)((H - 2 * padY) / rowH));
            int neededCols = Math.Max(1, (int)Math.Ceiling(count / (double)rows));

            // Giữ bánh xe tối thiểu ~42% bề rộng (hoặc gần hết chiều cao nếu có thể) rồi mới nới thêm cột legend.
            int pieMin = Math.Min(H - 2 * piePad, Math.Max((int)(120 * s), (int)(W * 0.42f)));
            int maxCols = Math.Max(1, (W - 2 * piePad - pieMin) / Math.Max(1, colW));
            int cols = Math.Max(1, Math.Min(neededCols, maxCols));
            int legendW = Math.Min(cols * colW, Math.Max(0, W - 2 * piePad - pieMin));
            if (legendW < colW)
                legendW = Math.Min(colW, Math.Max(0, W - 2 * piePad - (int)(90 * s)));

            pnlRouteLegend.Width = Math.Max(0, legendW);
        }

        private void PnlRouteLegend_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel canvas || _routeRevenueData == null || _routeRevenueData.Count == 0) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float s = canvas.DeviceDpi / 96f;
            int padX = (int)(RouteLegendPadX * s);
            int padY = (int)(RouteLegendPadY * s);
            int colW = (int)(RouteLegendColumnWidth * s);
            int cols = Math.Max(1, canvas.Width / Math.Max(1, colW));

            using var codeFont = new Font(ChartFontFamily, RouteLegendFontSize, FontStyle.Bold);
            using var amountFont = new Font(ChartFontFamily, 7.5F);
            using var codeBrush = new SolidBrush(Color.FromArgb(30, 41, 59));
            using var mutedBrush = new SolidBrush(Color.FromArgb(100, 116, 139));

            float textH = codeFont.GetHeight(g);
            float amountH = amountFont.GetHeight(g);
            float rowH = textH + 4 * s;
            int rows = Math.Max(1, (int)((canvas.Height - 2 * padY) / rowH));
            int slots = cols * rows;
            int count = _routeRevenueData.Count;
            int shown = count <= slots ? count : Math.Max(1, slots - 1);

            float dot = RouteLegendDot * s;
            float dotGap = RouteLegendDotGap * s;
            float rightPad = RouteLegendRightPad * s;

            using var noWrap = new StringFormat(StringFormatFlags.NoWrap)
            {
                Trimming = StringTrimming.EllipsisCharacter
            };
            using var rightFmt = new StringFormat(StringFormatFlags.NoWrap)
            {
                Alignment = StringAlignment.Far
            };

            for (int k = 0; k < shown; k++)
            {
                int col = k / rows;
                int row = k % rows;
                float x = padX + col * colW;
                float y = padY + row * rowH;

                var r = _routeRevenueData[k];
                var color = RouteChartPalette[k % RouteChartPalette.Length];

                using (var sb = new SolidBrush(color))
                {
                    g.FillEllipse(sb, x, y + (textH - dot) / 2f, dot, dot);
                }

                float contentX = x + dot + dotGap;
                float contentW = Math.Max(10, Math.Min(colW, canvas.Width - x) - (contentX - x) - rightPad);

                string pct = $"{r.Percentage:0.#}%";
                float pctW = g.MeasureString(pct, codeFont, 10000, noWrap).Width;
                g.DrawString(pct, codeFont, codeBrush,
                    new RectangleF(contentX, y, contentW, textH + 2), rightFmt);

                float leftW = Math.Max(0, contentW - pctW - 3 * s);
                float codeW = g.MeasureString(r.RouteCode, codeFont, 10000, noWrap).Width;
                if (leftW > 10 * s)
                {
                    g.DrawString(r.RouteCode, codeFont, codeBrush,
                        new RectangleF(contentX, y, Math.Min(leftW, codeW + 2), textH + 2), noWrap);

                    float amtX = contentX + codeW + 4 * s;
                    float amtW = contentX + leftW - amtX;
                    if (amtW > 12 * s)
                    {
                        string amount = FormatCompactAmount((double)r.Revenue);
                        g.DrawString(amount, amountFont, mutedBrush,
                            new RectangleF(amtX, y + (textH - amountH) / 2f, amtW, amountH + 2), noWrap);
                    }
                }
            }

            if (shown < count && shown < slots)
            {
                int col = shown / rows;
                int row = shown % rows;
                float x = padX + col * colW;
                float y = padY + row * rowH;
                string more = string.Format(UiTranslator.Translate("+{0} tuyến khác"), count - shown);
                g.DrawString(more, amountFont, mutedBrush,
                    new RectangleF(x + dot + dotGap, y + (textH - amountH) / 2f, colW - dot - dotGap, amountH + 2), noWrap);
            }
        }

        private void PnlRouteChartGdi_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel canvas || _routeRevenueData == null || _routeRevenueData.Count == 0) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float s = canvas.DeviceDpi / 96f;
            var pieRect = GetRoutePieRect(canvas);
            if (pieRect.Width <= 30) return;

            int diameter = pieRect.Width;
            int pieX = pieRect.X;
            int pieY = pieRect.Y;

            decimal total = _routeRevenueData.Sum(r => r.Revenue);

            if (total <= 0)
            {
                // Không có doanh thu trong kỳ: vẽ vòng tròn xám trung tính thể hiện 0% (không chia lát giả)
                using var emptyBrush = new SolidBrush(Color.FromArgb(226, 232, 240));
                g.FillEllipse(emptyBrush, pieRect);
            }
            else
            {
                float startAngle = 0;
                for (int i = 0; i < _routeRevenueData.Count; i++)
                {
                    var r = _routeRevenueData[i];
                    if (r.Revenue <= 0) continue;
                    float sweepAngle = (float)(r.Revenue / total) * 360f;
                    var col = RouteChartPalette[i % RouteChartPalette.Length];

                    using (var br = new SolidBrush(col))
                    {
                        g.FillPie(br, pieRect, startAngle, sweepAngle);
                    }
                    using (var pen = new Pen(Color.White, 2 * s))
                    {
                        g.DrawPie(pen, pieRect, startAngle, sweepAngle);
                    }

                    startAngle += sweepAngle;
                }
            }

            // Khoét lỗ tâm tạo hiệu ứng Donut Chart
            int holeDiameter = (int)(diameter * 0.52);
            int holeX = pieX + (diameter - holeDiameter) / 2;
            int holeY = pieY + (diameter - holeDiameter) / 2;
            using (var bgBr = new SolidBrush(Color.White))
            {
                g.FillEllipse(bgBr, holeX, holeY, holeDiameter, holeDiameter);
            }

            // Text tổng doanh thu ở tâm Donut
            using (var tf1 = new Font(ChartFontFamily, 7.5F, FontStyle.Bold))
            using (var tf2 = new Font(ChartFontFamily, 8.8F, FontStyle.Bold))
            using (var tb1 = new SolidBrush(Color.FromArgb(100, 116, 139)))
            using (var tb2 = new SolidBrush(Color.FromArgb(15, 23, 42)))
            {
                var s1 = UiTranslator.Translate("TỔNG CỘNG");
                string s2 = total >= 1_000_000m ? $"{total / 1_000_000m:0.##} tr" : $"{total:N0}";
                var sz1 = g.MeasureString(s1, tf1);
                var sz2 = g.MeasureString(s2, tf2);

                float cxText = holeX + holeDiameter / 2f;
                float cyText = holeY + holeDiameter / 2f;
                float topText = cyText - (sz1.Height + sz2.Height) / 2f;
                g.DrawString(s1, tf1, tb1, cxText - sz1.Width / 2f, topText);
                g.DrawString(s2, tf2, tb2, cxText - sz2.Width / 2f, topText + sz1.Height - 2 * s);
            }
        }

        /// <summary>Ghi lại nhãn số liệu theo ngôn ngữ hiện hành (template đã dịch trong từ điển).</summary>
        private void RefreshLocalizedTexts()
        {
            if (IsDisposed || Disposing) return;

            lblStatRevenue.Text = string.Format(UiTranslator.Translate("{0:N0} VNĐ"), _summary.TotalRevenue);
            lblStatTickets.Text = string.Format(UiTranslator.Translate("{0:N0} vé"), _summary.TotalTickets);
            lblStatRoutes.Text = string.Format(UiTranslator.Translate("{0} tuyến"), _summary.ActiveRoutes);
            lblStatVehicles.Text = string.Format(UiTranslator.Translate("{0} xe"), _summary.ActiveVehicles);

            lblCardRevenueSub.Text = string.Format(
                UiTranslator.Translate("Hôm nay: {0:N0} VNĐ ({1} vé)"), _summary.TodayRevenue, _summary.TodayTickets);

            lblFooterRecords.Text = string.Format(
                UiTranslator.Translate("Tổng ghi nhận: {0:N0} vé bán thành công | Giá vé TB: {1:N0} VNĐ"),
                _summary.TotalTickets, _summary.AverageTicketPrice);

            if (_drillDate.HasValue || _drillRouteId.HasValue)
            {
                UpdateDrillDownFooterStatus();
            }
            else if (!string.IsNullOrEmpty(_lastLoadError))
            {
                lblFooterStatus.Text = string.Format(UiTranslator.Translate("⚠️ Lỗi nạp số liệu: {0}"), _lastLoadError);
                lblFooterStatus.ForeColor = Color.FromArgb(239, 68, 68);
            }
            else if (_hasSyncedOnce)
            {
                lblFooterStatus.Text = UiTranslator.Translate("● Đã đồng bộ dữ liệu giao dịch vé thực tế từ CSDL");
                lblFooterStatus.ForeColor = Color.FromArgb(16, 185, 129);
            }
        }

        private void DgvRecentTransactions_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0 || dgvRecentTransactions.Columns[e.ColumnIndex].Name != "colPaymentStatus") return;
            if (e.Value is not string status) return;

            string localized = status switch
            {
                "Paid" => UiTranslator.Translate("Đã thanh toán"),
                "Pending" => UiTranslator.Translate("Chờ thanh toán"),
                "Refunded" => UiTranslator.Translate("Đã hoàn tiền"),
                "Failed" => UiTranslator.Translate("Thất bại"),
                _ => status
            };
            if (localized != status)
            {
                e.Value = localized;
                e.FormattingApplied = true;
            }
        }

        private void HandleCultureChanged()
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(HandleCultureChanged));
                return;
            }

            // Cho phép UiTranslator dịch các nhãn tĩnh trước khi đo đạc lại chiều rộng responsive
            UiTranslator.Apply(this);
            RefreshDateFilterOptions();
            UpdateToggleModeButton();
            RefreshLocalizedTexts();
            AdjustResponsiveLayout();

            dgvRecentTransactions.Invalidate();
            pnlRouteLegend.Invalidate();
            if (!_isGdiMode)
            {
                RenderLiveChartsTime(_dateRevenueData);
                RenderLiveChartsRoutes(_routeRevenueData);
            }
            else
            {
                pnlTimeChartGdi.Invalidate();
                pnlRouteChartGdi.Invalidate();
            }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            CultureHelper.CultureChanged -= HandleCultureChanged;
            _clockTimer?.Stop();
            _clockTimer?.Dispose();
            _dateChangeDebounceTimer?.Stop();
            _dateChangeDebounceTimer?.Dispose();
            base.OnHandleDestroyed(e);
        }
    }
}
