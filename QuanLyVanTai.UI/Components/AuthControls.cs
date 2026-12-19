using System.ComponentModel;
using System.Drawing.Drawing2D;
using FontAwesome.Sharp;

namespace QuanLyVanTai.UI.Components
{
    public enum AuthBannerKind
    {
        Warning,
        Error,
        Success
    }

    internal static class AuthPalette
    {
        public static readonly Color Accent = ColorTranslator.FromHtml("#EA580C");
        public static readonly Color AccentHover = ColorTranslator.FromHtml("#C2410C");
        public static readonly Color AccentSoft = ColorTranslator.FromHtml("#FFF7ED");
        public static readonly Color AccentLine = ColorTranslator.FromHtml("#FDBA74");
        public static readonly Color OutlineHover = ColorTranslator.FromHtml("#F1F5F9");
        public static readonly Color Ink = ColorTranslator.FromHtml("#0F172A");
        public static readonly Color LabelInk = ColorTranslator.FromHtml("#334155");
        public static readonly Color Muted = ColorTranslator.FromHtml("#64748B");
        public static readonly Color Faint = ColorTranslator.FromHtml("#94A3B8");
        public static readonly Color Hint = ColorTranslator.FromHtml("#8A94A6");
        public static readonly Color FieldLine = ColorTranslator.FromHtml("#CBD5E1");
        public static readonly Color SoftLine = ColorTranslator.FromHtml("#E2E8F0");
        public static readonly Color Danger = ColorTranslator.FromHtml("#DC2626");
        public static readonly Color DangerSoft = ColorTranslator.FromHtml("#FEF2F2");
        public static readonly Color DangerLine = ColorTranslator.FromHtml("#FECACA");
        public static readonly Color DangerInk = ColorTranslator.FromHtml("#991B1B");
        public static readonly Color WarnSoft = ColorTranslator.FromHtml("#FFF7ED");
        public static readonly Color WarnLine = ColorTranslator.FromHtml("#FED7AA");
        public static readonly Color WarnInk = ColorTranslator.FromHtml("#9A3412");
        public static readonly Color OkSoft = ColorTranslator.FromHtml("#F0FDF4");
        public static readonly Color OkLine = ColorTranslator.FromHtml("#BBF7D0");
        public static readonly Color OkInk = ColorTranslator.FromHtml("#166534");
        public static readonly Color Ok = ColorTranslator.FromHtml("#16A34A");
        public static readonly Color FooterBg = ColorTranslator.FromHtml("#FAFBFC");
        public static readonly Color FooterLine = ColorTranslator.FromHtml("#E6E9EE");
        public static readonly Color QBoxBg = ColorTranslator.FromHtml("#F8FAFC");

