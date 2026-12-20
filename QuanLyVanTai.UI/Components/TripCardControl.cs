using System.ComponentModel;
using System.Drawing.Drawing2D;
using Core.Configs;
using Core.Helpers;
using FontAwesome.Sharp;

namespace QuanLyVanTai.UI.Components
{
    public sealed class TripCardInfo
    {
        public int ScheduleId { get; init; }
        public DateTime DepartureTime { get; init; }
        public DateTime ArrivalTime { get; init; }
        public string RouteName { get; init; } = string.Empty;
        public string Origin { get; init; } = string.Empty;
        public string Destination { get; init; } = string.Empty;
        public decimal DistanceKm { get; init; }
        public decimal EstimatedHours { get; init; }
        public string VehicleType { get; init; } = string.Empty;
        public string LicensePlate { get; init; } = string.Empty;
        public int AvailableSeats { get; init; }
        public int TotalSeats { get; init; }
        public decimal BasePrice { get; init; }
    }

    /// <summary>Thẻ chuyến xe gọn (giờ đi → giờ đến, loại xe, chỗ trống, tuyến, giá) thay cho bảng nhiều cột.</summary>
    public class TripCardControl : Panel
    {
        private const int CardHeight = 142;
        private const int ButtonWidth = 132;
        private const int ButtonHeight = 38;

        private static readonly Color Accent = ColorTranslator.FromHtml("#EA580C");
        private static readonly Color Ink = ColorTranslator.FromHtml("#0F172A");
        private static readonly Color SoftInk = ColorTranslator.FromHtml("#334155");
        private static readonly Color Muted = ColorTranslator.FromHtml("#64748B");
        private static readonly Color Line = ColorTranslator.FromHtml("#E2E8F0");
        private static readonly Color LineHover = ColorTranslator.FromHtml("#FDBA74");
        private static readonly Color SelectedBg = ColorTranslator.FromHtml("#FFF7ED");
        private static readonly Color HoverBg = ColorTranslator.FromHtml("#FFFBF5");
        private static readonly Color Danger = ColorTranslator.FromHtml("#DC2626");
        private static readonly Color ChipBg = ColorTranslator.FromHtml("#F1F5F9");

        private static readonly Font TimeFont = new("Segoe UI", 15F, FontStyle.Bold);
        private static readonly Font MetaFont = new("Segoe UI", 8.5F);
        private static readonly Font InfoFont = new("Segoe UI", 9.5F, FontStyle.Bold);
        private static readonly Font RouteFont = new("Segoe UI", 9F);
        private static readonly Font PriceFont = new("Segoe UI", 14F, FontStyle.Bold);
        private static readonly Font ChipFont = new("Segoe UI", 8F, FontStyle.Bold);

        private const TextFormatFlags SingleLineFlags =
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding |
            TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;

        private const TextFormatFlags MeasureFlags =
            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;

        private readonly IconButton _btnSelect;
        private bool _isSelected;
        private bool _hover;

        public TripCardControl(TripCardInfo info)
        {
            Info = info ?? throw new ArgumentNullException(nameof(info));

            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            DoubleBuffered = true;
            Cursor = Cursors.Hand;

            _btnSelect = new IconButton
            {
                Name = "btnSelectTrip",
                TabStop = true,
                Cursor = Cursors.Hand
            };
            _btnSelect.Click += (_, _) => RaiseTripSelected();
            Controls.Add(_btnSelect);

            float s = DpiScale;
            Height = (int)Math.Round(CardHeight * s);
            Width = (int)Math.Round(400 * s);

            CultureHelper.CultureChanged += OnCultureChanged;
            UpdateButtonStyle();
            UpdateAccessibleName();
        }

        public TripCardInfo Info { get; }

