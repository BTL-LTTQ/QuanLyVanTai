using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Text.Json;
using Core.Configs;
using Core.Helpers;
using Core.Logging;
using Microsoft.Web.WebView2.Core;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.UI.Utils;

namespace QuanLyVanTai.UI.UserControls
{
    public partial class UcCustomerRouteMap : UserControl
    {
        private readonly RouteMapService _routeMapService;
        private List<RouteListDto> _routes = new();
        private RouteMapDto? _currentRouteMap;
        private bool _isWebViewReady = false;
        private bool _isMapDocumentLoaded = false;
        private TaskCompletionSource<bool>? _mapDocumentLoadedTcs;
        private string _activeLayerName = "street";
        private int? _targetRouteId;
        private bool _suppressRouteSelectionChange;
        private bool _suppressStationSelectionChange;
        private int _routeLoadVersion;

        public event Action<string, bool>? OnStatusChanged;
        public event Action<int>? OnNavigateToBooking;

        public UcCustomerRouteMap() : this(null)
        {
        }

        public UcCustomerRouteMap(int? initialRouteId)
        {
            InitializeComponent();
            _targetRouteId = initialRouteId;

            // Chống crash Visual Studio Designer theo chuẩn LTTQ
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode)
            {
                _routeMapService = null!;
                return;
            }

            _routeMapService = AppServices.GetRequiredService<RouteMapService>();
            SetupUi();
            WireEvents();
        }

        private void SetupUi()
        {
            this.Font = ThemeConfig.MainFont;
            this.BackColor = ThemeConfig.BackgroundColor;

            // Thanh tác vụ đáy + nút bấm theo chuẩn ThemeConfig (ButtonRole)
            ThemeConfig.StyleActionBar(flpLeftActions);
            ThemeConfig.StyleButton(btnDatVeTuyenNay, ButtonRole.Success, FontAwesome.Sharp.IconChar.Ticket);
            ThemeConfig.StyleButton(btnMoGoogleMaps, ButtonRole.Outline, FontAwesome.Sharp.IconChar.ArrowUpRightFromSquare);
            ThemeConfig.StyleButton(btnFitBounds, ButtonRole.Secondary, FontAwesome.Sharp.IconChar.Expand);
            ThemeConfig.StyleButton(btnExportMapImage, ButtonRole.Outline, FontAwesome.Sharp.IconChar.Camera);

            ThemeConfig.StyleButton(btnLamMoi, ButtonRole.Secondary, FontAwesome.Sharp.IconChar.Rotate);
            btnLamMoi.ImageAlign = ContentAlignment.MiddleCenter;
            btnLamMoi.Padding = new Padding(0);

            StyleLayerButton(btnLayerStreet, true);
            StyleLayerButton(btnLayerSatellite, false);
            StyleLayerButton(btnLayerTopo, false);

            ThemeConfig.StyleDataGridView(dgvStations, rowHeight: 34, headerHeight: 38);
        }

        private void StyleLayerButton(FontAwesome.Sharp.IconButton btn, bool isActive)
        {
            if (isActive)
            {
                btn.BackColor = ThemeConfig.PrimaryLight;
                btn.ForeColor = ThemeConfig.PrimaryColor;
                btn.FlatAppearance.BorderColor = Color.FromArgb(253, 186, 116);
                btn.IconColor = ThemeConfig.PrimaryColor;
            }
            else
            {
                btn.BackColor = Color.White;
                btn.ForeColor = ThemeConfig.TextMuted;
                btn.FlatAppearance.BorderColor = ThemeConfig.BorderColor;
                btn.IconColor = ThemeConfig.TextMuted;
            }
        }

