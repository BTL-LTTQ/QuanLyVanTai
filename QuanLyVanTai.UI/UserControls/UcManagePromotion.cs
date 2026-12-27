using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Core.Configs;
using Core.Helpers;
using Core.Security;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL.Models;
using QuanLyVanTai.UI.Utils;
using UserSession = Core.Security.UserSession;

namespace QuanLyVanTai.UI.UserControls
{
    public partial class UcManagePromotion : UserControl
    {
        private sealed record ComboOption(int Index, string Value, string Text);

        private static readonly string[] FilterStatusValues = { "Tất cả trạng thái", PromotionService.StatusActive, PromotionService.StatusEnded };
        private static readonly string[] DiscountTypeValues = { PromotionService.TypePercent, PromotionService.TypeFixedAmount };
        private static readonly string[] DetailStatusValues = { PromotionService.StatusActive, PromotionService.StatusEnded };

        private readonly AuditLogService _auditLogService = new();
        private readonly PromotionService _promotionService = new();
        private bool _canAddPromotion;
        private bool _canEditPromotion;
        private bool _canDeletePromotion;
        private bool _isAdding;
        private bool _isEditing;
        private bool _isBindingCombos;
        private bool _isPopulatingDetail;
        private int? _selectedPromotionId;

        private Label lblStatTotal = null!;
        private Label lblStatActive = null!;
        private Label lblStatEnded = null!;

        public UcManagePromotion()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode)
            {
                return;
            }

            if (!AuthorizationGuard.GuardFormAccess(this, SystemMenus.Promotion))
                return;

            ThemeConfig.StyleDataGridView(dgvKhuyenMai, rowHeight: 46, headerHeight: 46);
            ThemeConfig.StyleSuccessButton(btnThemKhuyenMai, IconChar.Plus);
            BuildStatCards();
            RefreshLocalizedCombos(resetSelection: true);
            WireEvents();
            ApplyPromotionRoleUi();
            this.Load += UcManagePromotion_Load;

            CultureHelper.CultureChanged += OnCultureChanged;
            Disposed += (_, _) => CultureHelper.CultureChanged -= OnCultureChanged;

            UpdatePromotionStats();

            // Ô nhập liệu dãn ra viền panel chi tiết khi kéo SplitContainer.
            DetailLayoutHelper.StretchFull(pnlDetail,
                txtDetailMa, txtDetailTen, cboDetailLoai, txtDetailGiaTri,
                cboDetailTrangThai, flpDetailActions);
            DetailLayoutHelper.StretchRow(pnlDetail, 17,
                (dtpDetailTuNgay, 18), (dtpDetailDenNgay, 195));

