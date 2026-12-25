using System.Drawing.Drawing2D;
using Core.Configs;
using Core.Logging;
using FontAwesome.Sharp;
using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL;
using QuanLyVanTai.UI.Utils;

namespace QuanLyVanTai.UI.UserControls
{
    /// <summary>
    /// Widget AI Chatbot nổi ở góc phải màn hình.
    /// Kiến trúc: UserControl chứa FAB toggle button + panel chat (ẩn/hiện khi bấm FAB).
    /// </summary>
    public class UcAiChatbot : UserControl
    {
        // === Event thông báo trạng thái đóng/mở cho Form cha ===
        public event EventHandler? ChatToggled;

        // === Services ===
        private IAiChatbotService? _chatbotService;
        private readonly List<ChatMessageDto> _history = new();
        private CancellationTokenSource? _cts;

        // === Kích thước cố định (đơn vị 96 DPI, nhân _scale khi dựng) ===
        private const int FabSize = 56;
        private const int ChatW = 360;
        private const int ChatH = 480;
        private const int HeaderH = 58;
        private const int TabsH = 42;
        private const int InputH = 58;
        private const int LoadingH = 3;

        // === Màu theo bộ nhận diện cam ===
        private static readonly Color Primary = Color.FromArgb(234, 88, 12);
        private static readonly Color PrimaryHover = Color.FromArgb(194, 65, 12);
        private static readonly Color PrimaryDown = Color.FromArgb(154, 52, 18);
        private static readonly Color PrimarySoft = Color.FromArgb(255, 237, 213);
        private static readonly Color PrimaryLighter = Color.FromArgb(255, 247, 237);
        private static readonly Color OutlineBorder = Color.FromArgb(253, 186, 116);
        private static readonly Color Surface = Color.FromArgb(248, 250, 252);
        private static readonly Color BorderLight = Color.FromArgb(226, 232, 240);
        private static readonly Color InputBorder = Color.FromArgb(203, 213, 225);
        private static readonly Color TextMain = Color.FromArgb(30, 41, 59);
        private static readonly Color NoteText = Color.FromArgb(154, 52, 18);
        private static readonly Color Danger = Color.FromArgb(239, 68, 68);
        private static readonly Color DangerHover = Color.FromArgb(220, 38, 38);
        private static readonly Color DangerBg = Color.FromArgb(254, 226, 226);
        private static readonly Color DangerBorder = Color.FromArgb(252, 165, 165);
        private static readonly Color DangerText = Color.FromArgb(185, 28, 28);

        // === UI Controls ===
        private Panel pnlChat = null!;
        private Panel pnlHeader = null!;
        private Panel pnlTabs = null!;
        private Panel pnlInput = null!;
        private Panel pnlInputBox = null!;
        private FlowLayoutPanel flowMsgs = null!;
        private FlowLayoutPanel pnlSuggestions = null!;
        private TextBox txtInput = null!;
        private Label lblPlaceholder = null!;
        private IconButton btnSend = null!;
        private IconButton btnStop = null!;
        private IconButton btnFab = null!;
        private IconButton btnClear = null!;
        private IconButton btnClose = null!;
        private Label lblStatus = null!;
        private ProgressBar pbLoading = null!;
        private ToolTip toolTip = null!;

        // === Font ===
        private Font _fontMsg = null!;
        private Font _fontMsgBold = null!;
        private Font _fontChip = null!;
        private Font _fontAvatar = null!;
        private Font _fontTag = null!;

        private float _scale = 1f;
        private bool _uiBuilt;
        private bool _layingOut;
        private bool _isOpen = false;
        private bool _waiting = false;
        private string? _context;
        private readonly List<MessageRow> _rows = new();

        // === Kéo thả nút chat tự do trong form ===
        private bool _draggingFab;
        private bool _dragMoved;
        private bool _userPositioned;
        private Point _dragStartCursor;
        private Point _dragStartLocation;
        private Point _fabAnchor;

        public bool IsOpen => _isOpen;

        public bool UserPositioned => _userPositioned;

        /// <summary>Giữ nút chat đúng chỗ người dùng đã kéo khi panel mở/đóng hoặc form resize.</summary>
        public void ApplyUserPosition()
        {
            if (!_userPositioned || Parent == null) return;
            var offset = new Point(btnFab.Left, btnFab.Top);
            Location = ClampToParent(new Point(_fabAnchor.X - offset.X, _fabAnchor.Y - offset.Y));
            _fabAnchor = new Point(Left + btnFab.Left, Top + btnFab.Top);
            BringToFront();
        }

        public UcAiChatbot()
        {
            AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.Transparent;
            toolTip = new ToolTip();

            if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                EnsureUi();
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            EnsureUi();

            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime && !DesignMode)
            {
                Task.Run(InitServiceAsync);
            }
        }

