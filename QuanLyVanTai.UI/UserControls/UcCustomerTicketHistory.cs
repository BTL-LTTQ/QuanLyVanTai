using System.ComponentModel;
using Core.Configs;
using Core.Helpers;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL.Models;
using QuanLyVanTai.UI.Forms;
using QuanLyVanTai.UI.Models;

namespace QuanLyVanTai.UI.UserControls
{
    public partial class UcCustomerTicketHistory : UserControl
    {
        private readonly TicketService _ticketService = new();
        private readonly CustomerBookingService _bookingService = new();
        private readonly EmailService _emailService = new();
        private List<TicketDisplayModel> _displayedTickets = new();
        private readonly int? _accountScopeId;

        private const int HistoryPageSize = 20;
        private int _currentPage = 1;
        private int _totalPages = 1;

        // Mã lọc theo vị trí combo: không phụ thuộc chữ hiển thị (bị dịch khi đổi ngôn ngữ)
        private static readonly string?[] StatusFilterCodes = [null, "Booked", "Cancelled", "Completed"];

        public event Action<string, bool>? OnStatusChanged;
        public event Action? OnNavigateToBooking;

        public UcCustomerTicketHistory() : this(null)
        {
        }

        public UcCustomerTicketHistory(string? searchKeyword, int? accountId = null)
        {
            InitializeComponent();

            // Chống crash Visual Studio Designer
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode)
            {
                return;
            }

            _accountScopeId = accountId;

            SetupUi();
            WireEvents();

