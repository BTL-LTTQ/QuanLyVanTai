namespace QuanLyVanTai.UI.Utils
{
    /// <summary>
    /// Giúp các ô nhập trong panel chi tiết dãn hết bề rộng khi kéo SplitContainer,
    /// thay vì cố định một chiều rộng và chừa khoảng trống bên phải.
    /// Không đổi Anchor: panel chi tiết bật AutoScroll, Anchor Right sẽ chạy theo
    /// DisplayRectangle và gây lệch khi panel thu nhỏ.
    /// </summary>
    public static class DetailLayoutHelper
    {
        /// <summary>Hàng ô đơn: mỗi ô dãn từ vị trí hiện tại tới sát mép phải panel (trừ Padding).</summary>
        public static void StretchFull(Panel panel, params Control[] controls)
        {
            void Apply()
            {
                int right = panel.ClientSize.Width - panel.Padding.Right;
                foreach (var c in controls)
                {
                    int w = Math.Max(80, right - c.Left);
                    if (c.Width != w) c.Width = w;
                }
            }
            panel.Resize += (_, _) => Apply();
            Apply();
        }

        /// <summary>Hàng nhiều ô cùng dòng: mỗi ô dãn tới sát ô kế tiếp (giữ gap), ô cuối dãn tới mép phải panel.</summary>
        public static void StretchRow(Panel panel, int gap, params (Control Control, int X)[] cells)
        {
            if (cells.Length == 0) return;
            void Apply()
            {
                int right = panel.ClientSize.Width - panel.Padding.Right;
                for (int i = 0; i < cells.Length; i++)
                {
                    int end = i == cells.Length - 1 ? right : cells[i + 1].X - gap;
                    int w = Math.Max(80, end - cells[i].X);
                    if (cells[i].Control.Width != w) cells[i].Control.Width = w;
                }
            }
            panel.Resize += (_, _) => Apply();
            Apply();
        }
    }
}
