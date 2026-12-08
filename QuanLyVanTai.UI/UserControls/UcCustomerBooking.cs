using System.ComponentModel;
using System.Text.RegularExpressions;
using Core.Configs;
using Core.Helpers;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL.Models;
using QuanLyVanTai.UI.Forms;

namespace QuanLyVanTai.UI.UserControls
{
    public partial class UcCustomerBooking : UserControl
    {
        private readonly TicketService _ticketService = new();
        private readonly SeatMapService _seatMapService = new();
        private readonly CustomerBookingService _bookingService = new();
        private readonly EmailService _emailService = new();

        private List<Route> _routes = new();
        private List<RouteLocationPair> _routePairs = new();
        private List<TripGridItem> _availableTrips = new();
        private TripGridItem? _selectedTrip;
        private VehicleSeatMapDto? _currentSeatMap;
        private PromotionVerifyResultDto? _currentPromotion;
        private int? _initialRouteId;
        private readonly bool _isCounterStaff;
        private bool _suppressEvents;

        public event Action<string, bool>? OnStatusChanged;
        public event Action? OnNavigateToHistory;
        public event Action<int>? OnNavigateToMap;

        public UcCustomerBooking() : this(null, false)
        {
        }

        public UcCustomerBooking(int? initialRouteId, bool isCounterStaff = false)
        {
            InitializeComponent();
            _initialRouteId = initialRouteId;
            _isCounterStaff = isCounterStaff;

            // Chống crash Visual Studio Designer
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode)
            {
                return;
            }

            SetupUi();
            WireEvents();
        }

        private void SetupUi()
        {
            this.Font = ThemeConfig.MainFont;
            this.BackColor = ThemeConfig.BackgroundColor;

            // Chuẩn hóa màu nút theo ThemeConfig.ButtonRole
            ThemeConfig.StyleButton(btnDatVe, ButtonRole.Success, IconChar.CircleCheck);
            ThemeConfig.StyleButton(btnHuyChon, ButtonRole.Secondary, IconChar.RotateLeft);
            ThemeConfig.StyleButton(btnXemLichSu, ButtonRole.Outline, IconChar.ClockRotateLeft);
            ThemeConfig.StyleButton(btnXemBanDo, ButtonRole.Outline, IconChar.MapLocationDot);
            ThemeConfig.StyleButton(btnTimChuyen, ButtonRole.Outline, IconChar.TableList);
            ThemeConfig.StyleButton(btnApDungKhuyenMai, ButtonRole.Primary, IconChar.Tag);

            // Style DataGridView chuyến xe
            ThemeConfig.StyleDataGridView(dgvChuyenXe, rowHeight: 36, headerHeight: 40, preserveCellAlignment: true);

            // Cấu hình phương thức thanh toán
            cboPhuongThucThanhToan.Items.Clear();
            if (_isCounterStaff)
            {
                cboPhuongThucThanhToan.Items.AddRange(new object[]
                {
                    "Tiền mặt tại quầy (Bán vé - Đã thanh toán)",
                    "Đặt giữ chỗ tại quầy (Chưa thanh toán)",
                    "VNPay Sandbox (QR / Thẻ ATM)",
                    "MoMo Sandbox (Ví MoMo QR / App)"
                });
                cboPhuongThucThanhToan.SelectedIndex = 0;
                btnDatVe.Text = "Xác nhận bán / đặt vé";
                btnXemLichSu.Text = "Tra cứu vé";
            }
            else
            {
                cboPhuongThucThanhToan.Items.AddRange(new object[]
                {
                    "VNPay Sandbox (QR / Thẻ ATM)",
                    "MoMo Sandbox (Ví MoMo QR / App)",
                    "Tiền mặt tại quầy vé"
                });
                cboPhuongThucThanhToan.SelectedIndex = 0;

                if (SessionManager.IsLoggedIn && SessionManager.CurrentUser != null)
                {
                    var user = SessionManager.CurrentUser;
                    if (!string.IsNullOrWhiteSpace(user.FullName) && string.IsNullOrWhiteSpace(txtTenKhachHang.Text))
                        txtTenKhachHang.Text = user.FullName;
                    if (!string.IsNullOrWhiteSpace(user.PhoneNumber) && string.IsNullOrWhiteSpace(txtSoDienThoai.Text))
                        txtSoDienThoai.Text = user.PhoneNumber;
                    if (!string.IsNullOrWhiteSpace(user.Email) && string.IsNullOrWhiteSpace(txtEmail.Text))
                        txtEmail.Text = user.Email;
                }
            }

            _suppressEvents = true;
            dtpNgayDi.Value = DateTime.Today;
            _suppressEvents = false;
        }

