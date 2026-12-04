using System.ComponentModel;
using Core.Configs;
using Core.Helpers;
using Core.Security;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.UI.UserControls;

namespace QuanLyVanTai.UI.Forms
{
    public partial class FormMain_KhachHang : Form
    {
        private readonly PermissionService _permissionService = new();
        private readonly List<Image> _navIcons = [];
        private UserControl? _currentView;

        public FormMain_KhachHang()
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

            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            timerClock.Interval = 1000;
            timerClock.Start();
        }

        private void ApplyRolePermissions()
        {
            bool isStaff = IsStaffRole();

            // Phân quyền chuẩn: Chỉ hiển thị nút và menu Quét QR Check-in và Quản lý vé cho Nhân viên / Lơ xe
            tsBtnCheckInQr.Visible = isStaff;
            mnuCheckInQr.Visible = isStaff;
            bool canManageTicket = isStaff && UserSession.HasPermission(SystemMenus.Ticket, PermissionAction.View);
            tsBtnManageTickets.Visible = canManageTicket;
            mnuQuanLyVe.Visible = canManageTicket;

            if (SessionManager.IsLoggedIn && SessionManager.CurrentUser != null)
            {
                var user = SessionManager.CurrentUser;
                if (isStaff)
                {
                    this.Text = "Hệ Thống Bán Vé, Quản Lý Vé & Quét QR Check-in (Nhân Viên Bán Vé)";
                    lblCurrentUser.Text = $"{UiTranslator.Translate(user.FullName)} ({UiTranslator.Translate(user.Role)} - {UiTranslator.Translate("Quầy vé")})";
                    tsBtnCheckInQr.ToolTipText = "Chức năng dành riêng cho Nhân viên / Lơ xe: Quét mã QR Check-in hành khách lên xe (Ctrl+Q)";
                    mnuDatVe.Text = "&Bán / Đặt vé tại quầy";
                    tsBtnBooking.Text = "Bán / Đặt Vé Quầy";
                    mnuLichSuDatVe.Text = "&Tra cứu vé (Tất cả)";
                    tsBtnHistory.Text = "Tra Cứu Vé";
                }
                else
                {
                    this.Text = "Hệ Thống Đặt Vé Xe Trực Tuyến - Dành Cho Khách Hàng";
                    lblCurrentUser.Text = $"{UiTranslator.Translate(user.FullName)} ({UiTranslator.Translate("Khách hàng")})";
                    mnuDatVe.Text = "&Đặt vé trực tuyến";
                    tsBtnBooking.Text = "Đặt Vé Xe";
                    mnuLichSuDatVe.Text = "&Vé của tôi (Lịch sử)";
                    tsBtnHistory.Text = "Vé Của Tôi";
                }
            }
            else
            {
                this.Text = "Hệ Thống Đặt Vé Xe Trực Tuyến - Khách Hàng";
                lblCurrentUser.Text = "Khách Hàng Trực Tuyến";
            }
        }

