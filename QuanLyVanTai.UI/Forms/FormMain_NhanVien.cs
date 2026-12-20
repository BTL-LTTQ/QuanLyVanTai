using System.ComponentModel;
using Core.Configs;
using Core.Helpers;
using Core.Logging;
using Core.Security;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.UI.UserControls;
using QuanLyVanTai.UI.Utils;

namespace QuanLyVanTai.UI.Forms
{
    public partial class FormMain_NhanVien : Form
    {
        private readonly PermissionService _permissionService = new();
        private readonly List<Image> _navIcons = [];
        private bool _isChangingLanguage = false;
        private UcAiChatbot? _chatbotWidget;
        private TrayNotificationService? _trayService;
        private UserControl? _currentView;

        public FormMain_NhanVien()
        {
            InitializeComponent();

            // Chống crash Visual Studio Designer
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode)
            {
                return;
            }

            SetupFormUi();
            WireEvents();
        }

        private void SetupFormUi()
        {
            this.Font = ThemeConfig.MainFont;
            this.BackColor = ThemeConfig.BackgroundColor;

            ApplyNavigationIcons();
            ApplyRolePermissions();
            SetupLanguageControls();
            CultureHelper.CultureChanged += OnCultureChanged;

            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            timerClock.Interval = 1000;
            timerClock.Start();
        }

        private void ApplyRolePermissions()
        {
            bool canManageTicket = UserSession.HasPermission(SystemMenus.Ticket, PermissionAction.View);
            tsBtnManageTickets.Visible = canManageTicket;
            tsBtnCheckInQr.Visible = canManageTicket;

            if (SessionManager.IsLoggedIn && SessionManager.CurrentUser != null)
            {
                var user = SessionManager.CurrentUser;
                this.Text = "Hệ Thống Bán Vé, Quản Lý Vé & Quét QR Check-in (Nhân Viên Bán Vé)";
                lblCurrentUser.Text = $"{UiTranslator.Translate(user.FullName)} ({UiTranslator.Translate(user.Role)} - {UiTranslator.Translate("Quầy vé")})";
                tsBtnBooking.Text = "Bán / Đặt Vé Quầy";
                tsBtnHistory.Text = "Tra Cứu Vé";
                tsBtnCheckInQr.ToolTipText = "Quét mã QR Check-in hành khách lên xe (Ctrl+Q)";
            }
            else
            {
                this.Text = "Hệ Thống Bán Vé, Quản Lý Vé & Quét QR Check-in (Nhân Viên Bán Vé)";
                lblCurrentUser.Text = "Nhân Viên Bán Vé";
            }
        }

