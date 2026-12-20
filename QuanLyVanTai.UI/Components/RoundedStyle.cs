using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using Core.Configs;
using FontAwesome.Sharp;

namespace QuanLyVanTai.UI.Components
{
    /// <summary>
    /// Bo góc nút theo phong cách màn đăng nhập (viên thuốc / pill) để đồng bộ toàn bộ màn đặt vé.
    /// </summary>
    public static class RoundedStyle
    {
        private sealed class ButtonState
        {
            public Color BorderColor = Color.Empty;
            public bool Hooked;
        }

        private static readonly ConditionalWeakTable<IconButton, ButtonState> States = new();

        public static float Scale(Control control) => control.DeviceDpi > 0 ? control.DeviceDpi / 96f : 1f;

        public static GraphicsPath CreateRoundPath(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
            if (d <= 0.5f)
            {
                path.AddRectangle(rect);
                return path;
            }
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>Bo tròn vùng hiển thị của control; logicalRadius &lt;= 0 là bo dạng viên thuốc (bán kính = nửa chiều cao).</summary>
        public static void ApplyRoundedRegion(Control control, int logicalRadius = 0)
        {
            void Update()
            {
                if (control.Width <= 0 || control.Height <= 0) return;
                float radius = logicalRadius > 0 ? logicalRadius * Scale(control) : control.Height / 2f;
                using var path = CreateRoundPath(new RectangleF(0, 0, control.Width, control.Height), radius);
                var old = control.Region;
                control.Region = new Region(path);
                old?.Dispose();
            }

            control.Resize += (_, _) => Update();
            control.HandleCreated += (_, _) => Update();
            Update();
        }

        /// <summary>Style chuẩn theo ThemeConfig rồi bo tròn dạng viên thuốc, vẽ viền bo góc cho vai trò có viền.</summary>
        public static void ApplyRoundedButton(IconButton button, ButtonRole role, IconChar icon = IconChar.None, int logicalRadius = 0)
        {
            ThemeConfig.StyleButton(button, role, icon);
            var (_, _, border) = ThemeConfig.GetRoleColors(role);
            button.FlatAppearance.BorderSize = 0;
            HookBorder(button, border);
            ApplyRoundedRegion(button, logicalRadius);
        }

        /// <summary>Bo tròn nút icon nhỏ nhưng giữ nguyên màu đã thiết kế (nút đổi chiều, chuyển ngày...).</summary>
        public static void ApplyRoundedIconButton(IconButton button, Color borderColor, int logicalRadius = 0)
        {
            button.FlatAppearance.BorderSize = 0;
            HookBorder(button, borderColor);
            ApplyRoundedRegion(button, logicalRadius);
        }

        private static void HookBorder(IconButton button, Color borderColor)
        {
            var state = States.GetOrCreateValue(button);
            state.BorderColor = borderColor;
            if (state.Hooked) return;
            state.Hooked = true;
            button.Paint += RoundedButton_Paint;
        }

        private static void RoundedButton_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not IconButton button) return;
            if (!States.TryGetValue(button, out var state) || state.BorderColor == Color.Empty) return;
            if (button.Width <= 0 || button.Height <= 0) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float s = Scale(button);
            float inset = 0.75f * s;
            float radius = Math.Max(1f, button.Height / 2f - inset);
            var rect = new RectangleF(inset, inset, button.Width - inset * 2f, button.Height - inset * 2f);
            using var path = CreateRoundPath(rect, radius);
            using var pen = new Pen(state.BorderColor, 1.2f * s);
            g.DrawPath(pen, path);
        }
    }
}
