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

        // === Kích thước cố định ===
        private const int FabSize = 56;
        private const int ChatW = 360;
        private const int ChatH = 430;
        private const int ChatSpacing = 6;

        // === UI Controls ===
        private Panel pnlChat = null!;
        private Panel pnlHeader = null!;
        private FlowLayoutPanel flowMsgs = null!;
        private FlowLayoutPanel pnlSuggestions = null!;
        private Panel pnlInput = null!;
        private TextBox txtInput = null!;
        private IconButton btnSend = null!;
        private IconButton btnStop = null!;
        private IconButton btnFab = null!;
        private Label lblStatus = null!;
        private Label lblTyping = null!;
        private ProgressBar pbLoading = null!;
        private ToolTip toolTip = null!;

        private bool _isOpen = false;
        private bool _waiting = false;
        private string? _context;
        private System.Windows.Forms.Timer? _dotTimer;
        private int _dotCount = 0;

        public bool IsOpen => _isOpen;

        public UcAiChatbot()
        {
            this.BackColor = Color.Transparent;
            toolTip = new ToolTip();

            BuildUI();

            // Mặc định ban đầu ở trạng thái thu gọn (chỉ hiển thị nút FAB)
            UpdateLayoutState(false);

            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || this.DesignMode)
            {
                return;
            }

            Task.Run(InitServiceAsync);
        }

        // ===================================================================
        // XÂY DỰNG GIAO DIỆN
        // ===================================================================
        private void BuildUI()
        {
            // ---------- FAB (Floating Action Button) ----------
            btnFab = new IconButton
            {
                Size = new Size(FabSize, FabSize),
                IconChar = IconChar.CommentDots,
                IconColor = Color.White,
                IconSize = 28,
                BackColor = ThemeConfig.PrimaryColor, // Xanh dương thương hiệu
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Text = string.Empty,
                TabStop = false
            };
            btnFab.FlatAppearance.BorderSize = 0;
            btnFab.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnFab.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);

            ApplyCircleRegion(btnFab);
            btnFab.SizeChanged += (s, e) => ApplyCircleRegion(btnFab);
            btnFab.Click += (s, e) => ToggleChat();

            toolTip.SetToolTip(btnFab, "Chatbot AI - Tư vấn lịch trình & giá vé nhà xe");
            this.Controls.Add(btnFab);

            // ---------- Panel Chat ----------
            pnlChat = new Panel
            {
                Size = new Size(ChatW, ChatH),
                Location = new Point(0, 0),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                Visible = false
            };

            // Viền panel chat
            pnlChat.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(203, 213, 225), 1.5f);
                e.Graphics.DrawRectangle(pen, 0, 0, pnlChat.Width - 1, pnlChat.Height - 1);
            };

            // --- Header ---
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = ThemeConfig.PrimaryColor
            };

            var picRobot = new IconPictureBox
            {
                IconChar = IconChar.Robot,
                IconColor = Color.White,
                IconSize = 26,
                Size = new Size(32, 32),
                Location = new Point(12, 12),
                BackColor = Color.Transparent
            };

            var lblTitle = new Label
            {
                Text = "Trợ Lý Ảo VanTai",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(48, 8)
            };

            lblStatus = new Label
            {
                Text = "● Đang chuẩn bị...",
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                ForeColor = Color.FromArgb(186, 230, 253),
                AutoSize = true,
                Location = new Point(50, 30)
            };

            var btnClose = new IconButton
            {
                IconChar = IconChar.Xmark,
                IconColor = Color.White,
                IconSize = 16,
                Size = new Size(28, 28),
                Location = new Point(ChatW - 36, 14),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Text = string.Empty
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 255, 255, 255);
            btnClose.Click += (s, e) => ToggleChat();
            toolTip.SetToolTip(btnClose, "Đóng khung chat");

            var btnClear = new IconButton
            {
                IconChar = IconChar.RotateLeft,
                IconColor = Color.White,
                IconSize = 14,
                Size = new Size(28, 28),
                Location = new Point(ChatW - 68, 14),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Text = string.Empty
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 255, 255, 255);
            btnClear.Click += ClearHistory;
            toolTip.SetToolTip(btnClear, "Xóa lịch sử hội thoại");

            pnlHeader.Controls.AddRange(new Control[] { picRobot, lblTitle, lblStatus, btnClose, btnClear });

            // --- Vùng gợi ý câu hỏi nhanh (Suggestion Chips) ---
            pnlSuggestions = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(6, 4, 6, 2),
                WrapContents = false,
                AutoScroll = true
            };
            AddSuggestionChip("🎫 Giá vé");
            AddSuggestionChip("🕐 Lịch trình");
            AddSuggestionChip("📍 Điểm đón");
            AddSuggestionChip("🚌 Loại xe");

            // --- Vùng hiển thị tin nhắn ---
            flowMsgs = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(8, 6, 8, 6)
            };

            var pnlBody = new Panel
            {
                Location = new Point(1, 56),
                Size = new Size(ChatW - 2, ChatH - 56 - 56),
                BackColor = ThemeConfig.BackgroundColor
            };
            pnlBody.Controls.Add(flowMsgs);
            pnlBody.Controls.Add(pnlSuggestions);

            // Typing label & Progress bar
            pbLoading = new ProgressBar
            {
                Style = ProgressBarStyle.Marquee,
                MarqueeAnimationSpeed = 25,
                Location = new Point(1, ChatH - 58),
                Size = new Size(ChatW - 2, 2),
                Visible = false
            };

            lblTyping = new Label
            {
                Text = string.Empty,
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(10, ChatH - 56 - 18),
                Size = new Size(240, 16),
                Visible = false
            };

            // --- Khu vực nhập tin nhắn ---
            pnlInput = new Panel
            {
                Location = new Point(1, ChatH - 56),
                Size = new Size(ChatW - 2, 55),
                BackColor = Color.White
            };

            var pnlInputDivider = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Color.FromArgb(226, 232, 240)
            };

            txtInput = new TextBox
            {
                Location = new Point(8, 12),
                Size = new Size(ChatW - 60, 32),
                Font = new Font("Segoe UI", 9.5F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = ThemeConfig.BackgroundColor,
                PlaceholderText = "Nhập câu hỏi... (Enter gửi)"
            };
            txtInput.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    _ = SendAsync();
                }
            };

            btnSend = new IconButton
            {
                Location = new Point(ChatW - 48, 9),
                Size = new Size(38, ThemeConfig.ButtonHeight),
                Text = string.Empty
            };
            ThemeConfig.StyleButton(btnSend, ButtonRole.Primary, IconChar.PaperPlane);
            btnSend.ImageAlign = ContentAlignment.MiddleCenter;
            btnSend.Padding = new Padding(0);
            btnSend.Click += async (s, e) => await SendAsync();
            toolTip.SetToolTip(btnSend, "Gửi tin nhắn");

            btnStop = new IconButton
            {
                Location = new Point(ChatW - 48, 9),
                Size = new Size(38, ThemeConfig.ButtonHeight),
                Text = string.Empty,
                Visible = false
            };
            ThemeConfig.StyleButton(btnStop, ButtonRole.Danger, IconChar.Stop);
            btnStop.ImageAlign = ContentAlignment.MiddleCenter;
            btnStop.Padding = new Padding(0);
            btnStop.Click += (s, e) => StopStreaming();
            toolTip.SetToolTip(btnStop, "Dừng phản hồi");

            pnlInput.Controls.AddRange(new Control[] { pnlInputDivider, txtInput, btnSend, btnStop });

            pnlChat.Controls.AddRange(new Control[] { pnlHeader, pnlBody, pbLoading, lblTyping, pnlInput });
            this.Controls.Add(pnlChat);
        }

        private void AddSuggestionChip(string text)
        {
            var btn = new Button
            {
                Text = text,
                AutoSize = true,
                Height = 26,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = ThemeConfig.PrimaryColor,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(2, 1, 4, 1)
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btn.FlatAppearance.MouseOverBackColor = ThemeConfig.PrimaryLight;
            btn.Click += (s, e) =>
            {
                txtInput.Text = text.Substring(2).Trim(); // Bỏ icon ở đầu
                _ = SendAsync();
            };
            pnlSuggestions.Controls.Add(btn);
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
                    lblStatus.ForeColor = isOffline ? Color.FromArgb(253, 186, 116) : Color.FromArgb(134, 239, 172);
                });
            }
            catch (Exception ex)
            {
                LoggerService.Warning("UcAiChatbot: Init service thất bại - {Msg}", ex.Message);
                _chatbotService = new AiChatbotService(new AiChatbotConfig { Provider = "Gemini", ApiKey = "offline" });
                RunOnUiThread(() =>
                {
                    lblStatus.Text = "● Ngoại tuyến";
                    lblStatus.ForeColor = Color.FromArgb(253, 186, 116);
                });
            }
        }

        private static async Task<string> BuildContextAsync()
        {
            try
            {
                using var db = new AppDbContext();
                var sb = new System.Text.StringBuilder();

                var routes = await db.Routes
                    .Where(r => r.Status == "Active")
                    .Take(8).ToListAsync();
                if (routes.Any())
                {
                    sb.AppendLine("TUYẾN XE HIỆN CÓ CỦA NHÀ XE:");
                    foreach (var r in routes)
                        sb.AppendLine($"  - Tuyến {r.RouteCode}: {r.RouteName} | {r.DistanceKm}km | Thời gian: ~{r.EstimatedHours}h | Giá vé từ: {r.BasePrice:N0}đ");
                }

                var stations = await db.Stations
                    .Where(s => s.Status == "Active").Take(6).ToListAsync();
                if (stations.Any())
                {
                    sb.AppendLine("CÁC TRẠM/BẾN XE ĐÓN TRẢ KHÁCH:");
                    foreach (var s in stations)
                        sb.AppendLine($"  - {s.StationName} ({s.City}): {s.Address}");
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
                        "🚌 Tiện ích loại xe (Giường nằm, Limousine VIP)\n\n" +
                        "Bạn cần nhà xe hỗ trợ thông tin gì ạ?");
                }
                txtInput.Focus();
                ScrollBottom();
            }
        }

        private void UpdateLayoutState(bool open)
        {
            pnlChat.Visible = open;

            if (open)
            {
                // Khi mở: Widget phóng to để chứa khung chat + nút FAB bên dưới
                this.Size = new Size(ChatW, ChatH + FabSize + 8);
                pnlChat.Location = new Point(0, 0);
                btnFab.Location = new Point(ChatW - FabSize - 2, ChatH + 4);
                btnFab.IconChar = IconChar.ChevronDown;
                toolTip.SetToolTip(btnFab, "Thu nhỏ khung chat");
            }
            else
            {
                // Khi đóng: Widget thu nhỏ vừa khít bằng kích thước nút tròn FAB
                this.Size = new Size(FabSize + 4, FabSize + 4);
                btnFab.Location = new Point(2, 2);
                btnFab.IconChar = IconChar.CommentDots;
                toolTip.SetToolTip(btnFab, "Chatbot AI - Tư vấn lịch trình & giá vé nhà xe");
            }
        }

        // ===================================================================
        // GỬI TIN NHẮN (STREAMING)
        // ===================================================================
        private async Task SendAsync()
        {
            if (_waiting || _chatbotService == null) return;
            string msg = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(msg)) return;

            var historySnapshot = new List<ChatMessageDto>(_history);

            txtInput.Clear();
            AddUserMessage(msg);
            AppendToHistory("user", msg);

            SetWaiting(true);
            StreamingBubbleHandle? botBubble = null;
            var fullReply = new System.Text.StringBuilder();

            _cts?.Cancel();
            _cts?.Dispose();
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            try
            {
                botBubble = CreateStreamingBotBubble();

                await foreach (string chunk in _chatbotService.SendMessageStreamAsync(
                    msg, historySnapshot, _context, token))
                {
                    if (string.IsNullOrEmpty(chunk))
                        continue;

                    fullReply.Append(chunk);
                    string currentText = fullReply.ToString();
                    RunOnUiThread(() => UpdateStreamingBubbleText(botBubble, currentText));
                }

                string finalText = fullReply.ToString().Trim();
                if (string.IsNullOrEmpty(finalText))
                {
                    RunOnUiThread(() => RemoveStreamingBubble(botBubble));
                    return;
                }

                RunOnUiThread(() =>
                {
                    UpdateStreamingBubbleText(botBubble, finalText);
                    if (!_chatbotService.LastResponseUsedFallback)
                    {
                        AddProviderTag(_chatbotService.CurrentProvider);
                    }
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
                        RemoveStreamingBubble(botBubble);
                    }
                    else
                    {
                        UpdateStreamingBubbleText(botBubble, partialText);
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
                        RemoveStreamingBubble(botBubble);
                    }
                    else
                    {
                        UpdateStreamingBubbleText(botBubble, partialText);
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
        // HIỂN THỊ BUBBLE TIN NHẮN
        // ===================================================================
        private sealed record StreamingBubbleHandle(FlowLayoutPanel Row, Panel Bubble, Label TextLabel);

        private void AddUserMessage(string text) => AddBubble(text, isUser: true);

        private void AddBotMessage(string text, string? provider = null, bool isError = false)
            => AddBubble(text, isUser: false, provider: provider, isError: isError);

        private StreamingBubbleHandle CreateStreamingBotBubble()
        {
            if (InvokeRequired)
            {
                return Invoke(CreateStreamingBotBubble);
            }

            var handle = BuildBubbleRow(string.Empty, isUser: false, isError: false);
            flowMsgs.Controls.Add(handle.Row);
            ScrollBottom();
            return handle;
        }

        private void UpdateStreamingBubbleText(StreamingBubbleHandle? handle, string text)
        {
            if (handle == null || IsDisposed || Disposing || handle.TextLabel.IsDisposed)
                return;

            flowMsgs.SuspendLayout();
            try
            {
                handle.TextLabel.Text = text;
            }
            finally
            {
                flowMsgs.ResumeLayout(true);
            }
            ScrollBottom();
        }

        private void RemoveStreamingBubble(StreamingBubbleHandle? handle)
        {
            if (handle == null || IsDisposed || Disposing || flowMsgs.IsDisposed)
                return;

            if (flowMsgs.Controls.Contains(handle.Row))
            {
                flowMsgs.Controls.Remove(handle.Row);
                handle.Row.Dispose();
            }
        }

        private void AddBubble(string text, bool isUser, string? provider = null, bool isError = false)
        {
            if (InvokeRequired)
            {
                Invoke(() => AddBubble(text, isUser, provider, isError));
                return;
            }

            var handle = BuildBubbleRow(text, isUser, isError);
            flowMsgs.Controls.Add(handle.Row);

            // Tag hiển thị nguồn trả lời (Gemini / OpenAI)
            if (!isUser && !string.IsNullOrEmpty(provider) && !provider.Contains("Offline") && !provider.Contains("Fallback"))
            {
                AddProviderTag(provider);
            }

            ScrollBottom();
        }

        private StreamingBubbleHandle BuildBubbleRow(string text, bool isUser, bool isError)
        {
            int containerWidth = flowMsgs.Width - flowMsgs.Padding.Horizontal - 24;
            if (containerWidth < 200) containerWidth = 310;
            int bubbleMax = (int)(containerWidth * 0.82);

            var bubble = new Panel
            {
                BackColor = isUser
                    ? (isError ? Color.FromArgb(254, 226, 226) : Color.FromArgb(37, 99, 235))
                    : (isError ? Color.FromArgb(254, 226, 226) : Color.White),
                Padding = new Padding(10, 8, 10, 8),
                Margin = new Padding(0, 2, 0, 2),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };

            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9.25F, FontStyle.Regular),
                ForeColor = isUser && !isError ? Color.White : Color.FromArgb(30, 41, 59),
                BackColor = Color.Transparent,
                AutoSize = true,
                MaximumSize = new Size(bubbleMax, 0)
            };
            bubble.Controls.Add(lbl);

            // Viền nhẹ cho bot message
            if (!isUser)
            {
                bubble.Paint += (s, e) =>
                {
                    using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
                    e.Graphics.DrawRectangle(pen, 0, 0, bubble.Width - 1, bubble.Height - 1);
                };
            }

            var row = new FlowLayoutPanel
            {
                Width = containerWidth,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = isUser ? FlowDirection.RightToLeft : FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0),
                Margin = new Padding(0, 3, 0, 3),
                BackColor = Color.Transparent
            };
            row.Controls.Add(bubble);

            return new StreamingBubbleHandle(row, bubble, lbl);
        }

        private void AddProviderTag(string provider)
        {
            if (string.IsNullOrWhiteSpace(provider) || provider.Contains("Offline") || provider.Contains("Fallback"))
                return;

            var lblTag = new Label
            {
                Text = $"✨ {provider}",
                Font = new Font("Segoe UI", 7.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = true,
                Margin = new Padding(4, 0, 0, 4)
            };
            flowMsgs.Controls.Add(lblTag);
        }

        private void ClearHistory(object? s, EventArgs e)
        {
            StopStreaming();
            flowMsgs.Controls.Clear();
            _history.Clear();
            AddBotMessage("🔄 Cuộc hội thoại đã được đặt lại. Bạn cần nhà xe tư vấn gì ạ?");
        }

        // ===================================================================
        // LOADING & TYPING INDICATOR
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
            lblTyping.Visible = on;
            if (on) { _dotCount = 0; StartDotTimer(); }
            else { StopDotTimer(); lblTyping.Text = string.Empty; }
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

        private void StartDotTimer()
        {
            _dotTimer?.Dispose();
            _dotTimer = new System.Windows.Forms.Timer { Interval = 400 };
            _dotTimer.Tick += (s, e) =>
            {
                _dotCount = (_dotCount % 3) + 1;
                lblTyping.Text = "Trợ lý đang soạn câu trả lời" + new string('.', _dotCount);
            };
            _dotTimer.Start();
        }

        private void StopDotTimer()
        {
            _dotTimer?.Stop();
            _dotTimer?.Dispose();
            _dotTimer = null;
        }

        private void ScrollBottom()
        {
            if (!flowMsgs.IsDisposed && flowMsgs.Controls.Count > 0)
            {
                flowMsgs.ScrollControlIntoView(flowMsgs.Controls[flowMsgs.Controls.Count - 1]);
            }
        }

        private static void ApplyCircleRegion(Control c)
        {
            using var path = new GraphicsPath();
            path.AddEllipse(0, 0, c.Width, c.Height);
            c.Region = new Region(path);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _cts?.Cancel();
                _cts?.Dispose();
                _dotTimer?.Dispose();
                toolTip?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
