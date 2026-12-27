using System.ComponentModel;
using System.Globalization;
using Core.Configs;
using Core.Helpers;
using Core.Security;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Exceptions;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.UI.Forms;
using QuanLyVanTai.UI.Utils;

namespace QuanLyVanTai.UI.UserControls
{
    public partial class UcManageVehicleAndStation : UserControl
    {
        private readonly VehicleManagementService _vehicleService = new();
        private readonly StationManagementService _stationService = new();
        private readonly RouteManagementService _routeService = new();

        private bool _isVehAdding = false;
        private int? _selectedVehId = null;
        // RouteId gốc của xe đang chọn — dùng làm fallback khi Lưu để không bao giờ ghi NULL oan
        // nếu combo bị reset (vd. SelectedIndex=-1) trong lúc sửa các trường khác.
        private int? _selectedVehRouteId = null;
        private List<RouteListDto> _availableRoutes = [];

        private bool _isStAdding = false;
        private int? _selectedStId = null;

        private const string DefaultVehicleTypeName = "Giường nằm 24 chỗ";

        // Mã lọc theo vị trí combo: không phụ thuộc chữ hiển thị (bị dịch khi đổi ngôn ngữ)
        private static readonly string?[] VehStatusFilterCodes = [null, "Ready", "InTransit", "Maintenance"];
        private static readonly string?[] VehManufacturerFilterCodes = [null, "Hyundai Universe", "Ford Transit DCar", "Thaco Mobihome", "Tracomeco", "Samco"];
        private static readonly string?[] StCityFilterCodes = [null, "Hà Nội", "Hải Phòng", "Đà Nẵng", "TP. Hồ Chí Minh", "Nghệ An"];
        private static readonly string?[] StStatusFilterCodes = [null, "Active", "Inactive"];

        // Mã trạng thái lưu CSDL theo vị trí combo hiển thị (nhãn tiếng Việt được UiTranslator dịch theo ngôn ngữ)
        private static readonly string[] VehStatusCodes = ["Ready", "InTransit", "Maintenance"];
        private static readonly string[] StStatusCodes = ["Active", "Inactive"];

        private Label lblVehStatTotal = null!;
        private Label lblVehStatReady = null!;
        private Label lblVehStatTransit = null!;
        private Label lblVehStatMaint = null!;
        private Label lblStStatTotal = null!;
        private Label lblStStatActive = null!;
        private Label lblStStatInactive = null!;
        private Label lblStStatCities = null!;