        private bool IsStaffRole()
        {
            if (!SessionManager.IsLoggedIn || SessionManager.CurrentUser == null)
            {
                return false;
            }

            string role = SessionManager.CurrentUser.Role ?? string.Empty;

            // Khách hàng hoặc Khách vãng lai -> KHÔNG PHẢI nhân viên
            if (string.Equals(role, SystemRoles.Customer, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(role, "Khách hàng", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(role, "Guest", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // Chỉ các vai trò nhân sự nhà xe (Nhân viên bán vé, Nhân viên, Lơ xe, Quản lý, Admin)
            return role.Contains("bán vé", StringComparison.OrdinalIgnoreCase) ||
                   role.Contains("nhân viên", StringComparison.OrdinalIgnoreCase) ||
                   role.Contains("lơ xe", StringComparison.OrdinalIgnoreCase) ||
                   role.Contains("quản lý", StringComparison.OrdinalIgnoreCase) ||
                   role.Contains("admin", StringComparison.OrdinalIgnoreCase);
        }

        private void WireEvents()
        {
            this.Load += async (s, e) =>
            {
                if (IsStaffRole())
                {
                    try
                    {
                        await _permissionService.LoadPermissionsToUserSessionAsync(UserSession.CurrentRole);
                    }
                    catch
                    {
                        // Bỏ qua lỗi nạp quyền dự phòng
                    }
                }
                ApplyRolePermissions();
                ShowBookingView();
            };

            timerClock.Tick += (s, e) =>
            {
                lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            };

            // Điều hướng chức năng
            mnuDatVe.Click += (s, e) => ShowBookingView();
            tsBtnBooking.Click += (s, e) => ShowBookingView();

            mnuBanDoLoTrinh.Click += (s, e) => ShowRouteMapView();
            tsBtnRouteMap.Click += (s, e) => ShowRouteMapView();

            mnuLichSuDatVe.Click += (s, e) => ShowHistoryView();
            tsBtnHistory.Click += (s, e) => ShowHistoryView();

            mnuQuanLyVe.Click += (s, e) => ShowManageTicketView();
            tsBtnManageTickets.Click += (s, e) => ShowManageTicketView();

            // Quét mã QR Check-in hành khách (Ctrl+Q)
            mnuCheckInQr.Click += (s, e) => OpenCheckInDialog();
            tsBtnCheckInQr.Click += (s, e) => OpenCheckInDialog();

            // Làm mới
            mnuLamMoi.Click += (s, e) => RefreshCurrentView();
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
            }
            finally
            {
                pnlContentHost.ResumeLayout();
            }
        }

        public void ShowBookingView(int? initialRouteId = null)
        {
            bool isStaff = IsStaffRole();
            var bookingView = new UcCustomerBooking(initialRouteId, isCounterStaff: isStaff);
            bookingView.OnStatusChanged += (msg, isLoading) => SetStatus(msg, isLoading);
            bookingView.OnNavigateToHistory += () => ShowHistoryView();
            bookingView.OnNavigateToMap += (routeId) => ShowRouteMapView(routeId);

            SwitchView(bookingView);
            SetStatus(isStaff ? "Màn hình: Bán vé & Đặt giữ chỗ tại quầy" : "Màn hình: Đặt vé trực quan bằng sơ đồ ghế", false);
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
            bool isStaff = IsStaffRole();
            string? searchPhone = phoneOrKeyword;
            if (string.IsNullOrWhiteSpace(searchPhone) && !isStaff)
            {
                // Khách hàng: gợi ý tìm theo SĐT tài khoản; danh sách luôn chỉ giới hạn trong tài khoản đang đăng nhập
                searchPhone = SessionManager.CurrentUser?.PhoneNumber;
            }

            // Nhân viên bán vé được tra cứu toàn bộ vé trong hệ thống (accountId = null)
            int? scopeAccountId = isStaff ? null : SessionManager.CurrentUser?.Id;
            var historyView = new UcCustomerTicketHistory(searchPhone, scopeAccountId);
            historyView.OnStatusChanged += (msg, isLoading) => SetStatus(msg, isLoading);
            historyView.OnNavigateToBooking += () => ShowBookingView();

            SwitchView(historyView);
            SetStatus(isStaff ? "Màn hình: Tra cứu toàn bộ vé & In vé" : "Màn hình: Lịch sử đặt vé & In vé điện tử", false);
            UpdateNavigationButtonState(isHistory: true);
        }

        public void ShowManageTicketView()
        {
            if (!IsStaffRole())
            {
                MessageBox.Show(
                    "Chức năng Quản lý vé chỉ dành cho Nhân viên bán vé / Quản trị viên!",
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

            mnuDatVe.Checked = isBooking;
            mnuBanDoLoTrinh.Checked = isRouteMap;
            mnuLichSuDatVe.Checked = isHistory;
            mnuQuanLyVe.Checked = isManageTickets;
        }

        /// <summary>Gán icon FontAwesome thống nhất cho menu và toolbar.</summary>
        private void ApplyNavigationIcons()
        {
            mnuHoSoCaNhan.Image = NavIcon(IconChar.UserPen);
            mnuDoiMatKhau.Image = NavIcon(IconChar.Key);
            mnuDangXuat.Image = NavIcon(IconChar.RightFromBracket, ThemeConfig.DangerColor);
            mnuThoat.Image = NavIcon(IconChar.DoorOpen);

            mnuDatVe.Image = NavIcon(IconChar.Ticket);
            mnuBanDoLoTrinh.Image = NavIcon(IconChar.MapLocationDot);
            mnuLichSuDatVe.Image = NavIcon(IconChar.ClockRotateLeft);
            mnuQuanLyVe.Image = NavIcon(IconChar.Tags);
            mnuCheckInQr.Image = NavIcon(IconChar.Qrcode);
            mnuLamMoi.Image = NavIcon(IconChar.ArrowsRotate);

            mnuHuongDan.Image = NavIcon(IconChar.CircleQuestion);
            mnuThongTin.Image = NavIcon(IconChar.CircleInfo);

            tsBtnBooking.Image = NavIcon(IconChar.Ticket);
            tsBtnRouteMap.Image = NavIcon(IconChar.MapLocationDot);
            tsBtnHistory.Image = NavIcon(IconChar.ClockRotateLeft);
            tsBtnManageTickets.Image = NavIcon(IconChar.Tags);
            tsBtnCheckInQr.Image = NavIcon(IconChar.Qrcode);
            tsBtnRefresh.Image = NavIcon(IconChar.ArrowsRotate);
            tsBtnGuide.Image = NavIcon(IconChar.CircleQuestion);
            tsBtnLogout.Image = NavIcon(IconChar.RightFromBracket, ThemeConfig.DangerColor);
        }

        private Image NavIcon(IconChar icon, Color? color = null)
        {
            var bitmap = FormsIconHelper.ToBitmap(icon, (Color?)color ?? Color.FromArgb(51, 65, 85), 20, 0, FlipOrientation.Normal);
            _navIcons.Add(bitmap);
            return bitmap;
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
            if (!IsStaffRole())
            {
                MessageBox.Show(
                    "Chức năng Quét mã QR Check-in chỉ dành riêng cho Nhân viên / Lơ xe!",
                    "Giới Hạn Quyền Hạn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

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
            string guide = "HƯỚNG DẪN ĐẶT VÉ TRỰC QUAN BẰNG SƠ ĐỒ GDI+:\n\n" +
                           "1. Chọn Tuyến xe và Ngày khởi hành mong muốn.\n" +
                           "2. Chọn khung giờ & Biển số xe cụ thể trong danh sách chuyến.\n" +
                           "3. Quan sát sơ đồ chỗ ngồi:\n" +
                           "   - Ghế màu Xanh nhạt: Còn trống (Click để chọn).\n" +
                           "   - Ghế màu Cam: Đang chọn (Click lần nữa để hủy chọn).\n" +
                           "   - Ghế màu Xám: Đã bán (Không thể chọn).\n" +
                           "4. Điền họ tên và SĐT (10 số, bắt đầu bằng 0).\n" +
                           "5. Nhập mã khuyến mãi (VD: TET2026, VIP10, GIAM50K) nếu có.\n" +
                           "6. Nhấn XÁC NHẬN ĐẶT VÉ -> Vào tab 'Vé Của Tôi' (Ctrl+H) để In vé hoặc Hủy vé (trước 1 giờ xuất bến).\n\n" +
                           "Chúc quý khách có chuyến đi thượng lộ bình an!";

            MessageBox.Show(guide, "Hướng Dẫn Sử Dụng", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowAboutDialog()
        {
            string about = "HỆ THỐNG QUẢN LÝ VẬN TẢI HÀNH KHÁCH\n" +
                           "Phân hệ: Đặt vé trực quan & Xuất vé điện tử PDF nhúng mã QR\n" +
                           "Nền tảng: .NET 10 / C# 13+ (Lập trình trực quan LTTQ)\n" +
                           "Kiến trúc: View Injection với UserControl chuẩn Desktop";

            MessageBox.Show(about, "Thông Tin Ứng Dụng", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            foreach (var icon in _navIcons)
                icon.Dispose();
            _navIcons.Clear();

            base.OnFormClosed(e);
        }
    }
}
