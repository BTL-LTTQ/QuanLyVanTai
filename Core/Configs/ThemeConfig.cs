using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace Core.Configs
{
    /// <summary>
    /// Vai trò ngữ nghĩa của nút bấm — mỗi vai trò có đúng 1 màu dùng thống nhất toàn hệ thống.
    /// </summary>
    public enum ButtonRole
    {
        Primary,    // Lưu, Xác nhận, Tìm kiếm, Tiếp tục        → Xanh dương #2563EB
        Success,    // Thêm mới, Thanh toán, Đặt vé             → Xanh lá   #10B981
        Warning,    // Sửa / Cập nhật                           → Cam       #F59E0B
        Danger,     // Xóa, Hủy vé                              → Đỏ        #EF4444
        Secondary,  // Hủy bỏ, Đóng, Quay lại, Làm mới, Bỏ chọn → Nền trắng viền xám
        Outline     // Tiện ích: Nhập/Xuất Excel, In, Lịch sử, Bản đồ → Nền trắng viền xanh
    }

    public static class ThemeConfig
    {
        // Bảng màu (Color Palette)
        public static Color PrimaryColor = ColorTranslator.FromHtml("#2563EB"); // Xanh dương đậm
        public static Color PrimaryLight = ColorTranslator.FromHtml("#DBEAFE"); // Xanh dương nhạt (nền chọn)
        public static Color SecondaryColor = ColorTranslator.FromHtml("#64748B"); // Xám nhạt
        public static Color BackgroundColor = ColorTranslator.FromHtml("#F8FAFC"); // Trắng xám
        public static Color PanelBackgroundColor = Color.White;
        public static Color BorderColor = ColorTranslator.FromHtml("#CBD5E1"); // Viền xám
        public static Color TextMain = ColorTranslator.FromHtml("#0F172A"); // Đen/Xám đậm chữ chính
        public static Color TextMuted = ColorTranslator.FromHtml("#475569"); // Chữ phụ / nhãn
        public static Color DangerColor = ColorTranslator.FromHtml("#EF4444"); // Đỏ (Nút xóa, cảnh báo)
        public static Color SuccessColor = ColorTranslator.FromHtml("#10B981"); // Xanh lá
        public static Color WarningColor = ColorTranslator.FromHtml("#F59E0B"); // Cam

        // Kích thước chuẩn của nút / thanh tác vụ
        public const int ButtonHeight = 38;
        public const int ButtonIconSize = 18;
        public const int ActionBarHeight = 58;

        // Font chữ
        public static Font MainFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static Font TitleFont = new Font("Segoe UI", 14F, FontStyle.Bold);
        public static Font ButtonFont = new Font("Segoe UI", 9F, FontStyle.Bold);

        // Helper methods for styling UI controls
        public static void StyleButton(IconButton button, Color bgColor, Color iconColor, IconChar icon)
        {
            button.BackColor = bgColor;
            button.ForeColor = Color.White;
            button.IconChar = icon;
            button.IconColor = iconColor;
            //button.IconSize = 18;
            button.Font = ButtonFont;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.TextImageRelation = TextImageRelation.ImageBeforeText;
            button.ImageAlign = ContentAlignment.MiddleCenter;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.Padding = new Padding(4, 0, 4, 0);
            //button.Size = new Size(110, 36);
        }
        
        public static void StylePrimaryButton(IconButton button, IconChar icon)
        {
            StyleButton(button, PrimaryColor, Color.White, icon);
        }
        
        public static void StyleDangerButton(IconButton button, IconChar icon)
        {
            StyleButton(button, DangerColor, Color.White, icon);
        }
        
        public static void StyleSecondaryButton(IconButton button, IconChar icon)
        {
            StyleButton(button, SecondaryColor, Color.White, icon);
        }
        
        public static void StyleSuccessButton(IconButton button, IconChar icon)
        {
            StyleButton(button, SuccessColor, Color.White, icon);
        }

        public static void StyleWarningButton(IconButton button, IconChar icon)
        {
            StyleButton(button, WarningColor, Color.White, icon);
        }

        /// <summary>
        /// Áp dụng style chuẩn theo vai trò ngữ nghĩa. Giữ nguyên Text/Size đã thiết kế trong Designer,
        /// chỉ đồng bộ màu, font, viền, icon. Truyền icon = IconChar.None để giữ icon hiện tại.
        /// </summary>
        public static void StyleButton(IconButton button, ButtonRole role, IconChar icon = IconChar.None)
        {
            if (button == null) return;

            var (back, fore, border) = GetRoleColors(role);
            button.BackColor = back;
            button.ForeColor = fore;
            button.IconColor = fore;
            if (icon != IconChar.None) button.IconChar = icon;
            button.IconFont = IconFont.Auto;
            button.IconSize = ButtonIconSize;
            button.Font = ButtonFont;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = border == Color.Empty ? 0 : 1;
            if (border != Color.Empty) button.FlatAppearance.BorderColor = border;
            button.FlatAppearance.MouseOverBackColor = role is ButtonRole.Secondary or ButtonRole.Outline
                ? Color.FromArgb(241, 245, 249)
                : ControlPaint.Light(back, 0.15f);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;

            // Căn giữa đồng bộ cả icon và chữ để icon luôn thẳng hàng với chữ, không bị lệch
            bool hasText = !string.IsNullOrWhiteSpace(button.Text);
            bool hasIcon = button.IconChar != IconChar.None;
            if (hasText && hasIcon)
            {
                button.Text = " " + button.Text.Trim();
            }

            button.TextImageRelation = hasText && hasIcon
                ? TextImageRelation.ImageBeforeText
                : TextImageRelation.Overlay;
            button.ImageAlign = ContentAlignment.MiddleCenter;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.Padding = new Padding(4, 0, 4, 0);

            double scale = button.DeviceDpi > 0 ? button.DeviceDpi / 96.0 : 1.0;
            if (button.Dock == DockStyle.None)
            {
                int targetHeight = (int)Math.Round(ButtonHeight * scale);
                if (button.Height < targetHeight) button.Height = targetHeight;
            }

            // Tự động nới chiều rộng tối thiểu nếu chữ bị chật (tránh xuống 2 dòng làm lệch icon)
            if (hasText && !button.AutoSize && button.Dock is DockStyle.None or DockStyle.Left or DockStyle.Right)
            {
                var textSize = TextRenderer.MeasureText(button.Text, button.Font);
                int iconWidth = hasIcon ? (int)Math.Round(button.IconSize * scale) + 6 : 0;
                int minWidth = textSize.Width + iconWidth + (int)Math.Round(24 * scale);
                if (button.Width < minWidth) button.Width = minWidth;
            }
        }

        public static (Color Back, Color Fore, Color Border) GetRoleColors(ButtonRole role) => role switch
        {
            ButtonRole.Primary   => (PrimaryColor, Color.White, Color.Empty),
            ButtonRole.Success   => (SuccessColor, Color.White, Color.Empty),
            ButtonRole.Warning   => (WarningColor, Color.White, Color.Empty),
            ButtonRole.Danger    => (DangerColor, Color.White, Color.Empty),
            ButtonRole.Secondary => (Color.White, TextMuted, BorderColor),
            ButtonRole.Outline   => (Color.White, PrimaryColor, ColorTranslator.FromHtml("#93C5FD")),
            _ => (PrimaryColor, Color.White, Color.Empty)
        };

        /// <summary>
        /// Đoán vai trò nút theo tên control (btnAdd/btnThem → Success, btnDelete/btnXoa → Danger, ...).
        /// Trả về null nếu không nhận diện được.
        /// </summary>
        public static ButtonRole? GuessRole(string controlName)
        {
            string n = (controlName ?? string.Empty).ToLowerInvariant();
            if (n.StartsWith("btn")) n = n[3..];

            bool Has(params string[] keys) => keys.Any(k => n.Contains(k));

            if (Has("delete", "xoa", "remove")) return ButtonRole.Danger;
            if (Has("cancel", "huy", "close", "dong", "back", "quaylai", "refresh", "lammoi", "reset", "clear", "bochon")) return ButtonRole.Secondary;
            if (Has("edit", "sua", "update", "capnhat")) return ButtonRole.Warning;
            if (Has("add", "them", "new", "create", "tao")) return ButtonRole.Success;
            if (Has("login", "dangnhap", "register", "dangky")) return ButtonRole.Primary;
            if (Has("import", "nhapexcel", "nhapfile", "export", "xuat", "print", "inve", "history", "lichsu", "map", "bando", "pdf", "excel", "csv")) return ButtonRole.Outline;
            if (n == "ok" || Has("save", "luu", "confirm", "xacnhan", "search", "tim", "apply", "apdung", "next", "tiep", "submit")) return ButtonRole.Primary;
            return null;
        }

        /// <summary>
        /// Duyệt đệ quy toàn bộ IconButton trong container và áp style chuẩn theo tên (GuessRole).
        /// Gọi một lần trong SetupUi() của mỗi UserControl/Form để mọi màn hình đồng bộ màu nút.
        /// </summary>
        public static void ApplyStandardButtons(Control root)
        {
            if (root == null) return;
            foreach (Control c in root.Controls)
            {
                if (c is IconButton ib && GuessRole(ib.Name) is ButtonRole role)
                {
                    StyleButton(ib, role);
                }
                if (c.HasChildren) ApplyStandardButtons(c);
            }
        }

        /// <summary>
        /// Chuẩn hóa thanh nút tác vụ đặt ở đáy form/view: nền trắng, căn phải, tự xuống dòng.
        /// </summary>
        public static void StyleActionBar(FlowLayoutPanel bar, bool alignRight = true)
        {
            if (bar == null) return;
            bar.BackColor = Color.White;
            bar.WrapContents = true;
            bar.FlowDirection = alignRight ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            double scale = bar.DeviceDpi > 0 ? bar.DeviceDpi / 96.0 : 1.0;
            int minHeight = (int)Math.Round(ActionBarHeight * scale);
            if (bar.Height < minHeight) bar.Height = minHeight;
            bar.Padding = new Padding(12, 8, 12, 8);
        }

        /// <summary>
        /// Áp dụng theme danh sách hiện đại (đồng bộ theo màn hình Bảng giá vé) cho DataGridView:
        /// nền trắng, header xám nhạt chữ đậm, chọn dòng xanh nhạt dễ đọc, xen kẽ dòng thoáng.
        /// </summary>
        public static void StyleDataGridView(
            DataGridView? dgv,
            int rowHeight = 36,
            int headerHeight = 46,
            bool preserveHeaderAlignment = false,
            bool preserveCellAlignment = false,
            float headerFontSize = 9.5F,
            float cellFontSize = 9.5F,
            bool headerWrap = true)
        {
            if (dgv == null) return;

            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgv.GridColor = Color.FromArgb(226, 232, 240);
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersHeight = headerHeight;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = rowHeight;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            var headerAlign = preserveHeaderAlignment && dgv.ColumnHeadersDefaultCellStyle.Alignment != DataGridViewContentAlignment.NotSet
                ? dgv.ColumnHeadersDefaultCellStyle.Alignment
                : DataGridViewContentAlignment.MiddleLeft;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = headerAlign,
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", headerFontSize, FontStyle.Bold),
                Padding = new Padding(4, 3, 4, 3),
                SelectionBackColor = Color.FromArgb(248, 250, 252),
                SelectionForeColor = Color.FromArgb(30, 41, 59),
                WrapMode = headerWrap ? DataGridViewTriState.True : DataGridViewTriState.False
            };

            var cellAlign = preserveCellAlignment && dgv.DefaultCellStyle.Alignment != DataGridViewContentAlignment.NotSet
                ? dgv.DefaultCellStyle.Alignment
                : DataGridViewContentAlignment.MiddleLeft;

            var rowSelectionBack = Color.FromArgb(219, 234, 254);
            var rowSelectionFore = Color.FromArgb(15, 23, 42);

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = cellAlign,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(15, 23, 42),
                Font = new Font("Segoe UI", cellFontSize),
                Padding = new Padding(6, 4, 6, 4),
                SelectionBackColor = rowSelectionBack,
                SelectionForeColor = rowSelectionFore
            };

            // Không đặt Alignment ở đây: style dòng xen kẽ ưu tiên cao hơn style cột,
            // đặt sẽ đè canh phải/giữa của từng cột và gây so le giữa dòng chẵn và dòng lẻ.
            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(15, 23, 42),
                Font = new Font("Segoe UI", cellFontSize),
                Padding = new Padding(6, 4, 6, 4),
                SelectionBackColor = rowSelectionBack,
                SelectionForeColor = rowSelectionFore
            };

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.DefaultCellStyle.SelectionBackColor = rowSelectionBack;
                col.DefaultCellStyle.SelectionForeColor = rowSelectionFore;

                // Canh tiêu đề cột theo đúng canh của dữ liệu (số → phải, trạng thái → giữa)
                var colAlign = col.DefaultCellStyle.Alignment;
                if (colAlign != DataGridViewContentAlignment.NotSet)
                {
                    col.HeaderCell.Style.Alignment = colAlign;
                }
            }
        }
    }
}