        private void WireEvents()
        {
            this.Load += async (s, e) =>
            {
                try
                {
                    await _permissionService.LoadPermissionsToUserSessionAsync(UserSession.CurrentRole);
                }
                catch
                {
                    // Bỏ qua lỗi nạp quyền dự phòng
                }
                ApplyRolePermissions();
                ShowBookingView();
                InitializeChatbotWidget();
                _trayService ??= new TrayNotificationService(this, "Nhân viên bán vé");
            };

            timerClock.Tick += (s, e) =>
            {
                lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            };

            // Điều hướng chức năng
            tsBtnBooking.Click += (s, e) => ShowBookingView();
            tsBtnRouteMap.Click += (s, e) => ShowRouteMapView();
            tsBtnHistory.Click += (s, e) => ShowHistoryView();
            tsBtnManageTickets.Click += (s, e) => ShowManageTicketView();
            tsBtnCheckInQr.Click += (s, e) => OpenCheckInDialog();
            tsBtnRefresh.Click += (s, e) => RefreshCurrentView();

            // Hướng dẫn & Giới thiệu
            mnuHuongDan.Click += (s, e) => ShowGuideDialog();
            tsBtnGuide.Click += (s, e) => ShowGuideDialog();
            mnuThongTin.Click += (s, e) => ShowAboutDialog();

            // Tài khoản & Đăng xuất & Thoát
            mnuHoSoCaNhan.Click += (s, e) => OpenUpdateProfileDialog();
            mnuDoiMatKhau.Click += (s, e) => OpenChangePasswordDialog();
            mnuDangXuat.Click += (s, e) => PerformLogout();
            tsBtnLogout.Click += (s, e) => PerformLogout();
            mnuThoat.Click += (s, e) => Application.Exit();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Control | Keys.B:
                    ShowBookingView();
                    return true;
                case Keys.Control | Keys.M:
                    ShowRouteMapView();
                    return true;
                case Keys.Control | Keys.H:
                    ShowHistoryView();
                    return true;
                case Keys.Control | Keys.T:
                    if (!UserSession.HasPermission(SystemMenus.Ticket, PermissionAction.View)) break;
                    ShowManageTicketView();
                    return true;
                case Keys.Control | Keys.Q:
                    if (!UserSession.HasPermission(SystemMenus.Ticket, PermissionAction.View)) break;
                    OpenCheckInDialog();
                    return true;
                case Keys.F5:
                    RefreshCurrentView();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        #region Cơ Chế Điều Hướng (View Injection)

        public void SwitchView(UserControl newView)
        {
            if (newView == null) return;

            pnlContentHost.SuspendLayout();
            try
            {
                if (_currentView != null)
                {
                    pnlContentHost.Controls.Remove(_currentView);
                    _currentView.Dispose();
                    _currentView = null;
                }

                newView.Dock = DockStyle.Fill;
                pnlContentHost.Controls.Add(newView);
                newView.BringToFront();
                UiTranslator.Apply(newView);
                _currentView = newView;
                _chatbotWidget?.BringToFront();
            }
            finally
            {
                pnlContentHost.ResumeLayout();
            }
        }

        public void ShowBookingView(int? initialRouteId = null)
        {
            var bookingView = new UcCustomerBooking(initialRouteId, isCounterStaff: true);
            bookingView.OnStatusChanged += (msg, isLoading) => SetStatus(msg, isLoading);
            bookingView.OnNavigateToHistory += () => ShowHistoryView();
            bookingView.OnNavigateToMap += (routeId) => ShowRouteMapView(routeId);

            SwitchView(bookingView);
            SetStatus("Màn hình: Bán vé & Đặt giữ chỗ tại quầy", false);
            UpdateNavigationButtonState(isBooking: true);
        }

        public void ShowRouteMapView(int? initialRouteId = null)
        {
            var mapView = new UcCustomerRouteMap(initialRouteId);
            mapView.OnStatusChanged += (msg, isLoading) => SetStatus(msg, isLoading);
            mapView.OnNavigateToBooking += (targetRouteId) => ShowBookingView(targetRouteId);

            SwitchView(mapView);
            SetStatus("Màn hình: Bản đồ lộ trình tuyến xe & vị trí trạm dừng (Map API)", false);
            UpdateNavigationButtonState(isRouteMap: true);
        }

        public void ShowHistoryView(string? phoneOrKeyword = null)
        {
            // Nhân viên bán vé được tra cứu toàn bộ vé trong hệ thống (accountId = null)
            var historyView = new UcCustomerTicketHistory(phoneOrKeyword, accountId: null);
            historyView.OnStatusChanged += (msg, isLoading) => SetStatus(msg, isLoading);
            historyView.OnNavigateToBooking += () => ShowBookingView();

            SwitchView(historyView);
            SetStatus("Màn hình: Tra cứu toàn bộ vé & In vé", false);
            UpdateNavigationButtonState(isHistory: true);
        }

        public void ShowManageTicketView()
        {
            if (!UserSession.HasPermission(SystemMenus.Ticket, PermissionAction.View))
            {
                MessageBox.Show(
                    "Tài khoản của bạn không được phép truy cập chức năng Quản lý vé!",
                    "Giới Hạn Quyền Hạn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var manageView = new UcManageTicket();
            SwitchView(manageView);
            SetStatus("Màn hình: Quản lý vé (Sửa SĐT/Email, Thu tiền, Hủy vé đã thanh toán, In vé)", false);
            UpdateNavigationButtonState(isManageTickets: true);
        }

        private void RefreshCurrentView()
        {
            if (_currentView is UcCustomerBooking bookingView)
            {
                _ = bookingView.LoadRoutesAsync();
            }
            else if (_currentView is UcCustomerRouteMap mapView)
            {
                _ = mapView.LoadRoutesAsync();
            }
            else if (_currentView is UcCustomerTicketHistory historyView)
            {
                _ = historyView.RefreshDataAsync();
            }
            else if (_currentView is UcManageTicket)
            {
                ShowManageTicketView();
            }
        }

        private void UpdateNavigationButtonState(bool isBooking = false, bool isRouteMap = false, bool isHistory = false, bool isManageTickets = false)
        {
            tsBtnBooking.Checked = isBooking;
            tsBtnRouteMap.Checked = isRouteMap;
            tsBtnHistory.Checked = isHistory;
            tsBtnManageTickets.Checked = isManageTickets;
        }

        /// <summary>Gán icon FontAwesome thống nhất cho menu và toolbar.</summary>
        private void ApplyNavigationIcons()
        {
            mnuHoSoCaNhan.Image = NavIcon(IconChar.UserPen);
            mnuDoiMatKhau.Image = NavIcon(IconChar.Key);
            mnuDangXuat.Image = NavIcon(IconChar.RightFromBracket, ThemeConfig.DangerColor);
            mnuThoat.Image = NavIcon(IconChar.DoorOpen);

            mnuHuongDan.Image = NavIcon(IconChar.CircleQuestion);
            mnuThongTin.Image = NavIcon(IconChar.CircleInfo);

            tsBtnBooking.Image = NavIcon(IconChar.Ticket);
            tsBtnRouteMap.Image = NavIcon(IconChar.MapLocationDot);
            tsBtnHistory.Image = NavIcon(IconChar.ClockRotateLeft);
            tsBtnManageTickets.Image = NavIcon(IconChar.Tags);
            tsBtnCheckInQr.Image = NavIcon(IconChar.Qrcode);
            tsBtnRefresh.Image = NavIcon(IconChar.ArrowsRotate);
            tsLblLanguage.Image = NavIcon(IconChar.Globe);
            tsBtnGuide.Image = NavIcon(IconChar.CircleQuestion);
            tsBtnLogout.Image = NavIcon(IconChar.RightFromBracket, ThemeConfig.DangerColor);
        }

        private Image NavIcon(IconChar icon, Color? color = null)
        {
            var bitmap = FormsIconHelper.ToBitmap(icon, (Color?)color ?? Color.FromArgb(51, 65, 85), 20, 0, FlipOrientation.Normal);
            _navIcons.Add(bitmap);
            return bitmap;
        }

        private void SetupLanguageControls()
        {
            tsCboLanguage.ComboBox.DisplayMember = "DisplayName";
            tsCboLanguage.ComboBox.ValueMember = "Code";
            tsCboLanguage.ComboBox.DataSource = CultureHelper.SupportedCultures
                .Select(c => new { Code = c.Code, DisplayName = $"{c.Flag} {c.DisplayName}" })
                .ToList();

            string current = CultureHelper.CurrentCulture.Name;
            var match = CultureHelper.SupportedCultures.FirstOrDefault(c => c.Code.Equals(current, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(match.Code))
            {
                tsCboLanguage.ComboBox.SelectedValue = match.Code;
            }

            tsCboLanguage.SelectedIndexChanged += (s, e) =>
            {
                if (_isChangingLanguage || tsCboLanguage.ComboBox.SelectedValue == null) return;
                CultureHelper.SetCulture(tsCboLanguage.ComboBox.SelectedValue.ToString()!, savePreference: true);
            };
        }

        private void OnCultureChanged()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(OnCultureChanged));
                return;
            }

            _isChangingLanguage = true;
            try
            {
                string current = CultureHelper.CurrentCulture.Name;
                var match = CultureHelper.SupportedCultures.FirstOrDefault(c => c.Code.Equals(current, StringComparison.OrdinalIgnoreCase));
                if (!string.IsNullOrEmpty(match.Code))
                {
                    tsCboLanguage.ComboBox.SelectedValue = match.Code;
                }
                ApplyRolePermissions();
                UiTranslator.Apply(this);
            }
            finally
            {
                _isChangingLanguage = false;
            }
        }

        private void InitializeChatbotWidget()
        {
            try
            {
                _chatbotWidget = new UcAiChatbot();
                _chatbotWidget.ChatToggled += (s, e) => PositionChatbotWidget();
                this.Controls.Add(_chatbotWidget);
                _chatbotWidget.BringToFront();
                PositionChatbotWidget();
                this.Resize += (s, e) => PositionChatbotWidget();
                this.Shown += (s, e) => PositionChatbotWidget();
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Không thể khởi tạo AI Chatbot Widget.");
            }
        }

        private void PositionChatbotWidget()
        {
            if (_chatbotWidget == null) return;
            if (_chatbotWidget.UserPositioned)
            {
                _chatbotWidget.ApplyUserPosition();
                return;
            }
            double scale = this.DeviceDpi > 0 ? this.DeviceDpi / 96.0 : 1.0;
            int margin = (int)Math.Round(18 * scale);
            int bottomOffset = (int)Math.Round(156 * scale);
            int x = this.ClientSize.Width - _chatbotWidget.Width - margin;
            int y = this.ClientSize.Height - _chatbotWidget.Height - bottomOffset;
            _chatbotWidget.Location = new Point(Math.Max(10, x), Math.Max(10, y));
            _chatbotWidget.BringToFront();
        }

        public void SetStatus(string text, bool isLoading)
        {
            lblStatus.Text = text;
            prgAction.Visible = isLoading;
        }

        #endregion

        #region Tác Vụ Phụ

        private void OpenCheckInDialog()
        {
            using var frm = new FrmPassengerCheckIn();
            frm.ShowDialog(this);
        }

        private void OpenUpdateProfileDialog()
        {
            using var frm = new FrmUpdateProfile();
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                ApplyRolePermissions();
            }
        }

