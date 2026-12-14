using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using Core.Configs;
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
        private readonly AuditLogService _auditLogService = new();
        private readonly PromotionService _promotionService = new();
        private bool _canAddPromotion;
        private bool _canEditPromotion;
        private bool _canDeletePromotion;
        private bool _isAdding;
        private bool _isEditing;
        private int? _selectedPromotionId;

        public UcManagePromotion()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode)
            {
                return;
            }

            if (!AuthorizationGuard.GuardFormAccess(this, SystemMenus.Promotion))
                return;

            ThemeConfig.StyleDataGridView(dgvKhuyenMai, rowHeight: 42, headerHeight: 46);
            ThemeConfig.StyleSuccessButton(btnThemKhuyenMai, IconChar.Plus);
            BuildStatCards();
            WireEvents();
            ApplyPromotionRoleUi();
            this.Load += UcManagePromotion_Load;

            cboTrangThai.SelectedIndex = 0;

            UpdatePromotionStats();

            // Ô nhập liệu dãn ra viền panel chi tiết khi kéo SplitContainer.
            DetailLayoutHelper.StretchFull(pnlDetail,
                txtDetailMa, txtDetailTen, cboDetailLoai, txtDetailGiaTri,
                cboDetailTrangThai, flpDetailActions);
            DetailLayoutHelper.StretchRow(pnlDetail, 17,
                (dtpDetailTuNgay, 18), (dtpDetailDenNgay, 195));

            SetDetailMode(false);
        }

        private Label lblStatTotal = null!;
        private Label lblStatActive = null!;
        private Label lblStatEnded = null!;

        private void WireEvents()
        {
            btnThemKhuyenMai.Click += BtnThemKhuyenMai_Click;
            btnSua.Click += BtnSua_Click;
            btnLuu.Click += BtnLuu_Click;
            btnHuy.Click += BtnHuy_Click;
            btnXoa.Click += BtnXoa_Click;

            txtKeyword.TextChanged += (_, _) => ApplyPromotionFilter();
            cboTrangThai.SelectedIndexChanged += (_, _) => ApplyPromotionFilter();
            dgvKhuyenMai.SelectionChanged += DgvKhuyenMai_SelectionChanged;

            txtDetailMa.Validating += (_, _) => ValidateDetailMa();
            txtDetailTen.Validating += (_, _) => ValidateDetailTen();
            txtDetailGiaTri.Validating += (_, _) => ValidateDetailGiaTri();
            dtpDetailDenNgay.Validating += (_, _) => ValidateDetailPeriod();
        }

        private void BuildStatCards()
        {
            pnlStats.Controls.Clear();
            pnlStats.Controls.Add(CreateStatCard("🎁 Tổng chương trình", "0", Color.FromArgb(59, 130, 246), 0, out lblStatTotal));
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
                if (row.Cells[ColTrangThai.Name].Value?.ToString() == "Đang áp dụng")
                    active++;
            }

            lblStatTotal.Text = total.ToString();
            lblStatActive.Text = active.ToString();
            lblStatEnded.Text = (total - active).ToString();
        }

        private void ApplyPromotionFilter()
        {
            string keyword = txtKeyword.Text.Trim();
            string status = cboTrangThai.SelectedItem?.ToString() ?? "Tất cả trạng thái";

            foreach (DataGridViewRow row in dgvKhuyenMai.Rows)
            {
                string ten = row.Cells[colTen.Name].Value?.ToString() ?? "";
                string ma = row.Cells[colMa.Name].Value?.ToString() ?? "";
                string trangThai = row.Cells[ColTrangThai.Name].Value?.ToString() ?? "";

                bool matchKeyword = keyword.Length == 0 ||
                    ten.Contains(keyword, StringComparison.CurrentCultureIgnoreCase) ||
                    ma.Contains(keyword, StringComparison.CurrentCultureIgnoreCase);
                bool matchStatus = status == "Tất cả trạng thái" || trangThai == status;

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
                    MessageBox.Show($"Không tải được danh sách khuyến mãi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                int idx = dgvKhuyenMai.Rows.Add(
                    p.Code ?? "",
                    p.Name,
                    p.DiscountType,
                    p.DiscountValue,
                    $"{p.StartDate:dd/MM/yyyy} - {p.EndDate:dd/MM/yyyy}",
                    p.Status);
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
            txtDetailMa.Text = row.Cells[colMa.Name].Value?.ToString() ?? "";
            txtDetailTen.Text = row.Cells[colTen.Name].Value?.ToString() ?? "";
            SetComboValue(cboDetailLoai, row.Cells[colLoai.Name].Value?.ToString(), "Giảm giá %");
            txtDetailGiaTri.Text = row.Cells[colGiaTri.Name].Value?.ToString() ?? "";
            ParsePeriod(row.Cells[colThoiGian.Name].Value?.ToString(), out DateTime tuNgay, out DateTime denNgay);
            dtpDetailTuNgay.Value = tuNgay;
            dtpDetailDenNgay.Value = denNgay;
            SetComboValue(cboDetailTrangThai, row.Cells[ColTrangThai.Name].Value?.ToString(), "Đang áp dụng");
        }

        private static void SetComboValue(ComboBox combo, string? value, string fallback)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                combo.SelectedItem = fallback;
                return;
            }

            if (!combo.Items.Contains(value))
                combo.Items.Add(value);
            combo.SelectedItem = value;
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
                errorProviderMain.SetError(txtDetailMa, "Vui lòng nhập mã khuyến mãi.");
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(ma, "^[A-Z0-9]+$"))
            {
                errorProviderMain.SetError(txtDetailMa, "Mã chỉ gồm chữ không dấu và số (VD: TET2026).");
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
                errorProviderMain.SetError(txtDetailTen, "Vui lòng nhập tên chương trình khuyến mãi.");
                return false;
            }

            errorProviderMain.SetError(txtDetailTen, string.Empty);
            return true;
        }

        private bool ValidateDetailGiaTri()
        {
            if (!_isAdding && !_isEditing)
                return true;

            if (string.IsNullOrWhiteSpace(txtDetailGiaTri.Text))
            {
                errorProviderMain.SetError(txtDetailGiaTri, "Vui lòng nhập giá trị khuyến mãi.");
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
                errorProviderMain.SetError(dtpDetailDenNgay, "Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");
                return false;
            }

            errorProviderMain.SetError(dtpDetailDenNgay, string.Empty);
            return true;
        }

        private void ClearDetailInputs()
        {
            txtDetailMa.Text = "";
            txtDetailTen.Text = "";
            cboDetailLoai.SelectedIndex = 0;
            txtDetailGiaTri.Text = "";
            dtpDetailTuNgay.Value = DateTime.Today;
            dtpDetailDenNgay.Value = DateTime.Today.AddDays(30);
            cboDetailTrangThai.SelectedIndex = 0;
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
            txtDetailTen.Focus();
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

            string ma = txtDetailMa.Text.Trim().ToUpperInvariant();
            string ten = txtDetailTen.Text.Trim();
            string giaTri = txtDetailGiaTri.Text.Trim();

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

            var promotion = new Promotion
            {
                Id = _selectedPromotionId ?? 0,
                Code = ma,
                Name = ten,
                DiscountType = cboDetailLoai.SelectedItem?.ToString() ?? "Giảm giá %",
                DiscountValue = giaTri,
                StartDate = dtpDetailTuNgay.Value.Date,
                EndDate = dtpDetailDenNgay.Value.Date,
                Status = cboDetailTrangThai.SelectedItem?.ToString() ?? "Đang áp dụng"
            };

            try
            {
                if (_isAdding)
                {
                    var (ok, msg, created) = await _promotionService.CreatePromotionAsync(promotion);
                    if (!ok)
                    {
                        MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _selectedPromotionId = created!.Id;
                    _ = WriteAuditTrailAsync("Thêm", created.Id.ToString(), $"Thêm khuyến mãi [{ten}] loại [{promotion.DiscountType}] giá trị [{giaTri}]");
                    MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var (ok, msg) = await _promotionService.UpdatePromotionAsync(promotion);
                    if (!ok)
                    {
                        MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _ = WriteAuditTrailAsync("Sửa", promotion.Id.ToString(), $"Sửa khuyến mãi [{ten}] loại [{promotion.DiscountType}] giá trị [{giaTri}]");
                    MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show($"Không lưu được khuyến mãi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            string ten = row?.Cells[colTen.Name].Value?.ToString() ?? "";

            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa chương trình khuyến mãi này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                var (ok, msg) = await _promotionService.DeletePromotionAsync(_selectedPromotionId.Value);
                if (!ok)
                {
                    MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _ = WriteAuditTrailAsync("Xóa", _selectedPromotionId.Value.ToString(), $"Xóa khuyến mãi [{ten}]");
                MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _selectedPromotionId = null;
                ClearDetailInputs();
                await LoadPromotionsAsync();
                SetDetailMode(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không xóa được khuyến mãi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
