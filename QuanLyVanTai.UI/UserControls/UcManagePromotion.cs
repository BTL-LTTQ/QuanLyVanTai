using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using Core.Configs;
using Core.Security;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.Services;
using UserSession = Core.Security.UserSession;

namespace QuanLyVanTai.UI.UserControls
{
    public partial class UcManagePromotion : UserControl
    {
        private readonly AuditLogService _auditLogService = new();
        private bool _canEditPromotion;
        private bool _canDeletePromotion;

        public UcManagePromotion()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode)
            {
                return;
            }

            if (!AuthorizationGuard.GuardFormAccess(this, SystemMenus.Promotion))
                return;

            dgvKhuyenMai.Visible = true;
            ThemeConfig.StyleDataGridView(dgvKhuyenMai, rowHeight: 42, headerHeight: 46);
            ThemeConfig.StyleActionBar(pnlActions);
            ThemeConfig.StyleButton(btnThemKhuyenMai, ButtonRole.Success, IconChar.Plus);
            BuildStatCards();
            WirePromotionSecurityAndAudit();
            this.Load += UcManagePromotion_Load;

            cboTrangThai.SelectedIndex = 0;
            txtKeyword.TextChanged += (_, _) => ApplyPromotionFilter();
            cboTrangThai.SelectedIndexChanged += (_, _) => ApplyPromotionFilter();

            // Dữ liệu mẫu
            dgvKhuyenMai.Rows.Add(
                "Giảm 20% vé Tết",
                "Giảm giá %",
                "20%",
                "01/10/2026 - 31/10/2026",
                "Đang áp dụng"
            );

            dgvKhuyenMai.Rows.Add(
                "Mừng ngày 30/4",
                "Giảm giá %",
                "15%",
                "25/04/2026 - 05/05/2026",
                "Đã kết thúc"
            );

