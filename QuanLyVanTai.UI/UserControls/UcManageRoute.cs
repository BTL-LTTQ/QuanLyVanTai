using System.ComponentModel;
using System.Globalization;
using Core.Configs;
using Core.Helpers;
using Core.Logging;
using Core.Security;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Exceptions;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.UI.Forms;
using QuanLyVanTai.UI.Models;
using QuanLyVanTai.UI.Utils;
using UserSession = Core.Security.UserSession;

namespace QuanLyVanTai.UI.UserControls
{
    public partial class UcManageRoute : UserControl
    {
        private readonly RouteManagementService _routeService = new();
        private readonly RouteExcelService _excelService = new();
        private readonly RouteJsonExportService _jsonExportService = new();
        private readonly StationManagementService _stationService = new();
        private readonly VehicleManagementService _vehicleService = new();

        // Data binding hai chiều: mọi control nhập liệu dùng chung một nguồn RouteEditModel
        private readonly BindingSource _routeBindingSource = new();

        // State tracking
        private bool _isAddingNew = false;
        private bool _suppressFkComboEvents = false;
        private int? _selectedRouteId = null;
        private List<StationSummaryDto> _allStations = [];
        private List<VehicleSummaryDto> _allVehicles = [];

        // Trạng thái tác vụ Import/Export Excel dài (có thể hủy / timeout)
        private CancellationTokenSource? _excelCts;
        private bool _excelCancelRequestedByUser;
        private string _lastProgressDetail = string.Empty;
        private static readonly TimeSpan ExcelOperationTimeout = TimeSpan.FromMinutes(10);

        private sealed class FkLookupItem
        {
            public int Id { get; set; }
            public string Display { get; set; } = string.Empty;
        }

        private sealed class RouteStatusOption
        {
            public string Code { get; init; } = "Active";
            public string Label { get; init; } = string.Empty;
            public string Display => UiTranslator.Translate(Label);
        }

        private static readonly RouteStatusOption[] RouteStatusOptions =
        [
            new() { Code = "Active", Label = "Đang khai thác" },
            new() { Code = "Suspended", Label = "Ngừng khai thác" }
        ];

        private bool _isReloadingRoutes = false;
        private System.Windows.Forms.Timer? _searchDebounceTimer;

        private const int RoutePageSize = 20;
        private int _currentPage = 1;
        private int _totalPages = 1;
        private List<RouteListDto> _loadedRoutes = [];
        private string? _loadedRouteKeyword;