        private void WireEvents()
        {
            this.Load += async (s, e) =>
            {
                await InitializeWebViewAsync();
                await LoadRoutesAsync();
            };

            cboTuyenXe.SelectedIndexChanged += async (s, e) =>
            {
                if (_suppressRouteSelectionChange) return;
                if (cboTuyenXe.SelectedValue is int routeId)
                {
                    await LoadSelectedRouteMapAsync(routeId);
                }
            };

            btnLamMoi.Click += async (s, e) =>
            {
                await LoadRoutesAsync();
            };

            dgvStations.SelectionChanged += (s, e) =>
            {
                if (_suppressStationSelectionChange) return;
                OnStationRowSelected();
            };

            btnFitBounds.Click += async (s, e) =>
            {
                await RunMapScriptAsync("fitRouteBounds();");
                lblMapStatus.ForeColor = Color.FromArgb(100, 116, 139);
                lblMapStatus.Text = UiTranslator.Translate("Đã căn chỉnh hiển thị toàn bộ lộ trình");
            };

            btnDatVeTuyenNay.Click += (s, e) =>
            {
                if (_currentRouteMap != null)
                {
                    OnNavigateToBooking?.Invoke(_currentRouteMap.RouteId);
                }
            };

            btnMoGoogleMaps.Click += (s, e) =>
            {
                OpenGoogleMapsInBrowser();
            };

            btnExportMapImage.Click += async (s, e) =>
            {
                await ExportMapImageAsync();
            };

            // Chuyển đổi lớp bản đồ
            btnLayerStreet.Click += async (s, e) => await SwitchLayerAsync(btnLayerStreet, "street");
            btnLayerSatellite.Click += async (s, e) => await SwitchLayerAsync(btnLayerSatellite, "satellite");
            btnLayerTopo.Click += async (s, e) => await SwitchLayerAsync(btnLayerTopo, "topo");
        }

        private async Task SwitchLayerAsync(FontAwesome.Sharp.IconButton activeButton, string layerName)
        {
            _activeLayerName = layerName;
            StyleLayerButton(btnLayerStreet, activeButton == btnLayerStreet);
            StyleLayerButton(btnLayerSatellite, activeButton == btnLayerSatellite);
            StyleLayerButton(btnLayerTopo, activeButton == btnLayerTopo);
            await RunMapScriptAsync($"setMapLayer('{layerName}');");
        }

        private async Task RunMapScriptAsync(string script)
        {
            if (!_isWebViewReady) return;

            try
            {
                await webViewMap.ExecuteScriptAsync(script);
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi thực thi JavaScript trên bản đồ");
            }
        }