        public static readonly Font BrandName = new("Segoe UI", 11.25F, FontStyle.Bold);
        public static readonly Font BrandSub = new("Segoe UI", 8.25F);
        public static readonly Font Title = new("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font Subtitle = new("Segoe UI", 9.5F);
        public static readonly Font FieldLabel = new("Segoe UI", 8.75F, FontStyle.Bold);
        public static readonly Font Input = new("Segoe UI", 10F);
        public static readonly Font InputStrong = new("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font Small = new("Segoe UI", 8.25F);
        public static readonly Font HintFont = new("Segoe UI", 8.25F);
        public static readonly Font Banner = new("Segoe UI", 9F);
        public static readonly Font Link = new("Segoe UI", 9F, FontStyle.Bold);
        public static readonly Font LinkSmall = new("Segoe UI", 8.25F, FontStyle.Bold);
        public static readonly Font Button = new("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font OptionTitle = new("Segoe UI", 9.75F, FontStyle.Bold);
        public static readonly Font OptionDesc = new("Segoe UI", 8.25F);
        public static readonly Font Stepper = new("Segoe UI", 9F, FontStyle.Bold);
        public static readonly Font StepNo = new("Segoe UI", 8.5F, FontStyle.Bold);
        public static readonly Font Footer = new("Segoe UI", 8F);
        public static readonly Font FooterSmall = new("Segoe UI", 8F, FontStyle.Bold);

        public static float UiScale(Control control) => control.DeviceDpi > 0 ? control.DeviceDpi / 96f : 1f;

        public static int S(Control control, float logical) => (int)Math.Round(logical * UiScale(control));

        public static GraphicsPath RoundRect(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
            if (d <= 0f)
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
    }

    public static class AuthStyle
    {
        public static void ApplyPrimaryButton(IconButton button)
        {
            button.BackColor = AuthPalette.Accent;
            button.ForeColor = Color.White;
            button.IconColor = Color.White;
            button.IconFont = IconFont.Auto;
            button.IconSize = 16;
            button.Font = AuthPalette.Button;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = AuthPalette.AccentHover;
            button.FlatAppearance.MouseDownBackColor = AuthPalette.AccentHover;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
            button.TextImageRelation = TextImageRelation.ImageBeforeText;
            // WinForms Button đẩy cả cụm icon + chữ sang trái khi ImageAlign = MiddleCenter;
            // MiddleRight + TextAlign MiddleCenter mới ra đúng giữa ô nút.
            button.ImageAlign = ContentAlignment.MiddleRight;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.Padding = new Padding(4, 0, 4, 0);
            ApplyRoundRegion(button, 8);
        }

        public static void ApplyOutlineButton(IconButton button, bool accent = true)
        {
            Color border = accent ? AuthPalette.AccentLine : AuthPalette.FieldLine;
            Color ink = accent ? AuthPalette.Accent : AuthPalette.Ink;
            Color hover = accent ? AuthPalette.AccentSoft : AuthPalette.OutlineHover;
            button.BackColor = Color.White;
            button.ForeColor = ink;
            button.IconColor = ink;
            button.IconFont = IconFont.Auto;
            // IconChar.None vẫn tạo bitmap trong suốt; bỏ hẳn ảnh để chữ khỏi bị đẩy lệch phải
            if (button.IconChar == IconChar.None) button.Image = null;
            button.Font = accent ? AuthPalette.Button : AuthPalette.Link;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = hover;
            button.FlatAppearance.MouseDownBackColor = hover;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
            button.TextImageRelation = TextImageRelation.ImageBeforeText;
            button.ImageAlign = ContentAlignment.MiddleRight;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.Padding = new Padding(4, 0, 4, 0);
            button.Paint += (s, e) =>
            {
                if (button.Width <= 0 || button.Height <= 0) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                float r = 8f * AuthPalette.UiScale(button);
                using var path = AuthPalette.RoundRect(new RectangleF(0.5f, 0.5f, button.Width - 1f, button.Height - 1f), r);
                using var pen = new Pen(border, 1f);
                e.Graphics.DrawPath(pen, path);
            };
            ApplyRoundRegion(button, 8);
        }

        public static void ApplyRoundRegion(Control control, int logicalRadius)
        {
            void Update()
            {
                if (control.Width <= 0 || control.Height <= 0) return;
                float r = logicalRadius * AuthPalette.UiScale(control);
                using var path = AuthPalette.RoundRect(new RectangleF(0, 0, control.Width, control.Height), r);
                var old = control.Region;
                control.Region = new Region(path);
                old?.Dispose();
            }

            control.Resize += (_, _) => Update();
            Update();
        }
    }

    /// <summary>Panel nền ảnh bìa màn xác thực, double buffer để ảnh không nhấp nháy khi đổi kích thước.</summary>
    public class AuthPhotoPanel : Panel
    {
        public AuthPhotoPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }

    /// <summary>Panel bo góc đơn giản (nền + viền) dùng cho ô câu hỏi bảo mật, logo...</summary>
    public class AuthRoundedBox : Panel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public int CornerRadius { get; set; } = 8;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public Color FillColor { get; set; } = Color.White;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public Color BorderColor { get; set; } = Color.Empty;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public float BorderWidth { get; set; } = 1f;

        public AuthRoundedBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float s = AuthPalette.UiScale(this);
            var rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using var path = AuthPalette.RoundRect(rect, CornerRadius * s);
            using (var fill = new SolidBrush(FillColor))
            {
                g.FillPath(fill, path);
            }
            if (BorderColor != Color.Empty && BorderWidth > 0f)
            {
                using var pen = new Pen(BorderColor, BorderWidth);
                g.DrawPath(pen, path);
            }
        }
    }

    /// <summary>Banner thông báo (cảnh báo / lỗi / thành công) có icon FontAwesome và tự tính chiều cao.</summary>
    public class AuthBanner : AuthRoundedBox
    {
        private readonly IconPictureBox _icon;
        private readonly Label _label;
        private AuthBannerKind _kind = AuthBannerKind.Warning;

        public AuthBanner()
        {
            CornerRadius = 8;
            BorderWidth = 1f;
            _icon = new IconPictureBox
            {
                IconSize = 16,
                Size = new Size(16, 16),
                TabStop = false
            };
            _label = new Label
            {
                AutoSize = false,
                Font = AuthPalette.Banner,
                Margin = new Padding(0)
            };
            Controls.Add(_label);
            Controls.Add(_icon);
            ApplyKind();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AuthBannerKind Kind
        {
            get => _kind;
            set
            {
                _kind = value;
                ApplyKind();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string BannerText
        {
            get => _label.Text;
            set
            {
                _label.Text = value ?? string.Empty;
                PerformLayout();
            }
        }

        public void SetMessage(AuthBannerKind kind, string text)
        {
            _kind = kind;
            ApplyKind();
            _label.Text = text ?? string.Empty;
            PerformLayout();
        }

        private void ApplyKind()
        {
            switch (_kind)
            {
                case AuthBannerKind.Error:
                    FillColor = AuthPalette.DangerSoft;
                    BorderColor = AuthPalette.DangerLine;
                    _label.ForeColor = AuthPalette.DangerInk;
                    _icon.IconChar = IconChar.CircleExclamation;
                    _icon.IconColor = AuthPalette.Danger;
                    break;
                case AuthBannerKind.Success:
                    FillColor = AuthPalette.OkSoft;
                    BorderColor = AuthPalette.OkLine;
                    _label.ForeColor = AuthPalette.OkInk;
                    _icon.IconChar = IconChar.CircleCheck;
                    _icon.IconColor = AuthPalette.Ok;
                    break;
                default:
                    FillColor = AuthPalette.WarnSoft;
                    BorderColor = AuthPalette.WarnLine;
                    _label.ForeColor = AuthPalette.WarnInk;
                    _icon.IconChar = IconChar.TriangleExclamation;
                    _icon.IconColor = AuthPalette.Accent;
                    break;
            }
            _label.BackColor = FillColor;
            _icon.BackColor = FillColor;
            Invalidate();
        }

        public int ComputeHeight(int width)
        {
            int textW = Math.Max(40, width - AuthPalette.S(this, 51));
            string text = string.IsNullOrEmpty(_label.Text) ? "A" : _label.Text;
            var measured = TextRenderer.MeasureText(text, _label.Font, new Size(textW, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix);
            return Math.Max(AuthPalette.S(this, 38), measured.Height + AuthPalette.S(this, 20));
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            _icon.Location = new Point(AuthPalette.S(this, 13), AuthPalette.S(this, 11));
            _label.Location = new Point(AuthPalette.S(this, 38), AuthPalette.S(this, 10));
            _label.Size = new Size(
                Math.Max(10, Width - AuthPalette.S(this, 51)),
                Math.Max(10, Height - AuthPalette.S(this, 18)));
        }
    }

    /// <summary>Ô nhập liệu bo góc: icon trái, placeholder, ẩn/hiện mật khẩu, link phải (Gửi lại mã), viền đỏ khi lỗi.</summary>
    public class AuthTextBox : Panel
    {
        private readonly TextBox _inner;
        private readonly IconPictureBox _pic;
        private readonly IconPictureBox _errIcon;
        private readonly IconPictureBox _eye;
        private readonly LinkLabel _trail;

        private IconChar _iconChar = IconChar.None;
        private bool _isPassword;
        private bool _hasError;
        private bool _showErrorBadge = true;
        private string _trailingLinkText = string.Empty;

        public AuthTextBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            DoubleBuffered = true;

            _inner = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = AuthPalette.Input,
                BackColor = Color.White,
                ForeColor = AuthPalette.Ink,
                AutoSize = true
            };
            _inner.TextChanged += (_, _) => ValueChanged?.Invoke(this, EventArgs.Empty);
            _inner.Enter += (_, _) => Invalidate();
            _inner.Leave += (_, _) => Invalidate();

            _pic = new IconPictureBox
            {
                IconChar = IconChar.None,
                IconSize = 16,
                Size = new Size(16, 16),
                IconColor = AuthPalette.Faint,
                BackColor = Color.White,
                TabStop = false,
                Visible = false
            };
            _pic.Click += (_, _) => _inner.Focus();

            _errIcon = new IconPictureBox
            {
                IconChar = IconChar.CircleExclamation,
                IconSize = 15,
                Size = new Size(15, 15),
                IconColor = AuthPalette.Danger,
                BackColor = Color.White,
                TabStop = false,
                Visible = false
            };
            _errIcon.Click += (_, _) => _inner.Focus();

            _eye = new IconPictureBox
            {
                IconChar = IconChar.Eye,
                IconSize = 16,
                Size = new Size(16, 16),
                IconColor = AuthPalette.Faint,
                BackColor = Color.White,
                TabStop = false,
                Visible = false,
                Cursor = Cursors.Hand
            };
            _eye.Click += (_, _) => TogglePasswordVisibility();

            _trail = new LinkLabel
            {
                AutoSize = true,
                Visible = false,
                LinkColor = AuthPalette.Accent,
                ActiveLinkColor = AuthPalette.AccentHover,
                VisitedLinkColor = AuthPalette.Accent,
                LinkBehavior = LinkBehavior.HoverUnderline,
                Font = AuthPalette.LinkSmall,
                BackColor = Color.White,
                TabStop = false
            };

            Controls.Add(_inner);
            Controls.Add(_pic);
            Controls.Add(_errIcon);
            Controls.Add(_eye);
            Controls.Add(_trail);

            Click += (_, _) => _inner.Focus();
            Resize += (_, _) => LayoutChildren();
        }

        public TextBox Box => _inner;
        public LinkLabel TrailingLink => _trail;
        public event EventHandler? ValueChanged;

        public override string Text
        {
            get => _inner.Text;
            set => _inner.Text = value ?? string.Empty;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IconChar IconChar
        {
            get => _iconChar;
            set
            {
                _iconChar = value;
                _pic.IconChar = value;
                _pic.Visible = value != IconChar.None;
                LayoutChildren();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Placeholder
        {
            get => _inner.PlaceholderText;
            set => _inner.PlaceholderText = value ?? string.Empty;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string InputName
        {
            get => _inner.Name;
            set => _inner.Name = value ?? string.Empty;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsPassword
        {
            get => _isPassword;
            set
            {
                _isPassword = value;
                _inner.UseSystemPasswordChar = value;
                _eye.IconChar = IconChar.Eye;
                _eye.IconColor = AuthPalette.Faint;
                _eye.Visible = value;
                UpdateErrorBadge();
                LayoutChildren();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowErrorBadge
        {
            get => _showErrorBadge;
            set
            {
                _showErrorBadge = value;
                UpdateErrorBadge();
                LayoutChildren();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool HasError
        {
            get => _hasError;
            set
            {
                if (_hasError == value) return;
                _hasError = value;
                UpdateErrorBadge();
                LayoutChildren();
                Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TrailingLinkText
        {
            get => _trailingLinkText;
            set
            {
                _trailingLinkText = value ?? string.Empty;
                _trail.Text = _trailingLinkText;
                _trail.Visible = _trailingLinkText.Length > 0;
                UpdateErrorBadge();
                LayoutChildren();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Font FieldFont
        {
            get => _inner.Font;
            set
            {
                _inner.Font = value;
                LayoutChildren();
            }
        }

        public void SetError(bool hasError) => HasError = hasError;

        public void Clear() => _inner.Clear();

        public void FocusInput() => _inner.Focus();

        private void UpdateErrorBadge()
        {
            _errIcon.Visible = _hasError && _showErrorBadge && !_isPassword && _trailingLinkText.Length == 0;
        }

        private void TogglePasswordVisibility()
        {
            if (!_isPassword) return;
            _inner.UseSystemPasswordChar = !_inner.UseSystemPasswordChar;
            _eye.IconChar = _inner.UseSystemPasswordChar ? IconChar.Eye : IconChar.EyeSlash;
            _eye.IconColor = _inner.UseSystemPasswordChar ? AuthPalette.Faint : AuthPalette.Accent;
            _inner.Focus();
        }

        private void LayoutChildren()
        {
            if (_inner == null || Width <= 0 || Height <= 0) return;

            float s = AuthPalette.UiScale(this);
            int In(float logical) => (int)Math.Round(logical * s);
            int padInset = In(2);
            int innerH = _inner.PreferredHeight > 0 ? _inner.PreferredHeight : In(24);
            int iconSize = In(16);
            int midInnerY = padInset + (Height - 2 * padInset - innerH) / 2;
            int midIconY = padInset + (Height - 2 * padInset - iconSize) / 2;

            int left = In(14);
            if (_iconChar != IconChar.None)
            {
                _pic.IconSize = iconSize;
                _pic.Size = new Size(iconSize, iconSize);
                _pic.Location = new Point(In(12), midIconY);
                left = In(38);
            }

            int right = In(12);
            if (_isPassword)
            {
                right = In(36);
                _eye.IconSize = iconSize;
                _eye.Size = new Size(iconSize, iconSize);
                _eye.Location = new Point(Width - In(12) - iconSize, midIconY);
            }
            else if (_trailingLinkText.Length > 0)
            {
                int lw = _trail.PreferredWidth;
                right = lw + In(24);
                _trail.Location = new Point(Width - In(12) - lw, padInset + (Height - 2 * padInset - _trail.PreferredHeight) / 2);
            }
            else if (_showErrorBadge)
            {
                right = In(28);
            }

            int errSize = In(15);
            _errIcon.IconSize = errSize;
            _errIcon.Size = new Size(errSize, errSize);
            _errIcon.Location = new Point(Width - In(12) - errSize, padInset + (Height - 2 * padInset - errSize) / 2);

            int textW = Math.Max(In(20), Width - left - right);
            _inner.Location = new Point(left, midInnerY);
            if (_inner.Width != textW) _inner.Width = textW;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float s = AuthPalette.UiScale(this);
            bool focused = _inner.Focused;

            if (focused || _hasError)
            {
                Color glowColor = _hasError
                    ? Color.FromArgb(26, AuthPalette.Danger)
                    : Color.FromArgb(36, AuthPalette.Accent);
                var glowRect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
                using var glowPath = AuthPalette.RoundRect(glowRect, 10f * s);
                using var glowPen = new Pen(glowColor, 3f * s) { Alignment = PenAlignment.Center };
                g.DrawPath(glowPen, glowPath);
            }

            var rect = new RectangleF(2f * s, 2f * s, Width - 4f * s, Height - 4f * s);
            using var path = AuthPalette.RoundRect(rect, 8f * s);
            using (var fill = new SolidBrush(Color.White))
            {
                g.FillPath(fill, path);
            }
            Color border = _hasError ? AuthPalette.Danger : focused ? AuthPalette.Accent : AuthPalette.FieldLine;
            using (var pen = new Pen(border, (_hasError || focused ? 1.6f : 1.2f) * s))
            {
                g.DrawPath(pen, path);
            }
        }
    }

    /// <summary>CheckBox vẽ tùy biến: ô vuông bo góc màu cam + dấu tích trắng.</summary>
    public class AuthCheckBox : CheckBox
    {
        public AuthCheckBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            ForeColor = AuthPalette.LabelInk;
            Font = new Font("Segoe UI", 9F);
            AutoSize = false;
            Cursor = Cursors.Hand;
        }

        protected override void OnCheckedChanged(EventArgs e)
        {
            base.OnCheckedChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            var g = pevent.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float s = AuthPalette.UiScale(this);
            int Box(float v) => (int)Math.Round(v * s);

            var box = new Rectangle(0, (Height - Box(16)) / 2, Box(16), Box(16));
            using var path = AuthPalette.RoundRect(box, 4f * s);
            if (Checked)
            {
                using var fill = new SolidBrush(AuthPalette.Accent);
                g.FillPath(fill, path);
                using var pen = new Pen(Color.White, 2f * s)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                g.DrawLines(pen, new[]
                {
                    new PointF(box.X + 4f * s, box.Y + 8.2f * s),
                    new PointF(box.X + 7f * s, box.Y + 11f * s),
                    new PointF(box.X + 12f * s, box.Y + 5.2f * s)
                });
            }
            else
            {
                using var fill = new SolidBrush(Color.White);
                g.FillPath(fill, path);
                using var pen = new Pen(AuthPalette.FieldLine, 1.4f * s);
                g.DrawPath(pen, path);
            }

            int textX = Box(23);
            var textRect = new Rectangle(textX, 0, Math.Max(0, Width - textX), Height);
            TextRenderer.DrawText(g, Text, Font, textRect, ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            if (Focused)
            {
                ControlPaint.DrawFocusRectangle(g, textRect, ForeColor, BackColor);
            }
        }
    }

    /// <summary>Thẻ chọn (radio card) cho phương thức xác minh: vòng tròn radio + tiêu đề + mô tả.</summary>
    public class AuthOptionRow : Control
    {
        private string _title = string.Empty;
        private string _description = string.Empty;
        private bool _selected;

        public AuthOptionRow()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            TabStop = true;
            AccessibleRole = AccessibleRole.RadioButton;
            Font = AuthPalette.Subtitle;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Title
        {
            get => _title;
            set
            {
                _title = value ?? string.Empty;
                Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Description
        {
            get => _description;
            set
            {
                _description = value ?? string.Empty;
                Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Selected
        {
            get => _selected;
            set
            {
                if (_selected == value) return;
                _selected = value;
                Invalidate();
            }
        }

        protected override bool IsInputKey(Keys keyData) =>
            keyData == Keys.Space || keyData == Keys.Enter || base.IsInputKey(keyData);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                OnClick(EventArgs.Empty);
            }
            base.OnKeyDown(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float s = AuthPalette.UiScale(this);
            int Px(float v) => (int)Math.Round(v * s);

            var rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using var path = AuthPalette.RoundRect(rect, 8f * s);
            using (var fill = new SolidBrush(_selected ? AuthPalette.AccentSoft : Color.White))
            {
                g.FillPath(fill, path);
            }
            Color borderColor = _selected || Focused ? AuthPalette.Accent : AuthPalette.SoftLine;
            using (var pen = new Pen(borderColor, (_selected ? 1.5f : 1.1f) * s))
            {
                g.DrawPath(pen, path);
            }

            float ringSize = 17f * s;
            var ring = new RectangleF(13f * s, (Height - ringSize) / 2f, ringSize, ringSize);
            using (var white = new SolidBrush(Color.White))
            {
                g.FillEllipse(white, ring);
            }
            using (var ringPen = new Pen(_selected ? AuthPalette.Accent : AuthPalette.FieldLine, 1.6f * s))
            {
                g.DrawEllipse(ringPen, ring);
            }
            if (_selected)
            {
                float dotSize = 8f * s;
                using var dot = new SolidBrush(AuthPalette.Accent);
                g.FillEllipse(dot, ring.X + (ring.Width - dotSize) / 2f, ring.Y + (ring.Height - dotSize) / 2f, dotSize, dotSize);
            }

            int textX = Px(42);
            int textW = Math.Max(10, Width - textX - Px(12));
            int cy = Height / 2;
            int titleH = Px(20);
            TextRenderer.DrawText(g, _title, AuthPalette.OptionTitle,
                new Rectangle(textX, cy - titleH, textW, titleH), AuthPalette.Ink,
                TextFormatFlags.Left | TextFormatFlags.Bottom | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, _description, AuthPalette.OptionDesc,
                new Rectangle(textX, cy + Px(1), textW, Px(18)), AuthPalette.Muted,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Thanh tiến trình 2 bước (Xác minh tài khoản → Đặt mật khẩu mới).</summary>
    public class AuthStepper : Control
    {
        private string _step1Text = string.Empty;
        private string _step2Text = string.Empty;
        private int _currentStep = 1;

        public AuthStepper()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 28;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Step1Text
        {
            get => _step1Text;
            set
            {
                _step1Text = value ?? string.Empty;
                Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Step2Text
        {
            get => _step2Text;
            set
            {
                _step2Text = value ?? string.Empty;
                Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CurrentStep
        {
            get => _currentStep;
            set
            {
                _currentStep = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float s = AuthPalette.UiScale(this);
            int Px(float v) => (int)Math.Round(v * s);
            int circle = Px(24);
            int gap = Px(8);
            int top = (Height - circle) / 2;

            int textMax = Math.Max(20, Width - 2 * (circle + gap) - Px(24));
            var m1 = TextRenderer.MeasureText(_step1Text, AuthPalette.Stepper, new Size(int.MaxValue, Px(24)), TextFormatFlags.NoPadding);
            var m2 = TextRenderer.MeasureText(_step2Text, AuthPalette.Stepper, new Size(int.MaxValue, Px(24)), TextFormatFlags.NoPadding);
            int w1 = m1.Width + Px(14);
            int w2 = m2.Width + Px(14);
            if (w1 + w2 > textMax && w1 + w2 > 0)
            {
                int newW1 = Math.Max(Px(16), textMax * w1 / (w1 + w2));
                w2 = Math.Max(Px(16), textMax - newW1);
                w1 = Math.Max(Px(16), textMax - w2);
            }

            int x1 = 0;
            int text1X = circle + gap;
            int group2Start = Width - (circle + gap + w2);
            int x2 = group2Start;

            // Đường nối giữa 2 bước
            int lineStart = text1X + w1 + Px(10);
            int lineEnd = x2 - Px(10);
            if (lineEnd > lineStart)
            {
                using var linePen = new Pen(AuthPalette.SoftLine, 1.5f * s);
                g.DrawLine(linePen, lineStart, Height / 2f, lineEnd, Height / 2f);
            }

            DrawStepCircle(g, new Rectangle(x1, top, circle, circle), 1, _currentStep == 1, _currentStep > 1, s);
            DrawStepCircle(g, new Rectangle(x2, top, circle, circle), 2, _currentStep == 2, false, s);

            Color color1 = _currentStep == 1 ? AuthPalette.Ink : _currentStep > 1 ? AuthPalette.LabelInk : AuthPalette.Faint;
            Color color2 = _currentStep == 2 ? AuthPalette.Ink : _currentStep > 2 ? AuthPalette.LabelInk : AuthPalette.Faint;
            TextRenderer.DrawText(g, _step1Text, AuthPalette.Stepper,
                new Rectangle(text1X, 0, Math.Max(Px(16), w1), Height), color1,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, _step2Text, AuthPalette.Stepper,
                new Rectangle(x2 + circle + gap, 0, Math.Max(Px(16), w2), Height), color2,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }

        private static void DrawStepCircle(Graphics g, Rectangle rect, int stepNo, bool active, bool done, float s)
        {
            float radius = rect.Width / 2f;
            if (done)
            {
                using var fill = new SolidBrush(AuthPalette.Ok);
                g.FillEllipse(fill, rect);
                using var pen = new Pen(Color.White, 1.9f * s)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                float x = rect.X;
                float y = rect.Y;
                float d = rect.Width;
                g.DrawLines(pen, new[]
                {
                    new PointF(x + d * 0.29f, y + d * 0.52f),
                    new PointF(x + d * 0.44f, y + d * 0.66f),
                    new PointF(x + d * 0.71f, y + d * 0.37f)
                });
                return;
            }

            if (active)
            {
                using var fill = new SolidBrush(AuthPalette.Accent);
                g.FillEllipse(fill, rect);
            }
            else
            {
                using var fill = new SolidBrush(Color.White);
                g.FillEllipse(fill, rect);
                using var pen = new Pen(AuthPalette.FieldLine, 1.4f * s);
                g.DrawEllipse(pen, rect);
            }

            Color numberColor = active ? Color.White : AuthPalette.Faint;
            TextRenderer.DrawText(g, stepNo.ToString(), AuthPalette.StepNo, rect, numberColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }

    internal class AuthMenuColorTable : ProfessionalColorTable
    {
        public override Color MenuBorder => AuthPalette.SoftLine;
        public override Color MenuItemBorder => AuthPalette.AccentSoft;
        public override Color MenuItemSelected => AuthPalette.AccentSoft;
        public override Color MenuItemSelectedGradientBegin => AuthPalette.AccentSoft;
        public override Color MenuItemSelectedGradientEnd => AuthPalette.AccentSoft;
        public override Color ToolStripDropDownBackground => Color.White;
        public override Color ImageMarginGradientBegin => Color.White;
        public override Color ImageMarginGradientMiddle => Color.White;
        public override Color ImageMarginGradientEnd => Color.White;
    }

    /// <summary>Hộp chọn (dropdown) vẽ tùy biến cùng phong cách với AuthTextBox.</summary>
    public class AuthSelectBox : Control
    {
        private readonly List<string> _items = new();
        private int _selectedIndex = -1;
        private string _placeholder = string.Empty;
        private bool _hasError;
        private bool _hover;

        public event EventHandler? SelectedIndexChanged;

        public AuthSelectBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = AuthPalette.Input;
            TabStop = true;
            AccessibleRole = AccessibleRole.ComboBox;
            Cursor = Cursors.Hand;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IReadOnlyList<string> Items => _items;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                int idx = value < 0 || value >= _items.Count ? -1 : value;
                if (idx == _selectedIndex) return;
                _selectedIndex = idx;
                Invalidate();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? SelectedItem => _selectedIndex >= 0 && _selectedIndex < _items.Count ? _items[_selectedIndex] : null;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Placeholder
        {
            get => _placeholder;
            set { _placeholder = value ?? string.Empty; Invalidate(); }
        }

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

        public void SetItems(IEnumerable<string> items)
        {
            _items.Clear();
            _items.AddRange(items);
            if (_selectedIndex >= _items.Count) _selectedIndex = -1;
            Invalidate();
        }

        private void OpenDropDown()
        {
            if (_items.Count == 0) return;
            var menu = new ContextMenuStrip
            {
                ShowImageMargin = false,
                ShowCheckMargin = false,
                BackColor = Color.White,
                Font = Font,
                Renderer = new ToolStripProfessionalRenderer(new AuthMenuColorTable()) { RoundedEdges = false },
                AutoSize = false
            };
            int s = AuthPalette.S(this, 1);
            int itemH = 30 * s;
            int pad = 4 * s;
            for (int i = 0; i < _items.Count; i++)
            {
                int index = i;
                var mi = new ToolStripMenuItem(_items[i])
                {
                    AutoSize = false,
                    Height = itemH,
                    Width = Math.Max(40, Width - pad * 2),
                    ForeColor = AuthPalette.Ink,
                    Font = Font,
                    Padding = new Padding(10 * s, 0, 0, 0)
                };
                mi.Click += (_, _) => SelectedIndex = index;
                menu.Items.Add(mi);
            }
            menu.Size = new Size(Width, itemH * _items.Count + pad * 2);
            menu.Closed += (_, _) =>
            {
                if (IsHandleCreated) BeginInvoke(new Action(menu.Dispose));
            };
            menu.Show(this, new Point(0, Height + 4 * s));
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hover = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                Focus();
                OpenDropDown();
            }
        }

        protected override bool IsInputKey(Keys keyData) =>
            keyData == Keys.Space || keyData == Keys.Enter || keyData == Keys.Up || keyData == Keys.Down || base.IsInputKey(keyData);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter || e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
            {
                e.Handled = true;
                OpenDropDown();
            }
            base.OnKeyDown(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float s = AuthPalette.UiScale(this);
            bool focused = Focused;

            if (focused || _hasError)
            {
                Color glowColor = _hasError
                    ? Color.FromArgb(26, AuthPalette.Danger)
                    : Color.FromArgb(36, AuthPalette.Accent);
                var glowRect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
                using var glowPath = AuthPalette.RoundRect(glowRect, 10f * s);
                using var glowPen = new Pen(glowColor, 3f * s) { Alignment = PenAlignment.Center };
                g.DrawPath(glowPen, glowPath);
            }

            var rect = new RectangleF(2f * s, 2f * s, Width - 4f * s, Height - 4f * s);
            using var path = AuthPalette.RoundRect(rect, 8f * s);
            using (var fill = new SolidBrush(Color.White))
            {
                g.FillPath(fill, path);
            }
            Color border = _hasError ? AuthPalette.Danger : focused ? AuthPalette.Accent : _hover ? AuthPalette.Faint : AuthPalette.FieldLine;
            using (var pen = new Pen(border, (_hasError || focused ? 1.6f : 1.2f) * s))
            {
                g.DrawPath(pen, path);
            }

            float cx = Width - 22f * s;
            float cy = Height / 2f;
            using (var chevronPen = new Pen(AuthPalette.Faint, 1.6f * s)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            })
            {
                g.DrawLines(chevronPen, new[]
                {
                    new PointF(cx - 4.5f * s, cy - 2f * s),
                    new PointF(cx, cy + 2.5f * s),
                    new PointF(cx + 4.5f * s, cy - 2f * s)
                });
            }

            bool hasSelection = _selectedIndex >= 0 && _selectedIndex < _items.Count;
            string text = hasSelection ? _items[_selectedIndex] : _placeholder;
            Color fore = hasSelection ? AuthPalette.Ink : AuthPalette.Faint;
            var textRect = new Rectangle((int)(14f * s), (int)(2f * s),
                Math.Max(10, Width - (int)(14f * s) - (int)(34f * s)), Math.Max(10, Height - (int)(4f * s)));
            TextRenderer.DrawText(g, text, Font, textRect, fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}