        public UcManageRoute()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode)
                return;
            SetupRuntimeUI();
            SetupEvents();
            ApplySecurity();
            CultureHelper.CultureChanged += OnCultureChanged;
            this.Disposed += (_, _) =>
            {
                CultureHelper.CultureChanged -= OnCultureChanged;
                _searchDebounceTimer?.Stop();
                _searchDebounceTimer?.Dispose();
            };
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
            dgvRoutes.Invalidate();
            // Refresh DataSource display text while preserving the bound Status code
            string currentStatus = CurrentRouteModel.Status;
            cboStatus.DataSource = null;
            cboStatus.DisplayMember = nameof(RouteStatusOption.Display);
            cboStatus.ValueMember = nameof(RouteStatusOption.Code);
            cboStatus.DataSource = RouteStatusOptions.ToList();
            cboStatus.SelectedValue = string.IsNullOrWhiteSpace(currentStatus) ? "Active" : currentStatus;
            UpdatePageInfo();
            _ = RefreshDashboardStatsAsync();
        }

        private static string LocalizeRouteStatus(string? status) => status switch
        {
            "Active" => UiTranslator.Translate("Đang khai thác"),
            "Suspended" => UiTranslator.Translate("Ngừng khai thác"),
            _ => status ?? string.Empty
        };

        private void DgvRoutes_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value is not string value) return;
            if (dgvRoutes.Columns[e.ColumnIndex].Name == "colStatus")
            {
                string localized = LocalizeRouteStatus(value);
                if (localized != value)
                {
                    e.Value = localized;
                    e.FormattingApplied = true;
                }
            }
        }

        private void SetupRuntimeUI()
        {
            this.Font = ThemeConfig.MainFont;
            this.BackColor = Color.FromArgb(248, 250, 252);

            SetupRouteDataBinding();

            // Style bottom action bar & buttons with unified semantic roles
            ThemeConfig.StyleActionBar(pnlActions);
            ThemeConfig.StyleButton(btnAdd, ButtonRole.Success, IconChar.PlusCircle);
            ThemeConfig.StyleButton(btnEdit, ButtonRole.Warning, IconChar.PenToSquare);
            ThemeConfig.StyleButton(btnDelete, ButtonRole.Danger, IconChar.TrashAlt);
            ThemeConfig.StyleButton(btnSave, ButtonRole.Primary, IconChar.FloppyDisk);
            ThemeConfig.StyleButton(btnCancel, ButtonRole.Secondary, IconChar.Times);
            ThemeConfig.StyleButton(btnHistory, ButtonRole.Outline, IconChar.ClockRotateLeft);
            ThemeConfig.StyleButton(btnExport, ButtonRole.Outline, IconChar.FileExcel);
            ThemeConfig.StyleButton(btnImport, ButtonRole.Outline, IconChar.FileImport);
            ThemeConfig.StyleButton(btnCancelExcel, ButtonRole.Danger, IconChar.Stop);
            ThemeConfig.StyleButton(btnPrevPage, ButtonRole.Outline, IconChar.ChevronLeft);
            ThemeConfig.StyleButton(btnNextPage, ButtonRole.Outline, IconChar.ChevronRight);

            // Attach Real-time Highlight Helper
            ThemeConfig.StyleDataGridView(dgvRoutes);
            dgvRoutes.CellFormatting += DgvRoutes_CellFormatting;
            DataGridViewHighlightHelper.AttachSearchHighlighter(dgvRoutes, () => txtSearch.Text);

            // Ô nhập liệu dãn ra viền panel chi tiết khi kéo SplitContainer.
            DetailLayoutHelper.StretchFull(pnlDetail,
                txtRouteName, cboFkStation, clbStations, cboFkVehicle, clbVehicles);
            DetailLayoutHelper.StretchRow(pnlDetail, 24,
                (txtRouteCode, 18), (cboStatus, 214));
            DetailLayoutHelper.StretchRow(pnlDetail, 23,
                (numDistance, 18), (numEstimatedHours, 146), (numBasePrice, 274));

            SetFormEditable(false);
        }

        /// <summary>
        /// Thiết lập data binding hai chiều giữa control nhập liệu và <see cref="RouteEditModel"/>.
        /// DataSourceUpdateMode.OnPropertyChanged: mỗi lần người dùng gõ/chọn, model được cập nhật ngay.
        /// </summary>
        private void SetupRouteDataBinding()
        {
            _routeBindingSource.DataSource = typeof(RouteEditModel);

            txtRouteCode.DataBindings.Add(
                nameof(TextBox.Text), _routeBindingSource, nameof(RouteEditModel.RouteCode),
                true, DataSourceUpdateMode.OnPropertyChanged);

            txtRouteName.DataBindings.Add(
                nameof(TextBox.Text), _routeBindingSource, nameof(RouteEditModel.RouteName),
                true, DataSourceUpdateMode.OnPropertyChanged);

            numDistance.DataBindings.Add(
                nameof(NumericUpDown.Value), _routeBindingSource, nameof(RouteEditModel.DistanceKm),
                true, DataSourceUpdateMode.OnPropertyChanged);

            numEstimatedHours.DataBindings.Add(
                nameof(NumericUpDown.Value), _routeBindingSource, nameof(RouteEditModel.EstimatedHours),
                true, DataSourceUpdateMode.OnPropertyChanged);

            numBasePrice.DataBindings.Add(
                nameof(NumericUpDown.Value), _routeBindingSource, nameof(RouteEditModel.BasePrice),
                true, DataSourceUpdateMode.OnPropertyChanged);

            // Dùng DataSource với Code/Display để không bị UiTranslator dịch làm hỏng binding 2 chiều khi đổi ngôn ngữ
            cboStatus.DisplayMember = nameof(RouteStatusOption.Display);
            cboStatus.ValueMember = nameof(RouteStatusOption.Code);
            cboStatus.DataSource = RouteStatusOptions.ToList();
            cboStatus.DataBindings.Add(
                nameof(ComboBox.SelectedValue), _routeBindingSource, nameof(RouteEditModel.Status),
                true, DataSourceUpdateMode.OnPropertyChanged);
        }

        /// <summary>Model đang gắn với form nhập liệu (BindingSource có thể đang ở trạng thái thêm mới).</summary>
        private RouteEditModel CurrentRouteModel =>
            _routeBindingSource.Current as RouteEditModel ?? new RouteEditModel();

        private void SetupEvents()
        {
            dgvRoutes.SelectionChanged += dgvRoutes_SelectionChanged;
            btnPrevPage.Click += (s, e) => ChangePage(_currentPage - 1);
            btnNextPage.Click += (s, e) => ChangePage(_currentPage + 1);

            // Real-time search debounce để tránh gọi song song chồng chéo lên DataGridView/DbContext
            txtSearch.TextChanged += (s, e) => ScheduleRouteSearch();

            btnAdd.Click += (s, e) => StartAddNew();
            btnEdit.Click += (s, e) => StartEdit();
            btnSave.Click += async (s, e) => await SaveRouteAsync();
            btnCancel.Click += (s, e) => CancelEdit();
            btnDelete.Click += async (s, e) => await DeleteSelectedRouteAsync();
            btnHistory.Click += (s, e) => ViewAuditHistory();
            btnExport.Click += async (s, e) => await ExportRoutesToExcelAsync();
            btnImport.Click += async (s, e) => await ImportRoutesFromExcelAsync();
            btnCancelExcel.Click += BtnCancelExcel_Click;

            // ContextMenuStrip trên DataGridView: xuất Excel / JSON nhanh
            mnuXuatExcel.Click += async (s, e) => await ExportRoutesToExcelAsync();
            mnuXuatJson.Click += async (s, e) => await ExportRoutesToJsonAsync();
            mnuXuatTatCa.Click += async (s, e) => await ExportRoutesToFolderAsync();

            cboFkStation.SelectedIndexChanged += (s, e) => ApplyFkStationSelection();
            cboFkVehicle.SelectedIndexChanged += (s, e) => ApplyFkVehicleSelection();

            // ErrorProvider: Validating cho 6 control nhập liệu (không chặn Hủy/chuyển dòng)
            txtRouteCode.Validating += TxtRouteCode_Validating;
            txtRouteName.Validating += TxtRouteName_Validating;
            numDistance.Validating += NumDistance_Validating;
            numEstimatedHours.Validating += NumEstimatedHours_Validating;
            numBasePrice.Validating += NumBasePrice_Validating;
            cboStatus.Validating += CboStatus_Validating;

            // Xóa icon lỗi ngay khi người dùng sửa lại dữ liệu
            txtRouteCode.TextChanged += (_, _) => errorProviderMain.SetError(txtRouteCode, string.Empty);
            txtRouteName.TextChanged += (_, _) => errorProviderMain.SetError(txtRouteName, string.Empty);
            numDistance.ValueChanged += (_, _) => errorProviderMain.SetError(numDistance, string.Empty);
            numDistance.TextChanged += (_, _) => errorProviderMain.SetError(numDistance, string.Empty);
            numEstimatedHours.ValueChanged += (_, _) => errorProviderMain.SetError(numEstimatedHours, string.Empty);
            numEstimatedHours.TextChanged += (_, _) => errorProviderMain.SetError(numEstimatedHours, string.Empty);
            numBasePrice.ValueChanged += (_, _) => errorProviderMain.SetError(numBasePrice, string.Empty);
            numBasePrice.TextChanged += (_, _) => errorProviderMain.SetError(numBasePrice, string.Empty);
            cboStatus.SelectedIndexChanged += (_, _) => errorProviderMain.SetError(cboStatus, string.Empty);

            // ── Drag & Drop: kéo file .xlsx thả vào DataGridView để import ──
            dgvRoutes.AllowDrop = true;
            dgvRoutes.DragEnter += DgvRoutes_DragEnter;
            dgvRoutes.DragDrop  += DgvRoutes_DragDrop;
        }

        /// <summary>
        /// Kiểm tra file kéo vào có phải .xlsx không.
        /// Nếu đúng: đổi cursor thành Copy để báo hiệu "có thể thả".
        /// Nếu sai : đổi cursor thành None để báo hiệu "không chấp nhận".
        /// </summary>
        private void DgvRoutes_DragEnter(object? sender, DragEventArgs e)
        {
            if (e.Data is null) return;

            bool isExcelFile =
                e.Data.GetDataPresent(DataFormats.FileDrop) &&
                e.Data.GetData(DataFormats.FileDrop) is string[] files &&
                files.Length == 1 &&
                files[0].EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase);

            e.Effect = isExcelFile ? DragDropEffects.Copy : DragDropEffects.None;
        }

        /// <summary>
        /// Người dùng thả file .xlsx vào DataGridView → gọi import luôn,
        /// không cần mở OpenFileDialog.
        /// </summary>
        private async void DgvRoutes_DragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is not string[] files || files.Length == 0)
                return;

            string filePath = files[0];

            string? fileError = FileDialogHelper.ValidateImportFile(filePath);
            if (fileError is not null)
            {
                MessageBox.Show(fileError, "File không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!AuthorizationGuard.CheckAccess(SystemMenus.Route, PermissionAction.Add))
                return;

            // Xác nhận trước khi import
            var confirm = MessageBox.Show(
                $"Import tuyến xe từ file:\n{Path.GetFileName(filePath)}\n\nXác nhận tiến hành?",
                "Xác nhận Import", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            await ImportRoutesFromFileAsync(filePath);
        }

        private void ApplySecurity()
        {
            AuthorizationGuard.ApplyControlSecurity(SystemMenus.Route, btnAdd, btnEdit, btnDelete, btnExport);
        }

        private async Task LoadInitialDataAsync()
        {
            try
            {
                var stationsDto = await _stationService.GetStationListAsync();
                _allStations = stationsDto.Select(dto => new StationSummaryDto
                {
                    Id          = dto.Id,
                    StationCode = dto.StationCode,
                    StationName = dto.StationName,
                    City        = dto.City,
                    Status      = dto.Status
                }).ToList();

                var vehiclesDto = await _vehicleService.GetVehicleListAsync();
                _allVehicles = vehiclesDto.Select(dto => new VehicleSummaryDto
                {
                    Id           = dto.Id,
                    LicensePlate = dto.LicensePlate,
                    VehicleType  = dto.VehicleType,
                    TotalSeats   = dto.TotalSeats,
                    Status       = dto.Status
                }).ToList();

                clbStations.Items.Clear();
                foreach (var st in _allStations)
                    clbStations.Items.Add($"{st.StationCode} - {st.StationName} ({st.City})");

                clbVehicles.Items.Clear();
                foreach (var v in _allVehicles)
                    clbVehicles.Items.Add($"{v.LicensePlate} ({v.VehicleType})");

                BindForeignKeyComboBoxes();
                await ReloadRoutesListAsync();
                await RefreshDashboardStatsAsync();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show($"Lỗi truy cập database: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu tuyến xe: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ScheduleRouteSearch()
        {
            _searchDebounceTimer?.Stop();
            _searchDebounceTimer?.Dispose();
            _searchDebounceTimer = new System.Windows.Forms.Timer { Interval = 300 };
            _searchDebounceTimer.Tick += async (s, e) =>
            {
                _searchDebounceTimer?.Stop();
                _searchDebounceTimer?.Dispose();
                _searchDebounceTimer = null;
                await ReloadRoutesListAsync(txtSearch.Text);
            };
            _searchDebounceTimer.Start();
        }

        private async Task ReloadRoutesListAsync(string? keyword = null)
        {
            if (_isReloadingRoutes) return;
            _isReloadingRoutes = true;
            try
            {
                var routes = await _routeService.GetRouteListAsync(keyword);
                _loadedRoutes = routes;

                if (!string.Equals(keyword ?? string.Empty, _loadedRouteKeyword ?? string.Empty, StringComparison.Ordinal))
                {
                    _loadedRouteKeyword = keyword;
                    _currentPage = 1;
                }

                int targetIndex = _selectedRouteId.HasValue
                    ? _loadedRoutes.FindIndex(r => r.Id == _selectedRouteId.Value)
                    : -1;
                if (targetIndex >= 0)
                    _currentPage = targetIndex / RoutePageSize + 1;

                RenderRoutesPage();
                SetFormEditable(false);
            }
            finally
            {
                _isReloadingRoutes = false;
            }
        }

        private void ChangePage(int page)
        {
            if (!dgvRoutes.Enabled) return;
            int target = Math.Clamp(page, 1, _totalPages);
            if (target == _currentPage) return;
            _currentPage = target;
            RenderRoutesPage();
            SetFormEditable(false);
        }

        private void RenderRoutesPage()
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling(_loadedRoutes.Count / (double)RoutePageSize));
            _currentPage = Math.Clamp(_currentPage, 1, totalPages);
            _totalPages = totalPages;

            var pageItems = _loadedRoutes
                .Skip((_currentPage - 1) * RoutePageSize)
                .Take(RoutePageSize)
                .ToList();

            int? currentId = _selectedRouteId;
            dgvRoutes.Rows.Clear();
            foreach (var r in pageItems)
            {
                string updatedInfo = r.CreatedBy ?? "quanly";

                int rowIndex = dgvRoutes.Rows.Add(
                    r.Id,
                    r.RouteCode,
                    r.RouteName,
                    $"{r.DistanceKm:N1}",
                    $"{r.EstimatedHours:N1}",
                    $"{r.BasePrice:N0}",
                    r.StationCount,
                    r.VehicleCount,
                    r.Status,
                    updatedInfo
                );

                if (currentId.HasValue && r.Id == currentId.Value)
                    dgvRoutes.Rows[rowIndex].Selected = true;
            }

            if (dgvRoutes.SelectedRows.Count == 0 && dgvRoutes.Rows.Count > 0)
                dgvRoutes.Rows[0].Selected = true;

            UpdatePageInfo();
        }

        private void UpdatePageInfo()
        {
            lblPageInfo.Text = _loadedRoutes.Count == 0
                ? UiTranslator.Translate("Trang 1/1 • 0 bản ghi")
                : string.Format(UiTranslator.Translate("Trang {0}/{1} • {2} bản ghi"), _currentPage, _totalPages, _loadedRoutes.Count);
            btnPrevPage.Enabled = _currentPage > 1;
            btnNextPage.Enabled = _currentPage < _totalPages;
        }

        /// <summary>
        /// Cập nhật 4 thẻ KPI từ số liệu tổng hợp trong CSDL.
        /// Luôn tính trên toàn bộ tuyến xe (không phụ thuộc từ khóa tìm kiếm đang gõ).
        /// </summary>
        private async Task RefreshDashboardStatsAsync()
        {
            var stats = await _routeService.GetDashboardStatsAsync();

            lblCard1Val.Text = stats.TotalRoutes.ToString("N0");
            lblCard2Val.Text = stats.ActiveRoutes.ToString("N0");
            lblCard3Val.Text = $"{stats.TotalDistanceKm:N0} km";
            lblCard4Val.Text = string.Format(UiTranslator.Translate("{0:N0} VNĐ"), stats.AverageBasePrice);
        }

        private async void dgvRoutes_SelectionChanged(object? sender, EventArgs e)
        {
            errorProviderMain.Clear();

            if (_isAddingNew || dgvRoutes.SelectedRows.Count == 0)
                return;

            var row = dgvRoutes.SelectedRows[0];
            int routeId = Convert.ToInt32(row.Cells["colId"].Value);
            _selectedRouteId = routeId;

            try
            {
                var route = await _routeService.GetRouteDetailAsync(routeId);
                DisplayRouteDetails(route);
            }
            catch (EntityNotFoundException)
            {
                // Row in grid but deleted from DB — ignore
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải chi tiết tuyến xe: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayRouteDetails(RouteDetailDto route)
        {
            errorProviderMain.Clear();

            // Gán model cho BindingSource — toàn bộ text/numeric/combo tự cập nhật nhờ data binding
            _routeBindingSource.DataSource = new RouteEditModel
            {
                RouteCode      = route.RouteCode,
                RouteName      = route.RouteName,
                DistanceKm     = Math.Min(numDistance.Maximum, route.DistanceKm),
                EstimatedHours = Math.Min(numEstimatedHours.Maximum, route.EstimatedHours),
                BasePrice      = Math.Min(numBasePrice.Maximum, route.BasePrice),
                Status         = route.Status
            };

            // Check multi-table Stations
            var routeStationIds = route.Stations.Select(s => s.Id).ToHashSet();
            for (int i = 0; i < _allStations.Count; i++)
                clbStations.SetItemChecked(i, routeStationIds.Contains(_allStations[i].Id));

            // Check multi-table Vehicles
            var routeVehicleIds = route.Vehicles.Select(v => v.Id).ToHashSet();
            for (int i = 0; i < _allVehicles.Count; i++)
                clbVehicles.SetItemChecked(i, routeVehicleIds.Contains(_allVehicles[i].Id));
        }

        private void SetFormEditable(bool editable)
        {
            txtRouteCode.ReadOnly = !editable;
            txtRouteName.ReadOnly = !editable;
            numDistance.Enabled = editable;
            numEstimatedHours.Enabled = editable;
            numBasePrice.Enabled = editable;
            cboStatus.Enabled = editable;
            clbStations.Enabled = editable;
            clbVehicles.Enabled = editable;
            cboFkStation.Enabled = editable;
            cboFkVehicle.Enabled = editable;

            btnAdd.Enabled = !editable && UserSession.HasPermission(SystemMenus.Route, PermissionAction.Add);
            btnEdit.Enabled = !editable && dgvRoutes.SelectedRows.Count > 0 && UserSession.HasPermission(SystemMenus.Route, PermissionAction.Edit);
            btnDelete.Enabled = !editable && dgvRoutes.SelectedRows.Count > 0 && UserSession.HasPermission(SystemMenus.Route, PermissionAction.Delete);
            btnHistory.Enabled = !editable && dgvRoutes.SelectedRows.Count > 0;
            bool canExport = UserSession.HasPermission(SystemMenus.Route, PermissionAction.Export);
            btnExport.Enabled = !editable && canExport;
            btnImport.Enabled = !editable && UserSession.HasPermission(SystemMenus.Route, PermissionAction.Add);

            btnSave.Enabled = editable;
            btnCancel.Enabled = editable;
            dgvRoutes.Enabled = !editable;
            pnlPagination.Enabled = !editable;
        }

        private void StartAddNew()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Route, PermissionAction.Add))
                return;

            _isAddingNew = true;
            _selectedRouteId = null;
            errorProviderMain.Clear();

            // Reset model rỗng — BindingSource tự đẩy giá trị mặc định xuống các control
            _routeBindingSource.DataSource = new RouteEditModel
            {
                BasePrice = 100000m,
                Status    = "Active"
            };

            for (int i = 0; i < clbStations.Items.Count; i++)
                clbStations.SetItemChecked(i, false);

            for (int i = 0; i < clbVehicles.Items.Count; i++)
                clbVehicles.SetItemChecked(i, false);

            SetFormEditable(true);
            txtRouteCode.Focus();
        }

        private void StartEdit()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Route, PermissionAction.Edit))
                return;

            if (_selectedRouteId == null)
            {
                MessageBox.Show("Vui lòng chọn một tuyến xe cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _isAddingNew = false;
            errorProviderMain.Clear();
            SetFormEditable(true);
            txtRouteCode.Focus();
        }

        private void CancelEdit()
        {
            _isAddingNew = false;
            errorProviderMain.Clear();
            SetFormEditable(false);
            dgvRoutes_SelectionChanged(null, EventArgs.Empty);
        }

        // ==========================================
        // VALIDATION VỚI ERRORPROVIDER
        // ==========================================

        private void TxtRouteCode_Validating(object? sender, CancelEventArgs e)
        {
            if (!btnSave.Enabled)
            {
                errorProviderMain.SetError(txtRouteCode, string.Empty);
                return;
            }
            ValidateRouteCode();
        }

        private void TxtRouteName_Validating(object? sender, CancelEventArgs e)
        {
            if (!btnSave.Enabled)
            {
                errorProviderMain.SetError(txtRouteName, string.Empty);
                return;
            }
            ValidateRouteName();
        }

        private void NumDistance_Validating(object? sender, CancelEventArgs e)
        {
            if (!btnSave.Enabled)
            {
                errorProviderMain.SetError(numDistance, string.Empty);
                return;
            }
            ValidateDistance();
        }

        private void NumEstimatedHours_Validating(object? sender, CancelEventArgs e)
        {
            if (!btnSave.Enabled)
            {
                errorProviderMain.SetError(numEstimatedHours, string.Empty);
                return;
            }
            ValidateEstimatedHours();
        }

        private void NumBasePrice_Validating(object? sender, CancelEventArgs e)
        {
            if (!btnSave.Enabled)
            {
                errorProviderMain.SetError(numBasePrice, string.Empty);
                return;
            }
            ValidateBasePrice();
        }

        private void CboStatus_Validating(object? sender, CancelEventArgs e)
        {
            if (!btnSave.Enabled)
            {
                errorProviderMain.SetError(cboStatus, string.Empty);
                return;
            }
            ValidateStatus();
        }

        private static bool TryGetNumericValue(NumericUpDown control, out decimal value)
        {
            string raw = control.Text.Trim();
            if (string.IsNullOrWhiteSpace(raw))
            {
                value = 0;
                return false;
            }

            if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.CurrentCulture, out value))
                return true;

            string normalized = raw.Replace(",", "");
            return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        private bool ValidateRouteCode()
        {
            if (string.IsNullOrWhiteSpace(txtRouteCode.Text))
            {
                errorProviderMain.SetError(txtRouteCode, UiTranslator.Translate("Vui lòng nhập Mã tuyến xe"));
                return false;
            }

            errorProviderMain.SetError(txtRouteCode, string.Empty);
            return true;
        }

        private bool ValidateRouteName()
        {
            if (string.IsNullOrWhiteSpace(txtRouteName.Text))
            {
                errorProviderMain.SetError(txtRouteName, UiTranslator.Translate("Vui lòng nhập Tên lộ trình tuyến xe"));
                return false;
            }

            errorProviderMain.SetError(txtRouteName, string.Empty);
            return true;
        }

        private bool ValidateDistance()
        {
            if (!TryGetNumericValue(numDistance, out decimal distance) || distance <= 0)
            {
                errorProviderMain.SetError(numDistance, UiTranslator.Translate("Khoảng cách phải lớn hơn 0"));
                return false;
            }

            errorProviderMain.SetError(numDistance, string.Empty);
            return true;
        }

        private bool ValidateEstimatedHours()
        {
            if (!TryGetNumericValue(numEstimatedHours, out decimal hours) || hours <= 0)
            {
                errorProviderMain.SetError(numEstimatedHours, UiTranslator.Translate("Thời gian ước tính phải lớn hơn 0"));
                return false;
            }

            errorProviderMain.SetError(numEstimatedHours, string.Empty);
            return true;
        }

        private bool ValidateBasePrice()
        {
            if (!TryGetNumericValue(numBasePrice, out decimal price) || price <= 0)
            {
                errorProviderMain.SetError(numBasePrice, UiTranslator.Translate("Giá vé cơ bản phải lớn hơn 0"));
                return false;
            }

            errorProviderMain.SetError(numBasePrice, string.Empty);
            return true;
        }

        private bool ValidateStatus()
        {
            if (cboStatus.SelectedValue == null || string.IsNullOrWhiteSpace(cboStatus.SelectedValue.ToString()))
            {
                errorProviderMain.SetError(cboStatus, UiTranslator.Translate("Vui lòng chọn trạng thái"));
                return false;
            }

            errorProviderMain.SetError(cboStatus, string.Empty);
            return true;
        }

        private bool ValidateForm()
        {
            bool okCode = ValidateRouteCode();
            bool okName = ValidateRouteName();
            bool okDistance = ValidateDistance();
            bool okHours = ValidateEstimatedHours();
            bool okPrice = ValidateBasePrice();
            bool okStatus = ValidateStatus();

            if (!okCode)
            {
                txtRouteCode.Focus();
                return false;
            }

            if (!okName)
            {
                txtRouteName.Focus();
                return false;
            }

            if (!okDistance)
            {
                numDistance.Focus();
                return false;
            }

            if (!okHours)
            {
                numEstimatedHours.Focus();
                return false;
            }

            if (!okPrice)
            {
                numBasePrice.Focus();
                return false;
            }

            if (!okStatus)
            {
                cboStatus.Focus();
                return false;
            }

            return true;
        }
        private async Task SaveRouteAsync()
        {
            if (!ValidateForm())
                return;

            // Đẩy nốt giá trị control đang chỉnh dở xuống model (binding hai chiều)
            _routeBindingSource.EndEdit();
            RouteEditModel model = CurrentRouteModel;

            string code = model.RouteCode.Trim();
            string name = model.RouteName.Trim();

            var selectedStationIds = new List<int>();
            for (int i = 0; i < clbStations.Items.Count; i++)
                if (clbStations.GetItemChecked(i) && i < _allStations.Count)
                    selectedStationIds.Add(_allStations[i].Id);

            var selectedVehicleIds = new List<int>();
            for (int i = 0; i < clbVehicles.Items.Count; i++)
                if (clbVehicles.GetItemChecked(i) && i < _allVehicles.Count)
                    selectedVehicleIds.Add(_allVehicles[i].Id);

            var dto = new RouteFormDto
            {
                Id                 = _selectedRouteId ?? 0,
                RouteCode          = code,
                RouteName          = name,
                DistanceKm         = model.DistanceKm,
                EstimatedHours     = model.EstimatedHours,
                BasePrice          = model.BasePrice,
                Status             = model.Status,
                SelectedStationIds = selectedStationIds,
                AssignedVehicleIds = selectedVehicleIds
            };

            try
            {
                if (_isAddingNew)
                {
                    var created = await _routeService.CreateRouteAsync(dto);
                    _selectedRouteId = created.Id;
                    errorProviderMain.Clear();
                    MessageBox.Show("Thêm tuyến xe thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SetFormEditable(false);
                    _isAddingNew = false;
                    await ReloadRoutesListAsync();
                    await RefreshDashboardStatsAsync();
                }
                else if (_selectedRouteId.HasValue)
                {
                    await _routeService.UpdateRouteAsync(dto);
                    errorProviderMain.Clear();
                    MessageBox.Show("Cập nhật tuyến xe thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SetFormEditable(false);
                    await ReloadRoutesListAsync();
                    await RefreshDashboardStatsAsync();
                }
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
                MessageBox.Show($"Vi phạm quy tắc: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show($"Lỗi database: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi không xác định: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task DeleteSelectedRouteAsync()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Route, PermissionAction.Delete))
                return;

            if (_selectedRouteId == null)
            {
                MessageBox.Show("Vui lòng chọn tuyến xe cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string code = txtRouteCode.Text;
            string name = txtRouteName.Text;

            using var confirmDlg = new FrmConfirmDelete(
                $"{code} ({name})",
                $"Đang có {clbStations.CheckedItems.Count} trạm dừng và {clbVehicles.CheckedItems.Count} xe được liên kết."
            );
            if (confirmDlg.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                await _routeService.DeleteRouteAsync(_selectedRouteId.Value, confirmDlg.IsSoftDelete);
                MessageBox.Show("Xóa tuyến xe thành công!", "Kết quả xóa an toàn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _selectedRouteId = null;
                await ReloadRoutesListAsync();
                await RefreshDashboardStatsAsync();
            }
            catch (EntityNotFoundException ex)
            {
                MessageBox.Show($"Không tìm thấy: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (BusinessRuleViolationException ex)
            {
                MessageBox.Show($"Vi phạm quy tắc: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show($"Lỗi database: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi không xác định: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Mở dialog lịch sử thao tác (Audit Trail) của tuyến xe đang chọn.
        /// </summary>
        private void ViewAuditHistory()
        {
            if (_selectedRouteId is not int routeId)
            {
                MessageBox.Show("Vui lòng chọn một tuyến xe để xem lịch sử thao tác!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new FrmRouteAuditHistory(routeId, txtRouteCode.Text, txtRouteName.Text);
            dialog.ShowDialog(FindForm());
        }

        // ── Import / Export Excel ─────────────────────────────────────────────

        /// <summary>
        /// Bọc IProgress&lt;int&gt; để cập nhật luôn lên ProgressBar + label.
        /// IProgress.Report chạy trên UI SynchronizationContext nên an toàn thread.
        /// </summary>
        private IProgress<int> CreateProgressReporter()
        {
            var host = FindForm() as FormMain;
            return new Progress<int>(pct =>
            {
                if (IsDisposed || Disposing) return;
                int clamped = Math.Clamp(pct, 0, 100);
                pbExcelProgress.Value = clamped;
                lblExcelProgress.Text = BuildProgressText(clamped);
                host?.SetStatusProgress(clamped);
            });
        }

        /// <summary>
        /// Báo tiến độ chi tiết theo số bản ghi (ví dụ "Đang ghi 12/50 bản ghi").
        /// Progress&lt;string&gt; tự marshal về UI thread qua SynchronizationContext.
        /// </summary>
        private IProgress<string> CreateDetailReporter()
        {
            return new Progress<string>(detail =>
            {
                if (IsDisposed || Disposing) return;
                _lastProgressDetail = detail;
                lblExcelProgress.Text = BuildProgressText(pbExcelProgress.Value);
            });
        }

        private string BuildProgressText(int percent)
        {
            string text = string.Format(UiTranslator.Translate("Tiến độ: {0}%"), percent);
            return string.IsNullOrWhiteSpace(_lastProgressDetail) ? text : $"{text} — {_lastProgressDetail}";
        }

        private void BtnCancelExcel_Click(object? sender, EventArgs e)
        {
            if (_excelCts is null || _excelCts.IsCancellationRequested)
                return;

            _excelCancelRequestedByUser = true;
            _excelCts.Cancel();
            btnCancelExcel.Enabled = false;
            lblExcelProgress.Text = UiTranslator.Translate("Đang hủy thao tác...");
        }

        private void ShowExcelCancelledMessage()
        {
            if (_excelCancelRequestedByUser)
            {
                MessageBox.Show("Đã hủy thao tác theo yêu cầu.", "Đã hủy",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    $"Tác vụ đã bị hủy do quá thời gian chờ ({ExcelOperationTimeout.TotalMinutes:0} phút).",
                    "Hết thời gian chờ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BeginExcelOperation(bool enabled)
        {
            // enabled == true: đang chạy Import/Export → hiện progress, khóa các nút thao tác khác.
            _lastProgressDetail = string.Empty;
            if (enabled)
            {
                _excelCancelRequestedByUser = false;
                _excelCts?.Dispose();
                // CancellationToken tự phát tín hiệu hủy khi quá thời gian chờ
                _excelCts = new CancellationTokenSource(ExcelOperationTimeout);
            }
            else
            {
                _excelCts?.Dispose();
                _excelCts = null;
            }

            pbExcelProgress.Value = 0;
            lblExcelProgress.Text = BuildProgressText(0);
            pbExcelProgress.Visible = enabled;
            lblExcelProgress.Visible = enabled;
            btnCancelExcel.Visible = enabled;
            btnCancelExcel.Enabled = enabled;
            (FindForm() as FormMain)?.SetStatusProgress(enabled ? 0 : (int?)null);

            btnImport.Enabled = !enabled;
            btnExport.Enabled = !enabled;
            btnAdd.Enabled = !enabled;
            btnEdit.Enabled = !enabled;
            btnDelete.Enabled = !enabled;
            btnHistory.Enabled = !enabled;
            dgvRoutes.Enabled = !enabled;
            pnlPagination.Enabled = !enabled;
        }

        /// <summary>
        /// Xuất toàn bộ tuyến xe ra file Excel (.xlsx) với thanh tiến độ + nút Hủy.
        /// File dialog chạy trên UI thread; ghi file nặng chạy trong Task.Run ở BLL.
        /// </summary>
        private async Task ExportRoutesToExcelAsync()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Route, PermissionAction.Export))
                return;

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Title = "Xuất danh sách tuyến xe ra Excel",
                FileName = $"DanhSach_TuyenXe_{DateTime.Now:yyyyMMdd_HHmmss}",
                Filter = "File Excel (*.xlsx)|*.xlsx",
                DefaultExt = "xlsx"
            };
            FileDialogHelper.ApplyLastDirectory(sfd, "route_excel");
            if (sfd.ShowDialog() != DialogResult.OK)
                return;
            FileDialogHelper.RememberDirectory("route_excel", sfd.FileName);

            BeginExcelOperation(true); // Ẩn nút + hiện progress
            try
            {
                var progress = CreateProgressReporter();
                var detail = CreateDetailReporter();
                int rowCount = await _excelService.ExportRoutesAsync(
                    sfd.FileName, progress, _excelCts!.Token, detail, txtSearch.Text);

                MessageBox.Show(
                    $"Đã xuất {rowCount} tuyến xe ra file:\n{sfd.FileName}",
                    "Xuất Excel thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (OperationCanceledException)
            {
                ShowExcelCancelledMessage();
            }
            catch (BusinessRuleViolationException ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DataAccessException ex)
            {
                LoggerService.Error(ex, "Lỗi database khi xuất Excel danh sách tuyến xe.");
                MessageBox.Show($"Lỗi database khi xuất Excel: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                LoggerService.Warning("Không thể ghi file Excel do đang được mở hoặc khóa: {Message}", ex.Message);
                MessageBox.Show(
                    "Không thể lưu file Excel vì file đang được mở trong ứng dụng khác hoặc đang bị khóa.\nVui lòng đóng file và thử lại.",
                    "Không thể ghi file", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                LoggerService.Warning("Không có quyền ghi file Excel: {Message}", ex.Message);
                MessageBox.Show(
                    "Không có quyền ghi vào thư mục đã chọn.\nVui lòng chọn thư mục khác và thử lại.",
                    "Không có quyền ghi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi xuất Excel danh sách tuyến xe.");
                MessageBox.Show($"Lỗi xuất Excel: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                BeginExcelOperation(false); // Khôi phục UI
            }
        }

        /// <summary>
        /// Xuất danh sách tuyến xe ra file JSON nghiệp vụ (.json) để tích hợp
        /// hệ thống ngoài. Chuỗi UTF-8 giữ nguyên tiếng Việt; bộ lọc từ ô tìm
        /// kiếm hiện tại được áp dụng để chỉ xuất đúng tập dữ liệu đang xem.
        /// </summary>
        private async Task ExportRoutesToJsonAsync()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Route, PermissionAction.Export))
                return;

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Title = "Xuất danh sách tuyến xe ra JSON",
                FileName = $"DanhSach_TuyenXe_{DateTime.Now:yyyyMMdd_HHmmss}",
                Filter = "File JSON (*.json)|*.json",
                DefaultExt = "json"
            };
            FileDialogHelper.ApplyLastDirectory(sfd, "route_json");
            if (sfd.ShowDialog() != DialogResult.OK)
                return;
            FileDialogHelper.RememberDirectory("route_json", sfd.FileName);

            try
            {
                int rowCount = await _jsonExportService.ExportRoutesAsync(sfd.FileName, txtSearch.Text);

                MessageBox.Show(
                    $"Đã xuất {rowCount} tuyến xe ra file JSON:\n{sfd.FileName}",
                    "Xuất JSON thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (BusinessRuleViolationException ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DataAccessException ex)
            {
                LoggerService.Error(ex, "Lỗi database khi xuất JSON danh sách tuyến xe.");
                MessageBox.Show($"Lỗi database khi xuất JSON: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                LoggerService.Warning("Không thể ghi file JSON do đang được mở hoặc khóa: {Message}", ex.Message);
                MessageBox.Show(
                    "Không thể lưu file JSON vì file đang được mở trong ứng dụng khác hoặc đang bị khóa.\nVui lòng đóng file và thử lại.",
                    "Không thể ghi file", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                LoggerService.Warning("Không có quyền ghi file JSON: {Message}", ex.Message);
                MessageBox.Show(
                    "Không có quyền ghi vào thư mục đã chọn.\nVui lòng chọn thư mục khác và thử lại.",
                    "Không có quyền ghi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi xuất JSON danh sách tuyến xe.");
                MessageBox.Show($"Lỗi xuất JSON: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Xuất đồng thời Excel + JSON vào một thư mục do người dùng chọn
        /// (sử dụng FolderBrowserDialog, nhớ thư mục gần nhất).
        /// </summary>
        private async Task ExportRoutesToFolderAsync()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Route, PermissionAction.Export))
                return;

            using FolderBrowserDialog fbd = new FolderBrowserDialog
            {
                Description = "Chọn thư mục để xuất danh sách tuyến xe (Excel + JSON)",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = true
            };
            FileDialogHelper.ApplyLastDirectory(fbd, "route_folder");
            if (fbd.ShowDialog() != DialogResult.OK)
                return;
            FileDialogHelper.RememberDirectory("route_folder", fbd.SelectedPath);

            string baseName = $"DanhSach_TuyenXe_{DateTime.Now:yyyyMMdd_HHmmss}";
            string excelPath = Path.Combine(fbd.SelectedPath, baseName + ".xlsx");
            string jsonPath = Path.Combine(fbd.SelectedPath, baseName + ".json");

            BeginExcelOperation(true);
            try
            {
                var progress = CreateProgressReporter();
                var detail = CreateDetailReporter();
                int excelRows = await _excelService.ExportRoutesAsync(
                    excelPath, progress, _excelCts!.Token, detail, txtSearch.Text);
                int jsonRows = await _jsonExportService.ExportRoutesAsync(jsonPath, txtSearch.Text);

                MessageBox.Show(
                    $"Đã xuất {excelRows} tuyến xe (Excel) và {jsonRows} tuyến xe (JSON) vào thư mục:\n" +
                    $"{fbd.SelectedPath}\n\n- {Path.GetFileName(excelPath)}\n- {Path.GetFileName(jsonPath)}",
                    "Xuất thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (OperationCanceledException)
            {
                ShowExcelCancelledMessage();
            }
            catch (BusinessRuleViolationException ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DataAccessException ex)
            {
                LoggerService.Error(ex, "Lỗi database khi xuất danh sách tuyến xe ra thư mục.");
                MessageBox.Show($"Lỗi database khi xuất file: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                LoggerService.Warning("Không thể ghi file xuất ra thư mục do đang được mở hoặc khóa: {Message}", ex.Message);
                MessageBox.Show(
                    "Không thể lưu file vì file đích đang được mở trong ứng dụng khác hoặc đang bị khóa.\nVui lòng đóng file và thử lại.",
                    "Không thể ghi file", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                LoggerService.Warning("Không có quyền ghi vào thư mục xuất: {Message}", ex.Message);
                MessageBox.Show(
                    "Không có quyền ghi vào thư mục đã chọn.\nVui lòng chọn thư mục khác và thử lại.",
                    "Không có quyền ghi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi xuất danh sách tuyến xe ra thư mục.");
                MessageBox.Show($"Lỗi xuất file: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                BeginExcelOperation(false);
            }
        }

        /// <summary>
        /// Import tuyến xe từ file Excel (.xlsx) với thanh tiến độ.
        /// Hỗ trợ chọn nhiều file cùng lúc; mọi file được kiểm tra trước khi import.
        /// </summary>
        private async Task ImportRoutesFromExcelAsync()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Route, PermissionAction.Add))
                return;

            using OpenFileDialog ofd = new OpenFileDialog
            {
                Title = "Chọn file Excel tuyến xe (.xlsx)",
                Filter = "File Excel (*.xlsx)|*.xlsx",
                CheckFileExists = true,
                Multiselect = true
            };
            FileDialogHelper.ApplyLastDirectory(ofd, "route_import");
            if (ofd.ShowDialog() != DialogResult.OK)
                return;
            FileDialogHelper.RememberDirectory("route_import", ofd.FileNames[0]);

            await ImportRoutesFromFilesAsync(ofd.FileNames);
        }

        /// <summary>
        /// Thực hiện import từ đường dẫn file cụ thể — dùng chung cho cả
        /// nút Import (OpenFileDialog) lẫn Drag &amp; Drop.
        /// </summary>
        private Task ImportRoutesFromFileAsync(string filePath)
            => ImportRoutesFromFilesAsync(new[] { filePath });

        /// <summary>
        /// Import một hoặc nhiều file Excel trong cùng một phiên thao tác:
        /// validate tất cả file trước, import tuần tự, cộng dồn kết quả và cho phép hủy.
        /// </summary>
        private async Task ImportRoutesFromFilesAsync(IReadOnlyList<string> filePaths)
        {
            if (filePaths.Count == 0)
                return;

            var validFiles = new List<string>();
            foreach (string path in filePaths)
            {
                string? error = FileDialogHelper.ValidateImportFile(path);
                if (error is not null)
                {
                    MessageBox.Show(error, "File không hợp lệ",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                validFiles.Add(path);
            }

            BeginExcelOperation(true); // Ẩn nút + hiện progress
            try
            {
                var progress = CreateProgressReporter();
                var detail = CreateDetailReporter();
                var ct = _excelCts!.Token;

                int totalRows = 0, successRows = 0, skippedRows = 0;
                for (int i = 0; i < validFiles.Count; i++)
                {
                    if (validFiles.Count > 1)
                        detail.Report(string.Format("File {0}/{1}: {2}", i + 1, validFiles.Count, Path.GetFileName(validFiles[i])));

                    var result = await _excelService.ImportRoutesAsync(validFiles[i], progress, ct, detail);
                    totalRows += result.TotalRows;
                    successRows += result.SuccessRows;
                    skippedRows += result.SkippedDuplicateRows;
                }

                string fileSummary = validFiles.Count == 1
                    ? ""
                    : $"Số file đã xử lý: {validFiles.Count}\n\n";

                MessageBox.Show(
                    $"Import thành công!\n\n" +
                    fileSummary +
                    $"Tổng dòng đọc   : {totalRows}\n" +
                    $"Đã thêm mới     : {successRows}\n" +
                    $"Bỏ qua (trùng mã): {skippedRows}",
                    "Import Excel thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await ReloadRoutesListAsync(txtSearch.Text);
                await RefreshDashboardStatsAsync();
            }
            catch (OperationCanceledException)
            {
                ShowExcelCancelledMessage();
            }
            catch (ExcelImportException ex)
            {
                LoggerService.Warning("Import Excel thất bại: {Message}", ex.Message);
                MessageBox.Show(ex.Message, "Import thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (DataAccessException ex)
            {
                LoggerService.Error(ex, "Lỗi database khi import Excel tuyến xe.");
                MessageBox.Show($"Lỗi database khi import Excel: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "Lỗi import Excel tuyến xe.");
                MessageBox.Show($"Lỗi import Excel: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                BeginExcelOperation(false); // Khôi phục UI
            }
        }

        private void BindForeignKeyComboBoxes()
        {
            _suppressFkComboEvents = true;
            try
            {
                var stationItems = new List<FkLookupItem>
                {
                    new() { Id = 0, Display = "-- Chọn trạm dừng (khóa ngoại) --" }
                };
                stationItems.AddRange(_allStations.Select(st => new FkLookupItem
                {
                    Id = st.Id,
                    Display = $"{st.StationCode} - {st.StationName} ({st.City})"
                }));
                cboFkStation.DisplayMember = nameof(FkLookupItem.Display);
                cboFkStation.ValueMember = nameof(FkLookupItem.Id);
                cboFkStation.DataSource = stationItems;

                var vehicleItems = new List<FkLookupItem>
                {
                    new() { Id = 0, Display = "-- Chọn phương tiện (khóa ngoại) --" }
                };
                vehicleItems.AddRange(_allVehicles.Select(v => new FkLookupItem
                {
                    Id = v.Id,
                    Display = $"{v.LicensePlate} ({v.VehicleType})"
                }));
                cboFkVehicle.DisplayMember = nameof(FkLookupItem.Display);
                cboFkVehicle.ValueMember = nameof(FkLookupItem.Id);
                cboFkVehicle.DataSource = vehicleItems;
            }
            finally
            {
                _suppressFkComboEvents = false;
            }
        }

        private void ApplyFkStationSelection()
        {
            if (_suppressFkComboEvents || cboFkStation.SelectedItem is not FkLookupItem item || item.Id <= 0)
                return;

            int idx = _allStations.FindIndex(st => st.Id == item.Id);
            if (idx >= 0 && idx < clbStations.Items.Count)
                clbStations.SetItemChecked(idx, true);
        }

        private void ApplyFkVehicleSelection()
        {
            if (_suppressFkComboEvents || cboFkVehicle.SelectedItem is not FkLookupItem item || item.Id <= 0)
                return;

            int idx = _allVehicles.FindIndex(v => v.Id == item.Id);
            if (idx >= 0 && idx < clbVehicles.Items.Count)
                clbVehicles.SetItemChecked(idx, true);
        }
    }
}