            SetDetailMode(false);
        }

        private void RefreshLocalizedCombos(bool resetSelection = false)
        {
            int filterIdx = resetSelection || cboTrangThai.SelectedIndex < 0 ? 0 : cboTrangThai.SelectedIndex;
            int typeIdx = resetSelection || cboDetailLoai.SelectedIndex < 0 ? 0 : cboDetailLoai.SelectedIndex;
            int statusIdx = resetSelection || cboDetailTrangThai.SelectedIndex < 0 ? 0 : cboDetailTrangThai.SelectedIndex;

            _isBindingCombos = true;
            try
            {
                BindCombo(cboTrangThai, FilterStatusValues, filterIdx);
                BindCombo(cboDetailLoai, DiscountTypeValues, typeIdx);
                BindCombo(cboDetailTrangThai, DetailStatusValues, statusIdx);
            }
            finally
            {
                _isBindingCombos = false;
            }
        }

        private static void BindCombo(ComboBox combo, string[] values, int selectedIndex)
        {
            combo.DisplayMember = nameof(ComboOption.Text);
            combo.ValueMember = nameof(ComboOption.Value);
            combo.DataSource = values
                .Select((val, idx) => new ComboOption(idx, val, UiTranslator.Translate(val)))
                .ToList();
            combo.SelectedIndex = Math.Clamp(selectedIndex, 0, values.Length - 1);
        }

        private void WireEvents()
        {
            btnThemKhuyenMai.Click += BtnThemKhuyenMai_Click;
            btnSua.Click += BtnSua_Click;
            btnLuu.Click += BtnLuu_Click;
            btnHuy.Click += BtnHuy_Click;
            btnXoa.Click += BtnXoa_Click;

            txtKeyword.TextChanged += (_, _) => ApplyPromotionFilter();
            cboTrangThai.SelectedIndexChanged += (_, _) =>
            {
                if (!_isBindingCombos) ApplyPromotionFilter();
            };
            dgvKhuyenMai.SelectionChanged += DgvKhuyenMai_SelectionChanged;
            dgvKhuyenMai.CellFormatting += DgvKhuyenMai_CellFormatting;

            // Validation trực quan với ErrorProvider khi rời ô hoặc đang sửa
            txtDetailMa.Validating += (_, _) => ValidateDetailMa();
            txtDetailMa.TextChanged += (_, _) =>
            {
                if ((_isAdding || _isEditing) && !_isPopulatingDetail)
                    errorProviderMain.SetError(txtDetailMa, string.Empty);
            };

            txtDetailTen.Validating += (_, _) => ValidateDetailTen();
            txtDetailTen.TextChanged += (_, _) =>
            {
                if ((_isAdding || _isEditing) && !_isPopulatingDetail)
                    errorProviderMain.SetError(txtDetailTen, string.Empty);
            };

            txtDetailGiaTri.Validating += (_, _) => ValidateDetailGiaTri();
            txtDetailGiaTri.TextChanged += (_, _) =>
            {
                if ((_isAdding || _isEditing) && !_isPopulatingDetail)
                    ValidateDetailGiaTri();
            };

            cboDetailLoai.SelectedIndexChanged += (_, _) =>
            {
                if (_isBindingCombos || _isPopulatingDetail) return;
                UpdateValuePlaceholder();
                if (_isAdding || _isEditing)
                    ValidateDetailGiaTri();
            };

            dtpDetailTuNgay.ValueChanged += (_, _) =>
            {
                if (!_isPopulatingDetail && (_isAdding || _isEditing))
                    ValidateDetailPeriod();
            };

            dtpDetailDenNgay.ValueChanged += (_, _) =>
            {
                if (!_isPopulatingDetail && (_isAdding || _isEditing))
                {
                    ValidateDetailPeriod();
                    AutoUpdateStatusFromEndDate();
                }
            };
            dtpDetailDenNgay.Validating += (_, _) => ValidateDetailPeriod();

            cboDetailTrangThai.SelectedIndexChanged += (_, _) =>
            {
                if (_isBindingCombos || _isPopulatingDetail || (!_isAdding && !_isEditing))
                    return;
                // Không cho chọn lại "Đang áp dụng" nếu ngày kết thúc đã ở quá khứ
                if (cboDetailTrangThai.SelectedIndex == 0 && dtpDetailDenNgay.Value.Date < DateTime.Today)
                {
                    errorProviderMain.SetError(cboDetailTrangThai,
                        UiTranslator.Translate("Ngày kết thúc đã ở quá khứ, trạng thái tự động chuyển sang Đã kết thúc."));
                    AutoUpdateStatusFromEndDate();
                }
                else
                {
                    errorProviderMain.SetError(cboDetailTrangThai, string.Empty);
                }
            };
        }

        private void UpdateValuePlaceholder()
        {
            txtDetailGiaTri.PlaceholderText = cboDetailLoai.SelectedIndex == 1
                ? "VD: 50000 hoặc 50.000"
                : "VD: 10% hoặc 12.5";
        }

        private void AutoUpdateStatusFromEndDate()
        {
            string effective = PromotionService.ResolveEffectiveStatus(
                dtpDetailDenNgay.Value.Date,
                cboDetailTrangThai.SelectedIndex == 1 ? PromotionService.StatusEnded : PromotionService.StatusActive);

            int targetIndex = effective == PromotionService.StatusEnded ? 1 : 0;
            if (cboDetailTrangThai.SelectedIndex != targetIndex)
            {
                _isBindingCombos = true;
                try
                {
                    cboDetailTrangThai.SelectedIndex = targetIndex;
                }
                finally
                {
                    _isBindingCombos = false;
                }
            }

            if (dtpDetailDenNgay.Value.Date >= DateTime.Today)
            {
                errorProviderMain.SetError(cboDetailTrangThai, string.Empty);
            }
        }

        private void BuildStatCards()
        {
            pnlStats.Controls.Clear();
            pnlStats.Controls.Add(CreateStatCard("🎁 Tổng chương trình", "0", Color.FromArgb(234, 88, 12), 0, out lblStatTotal));
            pnlStats.Controls.Add(CreateStatCard("✅ Đang áp dụng", "0", Color.FromArgb(16, 185, 129), 230, out lblStatActive));
            pnlStats.Controls.Add(CreateStatCard("⛔ Đã kết thúc", "0", Color.FromArgb(239, 68, 68), 460, out lblStatEnded));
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

        private void UpdatePromotionStats()
        {
            if (lblStatTotal == null)
                return;

            int total = dgvKhuyenMai.Rows.Count;
            int active = 0;
            foreach (DataGridViewRow row in dgvKhuyenMai.Rows)
            {
                if (row.Cells[ColTrangThai.Name].Value?.ToString() == PromotionService.StatusActive)
                    active++;
            }

            lblStatTotal.Text = total.ToString();
            lblStatActive.Text = active.ToString();
            lblStatEnded.Text = (total - active).ToString();
        }

        private void DgvKhuyenMai_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string colName = dgvKhuyenMai.Columns[e.ColumnIndex].Name;
            if ((colName == colLoai.Name || colName == ColTrangThai.Name) && e.Value is string raw)
            {
                string localized = UiTranslator.Translate(raw);
                if (localized != raw)
                {
                    e.Value = localized;
                    e.FormattingApplied = true;
                }
            }
        }

        private void OnCultureChanged()
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(OnCultureChanged));
                return;
            }

            UiTranslator.Apply(this);
            RefreshLocalizedCombos();
            dgvKhuyenMai.Invalidate();
        }

        private void ApplyPromotionFilter()
        {
            string keyword = txtKeyword.Text.Trim();
            // Lọc theo vị trí combo để không phụ thuộc chữ hiển thị (bị dịch khi đổi ngôn ngữ)
            string? statusFilter = cboTrangThai.SelectedIndex switch
            {
                1 => PromotionService.StatusActive,
                2 => PromotionService.StatusEnded,
                _ => null
            };

            foreach (DataGridViewRow row in dgvKhuyenMai.Rows)
            {
                string ten = row.Cells[colTen.Name].Value?.ToString() ?? "";
                string ma = row.Cells[colMa.Name].Value?.ToString() ?? "";
                string trangThai = row.Cells[ColTrangThai.Name].Value?.ToString() ?? "";

                bool matchKeyword = keyword.Length == 0 ||
                    ten.Contains(keyword, StringComparison.CurrentCultureIgnoreCase) ||
                    ma.Contains(keyword, StringComparison.CurrentCultureIgnoreCase);
                bool matchStatus = statusFilter == null || trangThai == statusFilter;

                row.Visible = matchKeyword && matchStatus;
            }
        }

        // ==========================================
        // TẢI DỮ LIỆU TỪ DATABASE
        // ==========================================
        private async void UcManagePromotion_Load(object? sender, EventArgs e)
        {
            if (!AuthorizationGuard.GuardFormAccess(this, SystemMenus.Promotion))
                return;
            ApplyPromotionRoleUi();

            try
            {
                await LoadPromotionsAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show(string.Format(UiTranslator.Translate("Không tải được danh sách khuyến mãi: {0}"), ex.Message),
                        UiTranslator.Translate("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadPromotionsAsync()
        {
            var promotions = await _promotionService.GetPromotionListAsync();

            if (dgvKhuyenMai.IsDisposed || dgvKhuyenMai.Columns.Count == 0)
                return;

            dgvKhuyenMai.Rows.Clear();
            foreach (var p in promotions)
            {
                string displayStatus = PromotionService.ResolveEffectiveStatus(p.EndDate, p.Status);
                int idx = dgvKhuyenMai.Rows.Add(
                    p.Code ?? "",
                    p.Name,
                    p.DiscountType,
                    p.DiscountValue,
                    $"{p.StartDate:dd/MM/yyyy} - {p.EndDate:dd/MM/yyyy}",
                    displayStatus);
                dgvKhuyenMai.Rows[idx].Tag = p.Id;
            }

            UpdatePromotionStats();
            ApplyPromotionFilter();
        }

        private void ApplyPromotionRoleUi()
        {
            _canAddPromotion = UserSession.HasPermission(SystemMenus.Promotion, PermissionAction.Add);
            _canEditPromotion = UserSession.HasPermission(SystemMenus.Promotion, PermissionAction.Edit);
            _canDeletePromotion = UserSession.HasPermission(SystemMenus.Promotion, PermissionAction.Delete);
            AuthorizationGuard.ApplyControlSecurity(
                SystemMenus.Promotion,
                btnThemKhuyenMai,
                hideWhenDenied: true);
            SetDetailMode(_isAdding || _isEditing);
        }

        // ==========================================
        // DETAIL PANEL (giống màn Quản lý vé)
        // ==========================================
        private void DgvKhuyenMai_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isAdding || _isEditing)
                return;

            if (dgvKhuyenMai.SelectedRows.Count == 0)
            {
                _selectedPromotionId = null;
                ClearDetailInputs();
                SetDetailMode(false);
                return;
            }

            var row = dgvKhuyenMai.SelectedRows[0];
            _selectedPromotionId = row.Tag is int id ? id : null;
            FillDetailFromRow(row);
            SetDetailMode(false);
        }

        private void FillDetailFromRow(DataGridViewRow row)
        {
            _isPopulatingDetail = true;
            try
            {
                txtDetailMa.Text = row.Cells[colMa.Name].Value?.ToString() ?? "";
                txtDetailTen.Text = row.Cells[colTen.Name].Value?.ToString() ?? "";
                cboDetailLoai.SelectedIndex = PromotionService.IsFixedAmountType(row.Cells[colLoai.Name].Value?.ToString()) ? 1 : 0;
                txtDetailGiaTri.Text = row.Cells[colGiaTri.Name].Value?.ToString() ?? "";
                ParsePeriod(row.Cells[colThoiGian.Name].Value?.ToString(), out DateTime tuNgay, out DateTime denNgay);
                dtpDetailTuNgay.Value = tuNgay;
                dtpDetailDenNgay.Value = denNgay;
                cboDetailTrangThai.SelectedIndex = row.Cells[ColTrangThai.Name].Value?.ToString() == PromotionService.StatusEnded ? 1 : 0;
                UpdateValuePlaceholder();
            }
            finally
            {
                _isPopulatingDetail = false;
            }
        }

        private static void ParsePeriod(string? text, out DateTime tuNgay, out DateTime denNgay)
        {
            tuNgay = DateTime.Today;
            denNgay = DateTime.Today;
            if (string.IsNullOrWhiteSpace(text))
                return;

            var parts = text.Split(" - ", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 0 && DateTime.TryParseExact(parts[0], "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedTu))
                tuNgay = parsedTu;

            if (parts.Length > 1 && DateTime.TryParseExact(parts[1], "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDen))
                denNgay = parsedDen;
        }

        private void SetDetailMode(bool editing)
        {
            bool fieldsEnabled = editing;

            if (!fieldsEnabled)
                errorProviderMain.Clear();

            txtDetailMa.ReadOnly = !fieldsEnabled;
            txtDetailTen.ReadOnly = !fieldsEnabled;
            cboDetailLoai.Enabled = fieldsEnabled;
            txtDetailGiaTri.ReadOnly = !fieldsEnabled;
            dtpDetailTuNgay.Enabled = fieldsEnabled;
            dtpDetailDenNgay.Enabled = fieldsEnabled;
            cboDetailTrangThai.Enabled = fieldsEnabled;

            btnThemKhuyenMai.Enabled = !fieldsEnabled && _canAddPromotion;
            btnSua.Enabled = !fieldsEnabled && _selectedPromotionId.HasValue && _canEditPromotion;
            btnLuu.Enabled = fieldsEnabled;
            btnHuy.Enabled = fieldsEnabled;
            btnXoa.Enabled = !fieldsEnabled && _selectedPromotionId.HasValue && _canDeletePromotion;
            dgvKhuyenMai.Enabled = !fieldsEnabled;
        }

        private bool ValidateDetailMa()
        {
            if (!_isAdding && !_isEditing)
                return true;

            string ma = txtDetailMa.Text.Trim().ToUpperInvariant();
            if (ma.Length == 0)
            {
                errorProviderMain.SetError(txtDetailMa, UiTranslator.Translate("Vui lòng nhập mã khuyến mãi."));
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(ma, "^[A-Z0-9]+$"))
            {
                errorProviderMain.SetError(txtDetailMa, UiTranslator.Translate("Mã chỉ gồm chữ không dấu và số (VD: TET2026)."));
                return false;
            }

            errorProviderMain.SetError(txtDetailMa, string.Empty);
            return true;
        }

        private bool ValidateDetailTen()
        {
            if (!_isAdding && !_isEditing)
                return true;

            if (string.IsNullOrWhiteSpace(txtDetailTen.Text))
            {
                errorProviderMain.SetError(txtDetailTen, UiTranslator.Translate("Vui lòng nhập tên chương trình khuyến mãi."));
                return false;
            }

            errorProviderMain.SetError(txtDetailTen, string.Empty);
            return true;
        }

        private bool ValidateDetailGiaTri()
        {
            if (!_isAdding && !_isEditing)
                return true;

            bool isPercent = cboDetailLoai.SelectedIndex != 1;
            if (!PromotionService.TryValidateDiscountValue(
                    txtDetailGiaTri.Text, isPercent, out _, out _, out string errMsg))
            {
                errorProviderMain.SetError(txtDetailGiaTri, UiTranslator.Translate(errMsg));
                return false;
            }

            errorProviderMain.SetError(txtDetailGiaTri, string.Empty);
            return true;
        }

        private bool ValidateDetailPeriod()
        {
            if (!_isAdding && !_isEditing)
                return true;

            if (dtpDetailDenNgay.Value.Date < dtpDetailTuNgay.Value.Date)
            {
                errorProviderMain.SetError(dtpDetailDenNgay, UiTranslator.Translate("Ngày kết thúc phải sau hoặc bằng ngày bắt đầu."));
                return false;
            }

            errorProviderMain.SetError(dtpDetailDenNgay, string.Empty);
            return true;
        }

        private void ClearDetailInputs()
        {
            _isPopulatingDetail = true;
            try
            {
                txtDetailMa.Text = "";
                txtDetailTen.Text = "";
                cboDetailLoai.SelectedIndex = 0;
                txtDetailGiaTri.Text = "";
                dtpDetailTuNgay.Value = DateTime.Today;
                dtpDetailDenNgay.Value = DateTime.Today.AddDays(30);
                cboDetailTrangThai.SelectedIndex = 0;
                UpdateValuePlaceholder();
            }
            finally
            {
                _isPopulatingDetail = false;
            }
        }

        private void BtnThemKhuyenMai_Click(object? sender, EventArgs e)
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Promotion, PermissionAction.Add))
                return;

            _isAdding = true;
            _isEditing = false;
            _selectedPromotionId = null;
            dgvKhuyenMai.ClearSelection();

            lblDetailTitle.Text = "THÊM KHUYẾN MÃI MỚI";
            ClearDetailInputs();
            SetDetailMode(true);
            txtDetailMa.Focus();
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Promotion, PermissionAction.Edit))
                return;

            if (!_selectedPromotionId.HasValue)
                return;

            _isAdding = false;
            _isEditing = true;
            lblDetailTitle.Text = "SỬA KHUYẾN MÃI";
            SetDetailMode(true);
            txtDetailTen.Focus();
        }

        private async void BtnLuu_Click(object? sender, EventArgs e)
        {
            if (!_isAdding && !_isEditing)
                return;

            if (_isAdding && !AuthorizationGuard.CheckAccess(SystemMenus.Promotion, PermissionAction.Add))
                return;
            if (_isEditing && !AuthorizationGuard.CheckAccess(SystemMenus.Promotion, PermissionAction.Edit))
                return;

            bool maHopLe = ValidateDetailMa();
            bool tenHopLe = ValidateDetailTen();
            bool giaTriHopLe = ValidateDetailGiaTri();
            bool thoiGianHopLe = ValidateDetailPeriod();

            if (!maHopLe)
                txtDetailMa.Focus();
            else if (!tenHopLe)
                txtDetailTen.Focus();
            else if (!giaTriHopLe)
                txtDetailGiaTri.Focus();
            else if (!thoiGianHopLe)
                dtpDetailDenNgay.Focus();

            if (!maHopLe || !tenHopLe || !giaTriHopLe || !thoiGianHopLe)
                return;

            bool isPercent = cboDetailLoai.SelectedIndex != 1;
            PromotionService.TryValidateDiscountValue(
                txtDetailGiaTri.Text, isPercent, out _, out string normalizedGiaTri, out _);

            string ma = txtDetailMa.Text.Trim().ToUpperInvariant();
            string ten = txtDetailTen.Text.Trim();
            string requestedStatus = cboDetailTrangThai.SelectedIndex == 1
                ? PromotionService.StatusEnded
                : PromotionService.StatusActive;
            string effectiveStatus = PromotionService.ResolveEffectiveStatus(dtpDetailDenNgay.Value.Date, requestedStatus);

            var promotion = new Promotion
            {
                Id = _selectedPromotionId ?? 0,
                Code = ma,
                Name = ten,
                // Lưu mã loại/trạng thái & giá trị chuẩn hóa (không phụ thuộc ngôn ngữ hiển thị)
                DiscountType = isPercent ? PromotionService.TypePercent : PromotionService.TypeFixedAmount,
                DiscountValue = normalizedGiaTri,
                StartDate = dtpDetailTuNgay.Value.Date,
                EndDate = dtpDetailDenNgay.Value.Date,
                Status = effectiveStatus
            };

            try
            {
                if (_isAdding)
                {
                    var (ok, msg, created) = await _promotionService.CreatePromotionAsync(promotion);
                    if (!ok)
                    {
                        if (msg.Contains("Mã khuyến mãi", StringComparison.OrdinalIgnoreCase))
                        {
                            errorProviderMain.SetError(txtDetailMa, msg);
                            txtDetailMa.Focus();
                        }
                        MessageBox.Show(msg, UiTranslator.Translate("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _selectedPromotionId = created!.Id;
                    _ = WriteAuditTrailAsync("Thêm", created.Id.ToString(), $"Thêm khuyến mãi [{ten}] loại [{promotion.DiscountType}] giá trị [{promotion.DiscountValue}]");
                    MessageBox.Show(msg, UiTranslator.Translate("Thành công"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var (ok, msg) = await _promotionService.UpdatePromotionAsync(promotion);
                    if (!ok)
                    {
                        if (msg.Contains("Mã khuyến mãi", StringComparison.OrdinalIgnoreCase))
                        {
                            errorProviderMain.SetError(txtDetailMa, msg);
                            txtDetailMa.Focus();
                        }
                        MessageBox.Show(msg, UiTranslator.Translate("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _ = WriteAuditTrailAsync("Sửa", promotion.Id.ToString(), $"Sửa khuyến mãi [{ten}] loại [{promotion.DiscountType}] giá trị [{promotion.DiscountValue}]");
                    MessageBox.Show(msg, UiTranslator.Translate("Thành công"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                lblDetailTitle.Text = "CHI TIẾT KHUYẾN MÃI";

                // Giữ cờ editing trong lúc tải lại lưới để SelectionChanged không xóa panel chi tiết.
                await LoadPromotionsAsync();
                SelectPromotionRowById(_selectedPromotionId.Value);

                _isAdding = false;
                _isEditing = false;
                SetDetailMode(false);
            }
            catch (Exception ex)
            {
                _isAdding = false;
                _isEditing = false;
                SetDetailMode(false);
                MessageBox.Show(string.Format(UiTranslator.Translate("Không lưu được khuyến mãi: {0}"), ex.Message),
                    UiTranslator.Translate("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectPromotionRowById(int promotionId)
        {
            dgvKhuyenMai.ClearSelection();
            foreach (DataGridViewRow row in dgvKhuyenMai.Rows)
            {
                if (row.Tag is int id && id == promotionId)
                {
                    row.Selected = true;
                    _selectedPromotionId = promotionId;
                    FillDetailFromRow(row);
                    break;
                }
            }
        }

        private void BtnHuy_Click(object? sender, EventArgs e)
        {
            _isAdding = false;
            _isEditing = false;
            lblDetailTitle.Text = "CHI TIẾT KHUYẾN MÃI";

            if (_selectedPromotionId.HasValue)
            {
                SelectPromotionRowById(_selectedPromotionId.Value);
            }
            else
            {
                ClearDetailInputs();
            }

            SetDetailMode(false);
        }

        private async void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Promotion, PermissionAction.Delete))
                return;

            if (!_selectedPromotionId.HasValue)
                return;

            var row = dgvKhuyenMai.SelectedRows.Count > 0 ? dgvKhuyenMai.SelectedRows[0] : null;
            string ma = row?.Cells[colMa.Name].Value?.ToString() ?? "";
            string ten = row?.Cells[colTen.Name].Value?.ToString() ?? "";

            int usedCount = 0;
            try
            {
                usedCount = await _promotionService.CountActiveTicketsUsingPromotionAsync(ma);
            }
            catch
            {
                // Không chặn hộp thoại xác nhận nếu bước đếm cảnh báo gặp lỗi phụ
            }

            string confirmText = usedCount > 0
                ? $"Mã [{ma}] hiện đang được sử dụng trên {usedCount} vé chưa hủy.\nXóa mềm sẽ ẩn mã khỏi danh sách nhưng vẫn bảo toàn lịch sử vé đã bán.\n\nBạn có chắc muốn xóa chương trình khuyến mãi này?"
                : UiTranslator.Translate("Bạn có chắc muốn xóa chương trình khuyến mãi này?");

            DialogResult result = MessageBox.Show(
                confirmText,
                UiTranslator.Translate("Xác nhận xóa"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                var (ok, msg) = await _promotionService.DeletePromotionAsync(_selectedPromotionId.Value);
                if (!ok)
                {
                    MessageBox.Show(msg, UiTranslator.Translate("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _ = WriteAuditTrailAsync("Xóa", _selectedPromotionId.Value.ToString(), $"Xóa khuyến mãi [{ten}] ({ma})");
                MessageBox.Show(msg, UiTranslator.Translate("Thành công"), MessageBoxButtons.OK, MessageBoxIcon.Information);

                _selectedPromotionId = null;
                ClearDetailInputs();
                await LoadPromotionsAsync();
                SetDetailMode(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(UiTranslator.Translate("Không xóa được khuyến mãi: {0}"), ex.Message),
                    UiTranslator.Translate("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task WriteAuditTrailAsync(string action, string recordId, string details)
        {
            await _auditLogService.LogActionAsync(
                action,
                "Khuyến mãi",
                recordId,
                $"{details} | Người thực hiện: {UserSession.CurrentUsername} | Thời điểm: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
        }
    }
}
