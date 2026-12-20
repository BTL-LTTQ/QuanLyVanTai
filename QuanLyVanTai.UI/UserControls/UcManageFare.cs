using System.ComponentModel;
using Core.Configs;
using Core.Helpers;
using Core.Security;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using UserSession = Core.Security.UserSession;

namespace QuanLyVanTai.UI.UserControls
{
    public partial class UcManageFare : UserControl
    {
        private readonly RouteManagementService _routeService = new();
        private readonly CancellationTokenSource _lifetimeCts = new();
        private List<RouteFareDto> _fares = [];
        private int? _selectedRouteId;
        private bool _isEditing;
        private bool _isRefreshing;
        private System.Windows.Forms.Timer? _debounceTimer;

        private Label lblStatTotal = new();
        private Label lblStatActive = new();
        private Label lblStatMin = new();
        private Label lblStatMax = new();

        public UcManageFare()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
            {
                return;
            }

            if (!AuthorizationGuard.GuardFormAccess(this, SystemMenus.TicketFare))
                return;

            SetupRuntimeUi();
            WireEvents();
            ApplySecurity();
            CultureHelper.CultureChanged += OnCultureChanged;

            Disposed += (_, _) =>
            {
                CultureHelper.CultureChanged -= OnCultureChanged;
                _debounceTimer?.Stop();
                _lifetimeCts.Cancel();
            };

            _ = RefreshFaresAsync();
        }

        private void SetupRuntimeUi()
        {
            Font = ThemeConfig.MainFont;
            BackColor = ThemeConfig.BackgroundColor;
            // Tắt mnemonic để dấu & trong "Cự Ly & Thời Gian Chạy:" hiển thị đúng
            lblDistanceHours.UseMnemonic = false;

            pnlStats.Controls.Clear();
            pnlStats.Controls.AddRange([
                CreateStatCard("🛣️ Tổng tuyến", "0", Color.FromArgb(234, 88, 12), 0, out lblStatTotal),
                CreateStatCard("✅ Đang khai thác", "0", Color.FromArgb(16, 185, 129), 230, out lblStatActive),
                CreateStatCard("📉 Giá thấp nhất", "0 đ", Color.FromArgb(14, 165, 233), 460, out lblStatMin),
                CreateStatCard("📈 Giá cao nhất", "0 đ", Color.FromArgb(245, 158, 11), 690, out lblStatMax)
            ]);

            cboStatusFilter.Items.Clear();
            cboStatusFilter.Items.AddRange(["Tất cả", "Đang khai thác", "Tạm ngưng"]);
            cboStatusFilter.SelectedIndex = 0;

            cboDetailStatus.Items.Clear();
            cboDetailStatus.Items.AddRange(["Đang khai thác", "Tạm ngưng"]);
            cboDetailStatus.SelectedIndex = 0;

            ThemeConfig.StyleActionBar(flpDetailButtons);
            ThemeConfig.StyleButton(btnRefresh, ButtonRole.Secondary, IconChar.RotateLeft);
            ThemeConfig.StyleButton(btnExport, ButtonRole.Outline, IconChar.FileExcel);
            ThemeConfig.StyleButton(btnEditFare, ButtonRole.Warning, IconChar.PenToSquare);
            ThemeConfig.StyleButton(btnSaveFare, ButtonRole.Primary, IconChar.FloppyDisk);
            ThemeConfig.StyleButton(btnCancelEdit, ButtonRole.Secondary, IconChar.Xmark);

            if (dgvFares.Columns.Count == 0)
            {
                dgvFares.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "ID", Visible = false });
                dgvFares.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRouteCode", HeaderText = "Mã Tuyến", FillWeight = 85, MinimumWidth = 90, DefaultCellStyle = { Font = new Font("Segoe UI", 9F, FontStyle.Bold) } });
                dgvFares.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRouteName", HeaderText = "Tuyến Đường", FillWeight = 190, MinimumWidth = 170 });
                dgvFares.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDistance", HeaderText = "Cự Ly (km)", FillWeight = 75, MinimumWidth = 80, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
                dgvFares.Columns.Add(new DataGridViewTextBoxColumn { Name = "colHours", HeaderText = "Giờ Chạy", FillWeight = 70, MinimumWidth = 75, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
                dgvFares.Columns.Add(new DataGridViewTextBoxColumn { Name = "colBasePrice", HeaderText = "Giá Niêm Yết (đ)", FillWeight = 115, MinimumWidth = 120, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(16, 124, 65) } });
                dgvFares.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPricePerKm", HeaderText = "Đơn Giá/km", FillWeight = 85, MinimumWidth = 90, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
                dgvFares.Columns.Add(new DataGridViewTextBoxColumn { Name = "colVehicles", HeaderText = "Số Xe", FillWeight = 55, MinimumWidth = 60, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
                dgvFares.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStatus", HeaderText = "Trạng Thái", FillWeight = 85, MinimumWidth = 90, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
            }

            ThemeConfig.StyleDataGridView(dgvFares);
            DataGridViewHighlightHelper.AttachSearchHighlighter(dgvFares, () => txtKeyword.Text);
            SetDetailMode(isEditing: false);
        }

        private Panel CreateStatCard(string title, string value, Color accent, int leftOffset, out Label lblVal)
        {
            var card = new Panel
            {
                BackColor = Color.White,
                Location = new Point(20 + leftOffset, 10),
                Size = new Size(216, 72),
                Padding = new Padding(12, 8, 12, 8)
            };

            var bar = new Panel
            {
                BackColor = accent,
                Dock = DockStyle.Left,
                Width = 5
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(14, 10),
                AutoSize = true
            };

            lblVal = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = accent,
                Location = new Point(14, 34),
                AutoSize = true
            };

            card.Controls.Add(lblVal);
            card.Controls.Add(lblTitle);
            card.Controls.Add(bar);
            return card;
        }

