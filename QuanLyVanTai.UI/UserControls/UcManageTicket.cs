using System.Text.RegularExpressions;
using Core.Configs;
using Core.Helpers;
using Core.Security;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL.Models;
using UserSession = Core.Security.UserSession;

namespace QuanLyVanTai.UI.UserControls
{
    public partial class UcManageTicket : UserControl
    {
        // ==========================================
        // SERVICES
        // ==========================================
        private readonly TicketService _ticketService = new();
        private readonly CustomerBookingService _bookingService = new();
        private readonly AuditLogService _auditLogService = new();

        // ==========================================
        // STATE
        // ==========================================
        private bool _isAdding = false;
        private bool _isEditing = false;
        private bool _isRefreshing = false;
        private const int TicketPageSize = 20;
        private int _currentPage = 1;
        private int _totalPages = 1;
        private int? _selectedTicketId = null;
        private List<Ticket> _loadedTickets = [];
        private List<Route> _routes = [];
        private List<Vehicle> _vehiclesForRoute = [];
        private readonly CancellationTokenSource _lifetimeCts = new();

        // Mã trạng thái trong DB luôn là tiếng Anh; combobox chỉ đổi nhãn hiển thị theo ngôn ngữ
        // nên lọc/lưu phải dựa theo SelectedIndex, không dùng text đã dịch.
        private static readonly string?[] PayFilterCodes = [null, "Pending", "Paid", "Refunded"];
        private static readonly string?[] TicketFilterCodes = [null, "Booked", "Boarded", "Completed", "Cancelled"];
        private static readonly string[] DetailPayCodes = ["Pending", "Paid", "Refunded"];
        private static readonly string[] DetailTicketCodes = ["Booked", "Boarded", "Completed", "Cancelled"];

        public UcManageTicket()
        {
            InitializeComponent();

            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || this.DesignMode)
            {
                return;
            }

            if (!AuthorizationGuard.GuardFormAccess(this, SystemMenus.Ticket))
                return;

            SetupRuntimeUI();
            WireEvents();
            ApplySecurity();
            CultureHelper.CultureChanged += OnCultureChanged;

            // Bấm mở màn hình nhiều lần sẽ Dispose view cũ trong khi tác vụ nạp vé còn chạy.
            // Huỷ token để continuation không ghi vào DataGridView đã bị dispose (Columns = 0).
            this.Disposed += (_, _) =>
            {
                CultureHelper.CultureChanged -= OnCultureChanged;
                _debounceTimer?.Stop();
                _lifetimeCts.Cancel();
            };

            _ = LoadInitialDataAsync();
        }