        private void OpenChangePasswordDialog()
        {
            using var frm = new FrmChangePassword();
            frm.ShowDialog(this);
        }

        private void PerformLogout()
        {
            if (MessageBox.Show("Quý khách có chắc chắn muốn đăng xuất tài khoản không?",
                    "Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SessionManager.ClearSession();
                this.Close();
            }
        }

        private void ShowGuideDialog()
        {
            string guide = "HƯỚNG DẪN BÁN VÉ & PHỤC VỤ HÀNH KHÁCH TẠI QUẦY:\n\n" +
                           "1. Chọn Tuyến xe và Ngày khởi hành mong muốn.\n" +
                           "2. Chọn khung giờ & Biển số xe cụ thể trong danh sách chuyến.\n" +
                           "3. Quan sát sơ đồ chỗ ngồi:\n" +
                           "   - Ghế màu Xanh nhạt: Còn trống (Click để chọn).\n" +
                           "   - Ghế màu Cam: Đang chọn (Click lần nữa để hủy chọn).\n" +
                           "   - Ghế màu Xám: Đã bán (Không thể chọn).\n" +
                           "4. Điền họ tên và SĐT (10 số, bắt đầu bằng 0).\n" +
                           "5. Nhập mã khuyến mãi nếu có (VD: TET2026, VIP10, GIAM50K, CHAOBANMOI).\n" +
                           "6. Nhấn xác nhận để xuất vé 'Bán vé - Đã thanh toán' hoặc 'Đặt giữ chỗ tại quầy'.\n" +
                           "7. Dùng Tra Cứu Vé (Ctrl+H) để tìm vé và in; Quản Lý Vé (Ctrl+T) để thu tiền, hủy vé; Quét QR Check-in (Ctrl+Q) để soát vé lên xe.";

            MessageBox.Show(guide, "Hướng Dẫn Sử Dụng", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowAboutDialog()
        {
            string about = "HỆ THỐNG QUẢN LÝ VẬN TẢI HÀNH KHÁCH\n" +
                           "Phân hệ: Nhân viên bán vé tại quầy\n" +
                           "Nền tảng: .NET 10 / C# 13+ (Lập trình trực quan LTTQ)\n" +
                           "Kiến trúc: View Injection với UserControl chuẩn Desktop";

            MessageBox.Show(about, "Thông Tin Ứng Dụng", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            CultureHelper.CultureChanged -= OnCultureChanged;
            _trayService?.Dispose();
            _trayService = null;
            _chatbotWidget?.Dispose();
            _currentView?.Dispose();

            foreach (var icon in _navIcons)
                icon.Dispose();
            _navIcons.Clear();

            base.OnFormClosed(e);
        }
    }
}