            CultureHelper.CultureChanged += OnCultureChanged;
            this.Disposed += (_, _) => CultureHelper.CultureChanged -= OnCultureChanged;

            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                txtTimKiem.Text = searchKeyword.Trim();
            }
        }

        public void SetSearchKeyword(string? keyword)
        {
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                txtTimKiem.Text = keyword.Trim();
                _ = LoadTicketsAsync();
            }
        }

        private void SetupUi()
        {
            this.Font = ThemeConfig.MainFont;
            this.BackColor = ThemeConfig.BackgroundColor;

            // Áp dụng theme button & thanh tác vụ đáy theo chuẩn ThemeConfig (ButtonRole)
            ThemeConfig.StyleActionBar(flpButtons);
            ThemeConfig.StyleButton(btnChiTiet, ButtonRole.Primary, IconChar.CircleInfo);
            ThemeConfig.StyleButton(btnTimKiem, ButtonRole.Primary, IconChar.Search);
            ThemeConfig.StyleButton(btnLamMoi, ButtonRole.Secondary, IconChar.RotateLeft);
            ThemeConfig.StyleButton(btnPrevPage, ButtonRole.Outline, IconChar.ChevronLeft);
            ThemeConfig.StyleButton(btnNextPage, ButtonRole.Outline, IconChar.ChevronRight);
            ThemeConfig.StyleButton(btnInVe, ButtonRole.Outline, IconChar.Print);
            ThemeConfig.StyleButton(btnGuiEmail, ButtonRole.Outline, IconChar.Envelope);
            ThemeConfig.StyleButton(btnHuyVe, ButtonRole.Danger, IconChar.Trash);
            ThemeConfig.StyleButton(btnQuayLai, ButtonRole.Secondary, IconChar.ArrowLeft);

            cboTrangThai.Items.Clear();
            cboTrangThai.Items.AddRange(new object[] { "Tất cả", "Đã đặt", "Đã hủy", "Đã hoàn thành" });
            cboTrangThai.SelectedIndex = 0;

            dgvTickets.AutoGenerateColumns = false;
            ThemeConfig.StyleDataGridView(dgvTickets);
        }

        private void WireEvents()
        {
            this.Load += async (s, e) => await LoadTicketsAsync();

            btnTimKiem.Click += async (s, e) => await LoadTicketsAsync();
            btnLamMoi.Click += async (s, e) => await RefreshDataAsync();
            btnQuayLai.Click += (s, e) => OnNavigateToBooking?.Invoke();

            txtTimKiem.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await LoadTicketsAsync();
                }
            };

            cboTrangThai.SelectedIndexChanged += async (s, e) => await LoadTicketsAsync();

            btnPrevPage.Click += (s, e) => ChangePage(_currentPage - 1);
            btnNextPage.Click += (s, e) => ChangePage(_currentPage + 1);

            btnChiTiet.Click += (s, e) => ViewSelectedTicketDetail();
            btnInVe.Click += async (s, e) => await PrintSelectedTicketAsync();
            btnGuiEmail.Click += async (s, e) => await EmailSelectedTicketAsync();
            btnHuyVe.Click += async (s, e) => await CancelSelectedTicketAsync();

            dgvTickets.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    ViewSelectedTicketDetail();
                }
            };

            dgvTickets.CellFormatting += DgvTickets_CellFormatting;
            dgvTickets.SelectionChanged += (s, e) => UpdateActionButtonsState();
        }

        public async Task RefreshDataAsync()
        {
            txtTimKiem.Clear();
            cboTrangThai.SelectedIndex = 0;
            await LoadTicketsAsync();
        }

        public async Task LoadTicketsAsync(bool keepPage = false)
        {
            SetStatus("Đang tải danh sách vé...", true);
            try
            {
                string kw = txtTimKiem.Text.Trim();
                int statusIdx = cboTrangThai.SelectedIndex;
                string status = statusIdx > 0 && statusIdx < StatusFilterCodes.Length
                    ? StatusFilterCodes[statusIdx]!
                    : "Tất cả";

                var criteria = new TicketFilterCriteria
                {
                    Keyword = string.IsNullOrWhiteSpace(kw) ? null : kw,
                    TicketStatus = status,
                    AccountId = _accountScopeId
                };

                var rawList = await _ticketService.SearchAndFilterTicketsAsync(criteria);

                _displayedTickets = rawList.Select(t => new TicketDisplayModel
                {
                    Id = t.Id,
                    TicketCode = t.TicketCode,
                    CustomerName = t.CustomerName,
                    CustomerPhone = t.CustomerPhone,
                    RouteName = t.Route?.RouteName ?? UiTranslator.Translate("Tuyến liên tỉnh"),
                    LicensePlate = t.Vehicle?.LicensePlate ?? UiTranslator.Translate("Chưa xếp xe"),
                    SeatNumber = t.SeatNumber,
                    DepartureTime = t.DepartureTime,
                    DepartureTimeDisplay = t.DepartureTime.ToString("dd/MM/yyyy HH:mm"),
                    Price = t.Price,
                    PriceDisplay = string.Format(UiTranslator.Translate("{0:N0} VNĐ"), t.Price),
                    TicketStatus = t.TicketStatus,
                    TicketStatusDisplay = t.TicketStatus switch
                    {
                        "Booked" => UiTranslator.Translate("Đã đặt"),
                        "Cancelled" => UiTranslator.Translate("Đã hủy"),
                        "Completed" => UiTranslator.Translate("Đã hoàn thành"),
                        _ => t.TicketStatus
                    },
                    PaymentStatus = t.PaymentStatus,
                    PaymentStatusDisplay = t.PaymentStatus switch
                    {
                        "Paid" or "Đã thanh toán" => UiTranslator.Translate("Đã thanh toán"),
                        "Pending" or "Chờ thanh toán" => UiTranslator.Translate("Chờ thanh toán"),
                        "Failed" or "Thất bại" => UiTranslator.Translate("Thất bại"),
                        "Refunded" or "Đã hoàn tiền" => UiTranslator.Translate("Đã hoàn tiền"),
                        _ => t.PaymentStatus
                    },
                    CreatedAt = t.CreatedAt.ToLocalTime(),
                    CreatedAtDisplay = t.CreatedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm")
                }).ToList();

                if (!keepPage)
                {
                    _currentPage = 1;
                }
                RenderTicketsPage();

                SetStatus(string.Format(UiTranslator.Translate("Tổng cộng: {0} vé"), _displayedTickets.Count), false);
            }
            catch (Exception ex)
            {
                SetStatus("Lỗi tải vé", false);
                MessageBox.Show("Lỗi tải danh sách lịch sử vé: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChangePage(int page)
        {
            int target = Math.Clamp(page, 1, _totalPages);
            if (target == _currentPage) return;
            _currentPage = target;
            RenderTicketsPage();
        }

        private void RenderTicketsPage()
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling(_displayedTickets.Count / (double)HistoryPageSize));
            _currentPage = Math.Clamp(_currentPage, 1, totalPages);
            _totalPages = totalPages;

            var pageItems = _displayedTickets.Skip((_currentPage - 1) * HistoryPageSize).Take(HistoryPageSize).ToList();

            dgvTickets.DataSource = null;
            dgvTickets.AutoGenerateColumns = false;
            dgvTickets.DataSource = pageItems;

            UpdatePageInfo();
            UpdateActionButtonsState();
        }

        private void UpdatePageInfo()
        {
            lblPageInfo.Text = _displayedTickets.Count == 0
                ? UiTranslator.Translate("Trang 1/1 • 0 bản ghi")
                : string.Format(UiTranslator.Translate("Trang {0}/{1} • {2} bản ghi"), _currentPage, _totalPages, _displayedTickets.Count);
            btnPrevPage.Enabled = _currentPage > 1;
            btnNextPage.Enabled = _currentPage < _totalPages;
        }

        private void OnCultureChanged()
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                Invoke(new Action(OnCultureChanged));
                return;
            }
            UpdatePageInfo();
        }

        private async Task PrintSelectedTicketAsync()
        {
            var selected = GetSelectedTicket();
            if (selected == null)
            {
                MessageBox.Show("Vui lòng chọn 1 chiếc vé trên bảng để in!", "Chưa chọn vé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selected.TicketStatus == "Cancelled")
            {
                MessageBox.Show(
                    $"Vé [{selected.TicketCode}] đã bị HỦY trước đó!\nKhông thể in thẻ lên xe cho vé không còn hiệu lực.",
                    "Vé Đã Bị Hủy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            SetStatus($"Đang chuẩn bị mẫu in vé [{selected.TicketCode}]...", true);
            try
            {
                var receipts = await _bookingService.GetTicketReceiptsAsync(new List<int> { selected.Id });
                if (receipts.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy thông tin chi tiết của vé này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var previewForm = new FrmTicketPrintPreview(receipts);
                previewForm.ShowDialog(this.FindForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị in vé: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetStatus("Sẵn sàng", false);
            }
        }

        private async Task EmailSelectedTicketAsync()
        {
            var selected = GetSelectedTicket();
            if (selected == null)
            {
                MessageBox.Show("Vui lòng chọn 1 chiếc vé trên bảng để gửi email!", "Chưa chọn vé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selected.TicketStatus == "Cancelled")
            {
                MessageBox.Show(
                    $"Vé [{selected.TicketCode}] đã bị HỦY trước đó!\nKhông thể gửi vé điện tử cho vé không còn hiệu lực.",
                    "Vé Đã Bị Hủy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var receipts = await _bookingService.GetTicketReceiptsAsync(new List<int> { selected.Id });
                if (receipts.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy thông tin chi tiết của vé này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string defaultEmail = !string.IsNullOrWhiteSpace(receipts[0].CustomerEmail)
                    ? receipts[0].CustomerEmail!
                    : (SessionManager.CurrentUser?.Email ?? string.Empty);

                string? targetEmail = PromptForEmail(defaultEmail);
                if (string.IsNullOrWhiteSpace(targetEmail))
                {
                    return; // Người dùng bấm Hủy
                }

                if (!System.Text.RegularExpressions.Regex.IsMatch(targetEmail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    MessageBox.Show("Địa chỉ email không đúng định dạng hợp lệ!", "Email không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SetStatus($"Đang tạo tệp PDF và gửi vé [{selected.TicketCode}] tới {targetEmail}...", true);

                var sendResult = await Task.Run(async () =>
                {
                    return await _emailService.SendTicketEmailAsync(targetEmail, selected.CustomerName, receipts);
                });

                if (sendResult.Success)
                {
                    string extraInfo = !string.IsNullOrWhiteSpace(sendResult.SavedCopyPath)
                        ? $"\n\n(Bản sao vé PDF lưu tại: {sendResult.SavedCopyPath})"
                        : string.Empty;

                    MessageBox.Show(
                        $"🎉 GỬI VÉ ĐIỆN TỬ THÀNH CÔNG!\n\n" +
                        $"• Mã vé: {selected.TicketCode}\n" +
                        $"• Người nhận: {selected.CustomerName}\n" +
                        $"• Địa chỉ email: {targetEmail}\n" +
                        $"• Tệp đính kèm: VeDienTu_{selected.TicketCode}.pdf{extraInfo}",
                        "Gửi Email Thành Công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        $"Gửi email thất bại: {sendResult.ErrorMessage}\n\n{sendResult.Message}",
                        "Không Thể Gửi Email",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi vé qua email: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetStatus("Sẵn sàng", false);
            }
        }

        private string? PromptForEmail(string defaultEmail)
        {
            using var promptForm = new Form
            {
                Width = 440,
                Height = 180,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Gửi Vé Điện Tử Qua Email",
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false
            };

            var lblPrompt = new Label
            {
                Left = 20,
                Top = 16,
                Width = 380,
                Text = "Nhập địa chỉ email nhận vé điện tử (kèm tệp PDF):"
            };
            var txtInput = new TextBox
            {
                Left = 20,
                Top = 42,
                Width = 380,
                Text = defaultEmail
            };
            var btnConfirm = new Button
            {
                Text = "Gửi Ngay",
                Left = 300,
                Width = 100,
                Height = ThemeConfig.ButtonHeight,
                Top = 82,
                BackColor = ThemeConfig.PrimaryColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = ThemeConfig.ButtonFont,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.OK
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            var btnCancel = new Button
            {
                Text = "Hủy",
                Left = 200,
                Width = 90,
                Height = ThemeConfig.ButtonHeight,
                Top = 82,
                BackColor = Color.White,
                ForeColor = ThemeConfig.TextMuted,
                FlatStyle = FlatStyle.Flat,
                Font = ThemeConfig.ButtonFont,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderColor = ThemeConfig.BorderColor;
            btnCancel.FlatAppearance.BorderSize = 1;

            promptForm.Controls.AddRange(new Control[] { lblPrompt, txtInput, btnConfirm, btnCancel });
            promptForm.AcceptButton = btnConfirm;
            promptForm.CancelButton = btnCancel;

            return promptForm.ShowDialog(this.FindForm()) == DialogResult.OK ? txtInput.Text.Trim() : null;
        }

        private async Task CancelSelectedTicketAsync()
        {
            var selected = GetSelectedTicket();
            if (selected == null)
            {
                MessageBox.Show("Vui lòng chọn 1 chiếc vé trên bảng cần hủy!", "Chưa chọn vé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selected.TicketStatus == "Cancelled")
            {
                MessageBox.Show($"Vé [{selected.TicketCode}] đã được hủy trước đó rồi!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (selected.DepartureTime <= DateTime.Now)
            {
                MessageBox.Show($"Chuyến xe đã xuất bến vào lúc {selected.DepartureTime:HH:mm dd/MM/yyyy}.\nKhông thể hủy vé đối với chuyến xe đã chạy!",
                    "Không Thể Hủy Vé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TimeSpan timeUntilDeparture = selected.DepartureTime - DateTime.Now;
            if (timeUntilDeparture < TimeSpan.FromHours(1))
            {
                int minutesLeft = Math.Max(0, (int)timeUntilDeparture.TotalMinutes);
                string warnMsg = $"KHÔNG THỂ HỦY VÉ!\n\n" +
                                 $"• Chuyến xe khởi hành lúc: {selected.DepartureTime:HH:mm dd/MM/yyyy}\n" +
                                 $"• Thời gian còn lại: chỉ còn {minutesLeft} phút nữa là xe xuất bến.\n\n" +
                                 $"Theo quy định của nhà xe, quý khách CHỈ ĐƯỢC HỦY VÉ TRƯỚC GIỜ KHỞI HÀNH TỐI THIỂU 1 GIỜ (60 phút) để bảo đảm quyền lợi xếp xe.";

                MessageBox.Show(warnMsg, "Vi Phạm Quy Định Hủy Vé (Dưới 1 Giờ)", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            string confirmMsg = $"XÁC NHẬN HỦY VÉ XE:\n\n" +
                                $"• Mã vé: {selected.TicketCode}\n" +
                                $"• Tuyến xe: {selected.RouteName}\n" +
                                $"• Số ghế: {selected.SeatNumber} (Xe: {selected.LicensePlate})\n" +
                                $"• Khởi hành: {selected.DepartureTime:dd/MM/yyyy HH:mm} (còn {(int)timeUntilDeparture.TotalHours} giờ {timeUntilDeparture.Minutes} phút)\n" +
                                $"• Cước hoàn trả: {selected.Price:N0} VNĐ\n\n" +
                                $"Quý khách có chắc chắn muốn hủy chiếc vé này không?\n(Chỗ ngồi sẽ được mở lại cho hành khách khác trên hệ thống).";

            if (MessageBox.Show(confirmMsg, "Xác nhận hủy vé", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            SetStatus($"Đang tiến hành hủy vé [{selected.TicketCode}]...", true);
            try
            {
                var result = await _ticketService.CancelTicketAsync(selected.Id);

                if (result.Success)
                {
                    MessageBox.Show(result.Message, "Hủy Vé Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadTicketsAsync(keepPage: true);
                }
                else
                {
                    MessageBox.Show(result.Message, "Không Thể Hủy Vé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trong quá trình hủy vé: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetStatus("Sẵn sàng", false);
            }
        }

        private TicketDisplayModel? GetSelectedTicket()
        {
            if (dgvTickets.CurrentRow?.DataBoundItem is TicketDisplayModel item)
            {
                return item;
            }
            return null;
        }

        private void ViewSelectedTicketDetail()
        {
            var selected = GetSelectedTicket();
            if (selected == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn 1 chiếc vé trên danh sách để xem chi tiết!",
                    "Chưa Chọn Vé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using var detailForm = new FrmTicketDetail(selected.Id);
            detailForm.ShowDialog(this.FindForm());
            if (detailForm.WasCancelled)
            {
                _ = LoadTicketsAsync(keepPage: true);
            }
        }

        private void UpdateActionButtonsState()
        {
            var selected = GetSelectedTicket();
            if (selected == null)
            {
                btnChiTiet.Enabled = false;
                btnInVe.Enabled = false;
                btnHuyVe.Enabled = false;
                return;
            }

            btnChiTiet.Enabled = true;

            bool isCancelled = selected.TicketStatus == "Cancelled";
            btnInVe.Enabled = !isCancelled;
            btnHuyVe.Enabled = !isCancelled;
        }

        private void DgvTickets_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvTickets.Rows.Count) return;

            var row = dgvTickets.Rows[e.RowIndex];
            if (row.DataBoundItem is TicketDisplayModel item)
            {
                if (item.TicketStatus == "Cancelled")
                {
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(148, 163, 184);
                    row.DefaultCellStyle.SelectionForeColor = Color.FromArgb(148, 163, 184);
                }
                else if (item.TicketStatus == "Completed")
                {
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
                }
                else
                {
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
                }
            }
        }

        private void SetStatus(string msg, bool isLoading)
        {
            OnStatusChanged?.Invoke(msg, isLoading);
        }
    }
}