            UpdatePromotionStats();
        }

        private Label lblStatTotal = null!;
        private Label lblStatActive = null!;
        private Label lblStatEnded = null!;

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
                if (row.Cells[4].Value?.ToString() == "Đang áp dụng")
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
                string ten = row.Cells[0].Value?.ToString() ?? "";
                string trangThai = row.Cells[4].Value?.ToString() ?? "";

                bool matchKeyword = keyword.Length == 0 ||
                    ten.Contains(keyword, StringComparison.CurrentCultureIgnoreCase);
                bool matchStatus = status == "Tất cả trạng thái" || trangThai == status;

                row.Visible = matchKeyword && matchStatus;
            }
        }
        private void dgvKhuyenMai_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.ColumnIndex != 5 || e.Graphics == null)
                return;

            if (!_canEditPromotion && !_canDeletePromotion)
            {
                e.PaintBackground(e.CellBounds, true);
                e.Handled = true;
                return;
            }

            e.PaintBackground(e.CellBounds, true);

            int buttonWidth = 38;
            int buttonHeight = 30;
            int spacing = 10;

            int totalWidth =
                buttonWidth * 2 + spacing;

            int startX =
                e.CellBounds.X +
                (e.CellBounds.Width - totalWidth) / 2;

            int startY =
                e.CellBounds.Y +
                (e.CellBounds.Height - buttonHeight) / 2;

            Rectangle rectSua = new Rectangle(
                startX,
                startY,
                buttonWidth,
                buttonHeight);

            Rectangle rectXoa = new Rectangle(
                startX + buttonWidth + spacing,
                startY,
                buttonWidth,
                buttonHeight);

            // Nút Sửa
            using (GraphicsPath pathSua =
                CreateRoundedRectangle(rectSua, 6))
            using (Brush brushSua =
                new SolidBrush(ThemeConfig.WarningColor))
            {
                e.Graphics.FillPath(
                    brushSua,
                    pathSua);
            }

            // Nút Xóa
            using (GraphicsPath pathXoa =
                CreateRoundedRectangle(rectXoa, 6))
            using (Brush brushXoa =
                new SolidBrush(ThemeConfig.DangerColor))
            {
                e.Graphics.FillPath(
                    brushXoa,
                    pathXoa);
            }

            // Icon Sửa
            using (Font fontSua =
                new Font("Segoe UI Symbol", 15))
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    "✎",
                    fontSua,
                    rectSua,
                    Color.White,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter);
            }

            // Icon Xóa
            using (Font fontXoa =
                new Font(
                    "Segoe UI",
                    15,
                    FontStyle.Bold))
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    "×",
                    fontXoa,
                    rectXoa,
                    Color.White,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter);
            }

            e.Handled = true;
        }

        private void dgvKhuyenMai_CellMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.ColumnIndex != 5)
                return;

            int buttonSize = 38;
            int spacing = 10;

            int totalWidth =
                buttonSize * 2 + spacing;

            int startX =
                (dgvKhuyenMai.Columns[e.ColumnIndex].Width -
                 totalWidth) / 2;

            // Sửa
            if (_canEditPromotion &&
                e.X >= startX &&
                e.X <= startX + buttonSize)
            {
                SuaKhuyenMai(e.RowIndex);
                return;
            }

            // Xóa
            int xoaStart =
                startX + buttonSize + spacing;

            if (_canDeletePromotion &&
                e.X >= xoaStart &&
                e.X <= xoaStart + buttonSize)
            {
                XoaKhuyenMai(e.RowIndex);
            }
        }
        private void UcManagePromotion_Load(object? sender, EventArgs e)
        {
            if (!AuthorizationGuard.GuardFormAccess(this, SystemMenus.Promotion))
                return;
            ApplyPromotionRoleUi();
        }

        private void WirePromotionSecurityAndAudit()
        {
            btnThemKhuyenMai.Click += BtnThemKhuyenMai_Click;
            ApplyPromotionRoleUi();
        }

        private void ApplyPromotionRoleUi()
        {
            _canEditPromotion = UserSession.HasPermission(SystemMenus.Promotion, PermissionAction.Edit);
            _canDeletePromotion = UserSession.HasPermission(SystemMenus.Promotion, PermissionAction.Delete);
            AuthorizationGuard.ApplyControlSecurity(
                SystemMenus.Promotion,
                btnThemKhuyenMai,
                hideWhenDenied: true);
            dgvKhuyenMai.Invalidate();
        }

        private void BtnThemKhuyenMai_Click(object? sender, EventArgs e)
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Promotion, PermissionAction.Add))
                return;

            dgvKhuyenMai.Rows.Add("Chương trình mới", "Giảm giá %", "10%", DateTime.Now.ToString("dd/MM/yyyy"), "Đang áp dụng");
            int rowIndex = dgvKhuyenMai.Rows.Count - 1;
            UpdatePromotionStats();
            ApplyPromotionFilter();
            _ = WriteAuditTrailAsync("Thêm", rowIndex.ToString(), "Thêm chương trình khuyến mãi");
            MessageBox.Show("Đã thêm chương trình khuyến mãi mẫu.", "Thêm khuyến mãi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SuaKhuyenMai(int rowIndex)
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Promotion, PermissionAction.Edit))
                return;

            string ten =
                dgvKhuyenMai.Rows[rowIndex]
                .Cells[0].Value?.ToString() ?? "";

            string loai =
                dgvKhuyenMai.Rows[rowIndex]
                .Cells[1].Value?.ToString() ?? "";

            string giaTri =
                dgvKhuyenMai.Rows[rowIndex]
                .Cells[2].Value?.ToString() ?? "";

            _ = WriteAuditTrailAsync("Sửa", rowIndex.ToString(), $"Sửa khuyến mãi [{ten}] loại [{loai}] giá trị [{giaTri}]");
            MessageBox.Show(
                $"Tên: {ten}\n" +
                $"Loại: {loai}\n" +
                $"Giá trị: {giaTri}\n\n" +
                "Đã ghi nhật ký chỉnh sửa.",
                "Sửa khuyến mãi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // =========================
        // XÓA KHUYẾN MÃI
        // =========================
        private void XoaKhuyenMai(int rowIndex)
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Promotion, PermissionAction.Delete))
                return;

            string ten = dgvKhuyenMai.Rows[rowIndex].Cells[0].Value?.ToString() ?? "";
            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa chương trình khuyến mãi này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                dgvKhuyenMai.Rows.RemoveAt(rowIndex);
                UpdatePromotionStats();
                ApplyPromotionFilter();
                _ = WriteAuditTrailAsync("Xóa", rowIndex.ToString(), $"Xóa khuyến mãi [{ten}]");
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

        // =========================
        // BO GÓC
        // =========================
        private GraphicsPath CreateRoundedRectangle(
            Rectangle rect,
            int radius)
        {
            GraphicsPath path =
                new GraphicsPath();

            int diameter = radius * 2;

            path.AddArc(
                rect.X,
                rect.Y,
                diameter,
                diameter,
                180,
                90);

            path.AddArc(
                rect.Right - diameter,
                rect.Y,
                diameter,
                diameter,
                270,
                90);

            path.AddArc(
                rect.Right - diameter,
                rect.Bottom - diameter,
                diameter,
                diameter,
                0,
                90);

            path.AddArc(
                rect.X,
                rect.Bottom - diameter,
                diameter,
                diameter,
                90,
                90);

            path.CloseFigure();

            return path;
        }
    }
}