        private void WireEvents()
        {
            _debounceTimer = new System.Windows.Forms.Timer { Interval = 280 };
            _debounceTimer.Tick += async (_, _) =>
            {
                _debounceTimer.Stop();
                await RefreshFaresAsync();
            };

            txtKeyword.TextChanged += (_, _) =>
            {
                _debounceTimer?.Stop();
                _debounceTimer?.Start();
            };
            cboStatusFilter.SelectedIndexChanged += async (_, _) => await RefreshFaresAsync();
            btnRefresh.Click += async (_, _) => await RefreshFaresAsync();
            btnExport.Click += async (_, _) => await ExportAsync();
            dgvFares.SelectionChanged += DgvFares_SelectionChanged;
            dgvFares.CellFormatting += DgvFares_CellFormatting;

            numBasePrice.ValueChanged += (_, _) =>
            {
                UpdateComputedPricePerKm();
                if (_isEditing) ValidateBasePrice();
            };

            btnEditFare.Click += (_, _) => StartEdit();
            btnSaveFare.Click += async (_, _) => await SaveFareAsync();
            btnCancelEdit.Click += (_, _) => CancelEdit();
        }

        private void ApplySecurity()
        {
            AuthorizationGuard.ApplyControlSecurity(SystemMenus.TicketFare, btnExport: btnExport);
            SetDetailMode(_isEditing);
        }