        public event EventHandler? TripSelected;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected == value) return;
                _isSelected = value;
                UpdateButtonStyle();
                Invalidate();
            }
        }

        private float DpiScale => RoundedStyle.Scale(this);

        private string MetaText
        {
            get
            {
                string duration = FormatDuration();
                if (Info.DistanceKm > 0)
                    return duration.Length > 0 ? $"{duration} • {Info.DistanceKm:0.#} km" : $"{Info.DistanceKm:0.#} km";
                return duration;
            }
        }

        private string InfoText
        {
            get
            {
                string seats = Info.AvailableSeats > 0
                    ? $"{Info.AvailableSeats} {UiTranslator.Translate("chỗ trống")}"
                    : UiTranslator.Translate("Hết chỗ");
                return string.IsNullOrWhiteSpace(Info.VehicleType) ? seats : $"{Info.VehicleType} • {seats}";
            }
        }

        private string RouteText =>
            !string.IsNullOrWhiteSpace(Info.Origin) && !string.IsNullOrWhiteSpace(Info.Destination)
                ? $"{Info.Origin} → {Info.Destination}"
                : Info.RouteName;

        private string PriceText => $"{Info.BasePrice:N0}đ";

        private string FormatDuration()
        {
            decimal hours = Info.EstimatedHours;
            if (hours <= 0 && Info.ArrivalTime > Info.DepartureTime)
                hours = (decimal)(Info.ArrivalTime - Info.DepartureTime).TotalHours;
            if (hours <= 0) return string.Empty;

            int totalMinutes = (int)Math.Round(hours * 60m);
            int h = totalMinutes / 60;
            int m = totalMinutes % 60;
            return m == 0 ? $"{h}h" : $"{h}h{m:00}";
        }

        private void UpdateButtonStyle()
        {
            if (_isSelected)
            {
                _btnSelect.Text = "Đang chọn";
                RoundedStyle.ApplyRoundedButton(_btnSelect, ButtonRole.Primary, IconChar.CircleCheck);
            }
            else
            {
                _btnSelect.IconChar = IconChar.None;
                _btnSelect.Image = null;
                _btnSelect.Text = "Chọn chuyến";
                RoundedStyle.ApplyRoundedButton(_btnSelect, ButtonRole.Outline, IconChar.None);
            }
            LayoutButton();
        }

        private void UpdateAccessibleName()
        {
            AccessibleName = string.IsNullOrWhiteSpace(RouteText)
                ? $"Chuyến {Info.DepartureTime:HH:mm} {Info.LicensePlate}".Trim()
                : $"Chuyến {Info.DepartureTime:HH:mm} {RouteText} {Info.LicensePlate}".Trim();
        }

        private void OnCultureChanged()
        {
            UpdateAccessibleName();
            Invalidate();
        }

        private void RaiseTripSelected() => TripSelected?.Invoke(this, EventArgs.Empty);

        private void LayoutButton()
        {
            if (_btnSelect is null) return;
            float s = DpiScale;
            int w = (int)Math.Round(ButtonWidth * s);
            int h = (int)Math.Round(ButtonHeight * s);
            _btnSelect.Size = new Size(w, h);
            _btnSelect.Location = new Point(Width - (int)Math.Round(12 * s) - w, Height - (int)Math.Round(6 * s) - h);
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            LayoutButton();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                CultureHelper.CultureChanged -= OnCultureChanged;
            }
            base.Dispose(disposing);
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            RaiseTripSelected();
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
            _hover = ClientRectangle.Contains(PointToClient(Cursor.Position));
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 0 || Height <= 0) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float s = DpiScale;

            var cardRect = new RectangleF(1f * s, 1f * s, Width - 2f * s, Height - 2f * s);
            using (var path = RoundedStyle.CreateRoundPath(cardRect, 12f * s))
            {
                Color bg = _isSelected ? SelectedBg : _hover ? HoverBg : Color.White;
                Color border = _isSelected ? Accent : _hover ? LineHover : Line;
                float borderWidth = _isSelected ? 1.8f : 1.1f;
                using (var fill = new SolidBrush(bg))
                    g.FillPath(fill, path);
                using (var pen = new Pen(border, borderWidth * s))
                    g.DrawPath(pen, path);
            }

            int left = (int)Math.Round(14 * s);
            int right = Width - (int)Math.Round(14 * s);
            int textWidth = Math.Max(10, right - left);

            int chipWidth = DrawPlateChip(g, right, s);
            DrawTimeRow(g, left, right - (chipWidth > 0 ? chipWidth + (int)Math.Round(8 * s) : 0), s);
            DrawRow(g, MetaText, MetaFont, Muted, left, 46, textWidth, s);
            DrawRow(g, InfoText, InfoFont, Info.AvailableSeats > 0 ? SoftInk : Danger, left, 66, textWidth, s);
            DrawRow(g, RouteText, RouteFont, Muted, left, 86, textWidth, s);
            DrawPrice(g, left, right, s);
        }

        private int DrawPlateChip(Graphics g, int right, float s)
        {
            if (string.IsNullOrWhiteSpace(Info.LicensePlate)) return 0;

            Size plateSize = TextRenderer.MeasureText(g, Info.LicensePlate, ChipFont, new Size(int.MaxValue, int.MaxValue), MeasureFlags);
            int chipW = plateSize.Width + (int)Math.Round(18 * s);
            int chipH = (int)Math.Round(22 * s);
            int chipX = right - chipW;
            int timeTop = (int)Math.Round(10 * s);
            int timeH = (int)Math.Round(28 * s);
            int chipY = timeTop + (timeH - chipH) / 2;

            using var chipPath = RoundedStyle.CreateRoundPath(new RectangleF(chipX, chipY, chipW, chipH), chipH / 2f);
            using (var fill = new SolidBrush(ChipBg))
                g.FillPath(fill, chipPath);
            TextRenderer.DrawText(g, Info.LicensePlate, ChipFont, new Rectangle(chipX, chipY, chipW, chipH), SoftInk,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            return chipW;
        }

        private void DrawTimeRow(Graphics g, int left, int right, float s)
        {
            int timeTop = (int)Math.Round(10 * s);
            int timeH = (int)Math.Round(28 * s);
            string dep = Info.DepartureTime.ToString("HH:mm");
            string arr = Info.ArrivalTime.ToString("HH:mm");

            Size depSize = TextRenderer.MeasureText(g, dep, TimeFont, new Size(int.MaxValue, int.MaxValue), MeasureFlags);
            TextRenderer.DrawText(g, dep, TimeFont, new Rectangle(left, timeTop, depSize.Width + 4, timeH), Ink, SingleLineFlags);

            int lineStart = left + depSize.Width + (int)Math.Round(8 * s);
            float cy = timeTop + timeH / 2f;
            int lineEnd = lineStart + (int)Math.Round(44 * s);

            using (var dot = new SolidBrush(Accent))
                g.FillEllipse(dot, lineStart, cy - 3.5f * s, 7f * s, 7f * s);
            using (var pen = new Pen(Color.FromArgb(203, 213, 225), 1.6f * s))
            {
                float x1 = lineStart + 9f * s;
                float x2 = lineEnd - 4f * s;
                if (x2 > x1) g.DrawLine(pen, x1, cy, x2, cy);
                g.DrawLines(pen, new[]
                {
                    new PointF(x2 - 6f * s, cy - 4f * s),
                    new PointF(x2, cy),
                    new PointF(x2 - 6f * s, cy + 4f * s)
                });
            }

            int arrX = (int)Math.Round(lineEnd + 8 * s);
            if (arrX < right)
            {
                TextRenderer.DrawText(g, arr, TimeFont, new Rectangle(arrX, timeTop, right - arrX, timeH), Ink, SingleLineFlags);
            }
        }

        private static void DrawRow(Graphics g, string text, Font font, Color color, int x, int centerLogical, int width, float s)
        {
            if (string.IsNullOrEmpty(text)) return;
            int h = font.Height + 2;
            int y = (int)Math.Round(centerLogical * s) - h / 2;
            TextRenderer.DrawText(g, text, font, new Rectangle(x, y, Math.Max(10, width), h), color, SingleLineFlags);
        }

        private void DrawPrice(Graphics g, int left, int right, float s)
        {
            int priceWidth = Math.Max(10, right - left - _btnSelect.Width - (int)Math.Round(8 * s));
            int h = PriceFont.Height + 2;
            int y = (int)Math.Round(117 * s) - h / 2;
            TextRenderer.DrawText(g, PriceText, PriceFont, new Rectangle(left, y, priceWidth, h), Accent, SingleLineFlags);
        }
    }
}
