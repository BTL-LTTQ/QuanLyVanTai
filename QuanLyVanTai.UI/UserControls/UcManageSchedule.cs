using System.ComponentModel;
using Core.Configs;
using Core.Helpers;
using Core.Security;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Exceptions;
using QuanLyVanTai.BLL.Services;
using UserSession = Core.Security.UserSession;

namespace QuanLyVanTai.UI.UserControls
{
    /// <summary>
    /// Màn hình Điều độ lịch trình &amp; Phân công tài xế.
    /// Toàn bộ nghiệp vụ (kiểm tra chồng lấn xe/tài xế, GPLX, state machine trạng thái)
    /// được xử lý ở <see cref="ScheduleService"/>; view chỉ hiển thị và thu thập dữ liệu.
    /// </summary>
    public partial class UcManageSchedule : UserControl
    {
        private readonly ScheduleService _scheduleService = new();
        private readonly RouteManagementService _routeService = new();
        private readonly VehicleManagementService _vehicleService = new();

        // ── State ─────────────────────────────────────────────────────────────
        private bool _isAddingNew = false;
        private bool _suppressComboEvents = false;
        private int? _selectedScheduleId = null;
        private string _originalStatus = "Scheduled";
        private string? _selectedRecurrenceGroupId = null;
        private DateTime _selectedDepartureTime = DateTime.Now;

        private List<RouteListDto> _allRoutes = [];
        private List<VehicleListDto> _routeVehicles = [];
        private List<DriverLookupDto> _allDrivers = [];

        private const int SchedulePageSize = 20;
        private int _currentPage = 1;
        private int _totalPages = 1;
        private int _totalRecords = 0;
        private List<ScheduleListDto> _pageSchedules = [];
        private int _reloadVersion = 0;
        private int _searchVersion = 0;

        private sealed class LookupItem
        {
            public int Id { get; set; }
            public string Display { get; set; } = string.Empty;
        }

        private sealed class StatusItem
        {
            public string? Value { get; set; }
            public string Display { get; set; } = string.Empty;
            public override string ToString() => UiTranslator.Translate(Display);
        }

        // Map mã trạng thái (lưu DB) → nhãn tiếng Việt hiển thị.
        private static readonly Dictionary<string, string> StatusLabels = new()
        {
            ["Scheduled"]  = "Đã lên lịch",
            ["InProgress"] = "Đang chạy",
            ["Completed"]  = "Hoàn thành",
            ["Cancelled"]  = "Đã hủy",
            ["Delayed"]    = "Bị trễ"
        };

        private int _selectedRouteIdOriginal;
        private int _selectedVehicleIdOriginal;
        private int _selectedPrimaryDriverIdOriginal;
        private int _selectedSecondaryDriverIdOriginal;
        private string? _selectedNotesOriginal;