        private void EnsureUi()
        {
            if (_uiBuilt) return;
            _uiBuilt = true;
            _scale = DeviceDpi > 0 ? DeviceDpi / 96f : 1f;
            BuildUI();
            UpdateLayoutState(false);
        }

        private int Dp(int v) => (int)Math.Round(v * _scale);

        // ===================================================================
        // XÂY DỰNG GIAO DIỆN
        // ===================================================================
        private void BuildUI()
        {
            _fontMsg = new Font("Segoe UI", 9.25F);
            _fontMsgBold = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            _fontChip = new Font("Segoe UI", 8F, FontStyle.Bold);
            _fontAvatar = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            _fontTag = new Font("Segoe UI", 7.5F, FontStyle.Italic);

            BuildFab();
            BuildChatPanel();
        }

        private void BuildFab()
        {
            btnFab = new IconButton
            {
                Name = "btnChatFab",
                Size = new Size(Dp(FabSize), Dp(FabSize)),
                IconChar = IconChar.CommentDots,
                IconColor = Color.White,
                IconSize = Dp(26),
                BackColor = Primary,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Text = string.Empty,
                TabStop = false
            };
            btnFab.FlatAppearance.BorderSize = 0;
            btnFab.FlatAppearance.MouseOverBackColor = PrimaryHover;
            btnFab.FlatAppearance.MouseDownBackColor = PrimaryDown;

            ApplyCircleRegion(btnFab);
            btnFab.SizeChanged += (s, e) => ApplyCircleRegion(btnFab);
            btnFab.Click += (s, e) =>
            {
                // Button bắn Click trước MouseUp: vừa kéo thả xong thì không coi là bấm mở/đóng chat
                if (_dragMoved) return;
                ToggleChat();
            };
            btnFab.MouseDown += BtnFab_MouseDown;
            btnFab.MouseMove += BtnFab_MouseMove;
            btnFab.MouseUp += BtnFab_MouseUp;
            btnFab.MouseCaptureChanged += (s, e) =>
            {
                if (_draggingFab && !btnFab.Capture) EndDrag();
            };

            toolTip.SetToolTip(btnFab, "Chatbot AI - Tư vấn lịch trình & giá vé nhà xe");
            this.Controls.Add(btnFab);
        }

        private void BtnFab_MouseDown(object? sender, MouseEventArgs e)
        {
            _dragMoved = false;
            if (e.Button != MouseButtons.Left || Parent == null) return;
            _draggingFab = true;
            _dragStartCursor = Cursor.Position;
            _dragStartLocation = Location;
            // Giữ chuột trên nút: nếu không, kéo nhanh làm con trỏ rời khỏi nút và mất MouseMove
            btnFab.Capture = true;
        }

        private void BtnFab_MouseMove(object? sender, MouseEventArgs e)
        {
            if (!_draggingFab || Parent == null) return;
            Point now = Cursor.Position;
            int dx = now.X - _dragStartCursor.X;
            int dy = now.Y - _dragStartCursor.Y;
            if (!_dragMoved && Math.Abs(dx) + Math.Abs(dy) < 5) return;
            if (!_dragMoved)
            {
                _dragMoved = true;
                btnFab.Cursor = Cursors.SizeAll;
            }
            Location = ClampToParent(new Point(_dragStartLocation.X + dx, _dragStartLocation.Y + dy));
        }

        private void BtnFab_MouseUp(object? sender, MouseEventArgs e)
        {
            if (btnFab.Capture) btnFab.Capture = false;
            EndDrag();
        }

        private void EndDrag()
        {
            _draggingFab = false;
            btnFab.Cursor = Cursors.Hand;
            if (!_dragMoved) return;
            _userPositioned = true;
            _fabAnchor = new Point(Left + btnFab.Left, Top + btnFab.Top);
        }

        private Point ClampToParent(Point location)
        {
            if (Parent == null) return location;
            int maxX = Math.Max(0, Parent.ClientSize.Width - Width);
            int maxY = Math.Max(0, Parent.ClientSize.Height - Height);
            return new Point(Math.Clamp(location.X, 0, maxX), Math.Clamp(location.Y, 0, maxY));
        }

