using System.ComponentModel;
using System.Text.RegularExpressions;
using Core.Configs;
using Core.Helpers;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL.Models;
using QuanLyVanTai.UI.Components;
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
        private List<TripItem> _availableTrips = new();
        private TripItem? _selectedTrip;
        private VehicleSeatMapDto? _currentSeatMap;
        private PromotionVerifyResultDto? _currentPromotion;
        private int? _initialRouteId;
        private readonly bool _isCounterStaff;
        private bool _suppressEvents;
        private bool _resizingTripCards;
        // Tăng mỗi lần nạp chuyến / sơ đồ ghế mới để bỏ kết quả cũ khi các lần await chồng nhau
        private int _tripsLoadVersion;
        private int _seatMapLoadVersion;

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
            CultureHelper.CultureChanged += OnCultureChanged;
            Disposed += (_, _) => CultureHelper.CultureChanged -= OnCultureChanged;
        }

        private void SetupUi()
        {
            this.Font = ThemeConfig.MainFont;
            this.BackColor = ThemeConfig.BackgroundColor;

            // Bo góc nút & ô nhập theo phong cách màn đăng nhập
            ApplyRoundedControls();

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
            dtpNgayDi.MinDate = DateTime.Today;
            dtpNgayDi.Value = DateTime.Today;
            _suppressEvents = false;
        }

        private void OnCultureChanged()
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                Invoke(new Action(OnCultureChanged));
                return;
            }
            RefreshLocalizedTexts();
        }

        // Cập nhật các nhãn sinh động theo ngôn ngữ mới mà không tải lại dữ liệu / mất ghế đã chọn
        private void RefreshLocalizedTexts()
        {
            var matched = GetMatchedRoutes();
            if (matched.Count == 0)
            {
                string origin = cboNoiDi.SelectedItem?.ToString() ?? string.Empty;
                string dest = cboNoiDen.SelectedItem?.ToString() ?? string.Empty;
                bool hasOpposite = _routePairs.Any(p =>
                    string.Equals(p.Origin, dest, StringComparison.CurrentCultureIgnoreCase) &&
                    string.Equals(p.Destination, origin, StringComparison.CurrentCultureIgnoreCase));
                lblStep1Badge.Text = UiTranslator.Translate("Chưa có tuyến phù hợp");
                lblSoChuyen.Text = hasOpposite
                    ? string.Format(UiTranslator.Translate("Chưa có tuyến chiều ngược ({0} → {1}). Hiện chỉ có tuyến {2} → {3}."), origin, dest, dest, origin)
                    : UiTranslator.Translate("Chưa có tuyến xe phù hợp với nơi đi / nơi đến đã chọn.");
            }
            else
            {
                lblStep1Badge.Text = string.Format(UiTranslator.Translate("{0:0.#} km • ~{1:0.#}h • từ {2:N0}đ"),
                    matched[0].DistanceKm, matched[0].EstimatedHours, matched.Min(r => r.BasePrice));
                string dateText = dtpNgayDi.Value.ToString("dd/MM/yyyy");
                lblSoChuyen.Text = _availableTrips.Count > 0
                    ? string.Format(UiTranslator.Translate("Tìm thấy {0} chuyến ngày {1} — nhấp thẻ chuyến để xem sơ đồ ghế bên cạnh."), _availableTrips.Count, dateText)
                    : string.Format(UiTranslator.Translate("Không có chuyến ngày {0}. Nhấn nút ◀ / ▶ cạnh ngày để xem ngày khác."), dateText);
            }

            if (_selectedTrip != null)
            {
                lblTTChuyen.Text = string.Format(UiTranslator.Translate("{0}\n{1} • Xe {2}"),
                    _selectedTrip.RouteName, _selectedTrip.DepartureTime.ToString("HH:mm dd/MM/yyyy"), _selectedTrip.LicensePlate);
                if (_currentSeatMap != null)
                    lblDonGia.Text = string.Format(UiTranslator.Translate("{0:N0} VNĐ / vé"), _currentSeatMap.BasePrice);
                OnSeatSelectionChanged(seatMapControl.GetSelectedSeats());
            }
            else
            {
                lblTTChuyen.Text = UiTranslator.Translate("Chưa chọn chuyến");
                lblDonGia.Text = UiTranslator.Translate("0 VNĐ");
                OnSeatSelectionChanged(new List<SeatVisualItem>());
                UpdateBottomSummary(0, string.Empty);
            }
            seatMapControl.Invalidate();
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

            // ② Chọn thẻ chuyến -> tự động nạp sơ đồ ghế ngay bên dưới
            flpTrips.Resize += (s, e) => ResizeTripCards();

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

        #region Giao diện bo góc (đồng bộ màn đăng nhập)

        private void ApplyRoundedControls()
        {
            RoundedStyle.ApplyRoundedButton(btnDatVe, ButtonRole.Success, IconChar.CircleCheck);
            RoundedStyle.ApplyRoundedButton(btnHuyChon, ButtonRole.Secondary, IconChar.RotateLeft);
            RoundedStyle.ApplyRoundedButton(btnXemLichSu, ButtonRole.Outline, IconChar.ClockRotateLeft);
            RoundedStyle.ApplyRoundedButton(btnXemBanDo, ButtonRole.Outline, IconChar.MapLocationDot);
            RoundedStyle.ApplyRoundedButton(btnTimChuyen, ButtonRole.Outline, IconChar.TableList);
            RoundedStyle.ApplyRoundedButton(btnApDungKhuyenMai, ButtonRole.Primary, IconChar.Tag);

            btnDoiChieu.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 247, 237);
            RoundedStyle.ApplyRoundedIconButton(btnDoiChieu, Color.FromArgb(203, 213, 225));
            btnNgayTruoc.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            RoundedStyle.ApplyRoundedIconButton(btnNgayTruoc, Color.FromArgb(203, 213, 225));
            btnNgaySau.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            RoundedStyle.ApplyRoundedIconButton(btnNgaySau, Color.FromArgb(203, 213, 225));

            WrapRoundedInput(txtTenKhachHang);
            WrapRoundedInput(txtSoDienThoai);
            WrapRoundedInput(txtEmail);
            WrapRoundedInput(txtGhiChu);
            WrapRoundedInput(txtMaKhuyenMai);
        }

        private void WrapRoundedInput(TextBox txt)
        {
            Control? parent = txt.Parent;
            if (parent == null || parent is RoundedInputHost) return;

            int childIndex = parent.Controls.GetChildIndex(txt);
            TableLayoutPanel? tlp = parent as TableLayoutPanel;
            int col = tlp?.GetColumn(txt) ?? -1;
            int row = tlp?.GetRow(txt) ?? -1;

            Padding margin = txt.Margin;
            AnchorStyles anchor = txt.Anchor;
            DockStyle dock = txt.Dock;
            int tabIndex = txt.TabIndex;
            int width = txt.Width;

            var host = new RoundedInputHost(txt)
            {
                Name = txt.Name + "Host",
                TabIndex = tabIndex,
                Margin = margin,
                Anchor = anchor,
                Dock = dock
            };
            txt.TabIndex = 0;

            if (txt.Multiline || tlp == null)
            {
                // Ghi chú (nhiều dòng) và mã khuyến mãi (cạnh nút Áp dụng) điền kín ô chứa
                host.Dock = DockStyle.Fill;
                host.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
            else
            {
                float s = RoundedStyle.Scale(this);
                host.Dock = DockStyle.None;
                host.Width = Math.Max(width, (int)Math.Round(160 * s));
                host.Height = (int)Math.Round(34 * s);
            }

            if (tlp != null)
            {
                tlp.Controls.Add(host, col, row);
            }
            else
            {
                parent.Controls.Add(host);
                parent.Controls.SetChildIndex(host, Math.Min(childIndex, parent.Controls.Count - 1));
            }
        }

        private void SetFieldError(TextBox txt, string message)
        {
            if (txt.Parent is RoundedInputHost host)
            {
                host.HasError = !string.IsNullOrEmpty(message);
                errorProviderMain.SetError(host, message);
                errorProviderMain.SetError(txt, string.Empty);
            }
            else
            {
                errorProviderMain.SetError(txt, message);
            }
        }

        private string GetFieldError(TextBox txt) =>
            txt.Parent is RoundedInputHost host ? errorProviderMain.GetError(host) : errorProviderMain.GetError(txt);

        #endregion

        #region ① Chọn nơi đi - nơi đến & ② Nạp chuyến tự động

        public async Task LoadRoutesAsync()
        {
            try
            {
                SetStatus(UiTranslator.Translate("Đang tải danh sách tuyến xe..."), true);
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
                SetStatus(string.Format(UiTranslator.Translate("Lỗi nạp tuyến xe: {0}"), ex.Message), false);
            }
            finally
            {
                SetStatus(UiTranslator.Translate("Sẵn sàng"), false);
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
            if (string.Equals(origin, dest, StringComparison.CurrentCultureIgnoreCase)) return;

            bool prev = _suppressEvents;
            _suppressEvents = true;
            try
            {
                // Nơi đi luôn lấy từ tuyến thật; nếu chưa có tuyến xuất phát từ "dest"
                // thì vẫn đổi chỗ 2 ô chọn để người dùng thấy nút hoạt động, khu chuyến sẽ báo chưa có tuyến.
                var origins = _routePairs
                    .Select(p => p.Origin)
                    .Distinct(StringComparer.CurrentCultureIgnoreCase)
                    .OrderBy(x => x)
                    .ToList();
                if (!origins.Any(o => string.Equals(o, dest, StringComparison.CurrentCultureIgnoreCase)))
                    origins.Insert(0, dest);

                cboNoiDi.DataSource = null;
                cboNoiDi.DataSource = origins;
                int originIdx = origins.FindIndex(o => string.Equals(o, dest, StringComparison.CurrentCultureIgnoreCase));
                if (originIdx >= 0) cboNoiDi.SelectedIndex = originIdx;

                PopulateDestinations(origin);
                if (!cboNoiDen.Items.Cast<object>().Any(x => string.Equals(x?.ToString(), origin, StringComparison.CurrentCultureIgnoreCase)))
                {
                    var dests = cboNoiDen.Items.Cast<object>().Select(x => x?.ToString() ?? string.Empty).ToList();
                    dests.Insert(0, origin);
                    cboNoiDen.DataSource = null;
                    cboNoiDen.DataSource = dests;
                }
            }
            finally
            {
                _suppressEvents = prev;
            }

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
            int version = ++_tripsLoadVersion;
            var matched = GetMatchedRoutes();
            if (matched.Count == 0)
            {
                string origin = cboNoiDi.SelectedItem?.ToString() ?? string.Empty;
                string dest = cboNoiDen.SelectedItem?.ToString() ?? string.Empty;
                bool hasOpposite = _routePairs.Any(p =>
                    string.Equals(p.Origin, dest, StringComparison.CurrentCultureIgnoreCase) &&
                    string.Equals(p.Destination, origin, StringComparison.CurrentCultureIgnoreCase));
                lblStep1Badge.Text = UiTranslator.Translate("Chưa có tuyến phù hợp");
                lblStep1Badge.ForeColor = ThemeConfig.DangerColor;
                ClearTripsAndSeatMap(hasOpposite
                    ? string.Format(UiTranslator.Translate("Chưa có tuyến chiều ngược ({0} → {1}). Hiện chỉ có tuyến {2} → {3}."), origin, dest, dest, origin)
                    : UiTranslator.Translate("Chưa có tuyến xe phù hợp với nơi đi / nơi đến đã chọn."));
                return;
            }

            var firstRoute = matched[0];
            lblStep1Badge.Text = string.Format(UiTranslator.Translate("{0:0.#} km • ~{1:0.#}h • từ {2:N0}đ"),
                firstRoute.DistanceKm, firstRoute.EstimatedHours, matched.Min(r => r.BasePrice));
            lblStep1Badge.ForeColor = Color.FromArgb(6, 95, 70);

            var matchedIds = matched.Select(r => r.Id).ToHashSet();

            try
            {
                SetStatus(UiTranslator.Translate("Đang tìm chuyến xe khả dụng..."), true);
                var criteria = new TripSearchCriteriaDto
                {
                    DepartureDate = dtpNgayDi.Value.Date,
                    RouteId = matchedIds.Count == 1 ? matchedIds.First() : null
                };

                var trips = await _bookingService.SearchAvailableTripsAsync(criteria);
                // Đã có lần nạp mới hơn (đổi ngày/tuyến trong lúc chờ DB) -> bỏ kết quả cũ
                if (version != _tripsLoadVersion || IsDisposed) return;
                if (matchedIds.Count > 1)
                {
                    trips = trips.Where(t => matchedIds.Contains(t.RouteId)).ToList();
                }

                _availableTrips = trips
                    .OrderBy(t => t.DepartureTime)
                    .Select(CreateTripItem)
                    .ToList();

                _suppressEvents = true;
                RebuildTripCards();
                _suppressEvents = false;

                if (_availableTrips.Count > 0)
                {
                    int targetIdx = 0;
                    if (selectScheduleId.HasValue)
                    {
                        int found = _availableTrips.FindIndex(t => t.ScheduleId == selectScheduleId.Value);
                        if (found >= 0) targetIdx = found;
                    }

                    _selectedTrip = _availableTrips[targetIdx];
                    UpdateTripCardSelection();
                    lblSoChuyen.Text = string.Format(UiTranslator.Translate("Tìm thấy {0} chuyến ngày {1} — nhấp thẻ chuyến để xem sơ đồ ghế bên cạnh."),
                        _availableTrips.Count, dtpNgayDi.Value.ToString("dd/MM/yyyy"));
                    lblSoChuyen.ForeColor = Color.FromArgb(6, 95, 70);

                    await LoadSeatMapForSelectedTripAsync();
                }
                else
                {
                    ClearTripsAndSeatMap(string.Format(UiTranslator.Translate("Không có chuyến ngày {0}. Nhấn nút ◀ / ▶ cạnh ngày để xem ngày khác."),
                        dtpNgayDi.Value.ToString("dd/MM/yyyy")));
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "[UcCustomerBooking] Lỗi tìm chuyến xe");
                if (version == _tripsLoadVersion)
                    SetStatus(string.Format(UiTranslator.Translate("Lỗi tìm chuyến xe: {0}"), ex.Message), false);
            }
            finally
            {
                if (version == _tripsLoadVersion && !IsDisposed)
                    SetStatus(UiTranslator.Translate("Sẵn sàng"), false);
            }
        }

        private TripItem CreateTripItem(AvailableTripDto dto)
        {
            var item = TripItem.FromDto(dto);
            var route = _routes.FirstOrDefault(r => r.Id == dto.RouteId);
            if (route != null)
            {
                item.DistanceKm = route.DistanceKm;
                item.EstimatedHours = route.EstimatedHours;
            }
            var pair = _routePairs.FirstOrDefault(p => p.Route.Id == dto.RouteId);
            if (pair != null)
            {
                item.Origin = pair.Origin;
                item.Destination = pair.Destination;
            }
            return item;
        }

        private void RebuildTripCards()
        {
            flpTrips.SuspendLayout();
            ClearTripCards();

            foreach (var item in _availableTrips)
            {
                var card = new TripCardControl(item.ToCardInfo())
                {
                    Name = "tripCard_" + item.ScheduleId,
                    Margin = new Padding(4)
                };
                int scheduleId = item.ScheduleId;
                card.TripSelected += async (_, _) => await SelectTripCardAsync(scheduleId);
                flpTrips.Controls.Add(card);
            }

            flpTrips.ResumeLayout();
            ResizeTripCards();
        }

        private void ClearTripCards()
        {
            while (flpTrips.Controls.Count > 0)
            {
                var card = flpTrips.Controls[0];
                flpTrips.Controls.RemoveAt(0);
                card.Dispose();
            }
        }

        private void UpdateTripCardSelection()
        {
            foreach (Control control in flpTrips.Controls)
            {
                if (control is TripCardControl card)
                    card.IsSelected = _selectedTrip != null && card.Info.ScheduleId == _selectedTrip.ScheduleId;
            }
        }

        private async Task SelectTripCardAsync(int scheduleId)
        {
            if (_suppressEvents) return;
            var item = _availableTrips.FirstOrDefault(t => t.ScheduleId == scheduleId);
            if (item == null) return;
            if (_selectedTrip != null && _selectedTrip.ScheduleId == item.ScheduleId) return;

            _selectedTrip = item;
            UpdateTripCardSelection();
            await LoadSeatMapForSelectedTripAsync();
        }

        private void ResizeTripCards()
        {
            if (_resizingTripCards || flpTrips.IsDisposed) return;
            _resizingTripCards = true;
            try
            {
                int scrollBar = flpTrips.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0;
                int available = flpTrips.ClientSize.Width - flpTrips.Padding.Horizontal - scrollBar;
                foreach (Control control in flpTrips.Controls)
                {
                    if (control is not TripCardControl card) continue;
                    int width = Math.Max(220, available - card.Margin.Horizontal);
                    if (card.Width != width) card.Width = width;
                }
            }
            finally
            {
                _resizingTripCards = false;
            }
        }

        private void ClearTripsAndSeatMap(string message)
        {
            _availableTrips.Clear();
            _selectedTrip = null;
            _currentSeatMap = null;
            _suppressEvents = true;
            ClearTripCards();
            _suppressEvents = false;
            lblSoChuyen.Text = message;
            lblSoChuyen.ForeColor = ThemeConfig.DangerColor;
            seatMapControl.LoadSeatMap(new VehicleSeatMapDto());
            lblTTChuyen.Text = UiTranslator.Translate("Chưa chọn chuyến");
            lblDonGia.Text = UiTranslator.Translate("0 VNĐ");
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
                MessageBox.Show(string.Format(UiTranslator.Translate("Lỗi tìm kiếm chuyến xe: {0}"), ex.Message),
                    UiTranslator.Translate("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            var trip = _selectedTrip;
            if (trip == null) return;
            int version = ++_seatMapLoadVersion;

            try
            {
                SetStatus(string.Format(UiTranslator.Translate("Đang tải sơ đồ ghế xe {0}..."), trip.LicensePlate), true);
                _currentPromotion = null;
                txtMaKhuyenMai.Clear();

                var seatMap = await _seatMapService.GetVehicleSeatMapAsync(
                    trip.VehicleId,
                    trip.DepartureTime,
                    trip.BasePrice);

                // Trong lúc chờ DB, người dùng có thể đã chọn chuyến khác / đổi ngày / bỏ chọn chuyến
                if (version != _seatMapLoadVersion || !ReferenceEquals(_selectedTrip, trip) || IsDisposed) return;

                _currentSeatMap = seatMap;
                seatMapControl.LoadSeatMap(_currentSeatMap);

                lblTTChuyen.Text = string.Format(UiTranslator.Translate("{0}\n{1} • Xe {2}"),
                    trip.RouteName, trip.DepartureTime.ToString("HH:mm dd/MM/yyyy"), trip.LicensePlate);
                lblDonGia.Text = string.Format(UiTranslator.Translate("{0:N0} VNĐ / vé"), _currentSeatMap.BasePrice);

                OnSeatSelectionChanged(new List<SeatVisualItem>());
                SetStatus(string.Format(UiTranslator.Translate("Đã tải sơ đồ xe {0} ({1}). Nhấp vào ghế trống để chọn!"),
                    trip.LicensePlate, trip.VehicleType), false);
            }
            catch (Exception ex)
            {
                if (version == _seatMapLoadVersion && !IsDisposed)
                    SetStatus(string.Format(UiTranslator.Translate("Lỗi tải sơ đồ ghế: {0}"), ex.Message), false);
            }
            finally
            {
                if (version == _seatMapLoadVersion && !IsDisposed)
                    SetStatus(UiTranslator.Translate("Sẵn sàng"), false);
            }
        }

        private void OnSeatSelectionChanged(List<SeatVisualItem> selectedSeats)
        {
            if (selectedSeats == null || selectedSeats.Count == 0)
            {
                lblTTGhe.Text = UiTranslator.Translate("Chưa chọn ghế");
                lblTTGhe.ForeColor = Color.FromArgb(71, 85, 105);
                lblTongTien.Text = UiTranslator.Translate("0 VNĐ");
                lblTienGiam.Text = UiTranslator.Translate("-0 VNĐ");
                _currentPromotion = null;
                UpdateBottomSummary(0, string.Empty);
                return;
            }

            var seatCodes = selectedSeats.Select(s => s.SeatCode).ToList();
            string seatText = string.Format(UiTranslator.Translate("{0} ({1} chỗ)"), string.Join(", ", seatCodes), selectedSeats.Count);
            lblTTGhe.Text = seatText;
            lblTTGhe.ForeColor = ThemeConfig.PrimaryColor;

            decimal subTotal = selectedSeats.Sum(s => s.FinalPrice);
            decimal finalTotal = subTotal;

            if (_currentPromotion != null && _currentPromotion.IsValid)
            {
                // Tính lại giống VerifyPromotionAsync: tôn trọng MinSubTotal, MaxDiscount và không vượt tổng tiền
                decimal discount;
                if (_currentPromotion.MinSubTotal.HasValue && subTotal < _currentPromotion.MinSubTotal.Value)
                {
                    discount = 0;
                }
                else if (_currentPromotion.DiscountPercent > 0)
                {
                    discount = Math.Round(subTotal * (_currentPromotion.DiscountPercent / 100m), 0);
                    if (_currentPromotion.MaxDiscount.HasValue && discount > _currentPromotion.MaxDiscount.Value)
                        discount = _currentPromotion.MaxDiscount.Value;
                    discount = Math.Min(discount, subTotal);
                }
                else
                {
                    discount = Math.Min(_currentPromotion.DiscountAmount, subTotal);
                }

                _currentPromotion.FinalTotal = Math.Max(0, subTotal - discount);
                finalTotal = _currentPromotion.FinalTotal;

                lblTienGiam.Text = string.Format(UiTranslator.Translate("-{0:N0} VNĐ"), discount);
                lblTongTien.Text = string.Format(UiTranslator.Translate("{0:N0} VNĐ"), finalTotal);
            }
            else
            {
                lblTienGiam.Text = UiTranslator.Translate("-0 VNĐ");
                lblTongTien.Text = string.Format(UiTranslator.Translate("{0:N0} VNĐ"), subTotal);
            }

            errorProviderMain.SetError(seatMapControl, string.Empty);
            UpdateBottomSummary(selectedSeats.Count, string.Join(", ", seatCodes));
        }

        private void UpdateBottomSummary(int seatCount, string seatList)
        {
            if (_selectedTrip == null)
            {
                lblTomTat.Text = UiTranslator.Translate("Chọn nơi đi, nơi đến và ngày khởi hành để tìm chuyến.");
            }
            else if (seatCount == 0)
            {
                lblTomTat.Text = string.Format(UiTranslator.Translate("Chuyến {0} ({1}) — Nhấp chọn ghế trên sơ đồ."),
                    _selectedTrip.DepartureTime.ToString("HH:mm dd/MM"), _selectedTrip.LicensePlate);
            }
            else
            {
                lblTomTat.Text = string.Format(UiTranslator.Translate("Chuyến {0} • Ghế: {1} • Tổng: {2}"),
                    _selectedTrip.DepartureTime.ToString("HH:mm dd/MM"), seatList, lblTongTien.Text);
            }
        }

        private async Task ApplyPromotionCodeAsync()
        {
            var selectedSeats = seatMapControl.GetSelectedSeats();
            if (selectedSeats.Count == 0)
            {
                MessageBox.Show(UiTranslator.Translate("Vui lòng chọn ít nhất 1 vị trí ghế trước khi áp dụng mã khuyến mãi!"),
                    UiTranslator.Translate("Chưa chọn ghế"), MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            SetStatus(UiTranslator.Translate("Đang kiểm tra mã khuyến mãi..."), true);

            try
            {
                _currentPromotion = await _bookingService.VerifyPromotionAsync(code, subTotal, SessionManager.CurrentUser?.Id);

                if (_currentPromotion.IsValid)
                {
                    OnSeatSelectionChanged(selectedSeats);
                    MessageBox.Show($"{_currentPromotion.Message}\n{_currentPromotion.Description}",
                        UiTranslator.Translate("Áp dụng thành công"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string rejectMessage = _currentPromotion?.Message ?? UiTranslator.Translate("Mã không hợp lệ!");
                    _currentPromotion = null;
                    OnSeatSelectionChanged(selectedSeats);
                    MessageBox.Show(rejectMessage, UiTranslator.Translate("Không hợp lệ"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                SetStatus(UiTranslator.Translate("Sẵn sàng"), false);
            }
        }

        #endregion

        #region Validation & Đặt vé

        private void TxtTenKhachHang_Validating(object? sender, CancelEventArgs e)
        {
            string name = txtTenKhachHang.Text.Trim();
            if (string.IsNullOrEmpty(name))
                SetFieldError(txtTenKhachHang, UiTranslator.Translate("Họ và tên khách hàng không được để trống!"));
            else if (name.Length < 2)
                SetFieldError(txtTenKhachHang, UiTranslator.Translate("Họ và tên phải có tối thiểu 2 ký tự!"));
            else
                SetFieldError(txtTenKhachHang, string.Empty);
        }

        private void TxtSoDienThoai_Validating(object? sender, CancelEventArgs e)
        {
            string phone = txtSoDienThoai.Text.Trim();
            if (string.IsNullOrEmpty(phone))
                SetFieldError(txtSoDienThoai, UiTranslator.Translate("Số điện thoại không được để trống!"));
            else if (!Regex.IsMatch(phone, @"^0\d{9}$"))
                SetFieldError(txtSoDienThoai, UiTranslator.Translate("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0 (VD: 0912345678)!"));
            else
                SetFieldError(txtSoDienThoai, string.Empty);
        }

        private void TxtEmail_Validating(object? sender, CancelEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            if (!string.IsNullOrEmpty(email) && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                SetFieldError(txtEmail, UiTranslator.Translate("Địa chỉ email không đúng định dạng (Ví dụ: khachhang@gmail.com)!"));
            else
                SetFieldError(txtEmail, string.Empty);
        }

        private bool ValidateAllInputs()
        {
            TxtTenKhachHang_Validating(txtTenKhachHang, new CancelEventArgs());
            TxtSoDienThoai_Validating(txtSoDienThoai, new CancelEventArgs());
            TxtEmail_Validating(txtEmail, new CancelEventArgs());

            if (!string.IsNullOrEmpty(GetFieldError(txtTenKhachHang)) ||
                !string.IsNullOrEmpty(GetFieldError(txtSoDienThoai)) ||
                !string.IsNullOrEmpty(GetFieldError(txtEmail)))
            {
                return false;
            }

            if (_selectedTrip == null)
            {
                MessageBox.Show(UiTranslator.Translate("Vui lòng chọn chuyến xe khởi hành!"),
                    UiTranslator.Translate("Chưa chọn chuyến xe"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var selectedSeats = seatMapControl.GetSelectedSeats();
            if (selectedSeats.Count == 0)
            {
                errorProviderMain.SetError(seatMapControl, UiTranslator.Translate("Vui lòng chọn ít nhất 1 chỗ ngồi trên sơ đồ xe!"));
                MessageBox.Show(UiTranslator.Translate("Vui lòng chọn ít nhất 1 vị trí ghế trên sơ đồ xe!"),
                    UiTranslator.Translate("Chưa chọn ghế"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            // Xác định phương thức theo vị trí combo (chữ hiển thị có thể bị dịch khi đổi ngôn ngữ)
            int methodIndex = cboPhuongThucThanhToan.SelectedIndex;
            bool isCounterReservePending = _isCounterStaff && methodIndex == 1;
            bool isDirectCounter = _isCounterStaff ? methodIndex <= 1 : methodIndex == 2;
            string chosenGateway = selectedMethod.Contains("MoMo", StringComparison.OrdinalIgnoreCase) ? "MoMo" : "VNPay";
            string paymentMethodName = isCounterReservePending
                ? "Đặt giữ chỗ tại quầy"
                : (isDirectCounter ? "Tiền mặt tại quầy" : $"{chosenGateway} Sandbox");
            string initialPaymentStatus = isCounterReservePending ? "Pending" : (isDirectCounter ? "Paid" : "Pending");
            string confirmType = isCounterReservePending
                ? UiTranslator.Translate("ĐẶT GIỮ CHỖ")
                : (_isCounterStaff ? UiTranslator.Translate("BÁN VÉ TẠI QUẦY") : UiTranslator.Translate("ĐẶT VÉ"));
            string paymentStatusText = initialPaymentStatus == "Paid"
                ? UiTranslator.Translate("Đã thanh toán")
                : UiTranslator.Translate("Chưa thanh toán (Giữ chỗ)");

            string confirmMsg = string.Format(
                UiTranslator.Translate("XÁC NHẬN {0}:\n\n• Hành khách: {1}\n• Điện thoại: {2}\n• Tuyến: {3}\n• Chuyến: {4} ({5})\n• Vị trí ghế: {6}\n• Phương thức: {7}\n• Trạng thái thanh toán: {8}\n• Tổng thanh toán: {9}\n\nXác nhận thực hiện giao dịch này?"),
                confirmType,
                txtTenKhachHang.Text.Trim(),
                txtSoDienThoai.Text.Trim(),
                trip.RouteName,
                trip.LicensePlate,
                trip.DepartureTime.ToString("dd/MM/yyyy HH:mm"),
                string.Join(", ", seatCodes),
                UiTranslator.Translate(paymentMethodName),
                paymentStatusText,
                lblTongTien.Text);

            if (MessageBox.Show(confirmMsg, UiTranslator.Translate("Xác nhận đặt vé"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            SetStatus(UiTranslator.Translate("Đang xử lý đặt vé & ghi nhận hệ thống..."), true);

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
                    MessageBox.Show(UiTranslator.Translate(result.Message), UiTranslator.Translate("Không thể đặt vé"), MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                        emailNotice = string.Format(UiTranslator.Translate("\n\n📧 Hệ thống đã tự động gửi vé điện tử (kèm tệp PDF) tới email:\n{0}"), customerEmail);
                    }

                    if (_isCounterStaff)
                    {
                        string stateLine = isCounterReservePending
                            ? UiTranslator.Translate("Trạng thái: Đã đặt giữ chỗ (Chưa thanh toán).")
                            : UiTranslator.Translate("Trạng thái: Đã bán & thanh toán tiền mặt tại quầy.");
                        var askPrint = MessageBox.Show(
                            string.Format(UiTranslator.Translate("{0}\n{1}{2}\n\nBạn có muốn IN VÉ LÊN XE ngay cho hành khách không?"),
                                result.Message, stateLine, emailNotice),
                            UiTranslator.Translate("Giao Dịch Quầy Thành Công"),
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
                            string.Format(UiTranslator.Translate("{0}\n\nVé của quý khách đã được lưu vào hệ thống thành công!{1}\n\nQuý khách có muốn chuyển ngay sang màn hình 'Vé của tôi' để xem và In vé không?"),
                                result.Message, emailNotice),
                            UiTranslator.Translate("Đặt Vé Thành Công"),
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
                    SetStatus(string.Format(UiTranslator.Translate("Thanh toán thành công qua {0} Sandbox!"), chosenGateway), false);

                    var ask = MessageBox.Show(
                        string.Format(UiTranslator.Translate("🎉 THANH TOÁN TRỰC TUYẾN THÀNH CÔNG!\n\n• Cổng thanh toán: {0} Sandbox\n• Mã vé: {1}\n• Số tiền: {2:N0} VNĐ\n\nVé của quý khách đã được kích hoạt thành công. Quý khách có muốn chuyển sang mục 'Vé của tôi' để in thẻ lên xe ngay không?"),
                            chosenGateway, string.Join(", ", result.CreatedTicketCodes), result.FinalAmount),
                        UiTranslator.Translate("Thanh Toán Hoàn Tất"),
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);

                    if (ask == DialogResult.Yes)
                        OnNavigateToHistory?.Invoke();
                }
                else
                {
                    SetStatus(UiTranslator.Translate("Giao dịch thanh toán chưa hoàn tất hoặc đã bị hủy."), false);
                    MessageBox.Show(
                        UiTranslator.Translate("Giao dịch thanh toán trực tuyến chưa hoàn tất hoặc đã bị hủy.\nGhế đã chọn đã được giải phóng trên sơ đồ."),
                        UiTranslator.Translate("Giao Dịch Chưa Hoàn Tất"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(UiTranslator.Translate("Lỗi trong quá trình đặt vé: {0}"), ex.Message),
                    UiTranslator.Translate("Lỗi Hệ Thống"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetStatus(UiTranslator.Translate("Sẵn sàng"), false);
            }
        }

        private void SetStatus(string msg, bool isLoading)
        {
            btnDatVe.Enabled = !isLoading;
            OnStatusChanged?.Invoke(msg, isLoading);
        }

        #endregion

        private sealed record RouteLocationPair(Route Route, string Origin, string Destination);

        private sealed class TripItem
        {
            public int ScheduleId { get; set; }
            public int RouteId { get; set; }
            public string RouteName { get; set; } = string.Empty;
            public string Origin { get; set; } = string.Empty;
            public string Destination { get; set; } = string.Empty;
            public decimal DistanceKm { get; set; }
            public decimal EstimatedHours { get; set; }
            public int VehicleId { get; set; }
            public string LicensePlate { get; set; } = string.Empty;
            public string VehicleType { get; set; } = string.Empty;
            public int TotalSeats { get; set; }
            public int AvailableSeats { get; set; }
            public decimal BasePrice { get; set; }
            public DateTime DepartureTime { get; set; }
            public DateTime ArrivalTime { get; set; }

            public static TripItem FromDto(AvailableTripDto dto) => new()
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

            public TripCardInfo ToCardInfo() => new()
            {
                ScheduleId = ScheduleId,
                DepartureTime = DepartureTime,
                ArrivalTime = ArrivalTime,
                RouteName = RouteName,
                Origin = Origin,
                Destination = Destination,
                DistanceKm = DistanceKm,
                EstimatedHours = EstimatedHours,
                VehicleType = VehicleType,
                LicensePlate = LicensePlate,
                AvailableSeats = AvailableSeats,
                TotalSeats = TotalSeats,
                BasePrice = BasePrice
            };
        }
    }
}
