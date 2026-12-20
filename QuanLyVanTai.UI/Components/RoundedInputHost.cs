using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace QuanLyVanTai.UI.Components
{
    /// <summary>
    /// Khung bo góc bọc TextBox (viền đổi màu khi focus / lỗi), đồng bộ phong cách ô nhập màn đăng nhập.
    /// </summary>
    public class RoundedInputHost : Panel
    {
        private const int PadX = 12;
        private const int PadY = 7;
        private const int MultiLineRadius = 12;

        private readonly TextBox _inner;
        private bool _hasError;

        public RoundedInputHost(TextBox inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));

            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            DoubleBuffered = true;

            _inner.BorderStyle = BorderStyle.None;
            _inner.BackColor = Color.White;
            _inner.ForeColor = Color.FromArgb(15, 23, 42);
            _inner.Dock = DockStyle.None;
            _inner.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _inner.Margin = new Padding(0);
            _inner.Enter += (_, _) => Invalidate();
            _inner.Leave += (_, _) => Invalidate();

            Controls.Add(_inner);
            Click += (_, _) => _inner.Focus();
        }

        public TextBox Inner => _inner;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool HasError
        {
            get => _hasError;
            set
            {
                if (_hasError == value) return;
                _hasError = value;
                Invalidate();
            }
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            LayoutInner();
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            LayoutInner();
        }

        private void LayoutInner()
        {
            if (Width <= 0 || Height <= 0 || _inner == null) return;
            float s = RoundedStyle.Scale(this);
            int padX = (int)Math.Round(PadX * s);
            int textW = Math.Max(10, Width - padX * 2);

            if (_inner.Multiline)
            {
                int padY = (int)Math.Round(PadY * s);
                int textH = Math.Max(10, Height - padY * 2);
                _inner.SetBounds(padX, padY, textW, textH);
                return;
            }

            int innerH = _inner.PreferredHeight;
            int y = Math.Max(0, (Height - innerH) / 2);
            if (_inner.Width != textW || _inner.Height != innerH || _inner.Top != y)
                _inner.SetBounds(padX, y, textW, innerH);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 0 || Height <= 0) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float s = RoundedStyle.Scale(this);
            float inset = 1.2f * s;
            float radius = _inner.Multiline
                ? MultiLineRadius * s
                : Math.Max(1f, Height / 2f - inset);
            var rect = new RectangleF(inset, inset, Width - inset * 2f, Height - inset * 2f);
            using var path = RoundedStyle.CreateRoundPath(rect, radius);

            using (var fill = new SolidBrush(Color.White))
            {
                g.FillPath(fill, path);
            }

            bool focused = _inner.Focused;
            Color border = _hasError
                ? Color.FromArgb(220, 38, 38)
                : focused ? Color.FromArgb(234, 88, 12) : Color.FromArgb(203, 213, 225);
            float width = (_hasError || focused) ? 1.5f : 1.1f;
            using var pen = new Pen(border, width * s);
            g.DrawPath(pen, path);
        }
    }
}