        public UcManageVehicleAndStation()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || this.DesignMode)
                return;
            SetupRuntimeUI();
            WireEvents();
            ApplySecurity();
            CultureHelper.CultureChanged += OnCultureChanged;
            this.Disposed += (_, _) => CultureHelper.CultureChanged -= OnCultureChanged;
            _ = LoadInitialDataAsync();
        }

        private void SetupRuntimeUI()
        {
            this.Font = ThemeConfig.MainFont;
            this.BackColor = ThemeConfig.BackgroundColor;

            // Highlight Search & uniform grid theme
            ThemeConfig.StyleDataGridView(dgvVehicles);
            ThemeConfig.StyleDataGridView(dgvStations);
            PopulateVehicleTypeCombos();
            // Hiển thị trạng thái bằng nhãn tiếng Việt để UiTranslator dịch theo ngôn ngữ; logic luôn đọc theo chỉ mục.
            cboVehStatus.Items.Clear();
            cboVehStatus.Items.AddRange(["Tất cả", "Sẵn sàng", "Đang vận hành", "Bảo trì"]);
            cboVehEditStatus.Items.Clear();
            cboVehEditStatus.Items.AddRange(["Sẵn sàng", "Đang vận hành", "Bảo trì"]);
            cboStStatus.Items.Clear();
            cboStStatus.Items.AddRange(["Tất cả", "Đang hoạt động", "Ngừng hoạt động"]);
            cboStEditStatus.Items.Clear();
            cboStEditStatus.Items.AddRange(["Đang hoạt động", "Ngừng hoạt động"]);
            dgvVehicles.CellFormatting += DgvVehicles_CellFormatting;
            dgvStations.CellFormatting += DgvStations_CellFormatting;
            cboVehStatus.SelectedIndex = 0;
            cboVehManufacturer.SelectedIndex = 0;
            cboStCity.SelectedIndex = 0;
            cboStStatus.SelectedIndex = 0;
            BuildStatPanels();
            DataGridViewHighlightHelper.AttachSearchHighlighter(dgvVehicles, () => txtVehKeyword.Text);
            DataGridViewHighlightHelper.AttachSearchHighlighter(dgvStations, () => txtStKeyword.Text);

            // Style action bars and buttons
            ThemeConfig.StyleActionBar(pnlVehActions, alignRight: true);
            ThemeConfig.StyleActionBar(pnlStActions, alignRight: true);

            ThemeConfig.StyleButton(btnVehReset, ButtonRole.Secondary, IconChar.RotateLeft);
            ThemeConfig.StyleButton(btnVehExport, ButtonRole.Outline, IconChar.FileExcel);
            ThemeConfig.StyleButton(btnVehPrevPage, ButtonRole.Outline, IconChar.ChevronLeft);
            ThemeConfig.StyleButton(btnVehNextPage, ButtonRole.Outline, IconChar.ChevronRight);

            ThemeConfig.StyleButton(btnVehAdd, ButtonRole.Success, IconChar.Plus);
            ThemeConfig.StyleButton(btnVehEdit, ButtonRole.Warning, IconChar.Pen);
            ThemeConfig.StyleButton(btnVehDelete, ButtonRole.Danger, IconChar.Trash);
            ThemeConfig.StyleButton(btnVehSave, ButtonRole.Primary, IconChar.FloppyDisk);
            ThemeConfig.StyleButton(btnVehCancel, ButtonRole.Secondary, IconChar.Times);

            ThemeConfig.StyleButton(btnStReset, ButtonRole.Secondary, IconChar.RotateLeft);
            ThemeConfig.StyleButton(btnStExport, ButtonRole.Outline, IconChar.FileExcel);
            ThemeConfig.StyleButton(btnStPrevPage, ButtonRole.Outline, IconChar.ChevronLeft);
            ThemeConfig.StyleButton(btnStNextPage, ButtonRole.Outline, IconChar.ChevronRight);

            ThemeConfig.StyleButton(btnStAdd, ButtonRole.Success, IconChar.Plus);
            ThemeConfig.StyleButton(btnStEdit, ButtonRole.Warning, IconChar.Pen);
            ThemeConfig.StyleButton(btnStDelete, ButtonRole.Danger, IconChar.Trash);
            ThemeConfig.StyleButton(btnStSave, ButtonRole.Primary, IconChar.FloppyDisk);
            ThemeConfig.StyleButton(btnStCancel, ButtonRole.Secondary, IconChar.Times);

            // Ô nhập liệu dãn ra viền panel chi tiết khi kéo SplitContainer (trước đây cố định 330px, hở mép phải).
            DetailLayoutHelper.StretchFull(pnlVehDetail,
                txtVehLicense, cboVehEditType, txtVehManufacturer, cboVehRoute);
            DetailLayoutHelper.StretchFull(pnlStDetail,
                txtStCode, txtStName, txtStAddress);
            DetailLayoutHelper.StretchRow(pnlVehDetail, 18,
                (numVehSeats, 18), (cboVehEditStatus, 192));
            DetailLayoutHelper.StretchRow(pnlStDetail, 18,
                (cboStEditCity, 18), (cboStEditStatus, 195));
            DetailLayoutHelper.StretchRow(pnlStDetail, 18,
                (txtStLatitude, 18), (txtStLongitude, 195));
        }

        private VehicleTypeInfo? GetSelectedEditVehicleType()
        {
            int idx = cboVehEditType.SelectedIndex;
            if (idx >= 0 && idx < VehicleTypeCatalog.All.Count)
                return VehicleTypeCatalog.All[idx];
            return VehicleTypeCatalog.FindByName(cboVehEditType.SelectedItem?.ToString());
        }

        private void PopulateVehicleTypeCombos()
        {
            cboVehEditType.Items.Clear();
            cboVehType.Items.Clear();
            cboVehType.Items.Add("Tất cả");
            foreach (var info in VehicleTypeCatalog.All)
            {
                cboVehEditType.Items.Add(info.Name);
                cboVehType.Items.Add(info.Name);
            }
            cboVehType.SelectedIndex = 0;
            cboVehEditType.SelectedItem = DefaultVehicleTypeName;
        }

        private void BuildStatPanels()
        {
            var pnlVehStats = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(15, 8, 15, 8),
                Name = "pnlVehStats"
            };
            pnlVehStats.Controls.Add(CreateStatCard("🚌 Tổng phương tiện", Color.FromArgb(234, 88, 12), 0, out lblVehStatTotal));
            pnlVehStats.Controls.Add(CreateStatCard("✅ Sẵn sàng", Color.FromArgb(16, 185, 129), 230, out lblVehStatReady));
            pnlVehStats.Controls.Add(CreateStatCard("🚚 Đang vận hành", Color.FromArgb(245, 158, 11), 460, out lblVehStatTransit));
            pnlVehStats.Controls.Add(CreateStatCard("🔧 Bảo trì", Color.FromArgb(239, 68, 68), 690, out lblVehStatMaint));
            tabVehicles.Controls.Add(pnlVehStats);

            var pnlStStats = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(15, 8, 15, 8),
                Name = "pnlStStats"
            };
            pnlStStats.Controls.Add(CreateStatCard("📍 Tổng trạm", Color.FromArgb(234, 88, 12), 0, out lblStStatTotal));
            pnlStStats.Controls.Add(CreateStatCard("✅ Đang hoạt động", Color.FromArgb(16, 185, 129), 230, out lblStStatActive));
            pnlStStats.Controls.Add(CreateStatCard("⛔ Ngừng hoạt động", Color.FromArgb(239, 68, 68), 460, out lblStStatInactive));
            pnlStStats.Controls.Add(CreateStatCard("🏙️ Tỉnh / thành", Color.FromArgb(245, 158, 11), 690, out lblStStatCities));
            tabStations.Controls.Add(pnlStStats);
        }

        private Panel CreateStatCard(string title, Color accent, int x, out Label valueLabel)
        {
            var card = new Panel
            {
                Size = new Size(215, 64),
                Location = new Point(x, 0),
                BackColor = Color.White
            };

            card.Controls.Add(new Panel { Size = new Size(4, 64), Location = new Point(0, 0), BackColor = accent });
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
                Text = "0",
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

        private static string? FilterCodeAt(int index, string?[] codes) =>
            index > 0 && index < codes.Length ? codes[index] : null;

        private static int IndexOfCode(string[] codes, string? code)
        {
            int idx = string.IsNullOrEmpty(code) ? -1 : Array.IndexOf(codes, code);
            return idx >= 0 ? idx : 0;
        }

        private static string CodeAt(string[] codes, int index, string fallback) =>
            index >= 0 && index < codes.Length ? codes[index] : fallback;

        private static string LocalizeVehStatus(string? status) => status switch
        {
            "Ready" => UiTranslator.Translate("Sẵn sàng"),
            "InTransit" => UiTranslator.Translate("Đang vận hành"),
            "Maintenance" => UiTranslator.Translate("Bảo trì"),
            _ => status ?? string.Empty
        };

        private static string LocalizeStStatus(string? status) => status switch
        {
            "Active" => UiTranslator.Translate("Đang hoạt động"),
            "Inactive" => UiTranslator.Translate("Ngừng hoạt động"),
            _ => status ?? string.Empty
        };

        private void DgvVehicles_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value is not string value) return;

            string colName = dgvVehicles.Columns[e.ColumnIndex].Name;
            string localized = colName switch
            {
                "colVehStatus" => LocalizeVehStatus(value),
                "colVehMfr" when value == "Chưa rõ" => UiTranslator.Translate(value),
                "colVehRoute" when value == "Chưa phân công" => UiTranslator.Translate(value),
                _ => value
            };
            if (localized != value)
            {
                e.Value = localized;
                e.FormattingApplied = true;
            }
        }

        private void DgvStations_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value is not string value) return;
            if (dgvStations.Columns[e.ColumnIndex].Name != "colStStatus") return;

            string localized = LocalizeStStatus(value);
            if (localized != value)
            {
                e.Value = localized;
                e.FormattingApplied = true;
            }
        }

        private void OnCultureChanged()
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                Invoke(new Action(OnCultureChanged));
                return;
            }
            dgvVehicles.Invalidate();
            dgvStations.Invalidate();
            UpdateVehPageInfo();
            UpdateStPageInfo();
        }

        private void UpdateVehicleStats(List<VehicleListDto> all)
        {
            lblVehStatTotal.Text = all.Count.ToString("N0");
            lblVehStatReady.Text = all.Count(v => v.Status == "Ready").ToString("N0");
            lblVehStatTransit.Text = all.Count(v => v.Status == "InTransit").ToString("N0");
            lblVehStatMaint.Text = all.Count(v => v.Status == "Maintenance").ToString("N0");
        }

        private void UpdateStationStats(List<StationListDto> all)
        {
            lblStStatTotal.Text = all.Count.ToString("N0");
            lblStStatActive.Text = all.Count(s => s.Status == "Active").ToString("N0");
            lblStStatInactive.Text = all.Count(s => s.Status != "Active").ToString("N0");
            lblStStatCities.Text = all
                .Where(s => !string.IsNullOrWhiteSpace(s.City))
                .Select(s => s.City)
                .Distinct()
                .Count()
                .ToString("N0");
        }

        private bool _isVehRefreshing = false;
        private bool _isStRefreshing = false;
        private System.Windows.Forms.Timer? _vehDebounce;
        private System.Windows.Forms.Timer? _stDebounce;

        private const int VehiclePageSize = 20;
        private const int StationPageSize = 20;
        private int _vehCurrentPage = 1;
        private int _vehTotalPages = 1;
        private List<VehicleListDto> _filteredVehicles = [];
        private int _stCurrentPage = 1;
        private int _stTotalPages = 1;
        private List<StationListDto> _filteredStations = [];

        private void WireEvents()
        {
            // Chuyển tab: xóa lỗi của tab trước (không chặn chuyển tab)
            tabMain.SelectedIndexChanged += (s, e) => ClearAllErrors();

            // Vehicles: debounce để tránh concurrent DbContext
            txtVehKeyword.TextChanged += (s, e) => ScheduleVehRefresh();
            cboVehType.SelectedIndexChanged += (s, e) => ScheduleVehRefresh();
            cboVehStatus.SelectedIndexChanged += (s, e) => ScheduleVehRefresh();
            cboVehManufacturer.SelectedIndexChanged += (s, e) => ScheduleVehRefresh();

            btnVehReset.Click += (s, e) =>
            {
                txtVehKeyword.Clear();
                cboVehType.SelectedIndex = 0;
                cboVehStatus.SelectedIndex = 0;
                cboVehManufacturer.SelectedIndex = 0;
            };

            btnVehExport.Click += async (s, e) => await ExportVehiclesAsync();

            cboVehEditType.SelectedIndexChanged += (s, e) =>
            {
                var info = GetSelectedEditVehicleType();
                if (info != null)
                    numVehSeats.Value = info.TotalSeats;
            };

            // Validation Tab Phương tiện
            txtVehLicense.Validating += txtVehLicense_Validating;
            txtVehLicense.TextChanged += (s, e) => errorProviderMain.SetError(txtVehLicense, string.Empty);
            numVehSeats.Validating += numVehSeats_Validating;
            numVehSeats.ValueChanged += (s, e) => errorProviderMain.SetError(numVehSeats, string.Empty);
            numVehSeats.TextChanged += (s, e) => errorProviderMain.SetError(numVehSeats, string.Empty);

            dgvVehicles.SelectionChanged += dgvVehicles_SelectionChanged;
            btnVehPrevPage.Click += (s, e) => ChangeVehPage(_vehCurrentPage - 1);
            btnVehNextPage.Click += (s, e) => ChangeVehPage(_vehCurrentPage + 1);
            btnVehAdd.Click += (s, e) => StartVehAdd();
            btnVehEdit.Click += (s, e) => StartVehEdit();
            btnVehSave.Click += async (s, e) => await SaveVehicleAsync();
            btnVehDelete.Click += async (s, e) => await DeleteVehicleAsync();
            btnVehCancel.Click += (s, e) => CancelVehEdit();

            // Stations: debounce để tránh concurrent DbContext
            txtStKeyword.TextChanged += (s, e) => ScheduleStRefresh();
            cboStCity.SelectedIndexChanged += (s, e) => ScheduleStRefresh();
            cboStStatus.SelectedIndexChanged += (s, e) => ScheduleStRefresh();

            btnStReset.Click += (s, e) =>
            {
                txtStKeyword.Clear();
                cboStCity.SelectedIndex = 0;
                cboStStatus.SelectedIndex = 0;
            };

            btnStExport.Click += async (s, e) => await ExportStationsAsync();

            // Validation Tab Trạm dừng
            txtStCode.Validating += txtStCode_Validating;
            txtStCode.TextChanged += (s, e) => errorProviderMain.SetError(txtStCode, string.Empty);
            txtStName.Validating += txtStName_Validating;
            txtStName.TextChanged += (s, e) => errorProviderMain.SetError(txtStName, string.Empty);
            txtStLatitude.Validating += txtStGps_Validating;
            txtStLongitude.Validating += txtStGps_Validating;
            txtStLatitude.TextChanged += OnStLatitudeTextChanged;
            txtStLongitude.TextChanged += OnStLongitudeTextChanged;

            dgvStations.SelectionChanged += dgvStations_SelectionChanged;
            btnStPrevPage.Click += (s, e) => ChangeStPage(_stCurrentPage - 1);
            btnStNextPage.Click += (s, e) => ChangeStPage(_stCurrentPage + 1);
            btnStAdd.Click += (s, e) => StartStAdd();
            btnStEdit.Click += (s, e) => StartStEdit();
            btnStSave.Click += async (s, e) => await SaveStationAsync();
            btnStDelete.Click += async (s, e) => await DeleteStationAsync();
            btnStCancel.Click += (s, e) => CancelStEdit();
        }

        private void ScheduleVehRefresh()
        {
            _vehDebounce?.Stop();
            _vehDebounce?.Dispose();
            _vehDebounce = new System.Windows.Forms.Timer { Interval = 300 };
            _vehDebounce.Tick += async (s, e) =>
            {
                _vehDebounce?.Stop();
                _vehDebounce?.Dispose();
                _vehDebounce = null;
                _vehCurrentPage = 1;
                await FilterVehiclesAsync();
            };
            _vehDebounce.Start();
        }

        private void ScheduleStRefresh()
        {
            _stDebounce?.Stop();
            _stDebounce?.Dispose();
            _stDebounce = new System.Windows.Forms.Timer { Interval = 300 };
            _stDebounce.Tick += async (s, e) =>
            {
                _stDebounce?.Stop();
                _stDebounce?.Dispose();
                _stDebounce = null;
                _stCurrentPage = 1;
                await FilterStationsAsync();
            };
            _stDebounce.Start();
        }

        private void ApplySecurity()
        {
            AuthorizationGuard.ApplyControlSecurity(SystemMenus.Vehicle, btnVehAdd, btnVehEdit, btnVehDelete, btnVehExport);
            AuthorizationGuard.ApplyControlSecurity(SystemMenus.Station, btnStAdd, btnStEdit, btnStDelete, btnStExport);
        }

        private async Task LoadInitialDataAsync()
        {
            try
            {
                _availableRoutes = await _routeService.GetRouteListAsync();
                cboVehRoute.Items.Clear();
                cboVehRoute.Items.Add("-- Chưa phân công --");
                foreach (var r in _availableRoutes)
                    cboVehRoute.Items.Add($"{r.RouteCode} - {r.RouteName}");
                cboVehRoute.SelectedIndex = 0;

                await FilterVehiclesAsync();
                await FilterStationsAsync();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show($"Lỗi truy cập database: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu phương tiện/trạm dừng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // LOGIC PHƯƠNG TIỆN
        // ==========================================
        private async Task FilterVehiclesAsync()
        {
            if (_isVehRefreshing) return;
            _isVehRefreshing = true;
            try
            {
                var allVehicles = await _vehicleService.GetVehicleListAsync();
                UpdateVehicleStats(allVehicles);

                // Client-side filter
                var keyword  = txtVehKeyword.Text.Trim().ToLower();
                var typeFilter = cboVehType.SelectedIndex > 0 && cboVehType.SelectedIndex <= VehicleTypeCatalog.All.Count
                    ? VehicleTypeCatalog.All[cboVehType.SelectedIndex - 1].Name
                    : null;
                var statusFilter = FilterCodeAt(cboVehStatus.SelectedIndex, VehStatusFilterCodes);
                var mfrFilter    = FilterCodeAt(cboVehManufacturer.SelectedIndex, VehManufacturerFilterCodes);

                var filtered = allVehicles.Where(v =>
                {
                    bool matchKeyword = string.IsNullOrEmpty(keyword)
                        || v.LicensePlate.ToLower().Contains(keyword)
                        || (v.VehicleType?.ToLower().Contains(keyword) ?? false)
                        || (v.Manufacturer?.ToLower().Contains(keyword) ?? false)
                        || (v.RouteCode?.ToLower().Contains(keyword) ?? false)
                        || (v.RouteName?.ToLower().Contains(keyword) ?? false);
                    bool matchType   = string.IsNullOrEmpty(typeFilter) || v.VehicleType == typeFilter;
                    bool matchStatus = string.IsNullOrEmpty(statusFilter) || v.Status == statusFilter;
                    bool matchMfr    = string.IsNullOrEmpty(mfrFilter)
                        || (v.Manufacturer?.Contains(mfrFilter, StringComparison.OrdinalIgnoreCase) ?? false);

                    return matchKeyword && matchType && matchStatus && matchMfr;
                }).ToList();

                _filteredVehicles = filtered;
                RenderVehiclesPage();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu phương tiện: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu phương tiện: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isVehRefreshing = false;
            }
        }

        private void ChangeVehPage(int page)
        {
            if (_isVehAdding) return;
            int target = Math.Clamp(page, 1, _vehTotalPages);
            if (target == _vehCurrentPage) return;
            _vehCurrentPage = target;
            RenderVehiclesPage();
        }

        private void RenderVehiclesPage()
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling(_filteredVehicles.Count / (double)VehiclePageSize));
            _vehCurrentPage = Math.Clamp(_vehCurrentPage, 1, totalPages);
            _vehTotalPages = totalPages;

            var pageItems = _filteredVehicles
                .Skip((_vehCurrentPage - 1) * VehiclePageSize)
                .Take(VehiclePageSize);

            dgvVehicles.Rows.Clear();
            foreach (var v in pageItems)
            {
                string routeName = v.RouteName != null
                    ? $"{v.RouteCode} ({v.RouteName})"
                    : "Chưa phân công";

                int idx = dgvVehicles.Rows.Add(
                    v.Id,
                    v.LicensePlate,
                    v.VehicleType,
                    v.TotalSeats,
                    v.Manufacturer ?? "Chưa rõ",
                    routeName,
                    v.Status
                );
                // Tag chỉ dùng nội bộ để đồng bộ combo; không hiển thị ra grid.
                dgvVehicles.Rows[idx].Tag = v.RouteId;

                var statusCell = dgvVehicles.Rows[idx].Cells["colVehStatus"];
                statusCell.Style.ForeColor = v.Status switch
                {
                    "Ready"     => Color.FromArgb(16, 185, 129),
                    "InTransit" => Color.FromArgb(234, 88, 12),
                    _           => Color.FromArgb(239, 68, 68)
                };
                statusCell.Style.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            }

            UpdateVehPageInfo();
        }

        private void UpdateVehPageInfo()
        {
            lblVehPageInfo.Text = _filteredVehicles.Count == 0
                ? UiTranslator.Translate("Trang 1/1 • 0 bản ghi")
                : string.Format(UiTranslator.Translate("Trang {0}/{1} • {2} bản ghi"), _vehCurrentPage, _vehTotalPages, _filteredVehicles.Count);
            btnVehPrevPage.Enabled = _vehCurrentPage > 1;
            btnVehNextPage.Enabled = _vehCurrentPage < _vehTotalPages;
        }

        private void dgvVehicles_SelectionChanged(object? sender, EventArgs e)
        {
            ClearVehicleErrors();
            if (_isVehAdding || dgvVehicles.SelectedRows.Count == 0) return;

            var row = dgvVehicles.SelectedRows[0];
            _selectedVehId = Convert.ToInt32(row.Cells["colVehId"].Value);

            txtVehLicense.Text = row.Cells["colVehPlate"].Value?.ToString() ?? "";
            var vType = row.Cells["colVehType"].Value?.ToString() ?? "";
            int seats = Convert.ToInt32(row.Cells["colVehSeats"].Value ?? 28);
            var typeInfo = VehicleTypeCatalog.FindByName(vType) ?? VehicleTypeCatalog.FindBySeats(seats);
            if (typeInfo != null)
            {
                int typeIdx = -1;
                for (int i = 0; i < VehicleTypeCatalog.All.Count; i++)
                {
                    if (VehicleTypeCatalog.All[i].Name == typeInfo.Name) { typeIdx = i; break; }
                }
                cboVehEditType.SelectedIndex = typeIdx >= 0 ? typeIdx : 0;
                numVehSeats.Value = typeInfo.TotalSeats;
            }
            else
            {
                // Loại xe cũ không có trong danh mục: chọn loại mặc định, vẫn giữ số chỗ thực tế của xe
                cboVehEditType.SelectedIndex = 1;
                numVehSeats.Value = Math.Clamp(seats, (int)numVehSeats.Minimum, (int)numVehSeats.Maximum);
            }

            string rawMfr = row.Cells["colVehMfr"].Value?.ToString() ?? "";
            txtVehManufacturer.Text = rawMfr == "Chưa rõ" ? "" : rawMfr;
            cboVehEditStatus.SelectedIndex = IndexOfCode(VehStatusCodes, row.Cells["colVehStatus"].Value?.ToString());

            // Đồng bộ combo phân công tuyến theo RouteId của xe (lưu trong Tag của dòng).
            // Trước đây không set -> luôn hiện "Chưa phân công" và Lưu sẽ xóa tuyến xe.
            int? routeId = row.Tag as int?;
            _selectedVehRouteId = routeId;
            int routeIdx = routeId.HasValue
                ? _availableRoutes.FindIndex(r => r.Id == routeId.Value)
                : -1;
            cboVehRoute.SelectedIndex = routeIdx >= 0 ? routeIdx + 1 : 0;

            ClearVehicleErrors();
        }

        private void StartVehAdd()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Vehicle, PermissionAction.Add)) return;

            _isVehAdding = true;
            _selectedVehId = null;
            _selectedVehRouteId = null;
            txtVehLicense.Clear();
            txtVehManufacturer.Clear();
            cboVehRoute.SelectedIndex = 0;
            var defaultType = VehicleTypeCatalog.FindByName(DefaultVehicleTypeName) ?? VehicleTypeCatalog.All[0];
            cboVehEditType.SelectedItem = defaultType.Name;
            numVehSeats.Value = defaultType.TotalSeats;
            cboVehEditStatus.SelectedIndex = 0; // "Ready"
            ClearVehicleErrors();
            btnVehSave.Enabled = true;
            btnVehCancel.Enabled = true;
            txtVehLicense.Focus();
        }

        private void StartVehEdit()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Vehicle, PermissionAction.Edit)) return;
            if (_selectedVehId == null) return;

            _isVehAdding = false;
            ClearVehicleErrors();
            btnVehSave.Enabled = true;
            btnVehCancel.Enabled = true;
            txtVehLicense.Focus();
        }

        private async Task SaveVehicleAsync()
        {
            if (!ValidateVehicleInputs(out int totalSeats))
                return;

            string plate = txtVehLicense.Text.Trim();

            int? assignedRouteId = null;
            if (cboVehRoute.SelectedIndex > 0 && cboVehRoute.SelectedIndex - 1 < _availableRoutes.Count)
                assignedRouteId = _availableRoutes[cboVehRoute.SelectedIndex - 1].Id;
            else if (!_isVehAdding && cboVehRoute.SelectedIndex == 0)
                // Combo đang ở mục "Chưa phân công": chỉ ghi NULL khi người dùng THỰC SỰ chọn mục này.
                // Nếu combo bị reset về 0/-1 ngoài ý muốn (vd. lúc mới chọn dòng mà _availableRoutes chưa nạp xong),
                // giữ nguyên RouteId gốc của xe để tránh xóa tuyến oan.
                assignedRouteId = _selectedVehRouteId;

            string selectedType = GetSelectedEditVehicleType()?.Name ?? DefaultVehicleTypeName;

            var dto = new VehicleFormDto
            {
                Id           = _selectedVehId ?? 0,
                LicensePlate = plate,
                VehicleType  = selectedType,
                TotalSeats   = totalSeats,
                Manufacturer = txtVehManufacturer.Text.Trim(),
                Status       = CodeAt(VehStatusCodes, cboVehEditStatus.SelectedIndex, "Ready"),
                RouteId      = assignedRouteId
            };

            try
            {
                if (_isVehAdding)
                {
                    await _vehicleService.CreateVehicleAsync(dto);
                    MessageBox.Show("Thêm phương tiện thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnVehSave.Enabled = false;
                    _isVehAdding = false;
                    ClearVehicleErrors();
                    await FilterVehiclesAsync();
                }
                else if (_selectedVehId.HasValue)
                {
                    await _vehicleService.UpdateVehicleAsync(dto);
                    MessageBox.Show("Cập nhật phương tiện thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnVehSave.Enabled = false;
                    ClearVehicleErrors();
                    await FilterVehiclesAsync();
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

        private async Task DeleteVehicleAsync()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Vehicle, PermissionAction.Delete)) return;
            if (_selectedVehId == null) return;

            using var confirmDlg = new FrmConfirmDelete(txtVehLicense.Text, "Phương tiện vận tải");
            if (confirmDlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                await _vehicleService.DeleteVehicleAsync(_selectedVehId.Value, confirmDlg.IsSoftDelete);
                MessageBox.Show("Xóa phương tiện thành công!", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _selectedVehId = null;
                await FilterVehiclesAsync();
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

        // ==========================================
        // LOGIC TRẠM DỪNG
        // ==========================================
        private async Task FilterStationsAsync()
        {
            if (_isStRefreshing) return;
            _isStRefreshing = true;
            try
            {
                var keyword = txtStKeyword.Text.Trim();
                var allStations = await _stationService.GetStationListAsync(string.IsNullOrWhiteSpace(keyword) ? null : keyword);
                UpdateStationStats(string.IsNullOrWhiteSpace(keyword)
                    ? allStations
                    : await _stationService.GetStationListAsync());

                // Client-side filter for city and status combos
                var cityFilter   = FilterCodeAt(cboStCity.SelectedIndex, StCityFilterCodes);
                var statusFilter = FilterCodeAt(cboStStatus.SelectedIndex, StStatusFilterCodes);

                var filtered = allStations.Where(s =>
                {
                    bool matchCity   = string.IsNullOrEmpty(cityFilter) || s.City == cityFilter;
                    bool matchStatus = string.IsNullOrEmpty(statusFilter) || s.Status == statusFilter;
                    return matchCity && matchStatus;
                }).ToList();

                _filteredStations = filtered;
                RenderStationsPage();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu trạm dừng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu trạm dừng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isStRefreshing = false;
            }
        }

        private void ChangeStPage(int page)
        {
            if (_isStAdding) return;
            int target = Math.Clamp(page, 1, _stTotalPages);
            if (target == _stCurrentPage) return;
            _stCurrentPage = target;
            RenderStationsPage();
        }

        private void RenderStationsPage()
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling(_filteredStations.Count / (double)StationPageSize));
            _stCurrentPage = Math.Clamp(_stCurrentPage, 1, totalPages);
            _stTotalPages = totalPages;

            var pageItems = _filteredStations
                .Skip((_stCurrentPage - 1) * StationPageSize)
                .Take(StationPageSize);

            dgvStations.Rows.Clear();
            foreach (var s in pageItems)
            {
                int idx = dgvStations.Rows.Add(
                    s.Id,
                    s.StationCode,
                    s.StationName,
                    s.Address,
                    s.City,
                    s.RouteCount,
                    s.Status
                );

                var statusCell = dgvStations.Rows[idx].Cells["colStStatus"];
                statusCell.Style.ForeColor = s.Status == "Active"
                    ? Color.FromArgb(16, 185, 129)
                    : Color.FromArgb(239, 68, 68);
                statusCell.Style.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                dgvStations.Rows[idx].Tag = s;
            }

            UpdateStPageInfo();
        }

        private void UpdateStPageInfo()
        {
            lblStPageInfo.Text = _filteredStations.Count == 0
                ? UiTranslator.Translate("Trang 1/1 • 0 bản ghi")
                : string.Format(UiTranslator.Translate("Trang {0}/{1} • {2} bản ghi"), _stCurrentPage, _stTotalPages, _filteredStations.Count);
            btnStPrevPage.Enabled = _stCurrentPage > 1;
            btnStNextPage.Enabled = _stCurrentPage < _stTotalPages;
        }

        private void dgvStations_SelectionChanged(object? sender, EventArgs e)
        {
            ClearStationErrors();
            if (_isStAdding || dgvStations.SelectedRows.Count == 0) return;

            var row = dgvStations.SelectedRows[0];
            _selectedStId = Convert.ToInt32(row.Cells["colStId"].Value);

            txtStCode.Text = row.Cells["colStCode"].Value?.ToString() ?? "";
            txtStName.Text = row.Cells["colStName"].Value?.ToString() ?? "";
            txtStAddress.Text = row.Cells["colStAddress"].Value?.ToString() ?? "";
            cboStEditCity.Text = row.Cells["colStCity"].Value?.ToString() ?? "Hà Nội";
            cboStEditStatus.SelectedIndex = IndexOfCode(StStatusCodes, row.Cells["colStStatus"].Value?.ToString());

            if (row.Tag is StationListDto dto)
            {
                txtStLatitude.Text = dto.Latitude?.ToString(CultureInfo.InvariantCulture) ?? "";
                txtStLongitude.Text = dto.Longitude?.ToString(CultureInfo.InvariantCulture) ?? "";
            }
            else
            {
                txtStLatitude.Clear();
                txtStLongitude.Clear();
            }

            ClearStationErrors();
        }

        private void StartStAdd()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Station, PermissionAction.Add)) return;

            _isStAdding = true;
            _selectedStId = null;
            txtStCode.Clear();
            txtStName.Clear();
            txtStAddress.Clear();
            txtStLatitude.Clear();
            txtStLongitude.Clear();
            if (cboStEditCity.SelectedIndex < 0 && string.IsNullOrWhiteSpace(cboStEditCity.Text))
                cboStEditCity.SelectedIndex = 0;
            if (cboStEditStatus.SelectedIndex < 0)
                cboStEditStatus.SelectedIndex = 0;
            ClearStationErrors();
            btnStSave.Enabled = true;
            btnStCancel.Enabled = true;
            txtStCode.Focus();
        }

        private void StartStEdit()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Station, PermissionAction.Edit)) return;
            if (_selectedStId == null) return;

            _isStAdding = false;
            ClearStationErrors();
            btnStSave.Enabled = true;
            btnStCancel.Enabled = true;
            txtStCode.Focus();
        }

        private async Task SaveStationAsync()
        {
            if (!ValidateStationInputs(out double? latitude, out double? longitude))
                return;

            string code = txtStCode.Text.Trim();
            string name = txtStName.Text.Trim();
            string city = string.IsNullOrWhiteSpace(cboStEditCity.Text)
                ? "Hà Nội"
                : cboStEditCity.Text.Trim();

            var dto = new StationFormDto
            {
                Id          = _selectedStId ?? 0,
                StationCode = code,
                StationName = name,
                Address     = txtStAddress.Text.Trim(),
                City        = city,
                Status      = CodeAt(StStatusCodes, cboStEditStatus.SelectedIndex, "Active"),
                Latitude    = latitude,
                Longitude   = longitude
            };

            try
            {
                if (_isStAdding)
                {
                    await _stationService.CreateStationAsync(dto);
                    MessageBox.Show("Thêm trạm dừng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnStSave.Enabled = false;
                    _isStAdding = false;
                    ClearStationErrors();
                    await FilterStationsAsync();
                }
                else if (_selectedStId.HasValue)
                {
                    await _stationService.UpdateStationAsync(dto);
                    MessageBox.Show("Cập nhật trạm dừng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnStSave.Enabled = false;
                    ClearStationErrors();
                    await FilterStationsAsync();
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

        private async Task DeleteStationAsync()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Station, PermissionAction.Delete)) return;
            if (_selectedStId == null) return;

            using var confirmDlg = new FrmConfirmDelete(txtStName.Text, "Trạm dừng bến xe");
            if (confirmDlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                await _stationService.DeleteStationAsync(_selectedStId.Value, confirmDlg.IsSoftDelete);
                MessageBox.Show("Xóa trạm dừng thành công!", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _selectedStId = null;
                await FilterStationsAsync();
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

        private void CancelVehEdit()
        {
            _isVehAdding = false;
            _selectedVehId = null;
            _selectedVehRouteId = null;
            txtVehLicense.Clear();
            txtVehManufacturer.Clear();
            cboVehRoute.SelectedIndex = 0;
            var defaultType = VehicleTypeCatalog.FindByName(DefaultVehicleTypeName) ?? VehicleTypeCatalog.All[0];
            cboVehEditType.SelectedItem = defaultType.Name;
            numVehSeats.Value = defaultType.TotalSeats;
            btnVehSave.Enabled = false;
            btnVehCancel.Enabled = false;
            dgvVehicles.ClearSelection();
            ClearVehicleErrors();
        }

        private void CancelStEdit()
        {
            _isStAdding = false;
            _selectedStId = null;
            txtStCode.Clear();
            txtStName.Clear();
            txtStAddress.Clear();
            txtStLatitude.Clear();
            txtStLongitude.Clear();
            btnStSave.Enabled = false;
            btnStCancel.Enabled = false;
            dgvStations.ClearSelection();
            ClearStationErrors();
        }

        // ==========================================
        // VALIDATION VỚI ERRORPROVIDER
        // ==========================================
        private const string ErrVehLicenseRequired = "Vui lòng nhập biển số xe";
        private const string ErrVehLicenseFormat = "Biển số xe không đúng định dạng (vd: 29B-123.45 hoặc 51B-12345)";
        private const string ErrVehSeatsInvalid = "Số ghế phải lớn hơn 0";
        private const string ErrStCodeRequired = "Vui lòng nhập mã trạm";
        private const string ErrStNameRequired = "Vui lòng nhập tên bến xe";
        private const string ErrStLatRange = "Vĩ độ phải từ -90 đến 90";
        private const string ErrStLonRange = "Kinh độ phải từ -180 đến 180";
        private const string ErrStGpsPair = "Vui lòng nhập đủ cả Vĩ độ và Kinh độ, hoặc để trống cả hai";

        private void ClearVehicleErrors()
        {
            errorProviderMain.SetError(txtVehLicense, string.Empty);
            errorProviderMain.SetError(numVehSeats, string.Empty);
        }

        private void ClearStationErrors()
        {
            errorProviderMain.SetError(txtStCode, string.Empty);
            errorProviderMain.SetError(txtStName, string.Empty);
            errorProviderMain.SetError(txtStLatitude, string.Empty);
            errorProviderMain.SetError(txtStLongitude, string.Empty);
        }

        private void ClearAllErrors()
        {
            errorProviderMain.Clear();
        }

        private void txtVehLicense_Validating(object? sender, CancelEventArgs e)
        {
            ValidateVehLicense();
        }

        private void numVehSeats_Validating(object? sender, CancelEventArgs e)
        {
            ValidateVehSeats(out _);
        }

        private bool ValidateVehLicense()
        {
            string plate = txtVehLicense.Text.Trim();
            if (string.IsNullOrWhiteSpace(plate))
            {
                errorProviderMain.SetError(txtVehLicense, ErrVehLicenseRequired);
                return false;
            }

            if (!VehicleManagementService.IsValidLicensePlate(plate))
            {
                errorProviderMain.SetError(txtVehLicense, ErrVehLicenseFormat);
                return false;
            }

            errorProviderMain.SetError(txtVehLicense, string.Empty);
            return true;
        }

        private bool ValidateVehSeats(out int seats)
        {
            string raw = numVehSeats.Text.Trim();
            if (string.IsNullOrWhiteSpace(raw) || !int.TryParse(raw, out seats) || seats <= 0)
            {
                seats = 0;
                errorProviderMain.SetError(numVehSeats, ErrVehSeatsInvalid);
                return false;
            }

            var typeInfo = GetSelectedEditVehicleType();
            if (typeInfo != null && seats != typeInfo.TotalSeats)
            {
                errorProviderMain.SetError(numVehSeats, $"Loại \"{typeInfo.Name}\" phải có đúng {typeInfo.TotalSeats} chỗ");
                return false;
            }

            if (seats >= numVehSeats.Minimum && seats <= numVehSeats.Maximum && numVehSeats.Value != seats)
            {
                numVehSeats.Value = seats;
            }

            errorProviderMain.SetError(numVehSeats, string.Empty);
            return true;
        }

        private bool ValidateVehicleInputs(out int seats)
        {
            bool okLicense = ValidateVehLicense();
            bool okSeats = ValidateVehSeats(out seats);

            if (!okLicense)
            {
                txtVehLicense.Focus();
                return false;
            }

            if (!okSeats)
            {
                numVehSeats.Focus();
                return false;
            }

            return true;
        }

        private void txtStCode_Validating(object? sender, CancelEventArgs e)
        {
            ValidateStCode();
        }

        private void txtStName_Validating(object? sender, CancelEventArgs e)
        {
            ValidateStName();
        }

        private void txtStGps_Validating(object? sender, CancelEventArgs e)
        {
            ValidateStGps(out _, out _);
        }

        private void OnStLatitudeTextChanged(object? sender, EventArgs e)
        {
            errorProviderMain.SetError(txtStLatitude, string.Empty);
            if (string.IsNullOrWhiteSpace(txtStLatitude.Text) && string.IsNullOrWhiteSpace(txtStLongitude.Text))
            {
                errorProviderMain.SetError(txtStLongitude, string.Empty);
            }
        }

        private void OnStLongitudeTextChanged(object? sender, EventArgs e)
        {
            errorProviderMain.SetError(txtStLongitude, string.Empty);
            if (string.IsNullOrWhiteSpace(txtStLatitude.Text) && string.IsNullOrWhiteSpace(txtStLongitude.Text))
            {
                errorProviderMain.SetError(txtStLatitude, string.Empty);
            }
        }

        private bool ValidateStCode()
        {
            if (string.IsNullOrWhiteSpace(txtStCode.Text))
            {
                errorProviderMain.SetError(txtStCode, ErrStCodeRequired);
                return false;
            }

            errorProviderMain.SetError(txtStCode, string.Empty);
            return true;
        }

        private bool ValidateStName()
        {
            if (string.IsNullOrWhiteSpace(txtStName.Text))
            {
                errorProviderMain.SetError(txtStName, ErrStNameRequired);
                return false;
            }

            errorProviderMain.SetError(txtStName, string.Empty);
            return true;
        }

        private static bool TryParseCoordinate(string? input, out double value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(input))
                return false;

            string normalized = input.Trim().Replace(',', '.');
            return double.TryParse(
                normalized,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out value) && !double.IsNaN(value) && !double.IsInfinity(value);
        }

        private bool ValidateStGps(out double? latitude, out double? longitude)
        {
            latitude = null;
            longitude = null;

            string latRaw = txtStLatitude.Text.Trim();
            string lonRaw = txtStLongitude.Text.Trim();
            bool hasLat = !string.IsNullOrEmpty(latRaw);
            bool hasLon = !string.IsNullOrEmpty(lonRaw);

            if (!hasLat && !hasLon)
            {
                errorProviderMain.SetError(txtStLatitude, string.Empty);
                errorProviderMain.SetError(txtStLongitude, string.Empty);
                return true;
            }

            bool latValid = true;
            bool lonValid = true;

            if (hasLat)
            {
                if (!TryParseCoordinate(latRaw, out double lat) || lat < -90 || lat > 90)
                {
                    errorProviderMain.SetError(txtStLatitude, ErrStLatRange);
                    latValid = false;
                }
                else
                {
                    latitude = lat;
                    errorProviderMain.SetError(txtStLatitude, string.Empty);
                }
            }
            else
            {
                errorProviderMain.SetError(txtStLatitude, ErrStGpsPair);
                latValid = false;
            }

            if (hasLon)
            {
                if (!TryParseCoordinate(lonRaw, out double lon) || lon < -180 || lon > 180)
                {
                    errorProviderMain.SetError(txtStLongitude, ErrStLonRange);
                    lonValid = false;
                }
                else
                {
                    longitude = lon;
                    errorProviderMain.SetError(txtStLongitude, string.Empty);
                }
            }
            else
            {
                errorProviderMain.SetError(txtStLongitude, ErrStGpsPair);
                lonValid = false;
            }

            if (!latValid || !lonValid)
            {
                latitude = null;
                longitude = null;
                return false;
            }

            return true;
        }

        private bool ValidateStationInputs(out double? latitude, out double? longitude)
        {
            bool okCode = ValidateStCode();
            bool okName = ValidateStName();
            bool okGps = ValidateStGps(out latitude, out longitude);

            if (!okCode)
            {
                txtStCode.Focus();
                return false;
            }

            if (!okName)
            {
                txtStName.Focus();
                return false;
            }

            if (!okGps)
            {
                if (!string.IsNullOrEmpty(errorProviderMain.GetError(txtStLatitude)))
                    txtStLatitude.Focus();
                else if (!string.IsNullOrEmpty(errorProviderMain.GetError(txtStLongitude)))
                    txtStLongitude.Focus();
                return false;
            }

            return true;
        }

        private async Task ExportVehiclesAsync()
        {
            btnVehExport.Enabled = false;
            try
            {
                using var exportGrid = DataExportHelper.CreateExportGrid(dgvVehicles, _filteredVehicles.Select(v =>
                {
                    string routeName = v.RouteName != null
                        ? $"{v.RouteCode} ({v.RouteName})"
                        : UiTranslator.Translate("Chưa phân công");
                    return new object[]
                    {
                        v.LicensePlate,
                        v.VehicleType,
                        v.TotalSeats,
                        v.Manufacturer ?? UiTranslator.Translate("Chưa rõ"),
                        routeName,
                        LocalizeVehStatus(v.Status)
                    };
                }));
                await DataExportHelper.ExportDataGridViewWithDialogAsync(exportGrid, "DanhSach_PhuongTien");
            }
            finally
            {
                AuthorizationGuard.ApplyControlSecurity(SystemMenus.Vehicle, btnExport: btnVehExport);
            }
        }

        private async Task ExportStationsAsync()
        {
            btnStExport.Enabled = false;
            try
            {
                using var exportGrid = DataExportHelper.CreateExportGrid(dgvStations, _filteredStations.Select(s => new object[]
                {
                    s.StationCode,
                    s.StationName,
                    s.Address,
                    s.City,
                    s.RouteCount,
                    LocalizeStStatus(s.Status)
                }));
                await DataExportHelper.ExportDataGridViewWithDialogAsync(exportGrid, "DanhSach_TramDung");
            }
            finally
            {
                AuthorizationGuard.ApplyControlSecurity(SystemMenus.Station, btnExport: btnStExport);
            }
        }
    }
}