        private void BuildChatPanel()
        {
            pnlChat = new Panel
            {
                Size = new Size(Dp(ChatW), Dp(ChatH)),
                Location = Point.Empty,
                BackColor = Color.White,
                Visible = false
            };
            pnlChat.Paint += (s, e) =>
            {
                using var pen = new Pen(BorderLight, Math.Max(1f, _scale));
                e.Graphics.DrawRectangle(pen, 0, 0, pnlChat.Width - 1, pnlChat.Height - 1);
            };

            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Color.White
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, Dp(HeaderH)));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, Dp(TabsH)));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, Dp(LoadingH)));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, Dp(InputH)));

            BuildHeader();
            BuildTabs();
            BuildMessageArea();
            BuildLoadingBar();
            BuildInputBar();

            tbl.Controls.Add(pnlHeader, 0, 0);
            tbl.Controls.Add(pnlTabs, 0, 1);
            tbl.Controls.Add(flowMsgs, 0, 2);
            tbl.Controls.Add(pbLoading, 0, 3);
            tbl.Controls.Add(pnlInput, 0, 4);

            pnlChat.Controls.Add(tbl);
            this.Controls.Add(pnlChat);
        }

        private void BuildHeader()
        {
            pnlHeader = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                BackColor = Primary
            };

            var picRobot = new IconPictureBox
            {
                IconChar = IconChar.Robot,
                IconColor = Color.White,
                IconSize = Dp(24),
                Size = new Size(Dp(30), Dp(30)),
                Location = new Point(Dp(12), Dp(14)),
                BackColor = Color.Transparent
            };

            var lblTitle = new Label
            {
                Text = "Trợ Lý Ảo VanTai",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(Dp(48), Dp(9))
            };

            lblStatus = new Label
            {
                Text = "● Đang chuẩn bị...",
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                ForeColor = PrimarySoft,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(Dp(50), Dp(32))
            };

            btnClear = MakeHeaderButton(IconChar.RotateLeft, 14, "Xóa lịch sử hội thoại", ClearHistory);
            btnClose = MakeHeaderButton(IconChar.Xmark, 16, "Đóng khung chat", (s, e) => ToggleChat());

            pnlHeader.Controls.AddRange(new Control[] { picRobot, lblTitle, lblStatus, btnClear, btnClose });
            pnlHeader.Resize += (s, e) =>
            {
                int sz = Dp(28);
                btnClose.Location = new Point(pnlHeader.Width - sz - Dp(10), Dp(15));
                btnClear.Location = new Point(btnClose.Left - sz - Dp(4), Dp(15));
            };
        }

        private IconButton MakeHeaderButton(IconChar icon, int iconSize, string tip, EventHandler onClick)
        {
            var b = new IconButton
            {
                Name = "btnChat" + icon,
                IconChar = icon,
                IconColor = Color.White,
                IconSize = Dp(iconSize),
                Size = new Size(Dp(28), Dp(28)),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Text = string.Empty,
                TabStop = false
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 255, 255, 255);
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(80, 255, 255, 255);
            b.Click += onClick;
            toolTip.SetToolTip(b, tip);
            return b;
        }

        private void BuildTabs()
        {
            pnlTabs = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                BackColor = Color.White
            };

            pnlSuggestions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(Dp(8), Dp(7), Dp(8), Dp(6)),
                WrapContents = false,
                AutoScroll = false,
                BackColor = Color.White
            };
            pnlTabs.Controls.Add(pnlSuggestions);

            AddSuggestionChip("🎫 Giá vé", "Giá vé");
            AddSuggestionChip("🕐 Lịch trình", "Lịch trình");
            AddSuggestionChip("📍 Điểm đón", "Điểm đón");
            AddSuggestionChip("🚌 Loại xe", "Loại xe");
        }

        private void AddSuggestionChip(string display, string query)
        {
            int textWidth = TextRenderer.MeasureText(display, _fontChip, new Size(1000, 100), TextFormatFlags.NoPadding).Width;
            var btn = new Button
            {
                Name = "btnChatChip",
                Text = display,
                Width = textWidth + Dp(18),
                Height = Dp(27),
                Font = _fontChip,
                BackColor = Color.White,
                ForeColor = Primary,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, Dp(5), 0),
                TabStop = false,
                Tag = query
            };
            btn.FlatAppearance.BorderColor = OutlineBorder;
            btn.FlatAppearance.MouseOverBackColor = PrimaryLighter;
            btn.FlatAppearance.MouseDownBackColor = PrimarySoft;
            btn.Click += (s, e) =>
            {
                txtInput.Text = query;
                _ = SendAsync();
            };
            pnlSuggestions.Controls.Add(btn);
        }

        private void BuildMessageArea()
        {
            flowMsgs = new FlowLayoutPanel
            {
                Name = "flowChatMessages",
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Surface,
                Padding = new Padding(Dp(10), Dp(10), Dp(10), Dp(6)),
                Margin = Padding.Empty
            };
            flowMsgs.ClientSizeChanged += (s, e) =>
            {
                if (_layingOut) return;
                foreach (var row in _rows)
                    UpdateRowLayout(row);
            };
        }

        private void BuildLoadingBar()
        {
            pbLoading = new ProgressBar
            {
                Name = "pbChatLoading",
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Style = ProgressBarStyle.Marquee,
                MarqueeAnimationSpeed = 25,
                Visible = false
            };
        }

        private void BuildInputBar()
        {
            pnlInput = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                BackColor = Color.White
            };
            pnlInput.Paint += (s, e) =>
            {
                using var pen = new Pen(BorderLight, 1f);
                e.Graphics.DrawLine(pen, 0, 0, pnlInput.Width, 0);
            };

            pnlInputBox = new Panel { BackColor = Color.White };
            pnlInputBox.Paint += (s, e) =>
            {
                using var path = RoundedRect(new Rectangle(0, 0, pnlInputBox.Width - 1, pnlInputBox.Height - 1), Dp(8));
                using var pen = new Pen(InputBorder, 1f);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawPath(pen, path);
            };
            pnlInputBox.Resize += (s, e) =>
            {
                using var path = RoundedRect(new Rectangle(0, 0, pnlInputBox.Width, pnlInputBox.Height), Dp(8));
                var old = pnlInputBox.Region;
                pnlInputBox.Region = new Region(path);
                old?.Dispose();
            };

            txtInput = new TextBox
            {
                Name = "txtChatInput",
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9.5F),
                BackColor = Color.White,
                ForeColor = TextMain
            };
            txtInput.TextChanged += (s, e) => lblPlaceholder.Visible = txtInput.TextLength == 0;
            txtInput.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    _ = SendAsync();
                }
            };
            lblPlaceholder = new Label
            {
                Name = "lblChatPlaceholder",
                Text = "Nhập câu hỏi... (Enter gửi)",
                Font = txtInput.Font,
                ForeColor = Color.FromArgb(148, 163, 184),
                BackColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false,
                UseMnemonic = false,
                Cursor = Cursors.IBeam
            };
            lblPlaceholder.MouseDown += (s, e) => txtInput.Focus();
            pnlInputBox.Controls.Add(txtInput);
            pnlInputBox.Controls.Add(lblPlaceholder);
            lblPlaceholder.BringToFront();
            pnlInputBox.Resize += (s, e) =>
            {
                int th = txtInput.PreferredHeight;
                int ty = Math.Max(0, (pnlInputBox.Height - th) / 2);
                int tx = Dp(10);
                int tw = Math.Max(Dp(40), pnlInputBox.Width - Dp(20));
                txtInput.SetBounds(tx, ty, tw, th);
                lblPlaceholder.SetBounds(tx + 1, ty + Dp(1), tw - 2, th - Dp(2));
            };

            btnSend = new IconButton
            {
                Name = "btnChatSend",
                IconChar = IconChar.PaperPlane,
                IconColor = Color.White,
                IconSize = Dp(16),
                BackColor = Primary,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Text = string.Empty,
                TabStop = false
            };
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.FlatAppearance.MouseOverBackColor = PrimaryHover;
            btnSend.FlatAppearance.MouseDownBackColor = PrimaryDown;
            btnSend.Resize += (s, e) => ApplyRoundedRegion(btnSend, Dp(8));
            btnSend.Click += async (s, e) => await SendAsync();
            toolTip.SetToolTip(btnSend, "Gửi tin nhắn");

            btnStop = new IconButton
            {
                Name = "btnChatStop",
                IconChar = IconChar.Stop,
                IconColor = Color.White,
                IconSize = Dp(14),
                BackColor = Danger,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Text = string.Empty,
                TabStop = false,
                Visible = false
            };
            btnStop.FlatAppearance.BorderSize = 0;
            btnStop.FlatAppearance.MouseOverBackColor = DangerHover;
            btnStop.FlatAppearance.MouseDownBackColor = DangerHover;
            btnStop.Resize += (s, e) => ApplyRoundedRegion(btnStop, Dp(8));
            btnStop.Click += (s, e) => StopStreaming();
            toolTip.SetToolTip(btnStop, "Dừng phản hồi");

            pnlInput.Controls.AddRange(new Control[] { pnlInputBox, btnSend, btnStop });
            pnlInput.Resize += (s, e) =>
            {
                int m = Dp(10);
                int btn = Dp(38);
                btnSend.Size = btnStop.Size = new Size(btn, btn);
                int boxH = Dp(38);
                int boxW = Math.Max(Dp(60), pnlInput.Width - m - btn - Dp(8) - m);
                pnlInputBox.SetBounds(m, (pnlInput.Height - boxH) / 2, boxW, boxH);
                btnSend.Location = new Point(pnlInput.Width - m - btn, (pnlInput.Height - btn) / 2);
                btnStop.Location = btnSend.Location;
            };
        }

        // ===================================================================
        // KHỞI TẠO SERVICE BẤT ĐỒNG BỘ
        // ===================================================================
        private async Task InitServiceAsync()
        {
            try
            {
                var config = ConfigReader.GetAiChatbotConfig();
                _chatbotService = AppServices.GetRequiredService<IAiChatbotService>();
                _context = await BuildContextAsync();

                RunOnUiThread(() =>
                {
                    bool isOffline = string.IsNullOrEmpty(config.ApiKey) ||
                                     config.ApiKey.StartsWith("YOUR_", StringComparison.OrdinalIgnoreCase) ||
                                     string.Equals(config.ApiKey, "offline", StringComparison.OrdinalIgnoreCase);
                    lblStatus.Text = isOffline ? "● Sẵn sàng (Ngoại tuyến)" : $"● Sẵn sàng ({config.Provider})";
                    lblStatus.ForeColor = isOffline ? PrimarySoft : Color.FromArgb(134, 239, 172);
                });
            }
            catch (Exception ex)
            {
                LoggerService.Warning("UcAiChatbot: Init service thất bại - {Msg}", ex.Message);
                _chatbotService = new AiChatbotService(new AiChatbotConfig { Provider = "Gemini", ApiKey = "offline" });
                RunOnUiThread(() =>
                {
                    lblStatus.Text = "● Sẵn sàng (Ngoại tuyến)";
                    lblStatus.ForeColor = PrimarySoft;
                });
            }
        }

        private static async Task<string> BuildContextAsync()
        {
            try
            {
                using var db = new AppDbContext();
                var sb = new System.Text.StringBuilder();
                var now = DateTime.Now;

                sb.AppendLine("[DATA] Nhà xe VanTai Express - dữ liệu thật từ hệ thống");

                var routes = await db.Routes
                    .Include(r => r.Stations)
                    .Where(r => r.Status == "Active")
                    .OrderBy(r => r.Id)
                    .ToListAsync();

                foreach (var r in routes)
                {
                    sb.AppendLine($"[ROUTE] {r.RouteName}|{r.DistanceKm.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)}|{r.EstimatedHours.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)}|{r.BasePrice:0}");
                    foreach (var st in r.Stations)
                        sb.AppendLine($"[ROUTE_STATION] {r.RouteName}|{st.StationName} ({st.City})");
                }

                var routeVehicles = await (
                    from s in db.Schedules
                    join v in db.Vehicles on s.VehicleId equals v.Id
                    join r in db.Routes on s.RouteId equals r.Id
                    select new { r.RouteName, v.VehicleType }).Distinct().ToListAsync();
                foreach (var rv in routeVehicles)
                    sb.AppendLine($"[ROUTE_VEHICLE] {rv.RouteName}|{rv.VehicleType}");

                var vehicles = await db.Vehicles
                    .Where(v => v.Status == "Ready")
                    .OrderBy(v => v.VehicleType)
                    .ToListAsync();
                var vehicleTypes = vehicles
                    .GroupBy(v => v.VehicleType)
                    .Select(g => new { Type = g.Key, Seats = g.Max(x => x.TotalSeats) });
                foreach (var v in vehicleTypes)
                    sb.AppendLine($"[VEHICLE] {v.Type}|{v.Seats}");

                var promos = await db.Promotions
                    .Where(p => p.Status == "Đang áp dụng" && p.StartDate <= now && p.EndDate >= now && p.Code != null && p.Code != "" && !p.IsDeleted)
                    .OrderBy(p => p.EndDate)
                    .ToListAsync();
                foreach (var p in promos)
                {
                    string val = (p.DiscountValue ?? string.Empty).Trim();
                    string shown;
                    if (p.DiscountType.Contains("%") || p.DiscountType.Contains("phần trăm", StringComparison.OrdinalIgnoreCase))
                    {
                        shown = val.TrimEnd('%') + "%";
                    }
                    else if (decimal.TryParse(val, out var amount))
                    {
                        shown = amount.ToString("N0") + "đ";
                    }
                    else
                    {
                        shown = val;
                    }
                    sb.AppendLine($"[PROMO] {p.Code}|{p.Name}|{shown}|{p.EndDate:dd/MM/yyyy}");
                }

                var stations = await db.Stations
                    .Where(s => s.Status == "Active")
                    .OrderBy(s => s.City).ThenBy(s => s.StationName)
                    .ToListAsync();
                foreach (var st in stations)
                    sb.AppendLine($"[STATION] {st.StationName}|{st.City}");

                var upcoming = await db.Schedules
                    .Include(s => s.Route)
                    .Include(s => s.Vehicle)
                    .Where(s => s.Status == "Scheduled" && s.DepartureTime >= now)
                    .OrderBy(s => s.DepartureTime)
                    .Take(40)
                    .ToListAsync();
                foreach (var sc in upcoming)
                {
                    if (sc.Route == null || sc.Vehicle == null) continue;
                    sb.AppendLine($"[SCHEDULE] {sc.Route.RouteName}|{sc.DepartureTime:dd/MM HH:mm}|{sc.Vehicle.VehicleType}");
                }

                return sb.ToString();
            }
            catch
            {
                return string.Empty;
            }
        }

        // ===================================================================
        // MỞ / ĐÓNG PANEL CHAT & CẬP NHẬT KÍCH THƯỚC WIDGET
        // ===================================================================
        public void ToggleChat()
        {
            EnsureUi();
            _isOpen = !_isOpen;
            UpdateLayoutState(_isOpen);
            ChatToggled?.Invoke(this, EventArgs.Empty);

            if (_isOpen)
            {
                if (flowMsgs.Controls.Count == 0)
                {
                    AddBotMessage(
                        "👋 Xin chào! Tôi là **Trợ lý ảo VanTai Express**.\n\n" +
                        "Tôi có thể giải đáp ngay về:\n" +
                        "🎫 Giá vé các tuyến & chương trình ưu đãi\n" +
                        "🕐 Lịch trình xe chạy & giờ khởi hành\n" +
                        "📍 Bến xe & điểm đón trả khách\n" +
                        "🚌 Tiện ích loại xe (Giường nằm 22-34 chỗ, có WC)\n\n" +
                        "Bạn cần nhà xe hỗ trợ thông tin gì ạ?");
                }
                txtInput.Focus();
                ScrollBottom();
            }
        }

        private void UpdateLayoutState(bool open)
        {
            if (pnlChat == null) return;
            pnlChat.Visible = open;

            if (open)
            {
                this.Size = new Size(Dp(ChatW), Dp(ChatH + FabSize + 8));
                pnlChat.Location = new Point(0, 0);
                btnFab.Size = new Size(Dp(FabSize), Dp(FabSize));
                btnFab.Location = new Point(Dp(ChatW) - btnFab.Width - Dp(2), Dp(ChatH) + Dp(4));
                btnFab.IconChar = IconChar.ChevronDown;
                toolTip.SetToolTip(btnFab, "Thu nhỏ khung chat");
            }
            else
            {
                this.Size = new Size(Dp(FabSize + 4), Dp(FabSize + 4));
                btnFab.Location = new Point(Dp(2), Dp(2));
                btnFab.IconChar = IconChar.CommentDots;
                toolTip.SetToolTip(btnFab, "Chatbot AI - Tư vấn lịch trình & giá vé nhà xe");
            }
        }

        // ===================================================================
        // GỬI TIN NHẮN (STREAMING)
        // ===================================================================
        private async Task SendAsync()
        {
            if (_waiting) return;
            string msg = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(msg)) return;

            if (_chatbotService == null)
            {
                AddBotMessage("⏳ Trợ lý đang khởi tạo, vui lòng thử lại sau giây lát ạ.", isError: true);
                return;
            }

            var historySnapshot = new List<ChatMessageDto>(_history);

            txtInput.Clear();
            AddUserMessage(msg);
            AppendToHistory("user", msg);

            SetWaiting(true);
            MessageRow? botRow = null;
            var fullReply = new System.Text.StringBuilder();

            _cts?.Cancel();
            _cts?.Dispose();
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            try
            {
                botRow = CreateStreamingBotBubble();

                await foreach (string chunk in _chatbotService.SendMessageStreamAsync(
                    msg, historySnapshot, _context, token))
                {
                    if (string.IsNullOrEmpty(chunk))
                        continue;

                    fullReply.Append(chunk);
                    string currentText = fullReply.ToString();
                    RunOnUiThread(() => UpdateStreamingBubbleText(botRow, currentText));
                }

                string finalText = fullReply.ToString().Trim();
                if (string.IsNullOrEmpty(finalText))
                {
                    RunOnUiThread(() => RemoveStreamingBubble(botRow));
                    return;
                }

                RunOnUiThread(() =>
                {
                    UpdateStreamingBubbleText(botRow, finalText);
                    if (_chatbotService.LastResponseUsedFallback)
                        AddOfflineNotice();
                    else
                        AddProviderTag(_chatbotService.CurrentProvider);
                    ScrollBottom();
                });

                AppendToHistory(GetAssistantRole(), finalText);
            }
            catch (OperationCanceledException)
            {
                string partialText = fullReply.ToString().Trim();
                RunOnUiThread(() =>
                {
                    if (string.IsNullOrEmpty(partialText))
                    {
                        RemoveStreamingBubble(botRow);
                    }
                    else
                    {
                        UpdateStreamingBubbleText(botRow, partialText);
                        AppendToHistory(GetAssistantRole(), partialText);
                    }
                });
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "UcAiChatbot: Lỗi gửi tin nhắn.");
                string partialText = fullReply.ToString().Trim();
                RunOnUiThread(() =>
                {
                    if (string.IsNullOrEmpty(partialText))
                    {
                        RemoveStreamingBubble(botRow);
                    }
                    else
                    {
                        UpdateStreamingBubbleText(botRow, partialText);
                    }
                    AddBotMessage("⚠ Có lỗi kết nối tới hệ thống AI. Vui lòng thử lại sau.", isError: true);
                });
            }
            finally
            {
                SetWaiting(false);
                RunOnUiThread(() =>
                {
                    if (!txtInput.IsDisposed && txtInput.Enabled)
                    {
                        txtInput.Focus();
                    }
                });
            }
        }

        private void StopStreaming()
        {
            try
            {
                _cts?.Cancel();
            }
            catch (ObjectDisposedException) { }
        }

        private string GetAssistantRole()
            => _chatbotService != null &&
               _chatbotService.CurrentProvider.Contains("OpenAI", StringComparison.OrdinalIgnoreCase)
                ? "assistant"
                : "model";

        private void AppendToHistory(string role, string content)
        {
            _history.Add(new ChatMessageDto { Role = role, Content = content });
            while (_history.Count > 20)
            {
                _history.RemoveAt(0);
            }
        }

        // ===================================================================
        // HIỂN THỊ BONG BÓNG TIN NHẮN
        // ===================================================================
        private enum BubbleKind { Bot, User, Notice, Error }

        private sealed class MessageRow
        {
            public Panel Row = null!;
            public Panel Bubble = null!;
            public ChatRichTextLabel Label = null!;
            public Panel? Avatar;
            public bool IsUser;
        }

        private void AddUserMessage(string text) => AddRow(BuildRow(text, BubbleKind.User));

        private void AddBotMessage(string text, bool isError = false)
            => AddRow(BuildRow(text, isError ? BubbleKind.Error : BubbleKind.Bot));

        private void AddOfflineNotice()
            => AddRow(BuildRow("ℹ️ Đang chạy ở chế độ ngoại tuyến — câu trả lời dựa trên dữ liệu tĩnh của hệ thống.", BubbleKind.Notice));

        private MessageRow? CreateStreamingBotBubble()
        {
            if (InvokeRequired)
                return Invoke(CreateStreamingBotBubble);

            var row = BuildRow("Đang soạn câu trả lời...", BubbleKind.Bot);
            AddRow(row);
            return row;
        }

        private void UpdateStreamingBubbleText(MessageRow? row, string text)
        {
            if (row == null || IsDisposed || Disposing || row.Label.IsDisposed)
                return;

            row.Label.RichText = text;
            ScrollBottom();
        }

        private void RemoveStreamingBubble(MessageRow? row)
        {
            if (row == null || IsDisposed || Disposing || flowMsgs.IsDisposed)
                return;

            if (_rows.Remove(row))
            {
                flowMsgs.Controls.Remove(row.Row);
                row.Row.Dispose();
            }
        }

        private void AddProviderTag(string provider)
        {
            if (string.IsNullOrWhiteSpace(provider) || provider.Contains("Offline") || provider.Contains("Fallback"))
                return;

            var lblTag = new Label
            {
                Text = $"✨ {provider}",
                Font = _fontTag,
                ForeColor = Color.FromArgb(148, 163, 184),
                BackColor = Color.Transparent,
                AutoSize = true,
                Margin = new Padding(Dp(36), 0, 0, Dp(6))
            };
            flowMsgs.Controls.Add(lblTag);
        }

        private MessageRow BuildRow(string text, BubbleKind kind)
        {
            bool isUser = kind == BubbleKind.User;

            var label = new ChatRichTextLabel(_fontMsg, _fontMsgBold)
            {
                RichText = text,
                ForeColor = kind switch
                {
                    BubbleKind.User => Color.White,
                    BubbleKind.Notice => NoteText,
                    BubbleKind.Error => DangerText,
                    _ => TextMain
                }
            };

            var bubble = new Panel
            {
                BackColor = kind switch
                {
                    BubbleKind.User => Primary,
                    BubbleKind.Notice => PrimaryLighter,
                    BubbleKind.Error => DangerBg,
                    _ => Color.White
                }
            };
            if (kind != BubbleKind.User)
            {
                bubble.Paint += (s, e) =>
                {
                    Color border = kind == BubbleKind.Notice ? OutlineBorder : (kind == BubbleKind.Error ? DangerBorder : BorderLight);
                    using var path = RoundedRect(new Rectangle(0, 0, bubble.Width - 1, bubble.Height - 1), Dp(10));
                    using var pen = new Pen(border, 1f);
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.DrawPath(pen, path);
                };
            }
            bubble.Resize += (s, e) =>
            {
                using var path = RoundedRect(new Rectangle(0, 0, bubble.Width, bubble.Height), Dp(10));
                var old = bubble.Region;
                bubble.Region = new Region(path);
                old?.Dispose();
            };
            bubble.Controls.Add(label);

            var row = new MessageRow
            {
                Row = new Panel { BackColor = Color.Transparent, Margin = new Padding(0, 0, 0, Dp(8)) },
                Bubble = bubble,
                Label = label,
                IsUser = isUser
            };

            if (!isUser)
            {
                var avatar = new Panel { BackColor = Primary };
                var lblAi = new Label
                {
                    Text = "AI",
                    ForeColor = Color.White,
                    Font = _fontAvatar,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent
                };
                avatar.Controls.Add(lblAi);
                avatar.Resize += (s, e) =>
                {
                    using var path = CirclePath(new Rectangle(0, 0, avatar.Width, avatar.Height));
                    var old = avatar.Region;
                    avatar.Region = new Region(path);
                    old?.Dispose();
                };
                row.Avatar = avatar;
                row.Row.Controls.Add(avatar);
            }
            row.Row.Controls.Add(bubble);

            label.SizeChanged += (s, e) =>
            {
                if (_layingOut || !_rows.Contains(row)) return;
                UpdateRowLayout(row);
                ScrollBottom();
            };

            return row;
        }

        private void AddRow(MessageRow row)
        {
            _rows.Add(row);
            flowMsgs.Controls.Add(row.Row);
            UpdateRowLayout(row);
            ScrollBottom();
        }

        private int GetRowWidth()
        {
            int w = flowMsgs.ClientSize.Width - flowMsgs.Padding.Horizontal - Dp(2);
            return Math.Max(Dp(180), w);
        }

        private void UpdateRowLayout(MessageRow row)
        {
            if (_layingOut) return;
            _layingOut = true;
            try
            {
                int rowW = GetRowWidth();
                int padH = Dp(10), padV = Dp(7);
                int avatar = Dp(28), gap = Dp(6);

                int innerMax = row.IsUser
                    ? rowW - padH * 2
                    : rowW - avatar - gap - padH * 2;
                row.Label.MaxTextWidth = Math.Max(Dp(60), innerMax);

                Size ls = row.Label.Size;
                int bw = ls.Width + padH * 2 + 1;
                int bh = ls.Height + padV * 2 + 1;
                row.Bubble.Size = new Size(bw, bh);
                row.Label.Location = new Point(padH, padV);

                int rowH;
                if (row.IsUser)
                {
                    row.Bubble.Location = new Point(Math.Max(0, rowW - bw), 0);
                    rowH = bh;
                }
                else
                {
                    row.Avatar!.Size = new Size(avatar, avatar);
                    row.Avatar.Location = Point.Empty;
                    row.Bubble.Location = new Point(avatar + gap, 0);
                    rowH = Math.Max(bh, avatar);
                }

                row.Row.Size = new Size(rowW, rowH);
                row.Bubble.Invalidate();
            }
            finally
            {
                _layingOut = false;
            }
        }

        private void ClearHistory(object? s, EventArgs e)
        {
            StopStreaming();
            flowMsgs.Controls.Clear();
            _rows.Clear();
            _history.Clear();
            AddBotMessage("🔄 Cuộc hội thoại đã được đặt lại. Bạn cần nhà xe tư vấn gì ạ?");
        }

        // ===================================================================
        // LOADING STATE
        // ===================================================================
        private void SetWaiting(bool on)
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                RunOnUiThread(() => SetWaiting(on));
                return;
            }
            _waiting = on;
            btnSend.Enabled = !on;
            btnSend.Visible = !on;
            btnStop.Visible = on;
            btnStop.Enabled = on;
            txtInput.Enabled = !on;
            pbLoading.Visible = on;
        }

        private void RunOnUiThread(Action action)
        {
            if (IsDisposed || Disposing || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(() =>
                    {
                        if (!IsDisposed && !Disposing)
                        {
                            action();
                        }
                    });
                }
                catch (ObjectDisposedException) { }
                catch (InvalidOperationException) { }
            }
            else
            {
                action();
            }
        }

        private void ScrollBottom()
        {
            if (flowMsgs.IsDisposed || flowMsgs.Controls.Count == 0) return;
            flowMsgs.PerformLayout();
            flowMsgs.AutoScrollPosition = new Point(0, flowMsgs.DisplayRectangle.Height);
        }

        private static GraphicsPath CirclePath(Rectangle rect)
        {
            var path = new GraphicsPath();
            path.AddEllipse(rect);
            return path;
        }

        private static GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            int r = Math.Max(1, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2));
            int d = r * 2;
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void ApplyCircleRegion(Control c)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            using var path = CirclePath(new Rectangle(0, 0, c.Width, c.Height));
            var old = c.Region;
            c.Region = new Region(path);
            old?.Dispose();
        }

        private static void ApplyRoundedRegion(Control c, int radius)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            using var path = RoundedRect(new Rectangle(0, 0, c.Width, c.Height), radius);
            var old = c.Region;
            c.Region = new Region(path);
            old?.Dispose();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _cts?.Cancel();
                _cts?.Dispose();
                toolTip?.Dispose();
                _fontMsg?.Dispose();
                _fontMsgBold?.Dispose();
                _fontChip?.Dispose();
                _fontAvatar?.Dispose();
                _fontTag?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