        public UcManageSchedule()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode)
                return;
            SetupRuntimeUI();
            SetupEvents();
            ApplySecurity();
            CultureHelper.CultureChanged += OnCultureChanged;
            this.Disposed += (_, _) => CultureHelper.CultureChanged -= OnCultureChanged;
            _ = LoadInitialDataAsync();
        }

        private void OnCultureChanged()
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                Invoke(new Action(OnCultureChanged));
                return;
            }
            dgvSchedules.Invalidate();
            UpdatePageInfo();
            // Refresh combo box display strings without triggering reload
            _suppressComboEvents = true;
            try
            {
                int locIdx = cboLocTrangThai.SelectedIndex;
                var locItems = cboLocTrangThai.Items.Cast<object>().ToList();
                cboLocTrangThai.Items.Clear();
                cboLocTrangThai.Items.AddRange(locItems.ToArray());
                cboLocTrangThai.SelectedIndex = locIdx;

                int stIdx = cboTrangThaiChuyen.SelectedIndex;
                var stItems = cboTrangThaiChuyen.Items.Cast<object>().ToList();
                cboTrangThaiChuyen.Items.Clear();
                cboTrangThaiChuyen.Items.AddRange(stItems.ToArray());
                cboTrangThaiChuyen.SelectedIndex = stIdx;
            }
            finally
            {
                _suppressComboEvents = false;
            }
        }

        private void DgvSchedules_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value is not string value) return;
            if (dgvSchedules.Columns[e.ColumnIndex].Name == "colTrangThai")
            {
                string translated = UiTranslator.Translate(value);
                if (translated != value)
                {
                    e.Value = translated;
                    e.FormattingApplied = true;
                }
            }
        }

        // ── Khởi tạo UI ───────────────────────────────────────────────────────

        private void SetupRuntimeUI()
        {
            this.Font = ThemeConfig.MainFont;
            this.BackColor = Color.FromArgb(248, 250, 252);

            ThemeConfig.StyleActionBar(pnlActions);
            ThemeConfig.StyleButton(btnAdd, ButtonRole.Success, IconChar.PlusCircle);
            ThemeConfig.StyleButton(btnEdit, ButtonRole.Warning, IconChar.PenToSquare);
            ThemeConfig.StyleButton(btnDelete, ButtonRole.Danger, IconChar.CalendarXmark);
            ThemeConfig.StyleButton(btnSave, ButtonRole.Primary, IconChar.FloppyDisk);
            ThemeConfig.StyleButton(btnCancel, ButtonRole.Secondary, IconChar.Times);
            ThemeConfig.StyleButton(btnRefresh, ButtonRole.Secondary, IconChar.RotateRight);
            ThemeConfig.StyleButton(btnPrevPage, ButtonRole.Outline, IconChar.ChevronLeft);
            ThemeConfig.StyleButton(btnNextPage, ButtonRole.Outline, IconChar.ChevronRight);

            ThemeConfig.StyleDataGridView(dgvSchedules);
            dgvSchedules.CellFormatting += DgvSchedules_CellFormatting;
            DataGridViewHighlightHelper.AttachSearchHighlighter(dgvSchedules, () => txtSearch.Text);

            // Bộ lọc thời gian mặc định: 7 ngày trước → 30 ngày tới
            dtpTuNgay.Value = DateTime.Today.AddDays(-7);
            dtpDenNgay.Value = DateTime.Today.AddDays(30);

            // Bộ lọc trạng thái
            cboLocTrangThai.Items.Clear();
            cboLocTrangThai.Items.Add(new StatusItem { Value = null, Display = "Tất cả trạng thái" });
            foreach (var pair in StatusLabels)
                cboLocTrangThai.Items.Add(new StatusItem { Value = pair.Key, Display = pair.Value });
            cboLocTrangThai.SelectedIndex = 0;

            // Trạng thái chuyến trong panel chi tiết
            cboTrangThaiChuyen.Items.Clear();
            foreach (var pair in StatusLabels)
                cboTrangThaiChuyen.Items.Add(new StatusItem { Value = pair.Key, Display = pair.Value });

            SetFormEditable(false);
        }

        private void SetupEvents()
        {
            dgvSchedules.SelectionChanged += dgvSchedules_SelectionChanged;
            btnPrevPage.Click += async (s, e) => await ChangePageAsync(_currentPage - 1);
            btnNextPage.Click += async (s, e) => await ChangePageAsync(_currentPage + 1);

            btnAdd.Click += (s, e) => StartAddNew();
            btnEdit.Click += (s, e) => StartEdit();
            btnSave.Click += async (s, e) => await SaveScheduleAsync();
            btnCancel.Click += (s, e) => CancelEdit();
            btnDelete.Click += async (s, e) => await CancelSelectedScheduleAsync();
            btnRefresh.Click += async (s, e) => await ReloadSchedulesAsync();

            // Lọc / tìm kiếm (phân trang phía DB — gõ từ khóa chờ 250ms rồi tải lại trang 1)
            txtSearch.TextChanged += (s, e) => OnSearchChanged();
            cboLocTrangThai.SelectedIndexChanged += async (s, e) =>
            {
                if (!_suppressComboEvents)
                {
                    _currentPage = 1;
                    await ReloadSchedulesAsync();
                }
            };
            dtpTuNgay.ValueChanged += async (s, e) =>
            {
                _currentPage = 1;
                await ReloadSchedulesAsync();
            };
            dtpDenNgay.ValueChanged += async (s, e) =>
            {
                _currentPage = 1;
                await ReloadSchedulesAsync();
            };

            // Khi đổi tuyến → nạp lại danh sách xe thuộc tuyến đó và tính lại giờ đến
            cboTuyen.SelectedIndexChanged += async (s, e) => await OnRouteChangedAsync();
            cboXe.SelectedIndexChanged += (s, e) =>
            {
                if (!_suppressComboEvents)
                    errorProviderMain.SetError(cboXe, string.Empty);
            };
            cboTaiXeChinh.SelectedIndexChanged += (s, e) => OnPrimaryDriverChanged();
            cboTaiXePhu.SelectedIndexChanged += (s, e) =>
            {
                if (!_suppressComboEvents)
                    ValidateSecondaryDriver();
            };

            // Tính lại giờ dự kiến đến khi đổi giờ khởi hành & xóa/cập nhật lỗi khi sửa giờ
            dtpKhoiHanh.ValueChanged += (s, e) =>
            {
                if (_suppressComboEvents)
                    return;
                RecalculateArrival();
                ValidateArrivalTime();
            };
            dtpDuKienDen.ValueChanged += (s, e) =>
            {
                if (!_suppressComboEvents)
                    ValidateArrivalTime();
            };

            // Validation qua ErrorProvider
            cboTuyen.Validating += cboTuyen_Validating;
            cboXe.Validating += cboXe_Validating;
            cboTaiXeChinh.Validating += cboTaiXeChinh_Validating;
            cboTaiXePhu.Validating += cboTaiXePhu_Validating;
            dtpKhoiHanh.Validating += dtpKhoiHanh_Validating;
            dtpDuKienDen.Validating += dtpDuKienDen_Validating;

            chkLapHangNgay.CheckedChanged += (s, e) =>
            {
                numSoNgayLap.Enabled = _isAddingNew && chkLapHangNgay.Checked;
            };
        }

        private void ApplySecurity()
        {
            AuthorizationGuard.ApplyControlSecurity(SystemMenus.Schedule, btnAdd, btnEdit, btnDelete);
        }

        // ── Nạp dữ liệu ───────────────────────────────────────────────────────

        private async Task LoadInitialDataAsync()
        {
            try
            {
                BeginBusy(true, "Đang tải dữ liệu...");

                _allRoutes = (await _routeService.GetRouteListAsync())
                    .Where(r => r.Status == "Active")
                    .ToList();

                _allDrivers = await _scheduleService.GetActiveDriversAsync();

                BindRouteComboBox();
                BindDriverComboBoxes();

                await ReloadSchedulesAsync();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show($"Lỗi truy cập database: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu lịch trình: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                BeginBusy(false);
            }
        }

        private void BindRouteComboBox()
        {
            _suppressComboEvents = true;
            try
            {
                var items = new List<LookupItem> { new() { Id = 0, Display = "-- Chọn tuyến xe --" } };
                items.AddRange(_allRoutes.Select(r => new LookupItem
                {
                    Id = r.Id,
                    Display = $"{r.RouteCode} - {r.RouteName}"
                }));

                cboTuyen.DisplayMember = nameof(LookupItem.Display);
                cboTuyen.ValueMember = nameof(LookupItem.Id);
                cboTuyen.DataSource = items;
            }
            finally
            {
                _suppressComboEvents = false;
            }
        }

        private void BindDriverComboBoxes()
        {
            _suppressComboEvents = true;
            try
            {
                var primary = new List<LookupItem> { new() { Id = 0, Display = "-- Chọn tài xế chính --" } };
                primary.AddRange(_allDrivers.Select(d => new LookupItem { Id = d.Id, Display = d.Display }));

                cboTaiXeChinh.DisplayMember = nameof(LookupItem.Display);
                cboTaiXeChinh.ValueMember = nameof(LookupItem.Id);
                cboTaiXeChinh.DataSource = primary;

                var secondary = new List<LookupItem> { new() { Id = 0, Display = "-- Không phân công --" } };
                secondary.AddRange(_allDrivers.Select(d => new LookupItem { Id = d.Id, Display = d.Display }));

                cboTaiXePhu.DisplayMember = nameof(LookupItem.Display);
                cboTaiXePhu.ValueMember = nameof(LookupItem.Id);
                cboTaiXePhu.DataSource = secondary;
            }
            finally
            {
                _suppressComboEvents = false;
            }
        }

        /// <summary>Nạp danh sách xe thuộc tuyến đang chọn vào cboXe (loại xe đang bảo dưỡng).</summary>
        private async Task OnRouteChangedAsync()
        {
            if (_suppressComboEvents)
                return;

            errorProviderMain.SetError(cboTuyen, string.Empty);
            errorProviderMain.SetError(cboXe, string.Empty);

            int keepVehicleId = GetSelectedId(cboXe);
            await LoadVehiclesForRouteAsync(GetSelectedId(cboTuyen), keepVehicleId > 0 ? keepVehicleId : null);
            RecalculateArrival();
            ValidateArrivalTime();
        }

        private void OnPrimaryDriverChanged()
        {
            if (_suppressComboEvents)
                return;

            errorProviderMain.SetError(cboTaiXeChinh, string.Empty);
            ValidateSecondaryDriver();
        }

        /// <summary>Nạp cboXe theo tuyến. keepVehicleId dùng để giữ lại lựa chọn khi chỉ đổi bộ lọc.</summary>
        private async Task LoadVehiclesForRouteAsync(int routeId, int? keepVehicleId)
        {
            try
            {
                if (routeId <= 0)
                    _routeVehicles = [];
                else
                    _routeVehicles = (await _vehicleService.GetVehiclesByRouteAsync(routeId))
                        .Where(v => v.Status != "Maintenance")
                        .ToList();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show($"Lỗi tải danh sách xe của tuyến: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _routeVehicles = [];
            }

            _suppressComboEvents = true;
            try
            {
                var items = new List<LookupItem> { new() { Id = 0, Display = "-- Chọn phương tiện --" } };
                items.AddRange(_routeVehicles.Select(v => new LookupItem
                {
                    Id = v.Id,
                    Display = $"{v.LicensePlate} ({v.VehicleType} - {v.TotalSeats} chỗ)"
                }));

                cboXe.DataSource = items;
                cboXe.DisplayMember = nameof(LookupItem.Display);
                cboXe.ValueMember = nameof(LookupItem.Id);

                if (keepVehicleId.HasValue && _routeVehicles.Any(v => v.Id == keepVehicleId.Value))
                    SelectComboById(cboXe, keepVehicleId.Value);
            }
            finally
            {
                _suppressComboEvents = false;
            }
        }

        /// <summary>Tự tính giờ đến dự kiến = giờ khởi hành + EstimatedHours của tuyến (tối thiểu 30 phút).</summary>
        private void RecalculateArrival()
        {
            if (_suppressComboEvents)
                return;

            int routeId = GetSelectedId(cboTuyen);
            var route = _allRoutes.FirstOrDefault(r => r.Id == routeId);
            if (route == null)
                return;

            double hours = Math.Max(0.5, (double)route.EstimatedHours);
            dtpDuKienDen.Value = dtpKhoiHanh.Value.AddHours(hours);
        }

        private async Task ReloadSchedulesAsync(bool keepSelection = true)
        {
            int version = ++_reloadVersion;
            int? keepId = keepSelection ? _selectedScheduleId : null;
            try
            {
                BeginBusy(true, "Đang tải lịch trình...");

                DateTime from = dtpTuNgay.Value.Date;
                DateTime to = dtpDenNgay.Value.Date.AddDays(1);
                string? status = (cboLocTrangThai.SelectedItem as StatusItem)?.Value;
                string? keyword = txtSearch.Text.Trim();

                var result = await _scheduleService.GetSchedulesPagedAsync(
                    from, to, status, keyword, _currentPage, SchedulePageSize, keepId: keepId);
                if (version != _reloadVersion || IsDisposed || Disposing)
                    return;

                _pageSchedules = result.Items;
                _totalRecords = result.TotalCount;
                _totalPages = result.TotalPages;
                _currentPage = result.Page;
                UpdateStats(result.Stats);
                RenderSchedulesPage();

                if (keepId.HasValue && _pageSchedules.Any(s => s.Id == keepId.Value))
                    SelectRowById(keepId.Value);
            }
            catch (DataAccessException ex)
            {
                if (version == _reloadVersion)
                    MessageBox.Show($"Lỗi truy cập database: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                if (version == _reloadVersion)
                    MessageBox.Show($"Lỗi tải lịch trình: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (version == _reloadVersion)
                {
                    UpdatePageInfo();
                    BeginBusy(false);
                }
            }
        }

        // ── Hiển thị ──────────────────────────────────────────────────────────

        private async void OnSearchChanged()
        {
            _currentPage = 1;
            int version = ++_searchVersion;
            try { await Task.Delay(250); } catch { }
            if (IsDisposed || Disposing || version != _searchVersion)
                return;
            await ReloadSchedulesAsync(keepSelection: false);
        }

        private async Task ChangePageAsync(int page)
        {
            if (!dgvSchedules.Enabled) return;
            int target = Math.Clamp(page, 1, _totalPages);
            if (target == _currentPage) return;
            _currentPage = target;
            await ReloadSchedulesAsync(keepSelection: false);
            SetFormEditable(false);
        }

        private void RenderSchedulesPage()
        {
            dgvSchedules.Rows.Clear();
            foreach (var s in _pageSchedules)
            {
                int rowIndex = dgvSchedules.Rows.Add(
                    s.Id,
                    s.ScheduleCode,
                    $"{s.RouteCode} - {s.RouteName}",
                    s.LicensePlate,
                    s.DepartureTime.ToString("dd/MM/yyyy HH:mm"),
                    s.EstimatedArrivalTime.ToString("dd/MM/yyyy HH:mm"),
                    string.IsNullOrWhiteSpace(s.PrimaryDriverName) ? "(chưa phân công)" : s.PrimaryDriverName,
                    StatusLabels.TryGetValue(s.Status, out var label) ? label : s.Status,
                    s.RecurrenceDisplay,
                    s.Notes ?? string.Empty);

                dgvSchedules.Rows[rowIndex].Tag = s.Status;
            }

            UpdatePageInfo();
        }

        private void UpdatePageInfo()
        {
            lblPageInfo.Text = _totalRecords == 0
                ? UiTranslator.Translate("Trang 1/1 • 0 bản ghi")
                : string.Format(UiTranslator.Translate("Trang {0}/{1} • {2} bản ghi"), _currentPage, _totalPages, _totalRecords);
            btnPrevPage.Enabled = _currentPage > 1;
            btnNextPage.Enabled = _currentPage < _totalPages;
        }

        private void UpdateStats(ScheduleStatsDto stats)
        {
            lblCard1Val.Text = stats.Total.ToString();
            lblCard2Val.Text = stats.Active.ToString();
            lblCard3Val.Text = stats.Completed.ToString();
            lblCard4Val.Text = stats.CancelledOrDelayed.ToString();
        }

        // ── Chọn dòng → hiển thị chi tiết ─────────────────────────────────────

        private async void dgvSchedules_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isAddingNew || dgvSchedules.SelectedRows.Count == 0)
                return;

            ClearErrors();

            var row = dgvSchedules.SelectedRows[0];
            int scheduleId = Convert.ToInt32(row.Cells["colId"].Value);
            _selectedScheduleId = scheduleId;

            try
            {
                var detail = await _scheduleService.GetScheduleDetailAsync(scheduleId);
                await DisplayScheduleDetailAsync(detail);
            }
            catch (EntityNotFoundException)
            {
                // Dòng còn trên lưới nhưng đã bị xóa khỏi DB — bỏ qua.
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải chi tiết chuyến xe: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task DisplayScheduleDetailAsync(ScheduleDetailDto detail)
        {
            // Nạp xe của tuyến trước khi chọn đúng xe của chuyến
            await LoadVehiclesForRouteAsync(detail.RouteId, detail.VehicleId);

            _suppressComboEvents = true;
            try
            {
                txtMaChuyen.Text = detail.ScheduleCode;
                _originalStatus = detail.Status;
                _selectedRecurrenceGroupId = detail.RecurrenceGroupId;
                _selectedDepartureTime = detail.DepartureTime;
                _selectedRouteIdOriginal = detail.RouteId;
                _selectedVehicleIdOriginal = detail.VehicleId;
                _selectedNotesOriginal = detail.Notes;

                SelectComboById(cboTuyen, detail.RouteId);
                SelectComboById(cboXe, detail.VehicleId);

                dtpKhoiHanh.Value = detail.DepartureTime;
                dtpDuKienDen.Value = detail.EstimatedArrivalTime;

                var primary = detail.Assignments
                    .FirstOrDefault(a => a.Role == "Primary" && a.AssignmentStatus != "Cancelled");
                var secondary = detail.Assignments
                    .FirstOrDefault(a => a.Role == "Secondary" && a.AssignmentStatus != "Cancelled");

                _selectedPrimaryDriverIdOriginal = primary?.DriverId ?? 0;
                _selectedSecondaryDriverIdOriginal = secondary?.DriverId ?? 0;
                SelectComboById(cboTaiXeChinh, primary?.DriverId ?? 0);
                SelectComboById(cboTaiXePhu, secondary?.DriverId ?? 0);

                SelectStatusCombo(cboTrangThaiChuyen, detail.Status);
                txtGhiChu.Text = detail.Notes ?? string.Empty;

                bool hasGroup = !string.IsNullOrWhiteSpace(detail.RecurrenceGroupId);
                chkLapHangNgay.Checked = hasGroup;
                numSoNgayLap.Value = Math.Clamp(detail.RecurrenceDays ?? 1, 1, ScheduleService.MaxRecurrenceDays);
                lblChuoiLap.Text = hasGroup
                    ? $"Chuỗi lặp: {detail.RecurrenceGroupId} ({detail.RecurrenceDays ?? 1} ngày)"
                    : "Chuỗi lặp: Chuyến đơn lẻ";
                chkDongBoChuoi.Visible = hasGroup;
                chkDongBoChuoi.Checked = hasGroup;
            }
            finally
            {
                _suppressComboEvents = false;
            }

            ClearErrors();
            SetFormEditable(false);
        }

        // ── Trạng thái form ───────────────────────────────────────────────────

        private void SetFormEditable(bool editable)
        {
            cboTuyen.Enabled = editable;
            cboXe.Enabled = editable;
            dtpKhoiHanh.Enabled = editable;
            dtpDuKienDen.Enabled = editable;
            cboTaiXeChinh.Enabled = editable;
            cboTaiXePhu.Enabled = editable;
            cboTrangThaiChuyen.Enabled = editable && !_isAddingNew;
            chkLapHangNgay.Enabled = editable && _isAddingNew;
            numSoNgayLap.Enabled = editable && _isAddingNew && chkLapHangNgay.Checked;
            chkDongBoChuoi.Enabled = editable && !_isAddingNew && !string.IsNullOrWhiteSpace(_selectedRecurrenceGroupId);
            txtGhiChu.ReadOnly = !editable;

            bool hasSelection = dgvSchedules.SelectedRows.Count > 0;
            string rowStatus = hasSelection ? dgvSchedules.SelectedRows[0].Tag?.ToString() ?? string.Empty : string.Empty;
            bool isTerminal = rowStatus is "Completed" or "Cancelled";

            btnAdd.Enabled = !editable && UserSession.HasPermission(SystemMenus.Schedule, PermissionAction.Add);
            btnEdit.Enabled = !editable && hasSelection && !isTerminal &&
                              UserSession.HasPermission(SystemMenus.Schedule, PermissionAction.Edit);
            btnDelete.Enabled = !editable && hasSelection && !isTerminal &&
                                UserSession.HasPermission(SystemMenus.Schedule, PermissionAction.Delete);
            btnRefresh.Enabled = !editable;

            btnSave.Enabled = editable;
            btnCancel.Enabled = editable;

            dgvSchedules.Enabled = !editable;
            pnlPagination.Enabled = !editable;
        }

        private void StartAddNew()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Schedule, PermissionAction.Add))
                return;

            _isAddingNew = true;
            _selectedScheduleId = null;
            _selectedRecurrenceGroupId = null;

            _suppressComboEvents = true;
            try
            {
                cboTuyen.SelectedIndex = 0;
                cboXe.DataSource = new List<LookupItem> { new() { Id = 0, Display = "-- Chọn phương tiện --" } };
                cboTaiXeChinh.SelectedIndex = 0;
                cboTaiXePhu.SelectedIndex = 0;
                SelectStatusCombo(cboTrangThaiChuyen, "Scheduled");

                dtpKhoiHanh.Value = DateTime.Now.AddHours(2);
                dtpDuKienDen.Value = DateTime.Now.AddHours(3);
                txtMaChuyen.Text = "(Tự sinh khi lưu)";
                chkLapHangNgay.Checked = true;
                numSoNgayLap.Value = 7;
                lblChuoiLap.Text = "Chuỗi lặp: Tạo đồng bộ hàng ngày (tối đa 15 ngày)";
                chkDongBoChuoi.Visible = false;
                chkDongBoChuoi.Checked = false;
                txtGhiChu.Clear();
            }
            finally
            {
                _suppressComboEvents = false;
            }

            _routeVehicles = [];
            ClearErrors();
            SetFormEditable(true);
            cboTuyen.Focus();
        }

        private void StartEdit()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Schedule, PermissionAction.Edit))
                return;

            if (_selectedScheduleId == null)
            {
                MessageBox.Show("Vui lòng chọn một chuyến xe cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _isAddingNew = false;
            ClearErrors();
            SetFormEditable(true);
            cboTuyen.Focus();
        }

        private void CancelEdit()
        {
            _isAddingNew = false;
            ClearErrors();
            SetFormEditable(false);
            dgvSchedules_SelectionChanged(null, EventArgs.Empty);
        }

        // ── Validation ────────────────────────────────────────────────────────

        private void cboTuyen_Validating(object? sender, CancelEventArgs e) => ValidateRoute();

        private void cboXe_Validating(object? sender, CancelEventArgs e) => ValidateVehicle();

        private void cboTaiXeChinh_Validating(object? sender, CancelEventArgs e) => ValidatePrimaryDriver();

        private void cboTaiXePhu_Validating(object? sender, CancelEventArgs e) => ValidateSecondaryDriver();

        private void dtpKhoiHanh_Validating(object? sender, CancelEventArgs e)
        {
            ValidateDepartureTime();
            ValidateArrivalTime();
        }

        private void dtpDuKienDen_Validating(object? sender, CancelEventArgs e) => ValidateArrivalTime();

        private bool ValidateDepartureTime()
        {
            if (_isAddingNew && dtpKhoiHanh.Value <= DateTime.Now)
            {
                errorProviderMain.SetError(dtpKhoiHanh, "Thời gian khởi hành phải là thời điểm trong tương lai");
                return false;
            }

            errorProviderMain.SetError(dtpKhoiHanh, string.Empty);
            return true;
        }

        private bool ValidateRoute()
        {
            if (GetSelectedId(cboTuyen) <= 0)
            {
                errorProviderMain.SetError(cboTuyen, "Vui lòng chọn tuyến xe");
                return false;
            }

            errorProviderMain.SetError(cboTuyen, string.Empty);
            return true;
        }

        private bool ValidateVehicle()
        {
            if (GetSelectedId(cboXe) <= 0)
            {
                errorProviderMain.SetError(cboXe, "Vui lòng chọn phương tiện");
                return false;
            }

            errorProviderMain.SetError(cboXe, string.Empty);
            return true;
        }

        private bool ValidatePrimaryDriver()
        {
            if (GetSelectedId(cboTaiXeChinh) <= 0)
            {
                errorProviderMain.SetError(cboTaiXeChinh, "Vui lòng chọn tài xế chính");
                return false;
            }

            errorProviderMain.SetError(cboTaiXeChinh, string.Empty);
            return true;
        }

        private bool ValidateSecondaryDriver()
        {
            int primaryId = GetSelectedId(cboTaiXeChinh);
            int secondaryId = GetSelectedId(cboTaiXePhu);

            if (secondaryId > 0 && secondaryId == primaryId)
            {
                errorProviderMain.SetError(cboTaiXePhu, "Tài xế phụ không được trùng với tài xế chính");
                return false;
            }

            errorProviderMain.SetError(cboTaiXePhu, string.Empty);
            return true;
        }

        private bool ValidateArrivalTime()
        {
            if (dtpDuKienDen.Value <= dtpKhoiHanh.Value)
            {
                errorProviderMain.SetError(dtpDuKienDen, "Giờ đến phải sau giờ khởi hành");
                return false;
            }

            errorProviderMain.SetError(dtpDuKienDen, string.Empty);
            return true;
        }

        private bool ValidateFormInputs()
        {
            bool isRouteValid = ValidateRoute();
            bool isVehicleValid = ValidateVehicle();
            bool isDepartureValid = ValidateDepartureTime();
            bool isArrivalValid = ValidateArrivalTime();
            bool isPrimaryValid = ValidatePrimaryDriver();
            bool isSecondaryValid = ValidateSecondaryDriver();

            Control? firstInvalid =
                !isRouteValid ? cboTuyen :
                !isVehicleValid ? cboXe :
                !isDepartureValid ? dtpKhoiHanh :
                !isArrivalValid ? dtpDuKienDen :
                !isPrimaryValid ? cboTaiXeChinh :
                !isSecondaryValid ? cboTaiXePhu :
                null;

            if (firstInvalid != null)
            {
                firstInvalid.Focus();
                return false;
            }

            return true;
        }

        private void ClearErrors()
        {
            errorProviderMain.Clear();
        }

        // ── Lưu ───────────────────────────────────────────────────────────────

        private async Task SaveScheduleAsync()
        {
            if (!ValidateFormInputs())
                return;

            int routeId = GetSelectedId(cboTuyen);
            int vehicleId = GetSelectedId(cboXe);
            int primaryDriverId = GetSelectedId(cboTaiXeChinh);
            int secondaryDriverId = GetSelectedId(cboTaiXePhu);

            var dto = new CreateScheduleDto
            {
                RouteId = routeId,
                VehicleId = vehicleId,
                // DateTimePicker trả giờ local → lưu trực tiếp theo chuẩn giờ địa phương
                DepartureTime = dtpKhoiHanh.Value,
                EstimatedArrivalTime = dtpDuKienDen.Value,
                Notes = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? null : txtGhiChu.Text.Trim(),
                RepeatDaily = _isAddingNew && chkLapHangNgay.Checked,
                RepeatDays = _isAddingNew && chkLapHangNgay.Checked ? (int)numSoNgayLap.Value : 1,
                Drivers =
                [
                    new AssignDriverDto { DriverId = primaryDriverId, Role = "Primary" }
                ]
            };

            if (secondaryDriverId > 0)
                dto.Drivers.Add(new AssignDriverDto { DriverId = secondaryDriverId, Role = "Secondary" });

            try
            {
                BeginBusy(true, "Đang lưu chuyến xe...");

                if (_isAddingNew)
                {
                    var batch = await _scheduleService.CreateRecurringScheduleAsync(dto);
                    _selectedScheduleId = batch.CreatedSchedules.FirstOrDefault()?.Id;
                    string successMsg = batch.TotalCreated > 1
                        ? $"Đã lập lịch & phân công đồng bộ {batch.TotalCreated} chuyến xe hàng ngày!\n" +
                          $"• Nhóm lặp: {batch.RecurrenceGroupId}\n" +
                          $"• Từ {dto.DepartureTime:dd/MM/yyyy} đến {dto.DepartureTime.AddDays(batch.TotalCreated - 1):dd/MM/yyyy} ({dto.DepartureTime:HH:mm})"
                        : $"Thêm chuyến xe [{batch.CreatedSchedules[0].ScheduleCode}] thành công!";
                    MessageBox.Show(successMsg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (_selectedScheduleId.HasValue)
                {
                    string newStatus = (cboTrangThaiChuyen.SelectedItem as StatusItem)?.Value ?? _originalStatus;
                    bool statusChanged = newStatus != _originalStatus;
                    bool onlyStatusChanged = statusChanged
                        && routeId == _selectedRouteIdOriginal
                        && vehicleId == _selectedVehicleIdOriginal
                        && primaryDriverId == _selectedPrimaryDriverIdOriginal
                        && secondaryDriverId == _selectedSecondaryDriverIdOriginal
                        && Math.Abs((dto.DepartureTime - _selectedDepartureTime).TotalMinutes) < 1
                        && dto.Notes == _selectedNotesOriginal;

                    int updatedCount = 1;
                    if (!onlyStatusChanged)
                    {
                        bool syncSeries = chkDongBoChuoi.Visible && chkDongBoChuoi.Checked &&
                                          !string.IsNullOrWhiteSpace(_selectedRecurrenceGroupId);
                        updatedCount = await _scheduleService.UpdateScheduleSeriesAsync(_selectedScheduleId.Value, dto, syncSeries);
                    }

                    if (statusChanged)
                        await _scheduleService.UpdateScheduleStatusAsync(_selectedScheduleId.Value, newStatus);

                    string updateMsg = updatedCount > 1
                        ? $"Đã cập nhật đồng bộ {updatedCount} chuyến xe trong chuỗi [{_selectedRecurrenceGroupId}]!"
                        : "Cập nhật chuyến xe thành công!";
                    MessageBox.Show(updateMsg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                _isAddingNew = false;
                ClearErrors();
                SetFormEditable(false);
                await ReloadSchedulesAsync();
            }
            catch (QuanLyVanTai.BLL.Exceptions.ValidationException ex)
            {
                MessageBox.Show($"Dữ liệu không hợp lệ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DuplicateEntityException ex)
            {
                MessageBox.Show($"Trùng lặp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (EntityNotFoundException ex)
            {
                MessageBox.Show($"Không tìm thấy: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (BusinessRuleViolationException ex)
            {
                MessageBox.Show(ex.Message, "Vi phạm quy tắc nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show($"Lỗi database: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi không xác định: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                BeginBusy(false);
            }
        }

        // ── Hủy chuyến ────────────────────────────────────────────────────────

        private async Task CancelSelectedScheduleAsync()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Schedule, PermissionAction.Delete))
                return;

            if (_selectedScheduleId == null)
            {
                MessageBox.Show("Vui lòng chọn chuyến xe cần hủy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string code = txtMaChuyen.Text;
            bool cancelSeries = false;

            if (!string.IsNullOrWhiteSpace(_selectedRecurrenceGroupId))
            {
                var seriesChoice = MessageBox.Show(
                    $"Chuyến [{code}] thuộc chuỗi lặp hàng ngày [{_selectedRecurrenceGroupId}].\n\n" +
                    "• Chọn YES để HỦY ĐỒNG BỘ tất cả chuyến sắp tới từ ngày này trở đi trong chuỗi.\n" +
                    "• Chọn NO để chỉ hủy riêng chuyến đang chọn.\n" +
                    "• Chọn CANCEL để giữ nguyên không hủy.",
                    "Hủy lịch trình lặp lại", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

                if (seriesChoice == DialogResult.Cancel)
                    return;

                cancelSeries = seriesChoice == DialogResult.Yes;
            }
            else
            {
                var confirm = MessageBox.Show(
                    $"Bạn có chắc chắn muốn hủy chuyến [{code}]?\n" +
                    "Xe và tài xế của chuyến sẽ được giải phóng khỏi lịch trình này.",
                    "Xác nhận hủy chuyến", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes)
                    return;
            }

            try
            {
                BeginBusy(true, "Đang hủy chuyến...");
                if (cancelSeries && !string.IsNullOrWhiteSpace(_selectedRecurrenceGroupId))
                {
                    int cancelledCount = await _scheduleService.CancelScheduleSeriesAsync(
                        _selectedRecurrenceGroupId, _selectedDepartureTime);
                    MessageBox.Show($"Đã hủy đồng bộ {cancelledCount} chuyến xe trong chuỗi [{_selectedRecurrenceGroupId}]!",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    await _scheduleService.UpdateScheduleStatusAsync(_selectedScheduleId.Value, "Cancelled");
                    MessageBox.Show($"Đã hủy chuyến [{code}]!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                await ReloadSchedulesAsync();
            }
            catch (BusinessRuleViolationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể hủy chuyến", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (EntityNotFoundException ex)
            {
                MessageBox.Show($"Không tìm thấy: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show($"Lỗi database: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi không xác định: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                BeginBusy(false);
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private void BeginBusy(bool busy, string message = "")
        {
            pbProgress.Visible = busy;
            lblProgress.Text = busy ? message : "Sẵn sàng";
            if (busy)
            {
                pbProgress.Style = ProgressBarStyle.Marquee;
                pbProgress.MarqueeAnimationSpeed = 30;
            }
            else
            {
                pbProgress.Style = ProgressBarStyle.Blocks;
                pbProgress.MarqueeAnimationSpeed = 0;
            }
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        private static int GetSelectedId(ComboBox combo)
            => (combo.SelectedItem as LookupItem)?.Id ?? 0;

        private static void SelectComboById(ComboBox combo, int id)
        {
            if (combo.DataSource is not IEnumerable<LookupItem> items)
                return;

            var target = items.FirstOrDefault(i => i.Id == id);
            if (target != null)
                combo.SelectedItem = target;
        }

        private static void SelectStatusCombo(ComboBox combo, string status)
        {
            foreach (var item in combo.Items)
            {
                if (item is StatusItem si && si.Value == status)
                {
                    combo.SelectedItem = si;
                    return;
                }
            }
        }

        private void SelectRowById(int id)
        {
            foreach (DataGridViewRow row in dgvSchedules.Rows)
            {
                if (Convert.ToInt32(row.Cells["colId"].Value) == id)
                {
                    row.Selected = true;
                    return;
                }
            }
        }
    }
}
