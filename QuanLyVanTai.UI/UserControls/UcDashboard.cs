using Core.Configs;
using Core.Helpers;
using Core.Logging;
using Core.Security;
using FontAwesome.Sharp;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using LiveChartsCore.SkiaSharpView.SKCharts;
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
        private readonly IDashboardService _dashboardService;
        private readonly RevenueReportPdfExportService _pdfExportService;
        private bool _isGdiMode = false;
        private List<RevenueByDateDto> _dateRevenueData = new();
        private List<RevenueByRouteDto> _routeRevenueData = new();
        private DashboardSummaryDto _summary = new();
        private DateTime _lastFromDate = DateTime.Today.AddDays(-6);
        private DateTime _lastToDate = DateTime.Today;
        private DateTime? _drillDate;
        private int? _drillRouteId;
        private System.Windows.Forms.Timer? _clockTimer;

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

            // Đăng ký sự kiện vẽ GDI+
            pnlTimeChartGdi.Paint += PnlTimeChartGdi_Paint;
            pnlTimeChartGdi.Resize += (_, _) => pnlTimeChartGdi.Invalidate();

            pnlRouteChartGdi.Paint += PnlRouteChartGdi_Paint;
            pnlRouteChartGdi.Resize += (_, _) => pnlRouteChartGdi.Invalidate();

            // Drill-down: click vào cột/đường/ lát biểu đồ để xem chi tiết giao dịch
            pnlTimeChartGdi.MouseClick += PnlTimeChartGdi_MouseClick;
            pnlRouteChartGdi.MouseClick += PnlRouteChartGdi_MouseClick;
            cartesianChartTime.DataPointerDown += (s, points) =>
            {
                if (points is null) return;
                var point = points.FirstOrDefault();
                if (point is null || point.Index < 0 || point.Index >= _dateRevenueData.Count) return;
                var d = _dateRevenueData[point.Index];
                _ = DrillDownAsync(d.Date, null, string.Format(UiTranslator.Translate("ngày {0}"), d.Date.ToString("dd/MM/yyyy")));
            };
            pieChartRoutes.DataPointerDown += (s, points) =>
            {
                if (points is null) return;
                var point = points.FirstOrDefault();
                if (point?.Context?.Series is null) return;
                var series = pieChartRoutes.Series?.ToArray() ?? Array.Empty<ISeries>();
                int idx = Array.IndexOf(series, point.Context.Series);
                if (idx < 0 || idx >= _routeRevenueData.Count) return;
                var r = _routeRevenueData[idx];
                _ = DrillDownAsync(null, r.RouteId, string.Format(UiTranslator.Translate("tuyến {0} ({1})"), r.RouteCode, r.RouteName));
            };

            // Cấu hình sự kiện bộ lọc
            cboDateFilter.SelectedIndex = 0; // "7 ngày gần nhất"
            cboDateFilter.SelectedIndexChanged += CboDateFilter_SelectedIndexChanged;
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

            // Dịch lại các nhãn số liệu + biểu đồ khi người dùng đổi ngôn ngữ
            CultureHelper.CultureChanged += HandleCultureChanged;

            // Nạp dữ liệu lần đầu
            ApplySelectedDatePreset();
            _ = LoadDashboardDataAsync();
        }

        private static void EnableDoubleBuffering(Control control)
        {
            var prop = typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            prop?.SetValue(control, true, null);
        }

        private void CboDateFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ApplySelectedDatePreset();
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
            if (_isGdiMode)
            {
                cartesianChartTime.Visible = false;
                pnlTimeChartGdi.Visible = true;

                pieChartRoutes.Visible = false;
                pnlRouteChartGdi.Visible = true;

                btnToggleMode.Text = " Chế độ: GDI+ Canvas (Trực tiếp)";
                btnToggleMode.IconChar = IconChar.PaintBrush;
                btnToggleMode.IconColor = ThemeConfig.PrimaryColor;

                pnlTimeChartGdi.Invalidate();
                pnlRouteChartGdi.Invalidate();
            }
            else
            {
                pnlTimeChartGdi.Visible = false;
                cartesianChartTime.Visible = true;

                pnlRouteChartGdi.Visible = false;
                pieChartRoutes.Visible = true;

                btnToggleMode.Text = " Chế độ: LiveCharts2 (Hiện đại)";
                btnToggleMode.IconChar = IconChar.ChartLine;
                btnToggleMode.IconColor = ThemeConfig.PrimaryColor;

                RenderLiveChartsTime(_dateRevenueData);
                RenderLiveChartsRoutes(_routeRevenueData);
            }
        }

        // =========================================================================
        //  DATA LOADING & BINDING (ASYNC - PHẢN ÁNH DỮ LIỆU THẬT CSDL)
        // =========================================================================
        public async Task LoadDashboardDataAsync()
        {
            try
            {
                lblFooterStatus.Text = UiTranslator.Translate("⏳ Đang truy vấn và tính toán thống kê giao dịch vé...");
                lblFooterStatus.ForeColor = Color.FromArgb(234, 88, 12);
                btnRefresh.Enabled = false;
                btnApplyFilter.Enabled = false;

                // Bỏ trạng thái drill-down khi tải lại dữ liệu tổng quan
                _drillDate = null;
                _drillRouteId = null;

                DateTime fromDate = dtpFromDate.Value.Date;
                DateTime toDate = dtpToDate.Value.Date;

                // Tác vụ nền truy vấn đồng thời qua DashboardService (BLL)
                var summaryTask = _dashboardService.GetSummaryAsync(fromDate, toDate);
                var dateRevenueTask = _dashboardService.GetRevenueByDateAsync(fromDate, toDate);
                var routeRevenueTask = _dashboardService.GetRevenueByRouteAsync(fromDate, toDate);
                var recentTask = _dashboardService.GetRecentTransactionsAsync(15);

                await Task.WhenAll(summaryTask, dateRevenueTask, routeRevenueTask, recentTask);

                var summary = await summaryTask;
                _dateRevenueData = await dateRevenueTask;
                _routeRevenueData = await routeRevenueTask;
                var recentTransactions = await recentTask;

                // Giữ snapshot số liệu để xuất PDF khớp đúng những gì đang hiển thị
                _summary = summary;
                _lastFromDate = fromDate;
                _lastToDate = toDate;

                // 1. Cập nhật Stat Cards (dùng template đã dịch theo ngôn ngữ hiện hành)
                RefreshLocalizedTexts();

                // 2. Cập nhật Biểu đồ (LiveCharts2 hoặc GDI+)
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
                lblFooterStatus.Text = string.Format(
                    UiTranslator.Translate("⚠️ Lỗi nạp số liệu: {0}"), ex.Message);
                lblFooterStatus.ForeColor = Color.FromArgb(239, 68, 68);
            }
            finally
            {
                btnRefresh.Enabled = true;
                btnApplyFilter.Enabled = true;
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
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc. Vui lòng chọn lại khoảng thời gian hợp lệ.",
                    "Khoảng thời gian không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (selectedFrom != _lastFromDate || selectedTo != _lastToDate)
            {
                await LoadDashboardDataAsync();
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
                MessageBox.Show($"Lỗi xem trước báo cáo doanh thu: {ex.Message}", "Lỗi",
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
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xuất báo cáo PDF: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            // Cột khai báo trước để đường xu hướng số vé luôn vẽ đè lên trên (không bị cột che mất);
            // nhãn doanh thu đặt giữa lòng cột nên không bị đường cắt ngang.
            return new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = UiTranslator.Translate("Doanh thu (VNĐ)"),
                    Values = revenues,
                    Fill = new SolidColorPaint(new SKColor(16, 185, 129)), // Emerald
                    Stroke = new SolidColorPaint(new SKColor(5, 150, 105), 1.5f),
                    MaxBarWidth = 46,
                    Rx = 4,
                    Ry = 4,
                    DataLabelsPaint = new SolidColorPaint(new SKColor(30, 41, 59)),
                    DataLabelsSize = 11,
                    DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Middle,
                    DataLabelsFormatter = p => p.Model <= 0 || p.Model < maxRevenue * 0.06
                        ? ""
                        : (p.Model >= 1_000_000 ? $"{p.Model / 1_000_000:0.##} tr"
                            : (p.Model >= 1_000 ? $"{p.Model / 1_000:0} k" : $"{p.Model:0}")),
                    YToolTipLabelFormatter = p => string.Format(UiTranslator.Translate("{0:N0} VNĐ"), p.Model),
                    ScalesYAt = 0
                },
                new LineSeries<double>
                {
                    Name = UiTranslator.Translate("Số lượng vé"),
                    Values = ticketCounts,
                    Stroke = new SolidColorPaint(new SKColor(234, 88, 12), 2.5f), // Orange
                    GeometryStroke = new SolidColorPaint(new SKColor(234, 88, 12), 2f),
                    GeometryFill = new SolidColorPaint(SKColors.White),
                    GeometrySize = 8,
                    Fill = null,
                    DataLabelsPaint = new SolidColorPaint(new SKColor(154, 52, 18)),
                    DataLabelsSize = 10,
                    DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top,
                    DataLabelsFormatter = p => p.Model > 0
                        ? string.Format(UiTranslator.Translate("{0} vé"), p.Model)
                        : "",
                    YToolTipLabelFormatter = p => string.Format(UiTranslator.Translate("{0} vé"), p.Model),
                    ScalesYAt = 1
                }
            };
        }

        private static Axis[] CreateTimeXAxes(List<RevenueByDateDto> data)
        {
            var labels = data.Select(d => d.DateLabel).ToArray();
            return new Axis[]
            {
                new Axis
                {
                    Labels = labels,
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
            pieChartRoutes.LegendPosition = LiveChartsCore.Measure.LegendPosition.Right;
            pieChartRoutes.LegendTextSize = 13;
            pieChartRoutes.LegendTextPaint = new SolidColorPaint(new SKColor(30, 41, 59)) { SKTypeface = RouteChartTypeface() };
            pieChartRoutes.TooltipTextPaint = new SolidColorPaint(new SKColor(30, 41, 59)) { SKTypeface = RouteChartTypeface() };
            pieChartRoutes.TooltipPosition = LiveChartsCore.Measure.TooltipPosition.Top;
        }

        private static ISeries[] CreateRouteSeries(List<RevenueByRouteDto> data)
        {
            ApplyChartTypeface();
            var palette = new SKColor[]
            {
                new(234, 88, 12),    // Orange
                new(16, 185, 129),   // Emerald
                new(14, 165, 233),   // Sky
                new(139, 92, 246),   // Purple
                new(239, 68, 68),    // Red
                new(236, 72, 153),   // Pink
                new(245, 158, 11),   // Amber
            };

            var seriesList = new List<ISeries>();
            for (int i = 0; i < data.Count; i++)
            {
                var item = data[i];
                var color = palette[i % palette.Length];
                seriesList.Add(new PieSeries<double>
                {
                    Name = item.RouteName,
                    Values = new double[] { (double)item.Revenue },
                    Fill = new SolidColorPaint(color),
                    Stroke = new SolidColorPaint(SKColors.White, 2),
                    // Nhãn % đặt trong lòng miếng: bỏ vòng nhãn ngoài nên LiveCharts không trừ ~70px đường kính, biểu đồ to gần hết khung.
                    DataLabelsPaint = new SolidColorPaint(new SKColor(30, 41, 59)),
                    DataLabelsSize = 12,
                    DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                    DataLabelsFormatter = p => item.Percentage >= 5 ? $"{item.Percentage:0.#}%" : "",
                    ToolTipLabelFormatter = point => string.Format(
                        UiTranslator.Translate("{0} ({1}): {2:N0} VNĐ ({3}%)"),
                        item.RouteCode, item.RouteName, point.Model, item.Percentage)
                });
            }

            return seriesList.ToArray();
        }

        // =========================================================================
        //  DRILL-DOWN: CLICK BIỂU ĐỒ → LỌC BẢNG GIAO DỊCH CHI TIẾT
        // =========================================================================
        private async Task DrillDownAsync(DateTime? date, int? routeId, string description)
        {
            try
            {
                _drillDate = date;
                _drillRouteId = routeId;

                var rows = await _dashboardService.GetTransactionsByFilterAsync(date, routeId);
                dgvRecentTransactions.DataSource = rows;

                lblFooterStatus.Text = string.Format(
                    UiTranslator.Translate("🔎 Đang xem chi tiết {0}: {1} giao dịch (bấm Làm mới để bỏ lọc)"),
                    description, rows.Count);
                lblFooterStatus.ForeColor = Color.FromArgb(234, 88, 12);
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi tải dữ liệu drill-down từ biểu đồ dashboard.");
                lblFooterStatus.Text = string.Format(
                    UiTranslator.Translate("⚠️ Lỗi tải chi tiết: {0}"), ex.Message);
                lblFooterStatus.ForeColor = Color.FromArgb(239, 68, 68);
            }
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
            _ = DrillDownAsync(d.Date, null,
                string.Format(UiTranslator.Translate("ngày {0}"), d.Date.ToString("dd/MM/yyyy")));
        }

        private void PnlRouteChartGdi_MouseClick(object? sender, MouseEventArgs e)
        {
            if (sender is not Panel canvas || _routeRevenueData.Count == 0) return;

            var pieRect = GetRoutePieRect(canvas, out _);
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

            decimal total = _routeRevenueData.Sum(r => r.Revenue);
            double cursor = 0;
            for (int i = 0; i < _routeRevenueData.Count; i++)
            {
                var r = _routeRevenueData[i];
                double sweep = total > 0 ? (double)(r.Revenue / total) * 360.0 : 360.0 / _routeRevenueData.Count;
                if (angle >= cursor && angle <= cursor + sweep)
                {
                    _ = DrillDownAsync(null, r.RouteId,
                        string.Format(UiTranslator.Translate("tuyến {0} ({1})"), r.RouteCode, r.RouteName));
                    return;
                }
                cursor += sweep;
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
                        MessageBox.Show("Chưa có dữ liệu để xuất biểu đồ.", "Thông báo",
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
                        MessageBox.Show("Chưa có dữ liệu để xuất biểu đồ.", "Thông báo",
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
                MessageBox.Show($"Lỗi xuất ảnh biểu đồ: {ex.Message}", "Lỗi",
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
            float barWidth = Math.Min(34f * s, step * 0.6f);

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
                if (barHeight <= 0) continue;

                var rect = new RectangleF(cx - barWidth / 2f, PT + ch - barHeight, barWidth, barHeight);
                using var br = new LinearGradientBrush(rect, Color.FromArgb(16, 185, 129), Color.FromArgb(5, 150, 105), LinearGradientMode.Vertical);
                g.FillRectangle(br, rect);
            }

            // 3. Đường Xu Hướng Số Lượng Vé (vẽ sau cột để cột không che mất đường)
            var points = new List<PointF>();
            for (int i = 0; i < count; i++)
            {
                var d = _dateRevenueData[i];
                float cx = PL + step * i + step / 2f;
                float py = PT + ch - (float)(d.TicketCount / maxTickets) * ch;
                points.Add(new PointF(cx, py));
            }

            if (points.Count > 1)
            {
                using var linePen = new Pen(Color.FromArgb(234, 88, 12), 2.5f);
                g.DrawLines(linePen, points.ToArray());

                float r = 3.5f * s;
                using var nodeFill = new SolidBrush(Color.White);
                using var nodeBorder = new Pen(Color.FromArgb(234, 88, 12), 2f);
                foreach (var pt in points)
                {
                    g.FillEllipse(nodeFill, pt.X - r, pt.Y - r, r * 2, r * 2);
                    g.DrawEllipse(nodeBorder, pt.X - r, pt.Y - r, r * 2, r * 2);
                }
            }

            // 4. Nhãn giá trị cột + nhãn X (Ngày) - vẽ sau cùng để luôn nằm trên cùng
            float maxXLabelW = 0;
            foreach (var item in _dateRevenueData)
                maxXLabelW = Math.Max(maxXLabelW, g.MeasureString(item.DateLabel, axisFont).Width);
            int labelEvery = Math.Max(1, (int)Math.Ceiling((maxXLabelW + 6 * s) / step));

            for (int i = 0; i < count; i++)
            {
                var d = _dateRevenueData[i];
                float cx = PL + step * i + step / 2f;
                float barHeight = (float)(d.Revenue / maxRev) * ch;
                float bx = cx - barWidth / 2f;
                float by = PT + ch - barHeight;

                if (barHeight > 0 && d.Revenue >= dataMaxRev * 0.06m)
                {
                    string topLabel = d.Revenue >= 1_000_000m ? $"{d.Revenue / 1_000_000m:0.##}tr"
                        : (d.Revenue >= 1_000m ? $"{d.Revenue / 1_000m:0}k" : $"{d.Revenue:0}");
                    var sz = g.MeasureString(topLabel, valFont);
                    if (barHeight >= sz.Height + 4 * s)
                    {
                        // Cột đủ cao: nhãn nằm giữa lòng cột, tránh xa đường xu hướng
                        float tx = cx - sz.Width / 2f;
                        float ty = by + (barHeight - sz.Height) / 2f + 1 * s;
                        g.DrawString(topLabel, valFont, valBrush, tx, ty);
                    }
                    else
                    {
                        // Cột quá thấp: đặt nhãn ngay trên đầu cột (không để vượt khung vẽ)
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

            // Nhãn số vé ngay trên từng điểm xanh để phân biệt rõ với cột doanh thu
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

        private static Rectangle GetRoutePieRect(Control canvas, out Rectangle legendRect)
        {
            float s = canvas.DeviceDpi / 96f;
            int W = canvas.Width;
            int H = canvas.Height;
            int pad = (int)(10 * s);

            int diameter = Math.Min(H - 2 * pad, (int)(W - pad * 3 - 150 * s));
            if (diameter < 60 * s)
                diameter = Math.Min((int)(W * 0.5f), H - 2 * pad);
            if (diameter <= 30)
            {
                legendRect = Rectangle.Empty;
                return Rectangle.Empty;
            }

            int pieX = pad;
            int pieY = (H - diameter) / 2;
            legendRect = Rectangle.FromLTRB(pieX + diameter + (int)(14 * s), pad, W - pad, H - pad);
            return new Rectangle(pieX, pieY, diameter, diameter);
        }

        private void PnlRouteChartGdi_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel canvas || _routeRevenueData == null || _routeRevenueData.Count == 0) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float s = canvas.DeviceDpi / 96f;
            var pieRect = GetRoutePieRect(canvas, out var legendRect);
            if (pieRect.Width <= 30) return;

            int diameter = pieRect.Width;
            int pieX = pieRect.X;
            int pieY = pieRect.Y;

            var colors = new Color[]
            {
                Color.FromArgb(234, 88, 12),    // Orange
                Color.FromArgb(16, 185, 129),   // Emerald
                Color.FromArgb(14, 165, 233),   // Sky
                Color.FromArgb(139, 92, 246),   // Purple
                Color.FromArgb(239, 68, 68),    // Red
                Color.FromArgb(236, 72, 153),   // Pink
                Color.FromArgb(245, 158, 11),   // Amber
            };

            decimal total = _routeRevenueData.Sum(r => r.Revenue);
            float startAngle = 0;

            for (int i = 0; i < _routeRevenueData.Count; i++)
            {
                var r = _routeRevenueData[i];
                float sweepAngle = total > 0 ? (float)(r.Revenue / total) * 360f : 360f / _routeRevenueData.Count;
                var col = colors[i % colors.Length];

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

            // Legend bên phải (đo theo chiều cao font thực tế để không đè chữ khi DPI > 100%)
            if (legendRect.Width <= 10 || legendRect.Height <= 10) return;

            using var nameFont = new Font(ChartFontFamily, 8.2F, FontStyle.Bold);
            using var subFont = new Font(ChartFontFamily, 7.8F);
            using var nameBrush = new SolidBrush(Color.FromArgb(30, 41, 59));
            using var subBrush = new SolidBrush(Color.FromArgb(100, 116, 139));

            float nameH = nameFont.GetHeight(g);
            float subH = subFont.GetHeight(g);
            float rowGap = 9 * s;
            float rowH = nameH + subH + rowGap;
            int maxRows = Math.Max(1, (int)((legendRect.Height + rowGap) / rowH));
            int shown = Math.Min(_routeRevenueData.Count, maxRows);
            if (shown < _routeRevenueData.Count && shown > 1) shown--;

            float dot = 9 * s;
            float indent = 15 * s;
            float textX = legendRect.X + indent;
            float textW = Math.Max(10, legendRect.Right - textX);
            using var ellipsis = new StringFormat(StringFormatFlags.NoWrap)
            {
                Trimming = StringTrimming.EllipsisCharacter
            };

            float legY = legendRect.Y;
            for (int i = 0; i < shown; i++)
            {
                var r = _routeRevenueData[i];
                var col = colors[i % colors.Length];

                using (var sb = new SolidBrush(col))
                {
                    g.FillEllipse(sb, legendRect.X, legY + (nameH - dot) / 2f, dot, dot);
                }

                string line1 = $"{r.RouteCode} ({r.Percentage:0.#}%)";
                string line2 = string.Format(
                    UiTranslator.Translate("{0:N0} VNĐ ({1} vé)"), r.Revenue, r.TicketCount);

                g.DrawString(line1, nameFont, nameBrush,
                    new RectangleF(textX, legY, textW, nameH + 2), ellipsis);
                g.DrawString(line2, subFont, subBrush,
                    new RectangleF(textX, legY + nameH, textW, subH + 2), ellipsis);

                legY += rowH;
            }

            if (shown < _routeRevenueData.Count)
            {
                string more = string.Format(
                    UiTranslator.Translate("+{0} tuyến khác"), _routeRevenueData.Count - shown);
                g.DrawString(more, subFont, subBrush,
                    new RectangleF(textX, legY, textW, subH + 2), ellipsis);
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

            RefreshLocalizedTexts();
            dgvRecentTransactions.Invalidate();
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
            base.OnHandleDestroyed(e);
        }
    }
}