        private async Task InitializeWebViewAsync()
        {
            try
            {
                lblLoading.Visible = true;
                lblLoading.Text = UiTranslator.Translate("Đang khởi tạo môi trường Bản đồ số WebView2...");

                // Lưu UserData ở LocalApplicationData để tránh lỗi phân quyền thư mục
                string userDataFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "QuanLyVanTai",
                    "WebView2_UserData");

                Directory.CreateDirectory(userDataFolder);

                var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
                await webViewMap.EnsureCoreWebView2Async(env);

                webViewMap.CoreWebView2.Settings.IsStatusBarEnabled = false;
                webViewMap.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
                webViewMap.CoreWebView2.Settings.IsZoomControlEnabled = true;

                // Lắng nghe thông điệp gửi ngược từ JavaScript trong WebView về WinForms
                webViewMap.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;
                webViewMap.NavigationCompleted += WebViewMap_NavigationCompleted;

                _isWebViewReady = true;
                lblLoading.Visible = false;
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi khi khởi tạo Microsoft WebView2");
                lblLoading.Visible = true;
                lblLoading.Text = UiTranslator.Translate("Không thể tải WebView2. Vui lòng đảm bảo máy tính đã cài đặt Microsoft Edge WebView2 Runtime.");
            }
        }

        private async void WebViewMap_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (e.IsSuccess)
            {
                _isMapDocumentLoaded = true;
                _mapDocumentLoadedTcs?.TrySetResult(true);
                if (_activeLayerName != "street")
                {
                    await RunMapScriptAsync($"setMapLayer('{_activeLayerName}');");
                }
            }
            else
            {
                _mapDocumentLoadedTcs?.TrySetResult(false);
            }
        }

        private void CoreWebView2_WebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                // JS gửi object JSON; TryGetWebMessageAsString() sẽ ném lỗi với message dạng JSON
                string rawJson = e.WebMessageAsJson;
                if (string.IsNullOrWhiteSpace(rawJson)) return;

                using var doc = JsonDocument.Parse(rawJson);
                var root = doc.RootElement;

                if (!root.TryGetProperty("type", out var typeProp)) return;

                switch (typeProp.GetString())
                {
                    case "stationSelected" when root.TryGetProperty("stationId", out var idProp):
                        SelectStationInGrid(idProp.GetInt32());
                        break;

                    case "mapReady":
                        _isMapDocumentLoaded = true;
                        _mapDocumentLoadedTcs?.TrySetResult(true);
                        break;

                    case "mapError":
                        string detail = root.TryGetProperty("message", out var msgProp)
                            ? msgProp.GetString() ?? string.Empty
                            : string.Empty;
                        lblMapStatus.ForeColor = Color.FromArgb(220, 38, 38);
                        lblMapStatus.Text = string.IsNullOrWhiteSpace(detail)
                            ? UiTranslator.Translate("Không tải được bản đồ. Vui lòng kiểm tra kết nối Internet.")
                            : detail;
                        break;
                }
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi phân tích WebMessage từ WebView2");
            }
        }

        private void SelectStationInGrid(int stationId)
        {
            foreach (DataGridViewRow row in dgvStations.Rows)
            {
                if (row.Tag is RouteStationMapPointDto point && point.StationId == stationId)
                {
                    // Chặn SelectionChanged tạm thời: đổi Selected rồi CurrentCell sẽ bắn 2 sự kiện
                    // và lần ghi sau có thể lấy nhầm CurrentRow cũ (bản đồ nhảy về trạm đầu).
                    _suppressStationSelectionChange = true;
                    try
                    {
                        row.Selected = true;
                        dgvStations.CurrentCell = row.Cells[1];
                    }
                    finally
                    {
                        _suppressStationSelectionChange = false;
                    }

                    FocusStationOnMap(point);
                    break;
                }
            }
        }

        private async void FocusStationOnMap(RouteStationMapPointDto point)
        {
            if (!_isWebViewReady) return;

            await RunMapScriptAsync($"focusStation({point.StationId});");
            lblMapStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblMapStatus.Text = string.Format(UiTranslator.Translate("Đã định vị: {0} ({1}, {2})"), point.StationName, point.Address, point.City);
        }

        public async Task LoadRoutesAsync()
        {
            try
            {
                OnStatusChanged?.Invoke("Đang nạp danh sách tuyến xe...", true);
                _routes = await _routeMapService.GetActiveRoutesWithStationsAsync();

                // Ưu tiên tuyến được yêu cầu mở, sau đó giữ tuyến đang chọn khi làm mới
                int? preferredId = _targetRouteId ?? cboTuyenXe.SelectedValue as int?;
                _targetRouteId = null;

                _suppressRouteSelectionChange = true;
                try
                {
                    cboTuyenXe.DataSource = null;
                    cboTuyenXe.DisplayMember = "RouteName";
                    cboTuyenXe.ValueMember = "Id";
                    cboTuyenXe.DataSource = _routes;

                    if (_routes.Any())
                    {
                        cboTuyenXe.SelectedValue = preferredId.HasValue && _routes.Any(r => r.Id == preferredId.Value)
                            ? preferredId.Value
                            : _routes[0].Id;
                    }
                }
                finally
                {
                    _suppressRouteSelectionChange = false;
                }

                if (cboTuyenXe.SelectedValue is int selectedId)
                {
                    await LoadSelectedRouteMapAsync(selectedId);
                }
                else
                {
                    lblRouteNameVal.Text = UiTranslator.Translate("Chưa có dữ liệu tuyến xe");
                    dgvStations.Rows.Clear();
                }

                OnStatusChanged?.Invoke(UiTranslator.Translate("Đã tải xong dữ liệu tuyến và bản đồ lộ trình."), false);
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi khi tải danh sách tuyến xe cho bản đồ");
                OnStatusChanged?.Invoke("Lỗi khi tải tuyến xe.", false);
                MessageBox.Show($"Không thể tải dữ liệu tuyến xe:\n{ex.Message}", "Lỗi Bản Đồ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public async Task LoadSelectedRouteMapAsync(int routeId)
        {
            try
            {
                int loadVersion = ++_routeLoadVersion;
                OnStatusChanged?.Invoke("Đang tải dữ liệu tọa độ lộ trình...", true);
                var routeMap = await _routeMapService.GetRouteMapDataAsync(routeId);

                // Người dùng đã chọn tuyến khác trong lúc chờ dữ liệu
                if (loadVersion != _routeLoadVersion) return;

                _currentRouteMap = routeMap;

                if (_currentRouteMap == null)
                {
                    lblRouteNameVal.Text = UiTranslator.Translate("Không tìm thấy thông tin tuyến");
                    dgvStations.Rows.Clear();
                    return;
                }

                // Cập nhật thông số lộ trình
                lblRouteNameVal.Text = $"{_currentRouteMap.RouteCode} - {_currentRouteMap.RouteName}";
                lblDistanceTimeVal.Text = string.Format(UiTranslator.Translate("{0:N0} km  (~{1:N1} giờ)"), _currentRouteMap.DistanceKm, _currentRouteMap.EstimatedHours);
                lblBasePriceVal.Text = string.Format(UiTranslator.Translate("{0:N0} VNĐ"), _currentRouteMap.BasePrice);
                lblStationCountVal.Text = FormatStationCountSummary(_currentRouteMap);

                // Đổ dữ liệu vào bảng trạm dừng (tạm chặn SelectionChanged để không tự động bay vào trạm 1 làm mất khung toàn tuyến & cảnh báo Geocode)
                _suppressStationSelectionChange = true;
                try
                {
                    dgvStations.Rows.Clear();
                    foreach (var st in _currentRouteMap.Stations)
                    {
                        string roleStr = st.IsDeparture ? UiTranslator.Translate("Điểm khởi hành") :
                                         st.IsDestination ? UiTranslator.Translate("Bến đến") : UiTranslator.Translate("Trạm dừng");
                        if (st.IsGeocoded)
                        {
                            roleStr += " (Geocode)";
                        }

                        int rowIdx = dgvStations.Rows.Add(
                            st.StopOrder,
                            st.StationName,
                            st.City,
                            roleStr
                        );

                        dgvStations.Rows[rowIdx].Tag = st;

                        if (st.IsDeparture)
                        {
                            dgvStations.Rows[rowIdx].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
                            dgvStations.Rows[rowIdx].DefaultCellStyle.ForeColor = Color.FromArgb(5, 150, 105);
                        }
                        else if (st.IsDestination)
                        {
                            dgvStations.Rows[rowIdx].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
                            dgvStations.Rows[rowIdx].DefaultCellStyle.ForeColor = Color.FromArgb(220, 38, 38);
                        }
                    }
                }
                finally
                {
                    _suppressStationSelectionChange = false;
                }

                // Hiển thị trên bản đồ tương tác WebView2
                if (_isWebViewReady)
                {
                    _isMapDocumentLoaded = false;
                    _mapDocumentLoadedTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

                    string html = _routeMapService.GenerateInteractiveMapHtml(_currentRouteMap);
                    webViewMap.NavigateToString(html);
                }

                if (!string.IsNullOrWhiteSpace(_currentRouteMap.GeocodingWarning))
                {
                    lblMapStatus.ForeColor = Color.FromArgb(217, 119, 6);
                    lblMapStatus.Text = _currentRouteMap.GeocodingWarning;
                }
                else
                {
                    lblMapStatus.ForeColor = Color.FromArgb(100, 116, 139);
                    lblMapStatus.Text = _currentRouteMap.GeocodedStationCount > 0
                        ? string.Format(UiTranslator.Translate("Lộ trình: {0} trạm dừng (đã tự động Geocode {1} trạm)."), _currentRouteMap.Stations.Count, _currentRouteMap.GeocodedStationCount)
                        : string.Format(UiTranslator.Translate("Lộ trình: {0} trạm dừng. Click vào marker để xem chi tiết."), _currentRouteMap.Stations.Count);
                }

                OnStatusChanged?.Invoke(string.Format(UiTranslator.Translate("Đang xem bản đồ tuyến {0}"), _currentRouteMap.RouteCode), false);
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi khi nạp dữ liệu lộ trình lên bản đồ");
                OnStatusChanged?.Invoke("Lỗi nạp bản đồ lộ trình.", false);
            }
        }

        private void OnStationRowSelected()
        {
            if (dgvStations.CurrentRow?.Tag is RouteStationMapPointDto point)
            {
                FocusStationOnMap(point);
            }
        }

        private void OpenGoogleMapsInBrowser()
        {
            if (_currentRouteMap == null || !_currentRouteMap.Stations.Any())
            {
                MessageBox.Show("Chưa có dữ liệu trạm dừng trên tuyến này để mở Google Maps.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string url = _routeMapService.GetGoogleMapsDirectionsUrl(_currentRouteMap);
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi khi mở Google Maps qua trình duyệt ngoài");
                MessageBox.Show($"Không thể mở liên kết trình duyệt:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string FormatStationCountSummary(RouteMapDto routeMap)
        {
            if (routeMap.MissingCoordinateCount > 0)
            {
                return string.Format(
                    UiTranslator.Translate("{0} trạm đón/trả ({1} trạm chưa có GPS)"),
                    routeMap.Stations.Count,
                    routeMap.MissingCoordinateCount);
            }

            if (routeMap.GeocodedStationCount > 0)
            {
                return string.Format(
                    UiTranslator.Translate("{0} trạm đón/trả ({1} trạm Geocode)"),
                    routeMap.Stations.Count,
                    routeMap.GeocodedStationCount);
            }

            return string.Format(UiTranslator.Translate("{0} trạm đón/trả"), routeMap.Stations.Count);
        }

        /// <summary>
        /// Xuất ảnh PNG bản đồ lộ trình hiện tại qua SaveFileDialog.
        /// Ưu tiên chụp trực tiếp từ WebView2 (CoreWebView2.CapturePreviewAsync) sau khi kiểm tra bản đồ đã tải xong;
        /// tự động fallback sang vẽ sơ đồ lộ trình GDI+ sắc nét nếu WebView2 chưa sẵn sàng hoặc lỗi chụp.
        /// </summary>
        private async Task ExportMapImageAsync()
        {
            if (_currentRouteMap == null || _currentRouteMap.Stations.Count == 0)
            {
                MessageBox.Show(
                    "Chưa có dữ liệu bản đồ lộ trình để xuất ảnh. Vui lòng chọn một tuyến xe có trạm dừng.",
                    "Thông Báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Title = "Xuất ảnh bản đồ lộ trình (PNG)",
                Filter = "Ảnh PNG (*.png)|*.png",
                DefaultExt = "png",
                FileName = $"BanDoLoTrinh_{_currentRouteMap.RouteCode}_{DateTime.Now:yyyyMMdd_HHmmss}.png"
            };
            FileDialogHelper.ApplyLastDirectory(sfd, "customer_route_map_png");

            if (sfd.ShowDialog(FindForm() ?? (IWin32Window)this) != DialogResult.OK || string.IsNullOrWhiteSpace(sfd.FileName))
            {
                // Người dùng bấm Hủy -> tuyệt đối không tạo file mới
                return;
            }

            FileDialogHelper.RememberDirectory("customer_route_map_png", sfd.FileName);
            string targetFilePath = sfd.FileName;

            btnExportMapImage.Enabled = false;
            try
            {
                bool capturedFromWebView = await TryCaptureMapPngToFileAsync(targetFilePath);

                lblMapStatus.ForeColor = Color.FromArgb(5, 150, 105);
                lblMapStatus.Text = UiTranslator.Translate("Đã xuất ảnh bản đồ lộ trình thành công.");

                string modeNote = capturedFromWebView
                    ? string.Empty
                    : "\n(Ghi chú: WebView2 chưa sẵn sàng nên hệ thống đã xuất sơ đồ lộ trình dự phòng bằng GDI+.)";

                MessageBox.Show(
                    $"Đã xuất ảnh bản đồ lộ trình thành công!\nĐường dẫn: {targetFilePath}{modeNote}",
                    "Xuất Ảnh Thành Công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi khi xuất ảnh bản đồ lộ trình");
                MessageBox.Show(
                    $"Không thể xuất ảnh bản đồ lộ trình:\n{ex.Message}",
                    "Lỗi Xuất Ảnh Bản Đồ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnExportMapImage.Enabled = true;
            }
        }

        /// <summary>
        /// Thực hiện chụp ảnh bản đồ hiện tại ra file PNG (tách riêng để kiểm chứng độc lập với hộp thoại SaveFileDialog).
        /// Trả về true nếu chụp trực tiếp từ WebView2, false nếu dùng chế độ vẽ GDI+ fallback.
        /// </summary>
        public async Task<bool> TryCaptureMapPngToFileAsync(string targetFilePath)
        {
            if (string.IsNullOrWhiteSpace(targetFilePath))
                throw new ArgumentException("Đường dẫn lưu ảnh không hợp lệ.", nameof(targetFilePath));

            if (_currentRouteMap == null || _currentRouteMap.Stations.Count == 0)
                throw new InvalidOperationException("Chưa có dữ liệu tuyến xe trên bản đồ để xuất ảnh.");

            string? directory = Path.GetDirectoryName(targetFilePath);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            if (_isWebViewReady && webViewMap.CoreWebView2 != null && webViewMap.Width > 0 && webViewMap.Height > 0)
            {
                try
                {
                    if (!_isMapDocumentLoaded && _mapDocumentLoadedTcs != null)
                    {
                        await Task.WhenAny(_mapDocumentLoadedTcs.Task, Task.Delay(3500));
                    }

                    if (_isMapDocumentLoaded)
                    {
                        // Chờ các mảnh bản đồ (tiles) đang tải hoàn tất tối đa ~1.5s để ảnh chụp đầy đủ sắc nét
                        for (int attempt = 0; attempt < 8; attempt++)
                        {
                            string readyResult = await webViewMap.ExecuteScriptAsync("typeof areMapTilesReady === 'function' ? areMapTilesReady() : true");
                            if (string.Equals(readyResult?.Trim(), "true", StringComparison.OrdinalIgnoreCase))
                                break;
                            await Task.Delay(200);
                        }

                        await Task.Delay(150);

                        using var memoryStream = new MemoryStream();
                        await webViewMap.CoreWebView2.CapturePreviewAsync(
                            CoreWebView2CapturePreviewImageFormat.Png,
                            memoryStream);

                        if (memoryStream.Length > 0)
                        {
                            await File.WriteAllBytesAsync(targetFilePath, memoryStream.ToArray());
                            return true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    LoggerService.Error(ex, "CapturePreviewAsync từ WebView2 gặp lỗi, chuyển sang fallback GDI+.");
                }
            }

            // Fallback GDI+ khi WebView2 chưa khởi tạo xong hoặc môi trường không có Edge WebView2 Runtime
            using Bitmap fallbackBitmap = RenderFallbackRouteMapBitmap(_currentRouteMap);
            fallbackBitmap.Save(targetFilePath, ImageFormat.Png);
            return false;
        }

        private static Bitmap RenderFallbackRouteMapBitmap(RouteMapDto routeMap)
        {
            const int width = 1280;
            const int height = 800;
            var bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // Nền bản đồ sáng dịu
            using (var bgBrush = new LinearGradientBrush(
                new Rectangle(0, 0, width, height),
                Color.FromArgb(255, 247, 237),
                Color.FromArgb(255, 237, 213),
                LinearGradientMode.ForwardDiagonal))
            {
                g.FillRectangle(bgBrush, 0, 0, width, height);
            }

            // Lưới kinh/vĩ tuyến trang trí
            using (var gridPen = new Pen(Color.FromArgb(203, 213, 225), 1f) { DashStyle = DashStyle.Dot })
            {
                for (int x = 120; x < width; x += 140)
                    g.DrawLine(gridPen, x, 90, x, height - 50);
                for (int y = 140; y < height - 50; y += 120)
                    g.DrawLine(gridPen, 60, y, width - 60, y);
            }

            var plotRect = new Rectangle(160, 170, width - 320, height - 270);
            var stations = routeMap.Stations;

            double minLat = stations.Min(s => s.Latitude);
            double maxLat = stations.Max(s => s.Latitude);
            double minLon = stations.Min(s => s.Longitude);
            double maxLon = stations.Max(s => s.Longitude);

            double latSpan = Math.Max(0.05, maxLat - minLat);
            double lonSpan = Math.Max(0.05, maxLon - minLon);

            var points = stations.Select(st =>
            {
                float px = plotRect.Left + (float)((st.Longitude - minLon) / lonSpan * plotRect.Width);
                float py = plotRect.Bottom - (float)((st.Latitude - minLat) / latSpan * plotRect.Height);
                if (stations.Count == 1)
                {
                    px = plotRect.Left + plotRect.Width / 2f;
                    py = plotRect.Top + plotRect.Height / 2f;
                }
                return new PointF(px, py);
            }).ToArray();

            if (points.Length > 1)
            {
                using var glowPen = new Pen(Color.FromArgb(90, 234, 88, 12), 10f)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                g.DrawLines(glowPen, points);

                using var mainPen = new Pen(Color.FromArgb(194, 65, 12), 4f)
                {
                    DashStyle = DashStyle.Dash,
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                g.DrawLines(mainPen, points);
            }

            using var pinFont = new Font("Segoe UI", 10F, FontStyle.Bold);
            using var labelFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            using var whiteBrush = new SolidBrush(Color.White);
            using var darkBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
            using var cardBrush = new SolidBrush(Color.FromArgb(235, 255, 255, 255));
            using var borderPen = new Pen(Color.White, 3f);
            using var centerFmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            for (int i = 0; i < stations.Count; i++)
            {
                var st = stations[i];
                PointF pt = points[i];
                Color pinColor = st.IsDeparture
                    ? Color.FromArgb(16, 185, 129)
                    : (st.IsDestination ? Color.FromArgb(239, 68, 68) : Color.FromArgb(2, 132, 199));

                var pinRect = new RectangleF(pt.X - 18, pt.Y - 18, 36, 36);
                using (var pinBrush = new SolidBrush(pinColor))
                {
                    g.FillEllipse(pinBrush, pinRect);
                }
                g.DrawEllipse(borderPen, pinRect);
                g.DrawString(st.StopOrder.ToString(), pinFont, whiteBrush, pinRect, centerFmt);

                string caption = $"{st.StopOrder}. {st.StationName} ({st.City})";
                SizeF textSize = g.MeasureString(caption, labelFont);
                var labelBox = new RectangleF(pt.X + 24, pt.Y - textSize.Height / 2 - 4, textSize.Width + 14, textSize.Height + 8);
                if (labelBox.Right > width - 20)
                    labelBox.X = pt.X - 24 - labelBox.Width;

                g.FillRectangle(cardBrush, labelBox);
                g.DrawString(caption, labelFont, darkBrush, labelBox.X + 7, labelBox.Y + 4);
            }

            // Thẻ tiêu đề tuyến ở góc trên trái
            var headerCard = new Rectangle(24, 24, 540, 96);
            g.FillRectangle(whiteBrush, headerCard);
            using (var cardBorder = new Pen(Color.FromArgb(203, 213, 225), 1.5f))
                g.DrawRectangle(cardBorder, headerCard);

            using var titleFont = new Font("Segoe UI", 14F, FontStyle.Bold);
            using var metaFont = new Font("Segoe UI", 10F);
            using var primaryBrush = new SolidBrush(Color.FromArgb(234, 88, 12));
            using var mutedBrush = new SolidBrush(Color.FromArgb(71, 85, 105));

            g.DrawString($"{routeMap.RouteCode} — {routeMap.RouteName}", titleFont, primaryBrush, 40, 38);
            g.DrawString(
                $"{routeMap.Stations.Count} trạm dừng  •  {routeMap.DistanceKm:N0} km  •  ~{routeMap.EstimatedHours:N1} giờ  •  {routeMap.BasePrice:N0} VNĐ",
                metaFont, mutedBrush, 40, 76);

            return bmp;
        }
    }
}