        // ==========================================
        // SETUP RUNTIME UI
        // ==========================================
        private void SetupRuntimeUI()
        {
            this.Font = ThemeConfig.MainFont;
            this.BackColor = ThemeConfig.BackgroundColor;

            // Stats cards
            pnlStats.Controls.Clear();
            var cardTotal = CreateStatCard("📋 Tổng vé", "0", Color.FromArgb(234, 88, 12), 0, out lblStatTotal);
            var cardBooked = CreateStatCard("🟡 Đã đặt", "0", Color.FromArgb(245, 158, 11), 230, out lblStatBooked);
            var cardPaid = CreateStatCard("✅ Đã thanh toán", "0", Color.FromArgb(16, 185, 129), 460, out lblStatPaid);
            var cardCancelled = CreateStatCard("❌ Đã hủy", "0", Color.FromArgb(239, 68, 68), 690, out lblStatCancelled);
            pnlStats.Controls.AddRange([cardTotal, cardBooked, cardPaid, cardCancelled]);

            // Toolbar items
            cboPayStatus.Items.Clear();
            cboPayStatus.Items.AddRange(["Tất cả", "Chờ thanh toán", "Đã thanh toán", "Đã hoàn tiền"]);
            cboPayStatus.SelectedIndex = 0;

            cboTicketStatus.Items.Clear();
            cboTicketStatus.Items.AddRange(["Tất cả", "Đã đặt", "Đã lên xe", "Đã hoàn thành", "Đã hủy"]);
            cboTicketStatus.SelectedIndex = 0;

            cboPriceRange.Items.Clear();
            cboPriceRange.Items.AddRange(["Tất cả mức giá", "Dưới 200.000 đ", "200.000 đ - 400.000 đ", "400.000 đ - 700.000 đ", "Trên 700.000 đ"]);
            cboPriceRange.SelectedIndex = 0;

            ThemeConfig.StyleActionBar(pnlActions, alignRight: true);
            ThemeConfig.StyleButton(btnRefresh, ButtonRole.Secondary, IconChar.RotateLeft);
            ThemeConfig.StyleButton(btnAdd, ButtonRole.Success, IconChar.Plus);
            ThemeConfig.StyleButton(btnExport, ButtonRole.Outline, IconChar.FileExcel);
            ThemeConfig.StyleButton(btnCheckInQr, ButtonRole.Outline, IconChar.Qrcode);
            ThemeConfig.StyleButton(btnPrevPage, ButtonRole.Outline, IconChar.ChevronLeft);
            ThemeConfig.StyleButton(btnNextPage, ButtonRole.Outline, IconChar.ChevronRight);

            // DataGridView setup
            if (dgvTickets.Columns.Count == 0)
            {
                dgvTickets.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "ID", Visible = false });
                dgvTickets.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCode", HeaderText = "Mã Vé", Width = 130, DefaultCellStyle = { Font = new Font("Segoe UI", 9F, FontStyle.Bold) } });
                dgvTickets.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCustomer", HeaderText = "Tên Hành Khách", Width = 150 });
                dgvTickets.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPhone", HeaderText = "Số Điện Thoại", Width = 110, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
                dgvTickets.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEmail", HeaderText = "Email", Width = 150 });
                dgvTickets.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRoute", HeaderText = "Tuyến Xe", Width = 170 });
                dgvTickets.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSeat", HeaderText = "Số Ghế", Width = 70, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
                dgvTickets.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDeparture", HeaderText = "Khởi Hành", Width = 135, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
                dgvTickets.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPrice", HeaderText = "Giá Vé (đ)", Width = 100, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
                dgvTickets.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPayStatus", HeaderText = "Thanh Toán", Width = 95, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
                dgvTickets.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTicketStatus", HeaderText = "Trạng Thái", Width = 95, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
            }

            ThemeConfig.StyleDataGridView(dgvTickets);
            DataGridViewHighlightHelper.AttachSearchHighlighter(dgvTickets, () => txtKeyword.Text);

            // Detail items
            cboDetailPayStatus.Items.Clear();
            cboDetailPayStatus.Items.AddRange(["Chờ thanh toán", "Đã thanh toán", "Đã hoàn tiền"]);
            cboDetailPayStatus.SelectedIndex = 0;

            cboDetailTicketStatus.Items.Clear();
            cboDetailTicketStatus.Items.AddRange(["Đã đặt", "Đã lên xe", "Đã hoàn thành", "Đã hủy"]);
            cboDetailTicketStatus.SelectedIndex = 0;

            ThemeConfig.StyleButton(btnEdit, ButtonRole.Warning, IconChar.PenToSquare);
            ThemeConfig.StyleButton(btnSave, ButtonRole.Primary, IconChar.FloppyDisk);
            ThemeConfig.StyleButton(btnCancel, ButtonRole.Secondary, IconChar.Xmark);
            ThemeConfig.StyleButton(btnConfirmPay, ButtonRole.Success, IconChar.MoneyBillWave);
            ThemeConfig.StyleButton(btnCancelTicket, ButtonRole.Danger, IconChar.Ban);
            ThemeConfig.StyleButton(btnPrintTicket, ButtonRole.Outline, IconChar.Print);
            ThemeConfig.StyleButton(btnDelete, ButtonRole.Danger, IconChar.Trash);

            SetDetailMode(false);
        }

        private Panel CreateStatCard(string title, string value, Color accent, int x, out Label valueLabel)
        {
            var card = new Panel
            {
                Size = new Size(215, 64),
                Location = new Point(x, 0),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            var bar = new Panel { Size = new Size(4, 64), Location = new Point(0, 0), BackColor = accent };
            card.Controls.Add(bar);

            card.Controls.Add(new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(14, 10),
                AutoSize = true
            });

            valueLabel = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = accent,
                Location = new Point(14, 28),
                AutoSize = true
            };
            card.Controls.Add(valueLabel);

            card.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            return card;
        }

        // ==========================================
        // WIRE EVENTS
        // ==========================================
        private void WireEvents()
        {
            // Debounce để tránh nhiều event fire đồng thời → DbContext concurrent error
            txtKeyword.TextChanged += (s, e) => ScheduleRefresh();
            cboRoute.SelectedIndexChanged += (s, e) => ScheduleRefresh();
            cboPayStatus.SelectedIndexChanged += (s, e) => ScheduleRefresh();
            cboTicketStatus.SelectedIndexChanged += (s, e) => ScheduleRefresh();
            cboPriceRange.SelectedIndexChanged += (s, e) => ScheduleRefresh();

            chkUseDateFilter.CheckedChanged += (s, e) =>
            {
                dtpFrom.Enabled = chkUseDateFilter.Checked;
                dtpTo.Enabled = chkUseDateFilter.Checked;
                errorProviderMain.SetError(dtpTo, string.Empty);
                ScheduleRefresh();
            };
            dtpFrom.ValueChanged += (s, e) =>
            {
                errorProviderMain.SetError(dtpTo, string.Empty);
                ScheduleRefresh();
            };
            dtpTo.ValueChanged += (s, e) =>
            {
                errorProviderMain.SetError(dtpTo, string.Empty);
                ScheduleRefresh();
            };

            btnRefresh.Click += async (s, e) => await LoadInitialDataAsync();
            btnAdd.Click += (s, e) => StartAdd();
            btnExport.Click += async (s, e) => await ExportAsync();
            btnCheckInQr.Click += async (s, e) => await OpenCheckInDialogAsync();
            btnPrevPage.Click += (s, e) => ChangePage(_currentPage - 1);
            btnNextPage.Click += (s, e) => ChangePage(_currentPage + 1);

            dgvTickets.SelectionChanged += DgvTickets_SelectionChanged;
            cboDetailRoute.SelectedIndexChanged += async (s, e) =>
            {
                if (_suppressRouteChange) return;
                errorProviderMain.SetError(cboDetailRoute, string.Empty);
                errorProviderMain.SetError(cboDetailVehicle, string.Empty);
                await LoadVehiclesForSelectedRouteAsync();
            };
            cboDetailVehicle.SelectedIndexChanged += (s, e) => errorProviderMain.SetError(cboDetailVehicle, string.Empty);

            txtCustomerName.TextChanged += (s, e) => errorProviderMain.SetError(txtCustomerName, string.Empty);
            txtCustomerPhone.TextChanged += (s, e) => errorProviderMain.SetError(txtCustomerPhone, string.Empty);
            txtCustomerEmail.TextChanged += (s, e) => errorProviderMain.SetError(txtCustomerEmail, string.Empty);
            txtSeatNumber.TextChanged += (s, e) => errorProviderMain.SetError(txtSeatNumber, string.Empty);
            numPrice.ValueChanged += (s, e) => errorProviderMain.SetError(numPrice, string.Empty);
            numPrice.TextChanged += (s, e) => errorProviderMain.SetError(numPrice, string.Empty);
            dtpDeparture.ValueChanged += (s, e) =>
            {
                if (_isAdding) errorProviderMain.SetError(dtpDeparture, string.Empty);
            };

            txtCustomerName.Validating += (s, e) => ValidateCustomerName();
            txtCustomerPhone.Validating += (s, e) => ValidateCustomerPhone();
            txtCustomerEmail.Validating += (s, e) => ValidateCustomerEmail();
            txtSeatNumber.Validating += (s, e) => ValidateSeatNumber();
            numPrice.Validating += (s, e) => ValidatePrice();
            dtpDeparture.Validating += (s, e) =>
            {
                if (_isAdding) ValidateDepartureTime();
            };
            cboDetailRoute.Validating += (s, e) => ValidateRoute();
            cboDetailVehicle.Validating += (s, e) => ValidateVehicle();

            btnEdit.Click += (s, e) => StartEdit();
            btnSave.Click += async (s, e) => await SaveAsync();
            btnCancel.Click += (s, e) => CancelEdit();
            btnConfirmPay.Click += async (s, e) => await ConfirmPaymentAsync();
            btnPrintTicket.Click += async (s, e) => await PrintSelectedTicketAsync();
            btnDelete.Click += async (s, e) => await DeleteAsync();
            btnCancelTicket.Click += async (s, e) => await CancelTicketAsync();
        }

        private System.Windows.Forms.Timer? _debounceTimer;

        private void ChangePage(int page)
        {
            if (_isAdding || _isEditing) return;
            int target = Math.Clamp(page, 1, _totalPages);
            if (target == _currentPage) return;
            _currentPage = target;
            RenderPage();
        }

        private void ScheduleRefresh()
        {
            _debounceTimer?.Stop();
            _debounceTimer?.Dispose();
            _debounceTimer = new System.Windows.Forms.Timer { Interval = 300 };
            _debounceTimer.Tick += async (s, e) =>
            {
                _debounceTimer?.Stop();
                _debounceTimer?.Dispose();
                _debounceTimer = null;
                if (IsDisposed) return;
                await RefreshGridAsync(_lifetimeCts.Token);
            };
            _debounceTimer.Start();
        }

        private void ApplySecurity()
        {
            AuthorizationGuard.ApplyControlSecurity(
                SystemMenus.Ticket,
                btnAdd, btnExport,
                hideWhenDenied: true);
        }

        // ==========================================
        // LOAD / REFRESH DATA
        // ==========================================
        private async Task LoadInitialDataAsync()
        {
            var token = _lifetimeCts.Token;
            try
            {
                // Load routes vào filter và detail combobox
                _routes = await _ticketService.GetActiveRoutesAsync();
                if (token.IsCancellationRequested || IsDisposed) return;

                cboRoute.Items.Clear();
                cboRoute.Items.Add("Tất cả");
                cboDetailRoute.Items.Clear();

                foreach (var r in _routes)
                {
                    cboRoute.Items.Add($"{r.RouteCode} - {r.RouteName}");
                    cboDetailRoute.Items.Add($"{r.RouteCode} - {r.RouteName}");
                }

                if (cboRoute.Items.Count > 0) cboRoute.SelectedIndex = 0;

                await RefreshGridAsync(token);
            }
            catch (OperationCanceledException)
            {
                // Màn hình đã bị đóng — bỏ qua kết quả nạp dở.
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task RefreshGridAsync(CancellationToken token = default)
        {
            if (_isRefreshing || token.IsCancellationRequested || IsDisposed) return;
            _isRefreshing = true;
            try
            {
                string? routeId = null;
                if (cboRoute.SelectedIndex > 0 && cboRoute.SelectedIndex - 1 < _routes.Count)
                    routeId = _routes[cboRoute.SelectedIndex - 1].Id.ToString();

                decimal? minPrice = null;
                decimal? maxPrice = null;
                switch (cboPriceRange.SelectedIndex)
                {
                    case 1: maxPrice = 200000m; break;
                    case 2: minPrice = 200000m; maxPrice = 400000m; break;
                    case 3: minPrice = 400000m; maxPrice = 700000m; break;
                    case 4: minPrice = 700000m; break;
                }

                if (chkUseDateFilter.Checked && dtpFrom.Value.Date > dtpTo.Value.Date)
                {
                    errorProviderMain.SetError(dtpTo, UiTranslator.Translate("Ngày bắt đầu không được lớn hơn ngày kết thúc"));
                    _loadedTickets = [];
                    _currentPage = 1;
                    RenderPage();
                    UpdateStats(_loadedTickets);
                    return;
                }
                errorProviderMain.SetError(dtpTo, string.Empty);

                var criteria = new TicketFilterCriteria
                {
                    Keyword = txtKeyword.Text,
                    RouteId = routeId,
                    PaymentStatus = PayStatusCodeAt(cboPayStatus.SelectedIndex),
                    TicketStatus = TicketStatusCodeAt(cboTicketStatus.SelectedIndex),
                    DepartureFrom = chkUseDateFilter.Checked ? dtpFrom.Value.Date : null,
                    DepartureTo = chkUseDateFilter.Checked ? dtpTo.Value.Date : null,
                    MinPrice = minPrice,
                    MaxPrice = maxPrice
                };

                var tickets = await _ticketService.SearchAndFilterTicketsAsync(criteria);
                if (token.IsCancellationRequested || IsDisposed) return;
                _loadedTickets = tickets;
                _currentPage = 1;
                RenderPage();
                UpdateStats(tickets);
            }
            catch (OperationCanceledException)
            {
                // Màn hình đã bị đóng — bỏ qua kết quả lọc dở.
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                MessageBox.Show($"Lỗi lọc dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private async Task OpenCheckInDialogAsync()
        {
            try
            {
                using var frm = new Forms.FrmPassengerCheckIn();
                frm.ShowDialog(this.FindForm());
                if (IsDisposed) return;
                await RefreshGridAsync(_lifetimeCts.Token);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể mở giao diện Check-in: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderPage()
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling(_loadedTickets.Count / (double)TicketPageSize));
            _currentPage = Math.Clamp(_currentPage, 1, totalPages);
            _totalPages = totalPages;

            var pageItems = _loadedTickets
                .Skip((_currentPage - 1) * TicketPageSize)
                .Take(TicketPageSize)
                .ToList();

            RenderGrid(pageItems);
            UpdatePageInfo();
            if (_loadedTickets.Count == 0 && !_isAdding && !_isEditing)
            {
                _selectedTicketId = null;
                ClearDetailPanel();
                SetDetailMode(isEditing: false);
            }
        }

        private void UpdatePageInfo()
        {
            lblPageInfo.Text = _loadedTickets.Count == 0
                ? UiTranslator.Translate("Trang 1/1 • 0 bản ghi")
                : string.Format(UiTranslator.Translate("Trang {0}/{1} • {2} bản ghi"), _currentPage, _totalPages, _loadedTickets.Count);
            btnPrevPage.Enabled = _currentPage > 1;
            btnNextPage.Enabled = _currentPage < _totalPages;
        }

        private static string? PayStatusCodeAt(int index)
            => index >= 1 && index < PayFilterCodes.Length ? PayFilterCodes[index] : null;

        private static string? TicketStatusCodeAt(int index)
            => index >= 1 && index < TicketFilterCodes.Length ? TicketFilterCodes[index] : null;

        private static string? DetailPayCode(ComboBox combo)
            => combo.SelectedIndex >= 0 && combo.SelectedIndex < DetailPayCodes.Length ? DetailPayCodes[combo.SelectedIndex] : null;

        private static string? DetailTicketCode(ComboBox combo)
            => combo.SelectedIndex >= 0 && combo.SelectedIndex < DetailTicketCodes.Length ? DetailTicketCodes[combo.SelectedIndex] : null;

        private static int IndexOfCode(string[] codes, string? code)
            => string.IsNullOrEmpty(code) ? -1 : Array.IndexOf(codes, code);

        private static string LocalizePayStatus(string? status) => status switch
        {
            "Pending" => UiTranslator.Translate("Chờ thanh toán"),
            "Paid" => UiTranslator.Translate("Đã thanh toán"),
            "Refunded" => UiTranslator.Translate("Đã hoàn tiền"),
            _ => status ?? string.Empty
        };

        private static string LocalizeTicketStatus(string? status) => status switch
        {
            "Booked" => UiTranslator.Translate("Đã đặt"),
            "Boarded" => UiTranslator.Translate("Đã lên xe"),
            "Completed" => UiTranslator.Translate("Đã hoàn thành"),
            "Cancelled" => UiTranslator.Translate("Đã hủy"),
            _ => status ?? string.Empty
        };

        private void OnCultureChanged()
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                Invoke(new Action(OnCultureChanged));
                return;
            }

            // Nhãn động (trạng thái trong bảng, phân trang, tiêu đề chi tiết) không dịch được bằng quét từ điển.
            RefreshLocalizedCells();
            UpdatePageInfo();
            RefreshDetailTitle();
        }

        private void RefreshLocalizedCells()
        {
            if (dgvTickets.IsDisposed || dgvTickets.Columns.Count == 0) return;

            int start = (_currentPage - 1) * TicketPageSize;
            for (int i = 0; i < dgvTickets.Rows.Count; i++)
            {
                int ticketIndex = start + i;
                if (ticketIndex < 0 || ticketIndex >= _loadedTickets.Count) continue;

                var t = _loadedTickets[ticketIndex];
                dgvTickets.Rows[i].Cells["colPayStatus"].Value = LocalizePayStatus(t.PaymentStatus);
                dgvTickets.Rows[i].Cells["colTicketStatus"].Value = LocalizeTicketStatus(t.TicketStatus);
            }
        }

        private void RefreshDetailTitle()
        {
            if (_isAdding)
                lblDetailTitle.Text = UiTranslator.Translate("BÁN / ĐẶT VÉ MỚI");
            else if (_isEditing)
                lblDetailTitle.Text = string.Format(UiTranslator.Translate("CHỈNH SỬA VÉ #{0}"), txtTicketCode.Text);
            else
                lblDetailTitle.Text = UiTranslator.Translate("CHI TIẾT VÉ XE");
        }

        private void RenderGrid(List<Ticket> tickets)
        {
            // DataGridView đã bị dispose (Columns = 0) thì không thể thêm dòng.
            if (dgvTickets.IsDisposed || dgvTickets.Columns.Count == 0) return;

            dgvTickets.Rows.Clear();

            foreach (var t in tickets)
            {
                int idx = dgvTickets.Rows.Add(
                    t.Id,
                    t.TicketCode,
                    t.CustomerName,
                    t.CustomerPhone,
                    t.CustomerEmail ?? string.Empty,
                    t.Route?.RouteName ?? "—",
                    t.SeatNumber,
                    t.DepartureTime.ToString("dd/MM/yyyy HH:mm"),
                    t.Price.ToString("N0"),
                    LocalizePayStatus(t.PaymentStatus),
                    LocalizeTicketStatus(t.TicketStatus)
                );

                var row = dgvTickets.Rows[idx];

                // Màu trạng thái thanh toán
                var payCell = row.Cells["colPayStatus"];
                payCell.Style.ForeColor = t.PaymentStatus switch
                {
                    "Paid" => Color.FromArgb(16, 185, 129),
                    "Refunded" => Color.FromArgb(245, 158, 11),
                    _ => Color.FromArgb(100, 116, 139)
                };
                payCell.Style.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

                // Màu trạng thái vé
                var statusCell = row.Cells["colTicketStatus"];
                statusCell.Style.ForeColor = t.TicketStatus switch
                {
                    "Boarded" => Color.FromArgb(14, 165, 233),
                    "Completed" => Color.FromArgb(16, 185, 129),
                    "Cancelled" => Color.FromArgb(239, 68, 68),
                    _ => Color.FromArgb(245, 158, 11)
                };
                statusCell.Style.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            }
        }

        private void UpdateStats(List<Ticket> tickets)
        {
            lblStatTotal.Text = tickets.Count.ToString();
            lblStatBooked.Text = tickets.Count(t => t.TicketStatus == "Booked").ToString();
            lblStatPaid.Text = tickets.Count(t => t.PaymentStatus == "Paid").ToString();
            lblStatCancelled.Text = tickets.Count(t => t.TicketStatus == "Cancelled").ToString();
        }

        // ==========================================
        // DETAIL PANEL LOGIC
        // ==========================================
        private bool _suppressRouteChange = false;

        private async void DgvTickets_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isAdding || _isEditing || dgvTickets.SelectedRows.Count == 0) return;

            ClearErrors();

            var row = dgvTickets.SelectedRows[0];
            _selectedTicketId = Convert.ToInt32(row.Cells["colId"].Value);

            await FillDetailFromSelectedAsync(row);
            SetDetailMode(isEditing: false);
        }

        private async Task FillDetailFromSelectedAsync(DataGridViewRow row)
        {
            var ticket = _loadedTickets.FirstOrDefault(t => t.Id == _selectedTicketId);

            txtTicketCode.Text = ticket?.TicketCode ?? row.Cells["colCode"].Value?.ToString() ?? "";
            txtCustomerName.Text = ticket?.CustomerName ?? row.Cells["colCustomer"].Value?.ToString() ?? "";
            txtCustomerPhone.Text = ticket?.CustomerPhone ?? row.Cells["colPhone"].Value?.ToString() ?? "";
            txtCustomerEmail.Text = ticket?.CustomerEmail ?? row.Cells["colEmail"].Value?.ToString() ?? "";
            txtSeatNumber.Text = ticket?.SeatNumber ?? row.Cells["colSeat"].Value?.ToString() ?? "";

            if (ticket != null)
            {
                numPrice.Value = Math.Clamp(ticket.Price, numPrice.Minimum, numPrice.Maximum);
                dtpDeparture.Value = ticket.DepartureTime;
            }
            else
            {
                if (decimal.TryParse(row.Cells["colPrice"].Value?.ToString()?.Replace(",", ""), out decimal price))
                    numPrice.Value = Math.Clamp(price, numPrice.Minimum, numPrice.Maximum);

                if (DateTime.TryParseExact(row.Cells["colDeparture"].Value?.ToString(), "dd/MM/yyyy HH:mm",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime dep))
                    dtpDeparture.Value = dep;
            }

            // Route + Vehicle
            _suppressRouteChange = true;
            try
            {
                int targetRouteIdx = -1;
                if (ticket != null)
                {
                    targetRouteIdx = _routes.FindIndex(r => r.Id == ticket.RouteId);
                }
                else
                {
                    string routeName = row.Cells["colRoute"].Value?.ToString() ?? "";
                    targetRouteIdx = _routes.FindIndex(r => r.RouteName == routeName);
                }

                if (targetRouteIdx >= 0)
                {
                    cboDetailRoute.SelectedIndex = targetRouteIdx;
                    await LoadVehiclesForSelectedRouteAsync();
                    if (ticket != null)
                    {
                        int vIdx = _vehiclesForRoute.FindIndex(v => v.Id == ticket.VehicleId);
                        if (vIdx >= 0 && vIdx < cboDetailVehicle.Items.Count)
                            cboDetailVehicle.SelectedIndex = vIdx;
                    }
                }
                else
                {
                    cboDetailRoute.SelectedIndex = -1;
                    _vehiclesForRoute = [];
                    cboDetailVehicle.Items.Clear();
                    cboDetailVehicle.Items.Add("-- Không tìm thấy tuyến xe --");
                    cboDetailVehicle.SelectedIndex = 0;
                }
            }
            finally
            {
                _suppressRouteChange = false;
            }

            int payIdx = IndexOfCode(DetailPayCodes, ticket?.PaymentStatus);
            if (payIdx >= 0) cboDetailPayStatus.SelectedIndex = payIdx;

            int ticketIdx = IndexOfCode(DetailTicketCodes, ticket?.TicketStatus);
            if (ticketIdx >= 0) cboDetailTicketStatus.SelectedIndex = ticketIdx;
        }

        private void SetDetailMode(bool isEditing)
        {
            _isEditing = isEditing && !_isAdding;
            bool canAdd = UserSession.HasPermission(SystemMenus.Ticket, PermissionAction.Add);
            bool canEdit = UserSession.HasPermission(SystemMenus.Ticket, PermissionAction.Edit);
            bool canDelete = UserSession.HasPermission(SystemMenus.Ticket, PermissionAction.Delete);

            bool fieldsEnabled = isEditing || _isAdding;

            var selected = _loadedTickets.FirstOrDefault(t => t.Id == _selectedTicketId);
            bool isCancelled = string.Equals(selected?.TicketStatus, "Cancelled", StringComparison.OrdinalIgnoreCase);
            bool isCompletedOrBoarded = string.Equals(selected?.TicketStatus, "Completed", StringComparison.OrdinalIgnoreCase)
                || string.Equals(selected?.TicketStatus, "Boarded", StringComparison.OrdinalIgnoreCase);
            bool isPaid = string.Equals(selected?.PaymentStatus, "Paid", StringComparison.OrdinalIgnoreCase);
            bool isPendingPay = string.Equals(selected?.PaymentStatus, "Pending", StringComparison.OrdinalIgnoreCase);

            txtCustomerName.ReadOnly = !fieldsEnabled;
            txtCustomerPhone.ReadOnly = !fieldsEnabled;
            txtCustomerEmail.ReadOnly = !fieldsEnabled;
            // Khi sửa vé chỉ cho phép chỉnh sửa thông tin khách hàng; giữ nguyên tuyến, xe, ghế, giá và giờ khởi hành.
            txtSeatNumber.ReadOnly = !_isAdding;
            numPrice.Enabled = _isAdding;
            dtpDeparture.Enabled = _isAdding;
            cboDetailRoute.Enabled = _isAdding;
            cboDetailVehicle.Enabled = _isAdding;
            cboDetailPayStatus.Enabled = _isAdding;
            cboDetailTicketStatus.Enabled = _isAdding;

            btnAdd.Enabled = !fieldsEnabled && canAdd;
            btnEdit.Enabled = !fieldsEnabled && _selectedTicketId.HasValue && !isCancelled && !isCompletedOrBoarded && canEdit;
            btnSave.Enabled = fieldsEnabled;
            btnCancel.Enabled = fieldsEnabled;
            btnConfirmPay.Enabled = !fieldsEnabled && _selectedTicketId.HasValue && !isCancelled && !isCompletedOrBoarded && isPendingPay && canEdit;
            btnCancelTicket.Enabled = !fieldsEnabled && _selectedTicketId.HasValue && !isCancelled && !isCompletedOrBoarded && canEdit;
            btnPrintTicket.Enabled = !fieldsEnabled && _selectedTicketId.HasValue && !isCancelled;
            btnDelete.Enabled = !fieldsEnabled && _selectedTicketId.HasValue && !isPaid && !isCompletedOrBoarded && canDelete;
            dgvTickets.Enabled = !fieldsEnabled;
            pnlPagination.Enabled = !fieldsEnabled;
        }

        private void StartAdd()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Ticket, PermissionAction.Add)) return;

            _isAdding = true;
            _isEditing = false;
            _selectedTicketId = null;
            dgvTickets.ClearSelection();

            lblDetailTitle.Text = UiTranslator.Translate("BÁN / ĐẶT VÉ MỚI");
            txtTicketCode.Text = "(Tự động sinh)";
            txtCustomerName.Text = "";
            txtCustomerPhone.Text = "";
            txtCustomerEmail.Text = "";
            txtSeatNumber.Text = "";
            numPrice.Value = _routes.FirstOrDefault()?.BasePrice ?? 0;
            var defaultDep = DateTime.Now.AddHours(2);
            dtpDeparture.Value = new DateTime(defaultDep.Year, defaultDep.Month, defaultDep.Day, defaultDep.Hour, 0, 0).AddHours(1);
            if (cboDetailRoute.Items.Count > 0) cboDetailRoute.SelectedIndex = 0;
            cboDetailPayStatus.SelectedIndex = IndexOfCode(DetailPayCodes, "Paid");
            cboDetailTicketStatus.SelectedIndex = IndexOfCode(DetailTicketCodes, "Booked");

            ClearErrors();
            SetDetailMode(isEditing: true);
            txtCustomerName.Focus();
        }

        private int _vehicleLoadVersion = 0;

        private void StartEdit()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Ticket, PermissionAction.Edit)) return;
            if (!_selectedTicketId.HasValue)
            {
                MessageBox.Show("Vui lòng chọn một vé cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selected = _loadedTickets.FirstOrDefault(t => t.Id == _selectedTicketId.Value);
            if (selected != null && (
                string.Equals(selected.TicketStatus, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(selected.TicketStatus, "Boarded", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(selected.TicketStatus, "Completed", StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Vé đã hủy, đã lên xe hoặc đã hoàn thành, không thể chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isAdding = false;
            lblDetailTitle.Text = string.Format(UiTranslator.Translate("CHỈNH SỬA VÉ #{0}"), txtTicketCode.Text);
            ClearErrors();
            SetDetailMode(isEditing: true);
            txtCustomerPhone.Focus();
        }

        private void CancelEdit()
        {
            _isAdding = false;
            _isEditing = false;
            lblDetailTitle.Text = UiTranslator.Translate("CHI TIẾT VÉ XE");
            SetDetailMode(isEditing: false);
            if (dgvTickets.SelectedRows.Count > 0)
            {
                DgvTickets_SelectionChanged(null, EventArgs.Empty);
            }
            else
            {
                ClearDetailPanel();
            }
        }

        private void ClearDetailPanel()
        {
            ClearErrors();
            txtTicketCode.Text = "";
            txtCustomerName.Text = "";
            txtCustomerPhone.Text = "";
            txtCustomerEmail.Text = "";
            txtSeatNumber.Text = "";
            numPrice.Value = 0;
            cboDetailPayStatus.SelectedIndex = 0;
            cboDetailTicketStatus.SelectedIndex = 0;
        }

        private async Task LoadVehiclesForSelectedRouteAsync()
        {
            int loadVersion = ++_vehicleLoadVersion;
            cboDetailVehicle.Items.Clear();

            if (cboDetailRoute.SelectedIndex < 0 || cboDetailRoute.SelectedIndex >= _routes.Count)
            {
                _vehiclesForRoute = [];
                cboDetailVehicle.Items.Add("-- Chọn tuyến xe trước --");
                cboDetailVehicle.SelectedIndex = 0;
                return;
            }

            int routeId = _routes[cboDetailRoute.SelectedIndex].Id;
            var vehicles = await _ticketService.GetVehiclesByRouteAsync(routeId);
            if (IsDisposed || _lifetimeCts.IsCancellationRequested || loadVersion != _vehicleLoadVersion) return;
            _vehiclesForRoute = vehicles;

            cboDetailVehicle.Items.Clear();
            if (_vehiclesForRoute.Count == 0)
            {
                cboDetailVehicle.Items.Add("-- Không có phương tiện --");
            }
            else
            {
                foreach (var v in _vehiclesForRoute)
                    cboDetailVehicle.Items.Add($"{v.LicensePlate} ({v.VehicleType} - {v.TotalSeats} chỗ)");
            }
            if (cboDetailVehicle.Items.Count > 0)
                cboDetailVehicle.SelectedIndex = 0;
        }

        // ==========================================
        // CRUD OPERATIONS
        // ==========================================
        private async Task SaveAsync()
        {
            if (!ValidateInput()) return;

            try
            {
                if (_isAdding)
                {
                    int routeIdx = cboDetailRoute.SelectedIndex;
                    int vehicleIdx = cboDetailVehicle.SelectedIndex;

                    var newTicket = new Ticket
                    {
                        CustomerName = txtCustomerName.Text.Trim(),
                        CustomerPhone = txtCustomerPhone.Text.Trim(),
                        CustomerEmail = string.IsNullOrWhiteSpace(txtCustomerEmail.Text) ? null : txtCustomerEmail.Text.Trim(),
                        SeatNumber = txtSeatNumber.Text.Trim().ToUpperInvariant(),
                        Price = numPrice.Value,
                        DepartureTime = new DateTime(dtpDeparture.Value.Year, dtpDeparture.Value.Month, dtpDeparture.Value.Day, dtpDeparture.Value.Hour, dtpDeparture.Value.Minute, 0),
                        RouteId = _routes[routeIdx].Id,
                        VehicleId = _vehiclesForRoute[vehicleIdx].Id,
                        PaymentStatus = DetailPayCode(cboDetailPayStatus) ?? "Pending",
                        TicketStatus = DetailTicketCode(cboDetailTicketStatus) ?? "Booked",
                        AccountId = UserSession.CurrentUserId > 0 ? UserSession.CurrentUserId : null
                    };

                    if (!AuthorizationGuard.CheckAccess(SystemMenus.Ticket, PermissionAction.Add)) return;
                    var (ok, msg, created) = await _ticketService.CreateTicketAsync(newTicket);
                    if (ok)
                    {
                        ClearErrors();
                        _ = WriteAuditAsync("Thêm", created!.Id.ToString(), $"Thêm vé [{created.TicketCode}] cho [{created.CustomerName}]");
                        MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        _isAdding = false;
                        _isEditing = false;
                        _selectedTicketId = created.Id;
                        lblDetailTitle.Text = UiTranslator.Translate("CHI TIẾT VÉ XE");
                        await RefreshGridAsync();
                        SelectTicketRowById(created.Id);
                    }
                    else
                    {
                        MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else if (_selectedTicketId.HasValue)
                {
                    if (!AuthorizationGuard.CheckAccess(SystemMenus.Ticket, PermissionAction.Edit)) return;
                    var updatedCustomerInfo = new Ticket
                    {
                        Id = _selectedTicketId.Value,
                        CustomerName = txtCustomerName.Text.Trim(),
                        CustomerPhone = txtCustomerPhone.Text.Trim(),
                        CustomerEmail = string.IsNullOrWhiteSpace(txtCustomerEmail.Text) ? null : txtCustomerEmail.Text.Trim()
                    };

                    var (ok, msg) = await _ticketService.UpdateTicketAsync(updatedCustomerInfo);
                    if (ok)
                    {
                        ClearErrors();
                        _ = WriteAuditAsync("Sửa", updatedCustomerInfo.Id.ToString(), $"Cập nhật thông tin khách hàng vé #{updatedCustomerInfo.Id} ({updatedCustomerInfo.CustomerName} - {updatedCustomerInfo.CustomerPhone})");
                        MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        _isEditing = false;
                        lblDetailTitle.Text = UiTranslator.Translate("CHI TIẾT VÉ XE");
                        await RefreshGridAsync();
                        SelectTicketRowById(updatedCustomerInfo.Id);
                    }
                    else
                    {
                        MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                SetDetailMode(isEditing: false);
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                MessageBox.Show($"Lỗi lưu thông tin vé: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectTicketRowById(int ticketId)
        {
            int index = _loadedTickets.FindIndex(t => t.Id == ticketId);
            if (index >= 0)
            {
                int targetPage = index / TicketPageSize + 1;
                if (targetPage != _currentPage)
                {
                    _currentPage = targetPage;
                    RenderPage();
                }
            }

            foreach (DataGridViewRow row in dgvTickets.Rows)
            {
                if (Convert.ToInt32(row.Cells["colId"].Value) == ticketId)
                {
                    row.Selected = true;
                    dgvTickets.CurrentCell = row.Cells["colCode"];
                    break;
                }
            }
        }

        private async Task DeleteAsync()
        {
            if (!_selectedTicketId.HasValue) return;
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Ticket, PermissionAction.Delete)) return;

            var result = MessageBox.Show(
                $"Xóa vé #{_selectedTicketId}? Hành động này không thể hoàn tác.",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            try
            {
                var (ok, msg) = await _ticketService.DeleteTicketAsync(_selectedTicketId.Value);
                if (ok)
                {
                    _ = WriteAuditAsync("Xóa", _selectedTicketId.Value.ToString(), $"Xóa vé #{_selectedTicketId}");
                    MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _selectedTicketId = null;
                    ClearDetailPanel();
                    await RefreshGridAsync();
                }
                else
                {
                    MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                MessageBox.Show($"Lỗi khi xóa vé: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CancelTicketAsync()
        {
            if (!_selectedTicketId.HasValue) return;
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Ticket, PermissionAction.Edit)) return;

            var selected = _loadedTickets.FirstOrDefault(t => t.Id == _selectedTicketId.Value);
            bool isPaid = string.Equals(selected?.PaymentStatus, "Paid", StringComparison.OrdinalIgnoreCase);

            string confirmText = isPaid
                ? $"Vé [{selected?.TicketCode}] ĐÃ THANH TOÁN ({selected?.Price:N0} VNĐ).\n\nBạn có chắc chắn muốn HỦY VÉ ĐÃ THANH TOÁN này và hoàn tiền (Refunded) không?"
                : $"Bạn có chắc muốn hủy vé [{selected?.TicketCode}]? Trạng thái sẽ chuyển sang Cancelled.";

            var result = MessageBox.Show(
                confirmText,
                "Xác nhận hủy vé",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                int ticketId = _selectedTicketId.Value;
                var (ok, msg) = await _ticketService.CancelTicketAsync(ticketId, isStaffCounterCancel: true);
                if (ok)
                {
                    _ = WriteAuditAsync("Hủy vé", ticketId.ToString(), msg);
                    MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await RefreshGridAsync();
                    SelectTicketRowById(ticketId);
                }
                else
                {
                    MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                MessageBox.Show($"Lỗi khi hủy vé: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ConfirmPaymentAsync()
        {
            if (!_selectedTicketId.HasValue) return;
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Ticket, PermissionAction.Edit)) return;

            var selected = _loadedTickets.FirstOrDefault(t => t.Id == _selectedTicketId.Value);
            if (selected == null) return;

            var confirm = MessageBox.Show(
                $"Xác nhận khách hàng đã thanh toán tại quầy cho vé [{selected.TicketCode}]?\nSố tiền: {selected.Price:N0} VNĐ",
                "Xác nhận thu tiền tại quầy",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                int ticketId = selected.Id;
                var (ok, msg) = await _ticketService.ConfirmCounterPaymentAsync(ticketId);
                if (ok)
                {
                    _ = WriteAuditAsync("Thu tiền", ticketId.ToString(), msg);
                    MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await RefreshGridAsync();
                    SelectTicketRowById(ticketId);
                }
                else
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                MessageBox.Show($"Lỗi khi xác nhận thu tiền: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task PrintSelectedTicketAsync()
        {
            if (!_selectedTicketId.HasValue) return;

            try
            {
                var receipts = await _bookingService.GetTicketReceiptsAsync([_selectedTicketId.Value]);
                if (receipts.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy thông tin vé để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var previewForm = new Forms.FrmTicketPrintPreview(receipts);
                previewForm.ShowDialog(this.FindForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi in vé: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ExportAsync()
        {
            btnExport.Enabled = false;
            try
            {
                await DataExportHelper.ExportDataGridViewWithDialogAsync(dgvTickets, "DanhSach_Ve");
            }
            finally
            {
                AuthorizationGuard.ApplyControlSecurity(SystemMenus.Ticket, btnExport: btnExport);
            }
        }

        // ==========================================
        // VALIDATION
        // ==========================================
        private bool ValidateCustomerName()
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                errorProviderMain.SetError(txtCustomerName, UiTranslator.Translate("Vui lòng nhập tên hành khách"));
                return false;
            }

            errorProviderMain.SetError(txtCustomerName, string.Empty);
            return true;
        }

        private bool ValidateCustomerPhone()
        {
            string phone = txtCustomerPhone.Text.Trim();
            if (!Regex.IsMatch(phone, @"^[0-9]{9,11}$"))
            {
                errorProviderMain.SetError(txtCustomerPhone, UiTranslator.Translate("Số điện thoại không hợp lệ"));
                return false;
            }

            errorProviderMain.SetError(txtCustomerPhone, string.Empty);
            return true;
        }

        private bool ValidateCustomerEmail()
        {
            string email = txtCustomerEmail.Text.Trim();
            if (!string.IsNullOrEmpty(email) && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errorProviderMain.SetError(txtCustomerEmail, UiTranslator.Translate("Địa chỉ email không đúng định dạng"));
                return false;
            }

            errorProviderMain.SetError(txtCustomerEmail, string.Empty);
            return true;
        }

        private bool ValidateSeatNumber()
        {
            string seat = txtSeatNumber.Text.Trim();
            if (string.IsNullOrWhiteSpace(seat))
            {
                errorProviderMain.SetError(txtSeatNumber, UiTranslator.Translate("Vui lòng nhập số ghế"));
                return false;
            }

            if (seat.Length > 10)
            {
                errorProviderMain.SetError(txtSeatNumber, UiTranslator.Translate("Số ghế tối đa 10 ký tự"));
                return false;
            }

            errorProviderMain.SetError(txtSeatNumber, string.Empty);
            return true;
        }

        private bool ValidatePrice()
        {
            if (numPrice.Value <= 0)
            {
                errorProviderMain.SetError(numPrice, UiTranslator.Translate("Giá vé phải lớn hơn 0"));
                return false;
            }

            errorProviderMain.SetError(numPrice, string.Empty);
            return true;
        }

        private bool ValidateDepartureTime()
        {
            if (dtpDeparture.Value <= DateTime.Now)
            {
                errorProviderMain.SetError(dtpDeparture, UiTranslator.Translate("Thời gian khởi hành không được ở trong quá khứ"));
                return false;
            }

            errorProviderMain.SetError(dtpDeparture, string.Empty);
            return true;
        }

        private bool ValidateRoute()
        {
            int routeIdx = cboDetailRoute.SelectedIndex;
            if (routeIdx < 0 || routeIdx >= _routes.Count)
            {
                errorProviderMain.SetError(cboDetailRoute, UiTranslator.Translate("Vui lòng chọn tuyến xe"));
                return false;
            }

            errorProviderMain.SetError(cboDetailRoute, string.Empty);
            return true;
        }

        private bool ValidateVehicle()
        {
            int vehicleIdx = cboDetailVehicle.SelectedIndex;
            if (vehicleIdx < 0 || vehicleIdx >= _vehiclesForRoute.Count)
            {
                errorProviderMain.SetError(cboDetailVehicle, UiTranslator.Translate("Vui lòng chọn phương tiện"));
                return false;
            }

            errorProviderMain.SetError(cboDetailVehicle, string.Empty);
            return true;
        }

        private void ClearErrors()
        {
            errorProviderMain.Clear();
        }

        private bool ValidateInput()
        {
            bool isNameValid = ValidateCustomerName();
            bool isPhoneValid = ValidateCustomerPhone();
            bool isEmailValid = ValidateCustomerEmail();

            if (!_isAdding)
            {
                Control? invalidCustomerField =
                    !isNameValid ? txtCustomerName :
                    !isPhoneValid ? txtCustomerPhone :
                    !isEmailValid ? txtCustomerEmail :
                    null;

                invalidCustomerField?.Focus();
                return invalidCustomerField == null;
            }

            bool isSeatValid = ValidateSeatNumber();
            bool isRouteValid = ValidateRoute();
            bool isVehicleValid = ValidateVehicle();
            bool isPriceValid = ValidatePrice();
            bool isDepartureValid = ValidateDepartureTime();

            Control? firstInvalid =
                !isNameValid ? txtCustomerName :
                !isPhoneValid ? txtCustomerPhone :
                !isEmailValid ? txtCustomerEmail :
                !isSeatValid ? txtSeatNumber :
                !isRouteValid ? cboDetailRoute :
                !isVehicleValid ? cboDetailVehicle :
                !isPriceValid ? numPrice :
                !isDepartureValid ? dtpDeparture :
                null;

            if (firstInvalid != null)
            {
                firstInvalid.Focus();
                return false;
            }

            return true;
        }

        // ==========================================
        // AUDIT
        // ==========================================
        private async Task WriteAuditAsync(string action, string recordId, string details)
        {
            await _auditLogService.LogActionAsync(
                action, "Ticket", recordId,
                $"{details} | Người thực hiện: {UserSession.CurrentUsername} | {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
        }
    }
}