        private async Task RefreshFaresAsync()
        {
            if (_isRefreshing || IsDisposed || _lifetimeCts.IsCancellationRequested)
                return;

            _isRefreshing = true;
            try
            {
                string? keyword = txtKeyword.Text.Trim();
                // Đọc mã trạng thái theo vị trí combo để không phụ thuộc chữ hiển thị (bị dịch khi đổi ngôn ngữ)
                string? status = cboStatusFilter.SelectedIndex switch
                {
                    1 => "Active",
                    2 => "Suspended",
                    _ => null
                };
                var list = await _routeService.GetFareTableAsync(keyword, status);
                if (IsDisposed || _lifetimeCts.IsCancellationRequested || dgvFares.IsDisposed || dgvFares.Columns.Count == 0)
                    return;

                _fares = list;
                dgvFares.Rows.Clear();

                foreach (var f in list)
                {
                    int rowIdx = dgvFares.Rows.Add(
                        f.Id,
                        f.RouteCode,
                        f.RouteName,
                        $"{f.DistanceKm:N0}",
                        $"{f.EstimatedHours:0.#}h",
                        $"{f.BasePrice:N0}",
                        $"{f.PricePerKm:N0}",
                        f.VehicleCount,
                        f.Status == "Active" ? "Đang khai thác" : "Tạm ngưng"
                    );
                    dgvFares.Rows[rowIdx].Tag = f.Id;
                }

                lblStatTotal.Text = list.Count.ToString();
                lblStatActive.Text = list.Count(r => r.Status == "Active").ToString();
                UpdateFareRangeStats();

                if (_selectedRouteId.HasValue)
                {
                    SelectRowById(_selectedRouteId.Value);
                }
                else if (dgvFares.Rows.Count > 0)
                {
                    dgvFares.Rows[0].Selected = true;
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show(string.Format(UiTranslator.Translate("Lỗi tải bảng giá vé: {0}"), ex.Message),
                        UiTranslator.Translate("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private void DgvFares_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvFares.Columns[e.ColumnIndex].Name == "colStatus" && e.Value is string status)
            {
                if (status == "Đang khai thác")
                {
                    e.CellStyle!.ForeColor = Color.FromArgb(22, 101, 52);
                    e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
                }
                else
                {
                    e.CellStyle!.ForeColor = Color.FromArgb(185, 28, 28);
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                }

                string localized = UiTranslator.Translate(status);
                if (localized != status)
                {
                    e.Value = localized;
                    e.FormattingApplied = true;
                }
            }
        }

        private void UpdateFareRangeStats()
        {
            lblStatMin.Text = _fares.Count > 0
                ? string.Format(UiTranslator.Translate("{0:N0} đ"), _fares.Min(r => r.BasePrice))
                : UiTranslator.Translate("0 đ");
            lblStatMax.Text = _fares.Count > 0
                ? string.Format(UiTranslator.Translate("{0:N0} đ"), _fares.Max(r => r.BasePrice))
                : UiTranslator.Translate("0 đ");
        }

        private void OnCultureChanged()
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                Invoke(new Action(OnCultureChanged));
                return;
            }
            dgvFares.Invalidate();
            UpdateFareRangeStats();
            if (!_isEditing)
                DgvFares_SelectionChanged(null, EventArgs.Empty);
            else
                UpdateComputedPricePerKm();
        }

        private void DgvFares_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isEditing || dgvFares.SelectedRows.Count == 0)
                return;

            if (dgvFares.SelectedRows[0].Cells["colId"].Value is not int routeId)
                return;

            var fare = _fares.FirstOrDefault(f => f.Id == routeId);
            if (fare == null)
                return;

            _selectedRouteId = fare.Id;
            txtRouteCode.Text = fare.RouteCode;
            txtRouteName.Text = fare.RouteName;
            txtDistanceHours.Text = string.Format(
                UiTranslator.Translate("{0:N0} km  •  {1:0.#} giờ"),
                fare.DistanceKm, fare.EstimatedHours);
            numBasePrice.Value = Math.Clamp(fare.BasePrice, numBasePrice.Minimum, numBasePrice.Maximum);
            cboDetailStatus.SelectedIndex = fare.Status == "Suspended" ? 1 : 0;
            UpdateComputedPricePerKm();
            SetDetailMode(isEditing: false);
        }

