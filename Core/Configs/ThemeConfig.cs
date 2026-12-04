using System.Drawing;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace Core.Configs
{
    public static class ThemeConfig
    {
        // Bảng màu (Color Palette)
        public static Color PrimaryColor = ColorTranslator.FromHtml("#2563EB"); // Xanh dương đậm
        public static Color SecondaryColor = ColorTranslator.FromHtml("#64748B"); // Xám nhạt
        public static Color BackgroundColor = ColorTranslator.FromHtml("#F8FAFC"); // Trắng xám
        public static Color PanelBackgroundColor = Color.White;
        public static Color TextMain = ColorTranslator.FromHtml("#0F172A"); // Đen/Xám đậm chữ chính
        public static Color DangerColor = ColorTranslator.FromHtml("#EF4444"); // Đỏ (Nút xóa, cảnh báo)
        public static Color SuccessColor = ColorTranslator.FromHtml("#10B981"); // Xanh lá
        public static Color WarningColor = ColorTranslator.FromHtml("#F59E0B"); // Cam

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