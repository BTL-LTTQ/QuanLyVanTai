using System.Text;

namespace QuanLyVanTai.UI.UserControls
{
    /// <summary>
    /// Nhãn vẽ văn bản hỗ trợ cú pháp **in đậm** và tự xuống dòng theo chiều rộng tối đa.
    /// Dùng TextRenderer (GDI) để đo và vẽ cùng một hệ số, tránh lệch giữa kích thước đo và vẽ.
    /// </summary>
    internal sealed class ChatRichTextLabel : Control
    {
        private const TextFormatFlags Flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;

        private sealed class Run
        {
            public string Text = string.Empty;
            public bool Bold;
            public int X;
            public int Width;
        }

        private sealed class Word
        {
            public readonly List<Run> Runs = new();
            public int X;
            public int Width;
        }

        private sealed class Line
        {
            public readonly List<Word> Words = new();
            public int Width;
        }

        private readonly Font _regularFont;
        private readonly Font _boldFont;
        private readonly List<Line> _lines = new();
        private string _richText = string.Empty;
        private int _maxWidth = 200;
        private int _lineHeight = 16;
        private bool _rebuilding;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int MaxTextWidth
        {
            get => _maxWidth;
            set
            {
                int v = Math.Max(40, value);
                if (_maxWidth == v) return;
                _maxWidth = v;
                if (!_rebuilding) Rebuild();
            }
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string RichText
        {
            get => _richText;
            set
            {
                string v = value ?? string.Empty;
                if (_richText == v) return;
                _richText = v;
                if (!_rebuilding) Rebuild();
            }
        }

        public ChatRichTextLabel(Font regularFont, Font boldFont)
        {
            _regularFont = regularFont;
            _boldFont = boldFont;
            SetStyle(ControlStyles.UserPaint
                     | ControlStyles.AllPaintingInWmPaint
                     | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = Color.FromArgb(30, 41, 59);
            TabStop = false;
        }

        private void Rebuild()
        {
            _rebuilding = true;
            try
            {
                _lines.Clear();
                using var g = CreateGraphics();
                _lineHeight = TextRenderer.MeasureText(g, "Ag", _regularFont, new Size(int.MaxValue, int.MaxValue), Flags).Height;
                int spaceWidth = TextRenderer.MeasureText(g, " ", _regularFont, new Size(int.MaxValue, int.MaxValue), Flags).Width;

                string text = _richText.Replace("\r\n", "\n").Replace('\r', '\n');
                var line = new Line();
                var word = new Word();
                var runText = new StringBuilder();
                bool runBold = false;
                bool bold = false;

                void FlushRun()
                {
                    if (runText.Length == 0) return;
                    string s = runText.ToString();
                    int rw = TextRenderer.MeasureText(g, s, runBold ? _boldFont : _regularFont, new Size(int.MaxValue, int.MaxValue), Flags).Width;
                    word.Runs.Add(new Run { Text = s, Bold = runBold, X = word.Width, Width = rw });
                    word.Width += rw;
                    runText.Clear();
                }

                void FlushWord()
                {
                    FlushRun();
                    if (word.Runs.Count == 0) return;
                    int gap = line.Words.Count > 0 ? spaceWidth : 0;
                    if (line.Words.Count > 0 && line.Width + gap + word.Width > _maxWidth)
                    {
                        _lines.Add(line);
                        line = new Line();
                        gap = 0;
                    }
                    word.X = line.Width + gap;
                    line.Words.Add(word);
                    line.Width = word.X + word.Width;
                    word = new Word();
                }

                void FlushLine()
                {
                    FlushWord();
                    _lines.Add(line);
                    line = new Line();
                }

                for (int i = 0; i < text.Length; i++)
                {
                    char c = text[i];
                    if (c == '*' && i + 1 < text.Length && text[i + 1] == '*')
                    {
                        FlushRun();
                        bold = !bold;
                        runBold = bold;
                        i++;
                    }
                    else if (c == '\n')
                    {
                        FlushLine();
                    }
                    else if (char.IsWhiteSpace(c))
                    {
                        FlushWord();
                    }
                    else
                    {
                        if (runText.Length == 0) runBold = bold;
                        runText.Append(c);
                    }
                }

                FlushWord();
                if (line.Words.Count > 0 || _lines.Count == 0)
                    _lines.Add(line);

                int maxLineWidth = 0;
                foreach (var l in _lines)
                    if (l.Width > maxLineWidth) maxLineWidth = l.Width;

                bool empty = _lines.Count == 1 && _lines[0].Words.Count == 0 && text.Length == 0;
                int width = empty ? 1 : Math.Min(_maxWidth, maxLineWidth) + 1;
                int height = empty ? 1 : _lines.Count * _lineHeight;
                if (Size.Width != width || Size.Height != height)
                    Size = new Size(width, height);
            }
            finally
            {
                _rebuilding = false;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int y = 0;
            foreach (var line in _lines)
            {
                foreach (var word in line.Words)
                {
                    foreach (var run in word.Runs)
                    {
                        TextRenderer.DrawText(e.Graphics, run.Text, run.Bold ? _boldFont : _regularFont,
                            new Point(word.X + run.X, y), ForeColor, Flags);
                    }
                }
                y += _lineHeight;
            }
        }
    }
}