        private void WireEvents()
        {
            this.Load += async (s, e) => await LoadRoutesAsync();

            // ① Chọn nơi đi / nơi đến / ngày -> tự động nạp chuyến ngay bên dưới
            cboNoiDi.SelectedIndexChanged += async (s, e) =>
            {
                if (_suppressEvents) return;
                PopulateDestinations();
                await LoadTripsForSelectionAsync();
            };
            cboNoiDen.SelectedIndexChanged += async (s, e) =>
            {
                if (_suppressEvents) return;
                await LoadTripsForSelectionAsync();
            };
            dtpNgayDi.ValueChanged += async (s, e) =>
            {
                if (_suppressEvents) return;
                await LoadTripsForSelectionAsync();
            };
            btnDoiChieu.Click += async (s, e) => await SwapOriginAndDestinationAsync();
            btnNgayTruoc.Click += async (s, e) => await ShiftDateAsync(-1);
            btnNgaySau.Click += async (s, e) => await ShiftDateAsync(1);
            btnTimChuyen.Click += async (s, e) => await OpenSearchTripsModalAsync();

            // ② Chọn chuyến -> tự động nạp sơ đồ ghế ngay bên dưới
            dgvChuyenXe.SelectionChanged += async (s, e) =>
            {
                if (_suppressEvents) return;
                if (dgvChuyenXe.CurrentRow?.DataBoundItem is TripGridItem item &&
                    (_selectedTrip == null || _selectedTrip.ScheduleId != item.ScheduleId))
                {
                    _selectedTrip = item;
                    await LoadSeatMapForSelectedTripAsync();
                }
            };

            // ③ Chọn ghế -> tự động cập nhật tóm tắt & tiền bên phải
            seatMapControl.SelectionChanged += (s, selectedSeats) => OnSeatSelectionChanged(selectedSeats);
            btnHuyChon.Click += (s, e) => seatMapControl.ClearSelection();

            // ④ Khuyến mãi & thanh toán
            btnApDungKhuyenMai.Click += async (s, e) => await ApplyPromotionCodeAsync();
            txtMaKhuyenMai.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await ApplyPromotionCodeAsync();
                }
            };

            btnDatVe.Click += async (s, e) => await ExecuteBookingAsync();
            btnXemLichSu.Click += (s, e) => OnNavigateToHistory?.Invoke();
            btnXemBanDo.Click += (s, e) =>
            {
                int routeId = _selectedTrip?.RouteId ?? GetMatchedRoutes().FirstOrDefault()?.Id ?? 0;
                OnNavigateToMap?.Invoke(routeId);
            };

            // Validation qua ErrorProvider
            txtTenKhachHang.Validating += TxtTenKhachHang_Validating;
            txtSoDienThoai.Validating += TxtSoDienThoai_Validating;
            txtEmail.Validating += TxtEmail_Validating;

            txtTenKhachHang.KeyDown += OnInputEnterNextControl;
            txtSoDienThoai.KeyDown += OnInputEnterNextControl;
            txtEmail.KeyDown += OnInputEnterNextControl;
            txtGhiChu.KeyDown += OnInputEnterNextControl;
        }

        #region ① Chọn nơi đi - nơi đến & ② Nạp chuyến tự động

        public async Task LoadRoutesAsync()
        {
            try
            {
                SetStatus("Đang tải danh sách tuyến xe...", true);
                _routes = await _ticketService.GetActiveRoutesAsync();
                _routePairs = _routes.Select(r =>
                {
                    var (origin, dest) = ParseOriginDestination(r);
                    return new RouteLocationPair(r, origin, dest);
                }).ToList();

                var origins = _routePairs
                    .Select(p => p.Origin)
                    .Distinct(StringComparer.CurrentCultureIgnoreCase)
                    .OrderBy(x => x)
                    .ToList();

                _suppressEvents = true;
                cboNoiDi.DataSource = null;
                cboNoiDi.DataSource = origins;

                if (origins.Count > 0)
                {
                    var initPair = _initialRouteId.HasValue
                        ? _routePairs.FirstOrDefault(p => p.Route.Id == _initialRouteId.Value)
                        : null;

                    if (initPair != null)
                    {
                        cboNoiDi.SelectedItem = origins.FirstOrDefault(o =>
                            string.Equals(o, initPair.Origin, StringComparison.CurrentCultureIgnoreCase));
                        PopulateDestinations(initPair.Destination);
                    }
                    else
                    {
                        cboNoiDi.SelectedIndex = 0;
                        PopulateDestinations();
                    }
                }
                else
                {
                    cboNoiDen.DataSource = null;
                }
                _suppressEvents = false;

                await LoadTripsForSelectionAsync();
            }
            catch (Exception ex)
            {
                SetStatus("Lỗi nạp tuyến xe: " + ex.Message, false);
            }
            finally
            {
                SetStatus("Sẵn sàng", false);
            }
        }

        private void PopulateDestinations(string? preferredDest = null)
        {
            string origin = cboNoiDi.SelectedItem?.ToString() ?? string.Empty;
            var destinations = _routePairs
                .Where(p => string.Equals(p.Origin, origin, StringComparison.CurrentCultureIgnoreCase))
                .Select(p => p.Destination)
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .OrderBy(x => x)
                .ToList();

            bool prev = _suppressEvents;
            _suppressEvents = true;
            cboNoiDen.DataSource = null;
            cboNoiDen.DataSource = destinations;
            if (!string.IsNullOrWhiteSpace(preferredDest))
            {
                var match = destinations.FirstOrDefault(d =>
                    string.Equals(d, preferredDest, StringComparison.CurrentCultureIgnoreCase));
                if (match != null) cboNoiDen.SelectedItem = match;
            }
            else if (destinations.Count > 0)
            {
                cboNoiDen.SelectedIndex = 0;
            }
            _suppressEvents = prev;
        }

        private async Task SwapOriginAndDestinationAsync()
        {
            string? origin = cboNoiDi.SelectedItem?.ToString();
            string? dest = cboNoiDen.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(origin) || string.IsNullOrWhiteSpace(dest)) return;

            bool hasReverse = _routePairs.Any(p =>
                string.Equals(p.Origin, dest, StringComparison.CurrentCultureIgnoreCase) &&
                string.Equals(p.Destination, origin, StringComparison.CurrentCultureIgnoreCase));

            if (!hasReverse)
            {
                SetStatus($"Chưa có tuyến chiều ngược ({dest} → {origin}).", false);
                return;
            }

            _suppressEvents = true;
            for (int i = 0; i < cboNoiDi.Items.Count; i++)
            {
                if (string.Equals(cboNoiDi.Items[i]?.ToString(), dest, StringComparison.CurrentCultureIgnoreCase))
                {
                    cboNoiDi.SelectedIndex = i;
                    break;
                }
            }
            PopulateDestinations(origin);
            _suppressEvents = false;

            await LoadTripsForSelectionAsync();
        }

        private async Task ShiftDateAsync(int deltaDays)
        {
            var next = dtpNgayDi.Value.Date.AddDays(deltaDays);
            if (next < dtpNgayDi.MinDate) return;
            dtpNgayDi.Value = next;
            // ValueChanged sẽ tự gọi LoadTripsForSelectionAsync
            await Task.CompletedTask;
        }

        private List<Route> GetMatchedRoutes()
        {
            string origin = cboNoiDi.SelectedItem?.ToString() ?? string.Empty;
            string dest = cboNoiDen.SelectedItem?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(origin) || string.IsNullOrWhiteSpace(dest)) return new List<Route>();

            return _routePairs
                .Where(p => string.Equals(p.Origin, origin, StringComparison.CurrentCultureIgnoreCase)
                         && string.Equals(p.Destination, dest, StringComparison.CurrentCultureIgnoreCase))
                .Select(p => p.Route)
                .ToList();
        }

        private async Task LoadTripsForSelectionAsync(int? selectScheduleId = null)
        {
            var matched = GetMatchedRoutes();
            if (matched.Count == 0)
            {
                lblStep1Badge.Text = "Chưa có tuyến phù hợp";
                lblStep1Badge.ForeColor = ThemeConfig.DangerColor;
                ClearTripsAndSeatMap("Chưa có tuyến xe phù hợp với nơi đi / nơi đến đã chọn.");
                return;
            }

            var firstRoute = matched[0];
            lblStep1Badge.Text = $"{firstRoute.DistanceKm:0.#} km • ~{firstRoute.EstimatedHours:0.#}h • từ {matched.Min(r => r.BasePrice):N0}đ";
            lblStep1Badge.ForeColor = Color.FromArgb(6, 95, 70);

            var matchedIds = matched.Select(r => r.Id).ToHashSet();

            try
            {
                SetStatus("Đang tìm chuyến xe khả dụng...", true);
                var criteria = new TripSearchCriteriaDto
                {
                    DepartureDate = dtpNgayDi.Value.Date,
                    RouteId = matchedIds.Count == 1 ? matchedIds.First() : null
                };

                var trips = await _bookingService.SearchAvailableTripsAsync(criteria);
                if (matchedIds.Count > 1)
                {
                    trips = trips.Where(t => matchedIds.Contains(t.RouteId)).ToList();
                }

                _availableTrips = trips
                    .OrderBy(t => t.DepartureTime)
                    .Select(TripGridItem.FromDto)
                    .ToList();

                _suppressEvents = true;
                dgvChuyenXe.DataSource = null;
                dgvChuyenXe.DataSource = _availableTrips;
                _suppressEvents = false;

                if (_availableTrips.Count > 0)
                {
                    int targetIdx = 0;
                    if (selectScheduleId.HasValue)
                    {
                        int found = _availableTrips.FindIndex(t => t.ScheduleId == selectScheduleId.Value);
                        if (found >= 0) targetIdx = found;
                    }

                    _suppressEvents = true;
                    dgvChuyenXe.ClearSelection();
                    dgvChuyenXe.Rows[targetIdx].Selected = true;
                    dgvChuyenXe.CurrentCell = dgvChuyenXe.Rows[targetIdx].Cells[0];
                    _suppressEvents = false;

                    _selectedTrip = _availableTrips[targetIdx];
                    lblSoChuyen.Text = $"Tìm thấy {_availableTrips.Count} chuyến ngày {dtpNgayDi.Value:dd/MM/yyyy} — nhấp dòng để xem sơ đồ ghế bên cạnh.";
                    lblSoChuyen.ForeColor = Color.FromArgb(6, 95, 70);

                    await LoadSeatMapForSelectedTripAsync();
                }
                else
                {
                    ClearTripsAndSeatMap($"Không có chuyến ngày {dtpNgayDi.Value:dd/MM/yyyy}. Nhấn nút ◀ / ▶ cạnh ngày để xem ngày khác.");
                }
            }
            catch (Exception ex)
            {
                SetStatus("Lỗi tìm chuyến xe: " + ex.Message, false);
            }
            finally
            {
                SetStatus("Sẵn sàng", false);
            }
        }

        private void ClearTripsAndSeatMap(string message)
        {
            _availableTrips.Clear();
            _selectedTrip = null;
            _currentSeatMap = null;
            _suppressEvents = true;
            dgvChuyenXe.DataSource = null;
            _suppressEvents = false;
            lblSoChuyen.Text = message;
            lblSoChuyen.ForeColor = ThemeConfig.DangerColor;
            seatMapControl.LoadSeatMap(new VehicleSeatMapDto());
            lblTTChuyen.Text = "Chưa chọn chuyến";
            lblDonGia.Text = "0 VNĐ";
            OnSeatSelectionChanged(new List<SeatVisualItem>());
        }

        private async Task OpenSearchTripsModalAsync()
        {
            try
            {
                string kw = cboNoiDen.SelectedItem?.ToString() ?? string.Empty;
                using var frm = new FrmSearchTrips(dtpNgayDi.Value, kw);
                if (frm.ShowDialog(this.FindForm()) == DialogResult.OK && frm.SelectedTrip != null)
                {
                    var trip = frm.SelectedTrip;
                    var pair = _routePairs.FirstOrDefault(p => p.Route.Id == trip.RouteId);
                    _suppressEvents = true;
                    if (pair != null)
                    {
                        for (int i = 0; i < cboNoiDi.Items.Count; i++)
                        {
                            if (string.Equals(cboNoiDi.Items[i]?.ToString(), pair.Origin, StringComparison.CurrentCultureIgnoreCase))
                            {
                                cboNoiDi.SelectedIndex = i;
                                break;
                            }
                        }
                        PopulateDestinations(pair.Destination);
                    }
                    dtpNgayDi.Value = trip.DepartureTime.Date;
                    _suppressEvents = false;

                    await LoadTripsForSelectionAsync(selectScheduleId: trip.ScheduleId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tìm kiếm chuyến xe: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static (string Origin, string Destination) ParseOriginDestination(Route route)
        {
            string cleaned = Regex.Replace(route.RouteName ?? string.Empty, @"\s*\([^)]*\)\s*$", string.Empty).Trim();
            string[] separators = new[] { " - ", " – ", " — ", " → ", " -> " };
            foreach (var sep in separators)
            {
                int idx = cleaned.IndexOf(sep, StringComparison.Ordinal);
                if (idx > 0)
                {
                    string o = cleaned[..idx].Trim();
                    string d = cleaned[(idx + sep.Length)..].Trim();
                    if (!string.IsNullOrEmpty(o) && !string.IsNullOrEmpty(d))
                        return (o, d);
                }
            }

            int dashIdx = cleaned.IndexOf('-');
            if (dashIdx > 0 && dashIdx < cleaned.Length - 1)
                return (cleaned[..dashIdx].Trim(), cleaned[(dashIdx + 1)..].Trim());

            return (cleaned, cleaned);
        }

        #endregion

        #region ③ Chọn chỗ & ④ Tính tiền / Khuyến mãi

        private async Task LoadSeatMapForSelectedTripAsync()
        {
            if (_selectedTrip == null) return;

            try
            {
                SetStatus($"Đang tải sơ đồ ghế xe {_selectedTrip.LicensePlate}...", true);
                _currentPromotion = null;
                txtMaKhuyenMai.Clear();

                _currentSeatMap = await _seatMapService.GetVehicleSeatMapAsync(
                    _selectedTrip.VehicleId,
                    _selectedTrip.DepartureTime,
                    _selectedTrip.BasePrice);

                seatMapControl.LoadSeatMap(_currentSeatMap);

                lblTTChuyen.Text = $"{_selectedTrip.RouteName}\n{_selectedTrip.DepartureTime:HH:mm dd/MM/yyyy} • Xe {_selectedTrip.LicensePlate}";
                lblDonGia.Text = $"{_currentSeatMap.BasePrice:N0} VNĐ / vé";

                OnSeatSelectionChanged(new List<SeatVisualItem>());
                SetStatus($"Đã tải sơ đồ xe {_selectedTrip.LicensePlate} ({_selectedTrip.VehicleType}). Nhấp vào ghế trống để chọn!", false);
            }
            catch (Exception ex)
            {
                SetStatus("Lỗi tải sơ đồ ghế: " + ex.Message, false);
            }
            finally
            {
                SetStatus("Sẵn sàng", false);
            }
        }

        private void OnSeatSelectionChanged(List<SeatVisualItem> selectedSeats)
        {
            if (selectedSeats == null || selectedSeats.Count == 0)
            {
                lblTTGhe.Text = "Chưa chọn ghế";
                lblTTGhe.ForeColor = Color.FromArgb(71, 85, 105);
                lblTongTien.Text = "0 VNĐ";
                lblTienGiam.Text = "-0 VNĐ";
                _currentPromotion = null;
                UpdateBottomSummary(0, string.Empty);
                return;
            }

            var seatCodes = selectedSeats.Select(s => s.SeatCode).ToList();
            string seatText = $"{string.Join(", ", seatCodes)} ({selectedSeats.Count} chỗ)";
            lblTTGhe.Text = seatText;
            lblTTGhe.ForeColor = ThemeConfig.PrimaryColor;

            decimal subTotal = selectedSeats.Sum(s => s.FinalPrice);
            decimal finalTotal = subTotal;

            if (_currentPromotion != null && _currentPromotion.IsValid)
            {
                decimal discount = _currentPromotion.DiscountPercent > 0
                    ? Math.Round(subTotal * (_currentPromotion.DiscountPercent / 100m), 0)
                    : _currentPromotion.DiscountAmount;

                _currentPromotion.DiscountAmount = discount;
                _currentPromotion.FinalTotal = Math.Max(0, subTotal - discount);
                finalTotal = _currentPromotion.FinalTotal;

                lblTienGiam.Text = $"-{discount:N0} VNĐ";
                lblTongTien.Text = $"{finalTotal:N0} VNĐ";
            }
            else
            {
                lblTienGiam.Text = "-0 VNĐ";
                lblTongTien.Text = $"{subTotal:N0} VNĐ";
            }

            errorProviderMain.SetError(seatMapControl, string.Empty);
            UpdateBottomSummary(selectedSeats.Count, string.Join(", ", seatCodes));
        }

        private void UpdateBottomSummary(int seatCount, string seatList)
        {
            if (_selectedTrip == null)
            {
                lblTomTat.Text = "Chọn nơi đi, nơi đến và ngày khởi hành để tìm chuyến.";
            }
            else if (seatCount == 0)
            {
                lblTomTat.Text = $"Chuyến {_selectedTrip.DepartureTime:HH:mm dd/MM} ({_selectedTrip.LicensePlate}) — Nhấp chọn ghế trên sơ đồ.";
            }
            else
            {
                lblTomTat.Text = $"Chuyến {_selectedTrip.DepartureTime:HH:mm dd/MM} • Ghế: {seatList} • Tổng: {lblTongTien.Text}";
            }
        }

        private async Task ApplyPromotionCodeAsync()
        {
            var selectedSeats = seatMapControl.GetSelectedSeats();
            if (selectedSeats.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 vị trí ghế trước khi áp dụng mã khuyến mãi!",
                    "Chưa chọn ghế", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string code = txtMaKhuyenMai.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                _currentPromotion = null;
                OnSeatSelectionChanged(selectedSeats);
                return;
            }

            decimal subTotal = selectedSeats.Sum(s => s.FinalPrice);
            SetStatus("Đang kiểm tra mã khuyến mãi...", true);

            try
            {
                _currentPromotion = await _bookingService.VerifyPromotionAsync(code, subTotal);

                if (_currentPromotion.IsValid)
                {
                    OnSeatSelectionChanged(selectedSeats);
                    MessageBox.Show($"{_currentPromotion.Message}\n{_currentPromotion.Description}",
                        "Áp dụng thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string rejectMessage = _currentPromotion?.Message ?? "Mã không hợp lệ!";
                    _currentPromotion = null;
                    OnSeatSelectionChanged(selectedSeats);
                    MessageBox.Show(rejectMessage, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                SetStatus("Sẵn sàng", false);
            }
        }

        #endregion

        #region Validation & Đặt vé

        private void TxtTenKhachHang_Validating(object? sender, CancelEventArgs e)
        {
            string name = txtTenKhachHang.Text.Trim();
            if (string.IsNullOrEmpty(name))
                errorProviderMain.SetError(txtTenKhachHang, "Họ và tên khách hàng không được để trống!");
            else if (name.Length < 2)
                errorProviderMain.SetError(txtTenKhachHang, "Họ và tên phải có tối thiểu 2 ký tự!");
            else
                errorProviderMain.SetError(txtTenKhachHang, string.Empty);
        }

        private void TxtSoDienThoai_Validating(object? sender, CancelEventArgs e)
        {
            string phone = txtSoDienThoai.Text.Trim();
            if (string.IsNullOrEmpty(phone))
                errorProviderMain.SetError(txtSoDienThoai, "Số điện thoại không được để trống!");
            else if (!Regex.IsMatch(phone, @"^0\d{9}$"))
                errorProviderMain.SetError(txtSoDienThoai, "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0 (VD: 0912345678)!");
            else
                errorProviderMain.SetError(txtSoDienThoai, string.Empty);
        }

        private void TxtEmail_Validating(object? sender, CancelEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            if (!string.IsNullOrEmpty(email) && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                errorProviderMain.SetError(txtEmail, "Địa chỉ email không đúng định dạng (Ví dụ: khachhang@gmail.com)!");
            else
                errorProviderMain.SetError(txtEmail, string.Empty);
        }

        private bool ValidateAllInputs()
        {
            TxtTenKhachHang_Validating(txtTenKhachHang, new CancelEventArgs());
            TxtSoDienThoai_Validating(txtSoDienThoai, new CancelEventArgs());
            TxtEmail_Validating(txtEmail, new CancelEventArgs());

            if (!string.IsNullOrEmpty(errorProviderMain.GetError(txtTenKhachHang)) ||
                !string.IsNullOrEmpty(errorProviderMain.GetError(txtSoDienThoai)) ||
                !string.IsNullOrEmpty(errorProviderMain.GetError(txtEmail)))
            {
                return false;
            }

            if (_selectedTrip == null)
            {
                MessageBox.Show("Vui lòng chọn chuyến xe khởi hành!", "Chưa chọn chuyến xe", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var selectedSeats = seatMapControl.GetSelectedSeats();
            if (selectedSeats.Count == 0)
            {
                errorProviderMain.SetError(seatMapControl, "Vui lòng chọn ít nhất 1 chỗ ngồi trên sơ đồ xe!");
                MessageBox.Show("Vui lòng chọn ít nhất 1 vị trí ghế trên sơ đồ xe!", "Chưa chọn ghế", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void OnInputEnterNextControl(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                this.SelectNextControl((Control)sender!, true, true, true, true);
            }
        }

        private async Task ExecuteBookingAsync()
        {
            if (!ValidateAllInputs()) return;

            var trip = _selectedTrip!;
            var selectedSeats = seatMapControl.GetSelectedSeats();
            var seatCodes = selectedSeats.Select(s => s.SeatCode).ToList();

            string selectedMethod = cboPhuongThucThanhToan.SelectedItem?.ToString() ?? string.Empty;
            bool isCounterReservePending = selectedMethod.Contains("Chưa thanh toán", StringComparison.OrdinalIgnoreCase);
            bool isDirectCounter = isCounterReservePending || selectedMethod.Contains("Tiền mặt", StringComparison.OrdinalIgnoreCase);
            string chosenGateway = selectedMethod.Contains("MoMo", StringComparison.OrdinalIgnoreCase) ? "MoMo" : "VNPay";
            string paymentMethodName = isCounterReservePending
                ? "Đặt giữ chỗ tại quầy"
                : (isDirectCounter ? "Tiền mặt tại quầy" : $"{chosenGateway} Sandbox");
            string initialPaymentStatus = isCounterReservePending ? "Pending" : (isDirectCounter ? "Paid" : "Pending");

            string confirmMsg = $"XÁC NHẬN {(isCounterReservePending ? "ĐẶT GIỮ CHỖ" : (_isCounterStaff ? "BÁN VÉ TẠI QUẦY" : "ĐẶT VÉ"))}:\n\n" +
                                $"• Hành khách: {txtTenKhachHang.Text.Trim()}\n" +
                                $"• Điện thoại: {txtSoDienThoai.Text.Trim()}\n" +
                                $"• Tuyến: {trip.RouteName}\n" +
                                $"• Chuyến: {trip.LicensePlate} ({trip.DepartureTime:dd/MM/yyyy HH:mm})\n" +
                                $"• Vị trí ghế: {string.Join(", ", seatCodes)}\n" +
                                $"• Phương thức: {paymentMethodName}\n" +
                                $"• Trạng thái thanh toán: {(initialPaymentStatus == "Paid" ? "Đã thanh toán" : "Chưa thanh toán (Giữ chỗ)")}\n" +
                                $"• Tổng thanh toán: {lblTongTien.Text}\n\n" +
                                $"Xác nhận thực hiện giao dịch này?";

            if (MessageBox.Show(confirmMsg, "Xác nhận đặt vé", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            SetStatus("Đang xử lý đặt vé & ghi nhận hệ thống...", true);

            try
            {
                int? accountId = SessionManager.CurrentUser?.Id;

                var bookingRequest = new BookingRequestDto
                {
                    ScheduleId = trip.ScheduleId,
                    RouteId = trip.RouteId,
                    VehicleId = trip.VehicleId,
                    DepartureTime = trip.DepartureTime,
                    CustomerName = txtTenKhachHang.Text.Trim(),
                    CustomerPhone = txtSoDienThoai.Text.Trim(),
                    CustomerEmail = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                    CustomerNotes = txtGhiChu.Text.Trim(),
                    SelectedSeats = seatCodes,
                    PromotionCode = txtMaKhuyenMai.Text.Trim(),
                    AccountId = accountId,
                    PaymentMethod = paymentMethodName,
                    PaymentStatus = initialPaymentStatus
                };

                var result = await _bookingService.BookTicketsAsync(bookingRequest);

                if (!result.Success)
                {
                    MessageBox.Show(result.Message, "Không thể đặt vé", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (isDirectCounter)
                {
                    System.Media.SystemSounds.Asterisk.Play();
                    SetStatus(result.Message, false);
                    await LoadTripsForSelectionAsync(selectScheduleId: trip.ScheduleId);

                    string emailNotice = string.Empty;
                    string customerEmail = txtEmail.Text.Trim();
                    string customerNameSnapshot = txtTenKhachHang.Text.Trim();
                    if (!isCounterReservePending && !string.IsNullOrWhiteSpace(customerEmail) && _emailService.Settings.EnableAutoSendOnPayment)
                    {
                        _ = Task.Run(async () =>
                        {
                            try
                            {
                                var receipts = await _bookingService.GetTicketReceiptsAsync(result.CreatedTicketIds);
                                await _emailService.SendTicketEmailAsync(customerEmail, customerNameSnapshot, receipts);
                            }
                            catch (Exception ex)
                            {
                                Serilog.Log.Error(ex, "[UcCustomerBooking] Lỗi tự động gửi email vé tiền mặt");
                            }
                        });
                        emailNotice = $"\n\n📧 Hệ thống đã tự động gửi vé điện tử (kèm tệp PDF) tới email:\n{customerEmail}";
                    }

                    if (_isCounterStaff)
                    {
                        string stateLine = isCounterReservePending
                            ? "Trạng thái: Đã đặt giữ chỗ (Chưa thanh toán)."
                            : "Trạng thái: Đã bán & thanh toán tiền mặt tại quầy.";
                        var askPrint = MessageBox.Show(
                            $"{result.Message}\n{stateLine}{emailNotice}\n\nBạn có muốn IN VÉ LÊN XE ngay cho hành khách không?",
                            "Giao Dịch Quầy Thành Công",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information);

                        if (askPrint == DialogResult.Yes)
                        {
                            var receipts = await _bookingService.GetTicketReceiptsAsync(result.CreatedTicketIds);
                            if (receipts.Count > 0)
                            {
                                using var previewForm = new FrmTicketPrintPreview(receipts);
                                previewForm.ShowDialog(this.FindForm());
                            }
                        }

                        txtTenKhachHang.Clear();
                        txtSoDienThoai.Clear();
                        txtEmail.Clear();
                        txtGhiChu.Clear();
                        txtMaKhuyenMai.Clear();
                        errorProviderMain.Clear();
                    }
                    else
                    {
                        var ask = MessageBox.Show(
                            $"{result.Message}\n\nVé của quý khách đã được lưu vào hệ thống thành công!{emailNotice}\n\nQuý khách có muốn chuyển ngay sang màn hình 'Vé của tôi' để xem và In vé không?",
                            "Đặt Vé Thành Công",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information);

                        if (ask == DialogResult.Yes)
                            OnNavigateToHistory?.Invoke();
                    }
                    return;
                }

                // Thanh toán trực tuyến (VNPay / MoMo Sandbox)
                string orderCode = $"ORDER-{result.CreatedTicketCodes.First()}";
                using var paymentForm = new FrmPaymentCheckout(
                    gateway: chosenGateway,
                    orderCode: orderCode,
                    amount: result.FinalAmount,
                    ticketIds: result.CreatedTicketIds,
                    ticketCodes: result.CreatedTicketCodes,
                    customerName: txtTenKhachHang.Text.Trim(),
                    customerPhone: txtSoDienThoai.Text.Trim(),
                    routeName: $"{trip.RouteName} ({trip.DepartureTime:dd/MM/yyyy HH:mm})",
                    seatNumbers: string.Join(", ", seatCodes),
                    customerEmail: string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim()
                );

                var payDialogResult = paymentForm.ShowDialog(this.FindForm());
                await LoadTripsForSelectionAsync(selectScheduleId: trip.ScheduleId);

                if (payDialogResult == DialogResult.OK && paymentForm.IsPaymentSuccessful)
                {
                    SetStatus($"Thanh toán thành công qua {chosenGateway} Sandbox!", false);

                    var ask = MessageBox.Show(
                        $"🎉 THANH TOÁN TRỰC TUYẾN THÀNH CÔNG!\n\n" +
                        $"• Cổng thanh toán: {chosenGateway} Sandbox\n" +
                        $"• Mã vé: {string.Join(", ", result.CreatedTicketCodes)}\n" +
                        $"• Số tiền: {result.FinalAmount:N0} VNĐ\n\n" +
                        $"Vé của quý khách đã được kích hoạt thành công. Quý khách có muốn chuyển sang mục 'Vé của tôi' để in thẻ lên xe ngay không?",
                        "Thanh Toán Hoàn Tất",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);

                    if (ask == DialogResult.Yes)
                        OnNavigateToHistory?.Invoke();
                }
                else
                {
                    SetStatus("Giao dịch thanh toán chưa hoàn tất hoặc đã bị hủy.", false);
                    MessageBox.Show(
                        "Giao dịch thanh toán trực tuyến chưa hoàn tất hoặc đã bị hủy.\nGhế đã chọn đã được giải phóng trên sơ đồ.",
                        "Giao Dịch Chưa Hoàn Tất",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trong quá trình đặt vé: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetStatus("Sẵn sàng", false);
            }
        }

        private void SetStatus(string msg, bool isLoading)
        {
            btnDatVe.Enabled = !isLoading;
            OnStatusChanged?.Invoke(msg, isLoading);
        }

        #endregion

        private sealed record RouteLocationPair(Route Route, string Origin, string Destination);

        private sealed class TripGridItem
        {
            public int ScheduleId { get; set; }
            public int RouteId { get; set; }
            public string RouteName { get; set; } = string.Empty;
            public int VehicleId { get; set; }
            public string LicensePlate { get; set; } = string.Empty;
            public string VehicleType { get; set; } = string.Empty;
            public int TotalSeats { get; set; }
            public int AvailableSeats { get; set; }
            public decimal BasePrice { get; set; }
            public DateTime DepartureTime { get; set; }
            public DateTime ArrivalTime { get; set; }
            public string SeatsText => $"{AvailableSeats}/{TotalSeats} chỗ";

            public static TripGridItem FromDto(AvailableTripDto dto) => new()
            {
                ScheduleId = dto.ScheduleId,
                RouteId = dto.RouteId,
                RouteName = dto.RouteName,
                VehicleId = dto.VehicleId,
                LicensePlate = dto.LicensePlate,
                VehicleType = dto.VehicleType,
                TotalSeats = dto.TotalSeats,
                AvailableSeats = dto.AvailableSeats,
                BasePrice = dto.BasePrice,
                DepartureTime = dto.DepartureTime,
                ArrivalTime = dto.EstimatedArrivalTime
            };
        }
    }
}