        private void UpdateComputedPricePerKm()
        {
            var current = _fares.FirstOrDefault(f => f.Id == _selectedRouteId);
            if (current != null && current.DistanceKm > 0)
            {
                decimal perKm = Math.Round(numBasePrice.Value / current.DistanceKm, 0);
                txtPricePerKm.Text = string.Format(UiTranslator.Translate("{0:N0} VNĐ/km"), perKm);
            }
            else
            {
                txtPricePerKm.Text = "—";
            }
        }

        private void SetDetailMode(bool isEditing)
        {
            _isEditing = isEditing;
            bool canEdit = UserSession.HasPermission(SystemMenus.TicketFare, PermissionAction.Edit);

            numBasePrice.Enabled = isEditing;
            cboDetailStatus.Enabled = isEditing;
            btnEditFare.Enabled = !isEditing && _selectedRouteId.HasValue && canEdit;
            btnSaveFare.Enabled = isEditing;
            btnCancelEdit.Enabled = isEditing;
            dgvFares.Enabled = !isEditing;
        }

        private void StartEdit()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.TicketFare, PermissionAction.Edit))
                return;

            if (!_selectedRouteId.HasValue)
            {
                MessageBox.Show(UiTranslator.Translate("Vui lòng chọn tuyến xe cần điều chỉnh giá vé."),
                    UiTranslator.Translate("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            errorProviderMain.Clear();
            SetDetailMode(isEditing: true);
            numBasePrice.Focus();
        }

        private void CancelEdit()
        {
            errorProviderMain.Clear();
            SetDetailMode(isEditing: false);
            DgvFares_SelectionChanged(null, EventArgs.Empty);
        }

        private bool ValidateBasePrice()
        {
            if (numBasePrice.Value <= 0)
            {
                errorProviderMain.SetError(numBasePrice, UiTranslator.Translate("Giá vé niêm yết phải lớn hơn 0 VNĐ."));
                return false;
            }

            errorProviderMain.SetError(numBasePrice, string.Empty);
            return true;
        }

        private async Task SaveFareAsync()
        {
            if (!_selectedRouteId.HasValue)
                return;

            if (!AuthorizationGuard.CheckAccess(SystemMenus.TicketFare, PermissionAction.Edit))
                return;

            if (!ValidateBasePrice())
            {
                numBasePrice.Focus();
                return;
            }

            try
            {
                btnSaveFare.Enabled = false;
                string? status = cboDetailStatus.SelectedIndex == 1 ? "Suspended" : "Active";
                string updatedBy = string.IsNullOrWhiteSpace(UserSession.CurrentUsername) ? "quanly" : UserSession.CurrentUsername;

                var updated = await _routeService.UpdateRouteFareAsync(_selectedRouteId.Value, numBasePrice.Value, status, updatedBy);
                errorProviderMain.Clear();
                MessageBox.Show(
                    string.Format(UiTranslator.Translate("Đã cập nhật giá vé tuyến {0} ({1}) thành {2:N0} VNĐ."),
                        updated.RouteCode, updated.RouteName, updated.BasePrice),
                    UiTranslator.Translate("Cập Nhật Thành Công"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                SetDetailMode(isEditing: false);
                await RefreshFaresAsync();
                SelectRowById(updated.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(UiTranslator.Translate("Không thể lưu giá vé mới: {0}"), ex.Message),
                    UiTranslator.Translate("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetDetailMode(isEditing: true);
            }
        }

        private void SelectRowById(int routeId)
        {
            foreach (DataGridViewRow row in dgvFares.Rows)
            {
                if (row.Cells["colId"].Value is int id && id == routeId)
                {
                    row.Selected = true;
                    dgvFares.CurrentCell = row.Cells["colRouteCode"];
                    break;
                }
            }
        }

        private async Task ExportAsync()
        {
            btnExport.Enabled = false;
            try
            {
                await DataExportHelper.ExportDataGridViewWithDialogAsync(dgvFares, "BangGiaVe_TuyenXe");
            }
            finally
            {
                AuthorizationGuard.ApplyControlSecurity(SystemMenus.TicketFare, btnExport: btnExport);
            }
        }
    }
}
