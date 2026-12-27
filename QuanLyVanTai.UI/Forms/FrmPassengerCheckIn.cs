using System;
using System.ComponentModel;
using System.Drawing;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Forms;
using Core.Configs;
using Core.Helpers;
using Core.Security;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;

namespace QuanLyVanTai.UI.Forms
{
    public partial class FrmPassengerCheckIn : Form
    {
        private readonly PassengerCheckInService _checkInService = new();
        private string? _lastScannedTicketCode = null;
        private bool _isRefreshingRealtime = false;

        public FrmPassengerCheckIn()
        {
            InitializeComponent();

            // Chống crash Visual Studio Designer
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode)
            {
                return;
            }

            this.KeyPreview = true;
            SetupUi();
            WireEvents();
        }

        private void SetupUi()
        {
            this.Font = ThemeConfig.MainFont;
            this.BackColor = ThemeConfig.BackgroundColor;

            // Nút bấm theo ButtonRole chuẩn
            ThemeConfig.StyleActionBar(flpActions);
            ThemeConfig.StyleButton(btnCheckIn, ButtonRole.Success, IconChar.Check);
            ThemeConfig.StyleButton(btnScanCamera, ButtonRole.Primary, IconChar.Camera);
            ThemeConfig.StyleButton(btnRevert, ButtonRole.Secondary, IconChar.RotateLeft);
            ThemeConfig.StyleButton(btnRefreshList, ButtonRole.Secondary, IconChar.RotateLeft);
            ThemeConfig.StyleButton(btnClose, ButtonRole.Secondary, IconChar.Xmark);

            // Bảng danh sách & bảng thống kê chuyến hôm nay
            SetupTripStatsGridView();
            SetupDataGridView();
        }

        private void SetupTripStatsGridView()
        {
            dgvTripStats.Columns.Clear();
            dgvTripStats.AutoGenerateColumns = false;
            dgvTripStats.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvTripStats.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTripTime",
                HeaderText = "Giờ",
                DataPropertyName = "DepartureTime",
                FillWeight = 55,
                MinimumWidth = 60,
                DefaultCellStyle = { Format = "HH:mm", Alignment = DataGridViewContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 9F, FontStyle.Bold) }
            });

            dgvTripStats.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTripRoute",
                HeaderText = "Tuyến Đường",
                DataPropertyName = "RouteName",
                FillWeight = 165,
                MinimumWidth = 140
            });

            dgvTripStats.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTripVehicle",
                HeaderText = "Biển Số",
                DataPropertyName = "VehiclePlate",
                FillWeight = 85,
                MinimumWidth = 85,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvTripStats.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTripCheckedIn",
                HeaderText = "Đã Lên",
                DataPropertyName = "CheckedInCount",
                FillWeight = 60,
                MinimumWidth = 60,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(16, 185, 129) }
            });

            dgvTripStats.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTripPaid",
                HeaderText = "Vé TT",
                DataPropertyName = "PaidTicketsCount",
                FillWeight = 55,
                MinimumWidth = 55,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 9F, FontStyle.Bold) }
            });

            dgvTripStats.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTripPending",
                HeaderText = "Thiếu",
                DataPropertyName = "PendingCheckInCount",
                FillWeight = 55,
                MinimumWidth = 55,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter, ForeColor = Color.FromArgb(245, 158, 11) }
            });

            dgvTripStats.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTripProgress",
                HeaderText = "Tiến Độ",
                DataPropertyName = "CheckInProgressText",
                FillWeight = 80,
                MinimumWidth = 80,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(234, 88, 12) }
            });

            ThemeConfig.StyleDataGridView(dgvTripStats, rowHeight: 32, headerHeight: 36, headerFontSize: 8.5F, cellFontSize: 9F, headerWrap: false);
        }

        private void SetupDataGridView()
        {
            dgvCheckedIn.Columns.Clear();
            dgvCheckedIn.AutoGenerateColumns = false;
            dgvCheckedIn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvCheckedIn.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTicketCode",
                HeaderText = "Mã Vé",
                DataPropertyName = "TicketCode",
                Width = 115,
                DefaultCellStyle = { Font = new Font("Segoe UI", 9F, FontStyle.Bold) }
            });

            dgvCheckedIn.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCustomer",
                HeaderText = "Hành Khách",
                DataPropertyName = "CustomerName",
                Width = 135
            });

            dgvCheckedIn.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSeat",
                HeaderText = "Ghế",
                DataPropertyName = "SeatNumber",
                Width = 65,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(14, 165, 233) }
            });

            dgvCheckedIn.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPhone",
                HeaderText = "SĐT",
                DataPropertyName = "CustomerPhone",
                FillWeight = 90,
                MinimumWidth = 85,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvCheckedIn.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colRoute",
                HeaderText = "Tuyến",
                DataPropertyName = "RouteName",
                FillWeight = 140,
                MinimumWidth = 110
            });

            dgvCheckedIn.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colVehicle",
                HeaderText = "Biển Số",
                DataPropertyName = "VehiclePlate",
                FillWeight = 85,
                MinimumWidth = 80,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvCheckedIn.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTime",
                HeaderText = "Giờ Lên",
                DataPropertyName = "CheckInTime",
                FillWeight = 105,
                MinimumWidth = 95,
                DefaultCellStyle = { Format = "HH:mm:ss dd/MM", Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvCheckedIn.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStaff",
                HeaderText = "Nhân Viên",
                DataPropertyName = "CheckedInBy",
                FillWeight = 85,
                MinimumWidth = 80
            });

            ThemeConfig.StyleDataGridView(dgvCheckedIn, rowHeight: 34, headerHeight: 38, headerFontSize: 8.8F, cellFontSize: 9F, headerWrap: false);
        }

        private void WireEvents()
        {
            this.Load += async (s, e) =>
            {
                await RefreshRealtimeDataAsync();
                timerRealtime.Start();
                txtQrInput.Focus();
            };

            this.FormClosed += (s, e) =>
            {
                timerRealtime.Stop();
            };

            timerRealtime.Tick += async (s, e) =>
            {
                if (!this.IsDisposed && this.Visible)
                {
                    await RefreshRealtimeDataAsync();
                }
            };

            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.Close();
                }
            };

            txtQrInput.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await HandleCheckInActionAsync();
                }
            };

            btnCheckIn.Click += async (s, e) => await HandleCheckInActionAsync();
            btnScanCamera.Click += async (s, e) => await HandleScanCameraAsync();
            btnRevert.Click += async (s, e) => await HandleRevertActionAsync();
            btnRefreshList.Click += async (s, e) => await RefreshRealtimeDataAsync();
            btnClose.Click += (s, e) => this.Close();
        }

        private async Task HandleCheckInActionAsync()
        {
            string rawInput = txtQrInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(rawInput))
            {
                MessageBox.Show(UiTranslator.Translate("Vui lòng nhập mã vé hoặc đưa mã QR trước đầu đọc scanner!"),
                                UiTranslator.Translate("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtQrInput.Focus();
                return;
            }

            lblFooterStatus.Text = "Đang đối chiếu cơ sở dữ liệu và xử lý check-in...";
            string staffName = UserSession.CurrentUsername ?? "StaffCheckIn";

            try
            {
                var result = await _checkInService.ProcessCheckInAsync(rawInput, staffName);
                DisplayCheckInResult(result);

                if (result.Success)
                {
                    _lastScannedTicketCode = result.TicketCode;
                    lblFooterStatus.Text = string.Format(
                        UiTranslator.Translate("Check-in thành công vé {0} lúc {1}"),
                        result.TicketCode, DateTime.Now.ToString("HH:mm:ss"));
                    await RefreshRealtimeDataAsync();
                }
                else
                {
                    lblFooterStatus.Text = result.Message;
                }
            }
            catch (Exception ex)
            {
                lblFooterStatus.Text = string.Format(UiTranslator.Translate("Lỗi xử lý: {0}"), ex.Message);
                MessageBox.Show(string.Format(UiTranslator.Translate("Lỗi trong quá trình check-in: {0}"), ex.Message),
                    UiTranslator.Translate("Lỗi hệ thống"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                txtQrInput.SelectAll();
                txtQrInput.Focus();
            }
        }

        private async Task HandleScanCameraAsync()
        {
            using var scanner = new FrmCameraScanner();
            if (scanner.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(scanner.QrPayload))
            {
                txtQrInput.Text = scanner.QrPayload;
                await HandleCheckInActionAsync();
            }
            else
            {
                txtQrInput.Focus();
            }
        }

        private async Task HandleRevertActionAsync()
        {
            if (string.IsNullOrWhiteSpace(_lastScannedTicketCode))
            {
                MessageBox.Show(UiTranslator.Translate("Chưa có lượt check-in nào trong phiên để hoàn tác!"),
                                UiTranslator.Translate("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                string.Format(UiTranslator.Translate("Bạn có chắc chắn muốn hoàn tác trạng thái check-in của vé '{0}' trở lại 'Booked'?"), _lastScannedTicketCode),
                UiTranslator.Translate("Xác nhận hoàn tác"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    bool reverted = await _checkInService.RevertCheckInAsync(_lastScannedTicketCode, UserSession.CurrentUsername);
                    if (reverted)
                    {
                        MessageBox.Show(string.Format(UiTranslator.Translate("Đã hoàn tác check-in vé {0} thành công!"), _lastScannedTicketCode),
                            UiTranslator.Translate("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetCardStatus();
                        _lastScannedTicketCode = null;
                        await RefreshRealtimeDataAsync();
                    }
                    else
                    {
                        MessageBox.Show(UiTranslator.Translate("Không thể hoàn tác vé này (có thể vé không ở trạng thái Boarded)."),
                            UiTranslator.Translate("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    lblFooterStatus.Text = string.Format(UiTranslator.Translate("Lỗi xử lý: {0}"), ex.Message);
                    MessageBox.Show(string.Format(UiTranslator.Translate("Lỗi trong quá trình hoàn tác: {0}"), ex.Message),
                        UiTranslator.Translate("Lỗi hệ thống"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DisplayCheckInResult(CheckInResultDto result)
        {
            if (result.Success)
            {
                // Thẻ lên xe hợp lệ - Màu xanh lá thành công
                pnlCardStatus.BackColor = Color.FromArgb(16, 185, 129);
                lblCardStatusTitle.ForeColor = Color.White;
                lblCardStatusTitle.Text = "✅ ĐÃ LÊN XE THÀNH CÔNG";

                lblCardTicketCode.Text = result.TicketCode;
                lblCardCustomerName.Text = result.CustomerName;
                lblCardCustomerPhone.Text = result.CustomerPhone;
                lblCardSeat.Text = result.SeatNumber;
                lblCardSeat.ForeColor = Color.FromArgb(16, 185, 129);
                lblCardRoute.Text = result.RouteName;
                lblCardVehicle.Text = result.VehiclePlate;
                lblCardDeparture.Text = result.DepartureTime.ToString("HH:mm dd/MM/yyyy");
                lblCardCheckInTime.Text = result.CheckInTime.ToString("HH:mm:ss dd/MM/yyyy");

                try { SystemSounds.Asterisk.Play(); } catch { }
            }
            else
            {
                if (result.Status == CheckInStatus.AlreadyBoarded)
                {
                    // Cảnh báo vé đã lên xe - Màu cam hổ phách
                    pnlCardStatus.BackColor = Color.FromArgb(245, 158, 11);
                    lblCardStatusTitle.ForeColor = Color.White;
                    lblCardStatusTitle.Text = "⚠️ VÉ ĐÃ CHECK-IN LÊN XE TRƯỚC ĐÓ";

                    lblCardTicketCode.Text = result.TicketCode;
                    lblCardCustomerName.Text = result.CustomerName;
                    lblCardCustomerPhone.Text = result.CustomerPhone;
                    lblCardSeat.Text = result.SeatNumber;
                    lblCardSeat.ForeColor = Color.FromArgb(245, 158, 11);
                    lblCardRoute.Text = result.RouteName;
                    lblCardVehicle.Text = result.VehiclePlate;
                    lblCardDeparture.Text = result.DepartureTime.ToString("HH:mm dd/MM/yyyy");
                    lblCardCheckInTime.Text = result.CheckInTime.ToString("HH:mm:ss dd/MM/yyyy");

                    try { SystemSounds.Exclamation.Play(); } catch { }
                }
                else
                {
                    // Lỗi nghiêm trọng: Vé hủy / Chưa thanh toán / Sai ngày / Đã qua giờ / Không tồn tại - Màu đỏ nguy hiểm
                    pnlCardStatus.BackColor = Color.FromArgb(239, 68, 68);
                    lblCardStatusTitle.ForeColor = Color.White;
                    lblCardStatusTitle.Text = $"⛔ {result.Status switch {
                        CheckInStatus.Cancelled => "VÉ ĐÃ BỊ HỦY",
                        CheckInStatus.Unpaid => "VÉ CHƯA THANH TOÁN",
                        CheckInStatus.WrongDate => "SAI NGÀY (CHỈ CHECK-IN HÔM NAY)",
                        CheckInStatus.Expired => "ĐÃ QUA GIỜ KHỞI HÀNH",
                        CheckInStatus.NotFound => "KHÔNG TÌM THẤY VÉ",
                        _ => "MÃ QR KHÔNG HỢP LỆ"
                    }}";

                    lblCardTicketCode.Text = !string.IsNullOrEmpty(result.TicketCode) ? result.TicketCode : "—";
                    lblCardCustomerName.Text = !string.IsNullOrEmpty(result.CustomerName) ? result.CustomerName : "—";
                    lblCardCustomerPhone.Text = !string.IsNullOrEmpty(result.CustomerPhone) ? result.CustomerPhone : "—";
                    lblCardSeat.Text = !string.IsNullOrEmpty(result.SeatNumber) ? result.SeatNumber : "—";
                    lblCardSeat.ForeColor = Color.FromArgb(239, 68, 68);
                    lblCardRoute.Text = !string.IsNullOrEmpty(result.RouteName) ? result.RouteName : "—";
                    lblCardVehicle.Text = !string.IsNullOrEmpty(result.VehiclePlate) ? result.VehiclePlate : "—";
                    lblCardDeparture.Text = result.DepartureTime != default ? result.DepartureTime.ToString("HH:mm dd/MM/yyyy") : "—";
                    lblCardCheckInTime.Text = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");

                    try { SystemSounds.Hand.Play(); } catch { }
                }
            }
        }

        private void ResetCardStatus()
        {
            pnlCardStatus.BackColor = Color.FromArgb(241, 245, 249);
            lblCardStatusTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblCardStatusTitle.Text = "CHỜ QUÉT MÃ QR...";

            lblCardTicketCode.Text = "—";
            lblCardCustomerName.Text = "—";
            lblCardCustomerPhone.Text = "—";
            lblCardSeat.Text = "—";
            lblCardSeat.ForeColor = Color.FromArgb(14, 165, 233);
            lblCardRoute.Text = "—";
            lblCardVehicle.Text = "—";
            lblCardDeparture.Text = "—";
            lblCardCheckInTime.Text = "—";
        }

        private async Task RefreshRealtimeDataAsync()
        {
            if (_isRefreshingRealtime || IsDisposed) return;
            _isRefreshingRealtime = true;
            try
            {
                var stats = await _checkInService.GetTodayTripCheckInStatsAsync();
                if (IsDisposed) return;

                dgvTripStats.DataSource = null;
                dgvTripStats.AutoGenerateColumns = false;
                dgvTripStats.DataSource = stats;

                int totalCheckedIn = stats.Sum(s => s.CheckedInCount);
                int totalPaid = stats.Sum(s => s.PaidTicketsCount);
                lblTripSummaryBadge.Text = string.Format(
                    UiTranslator.Translate("{0} chuyến | {1}/{2} khách"),
                    stats.Count, totalCheckedIn, totalPaid);

                await LoadCheckedInListAsync();
                lblRealtimeStatus.Text = $"● Realtime ({DateTime.Now:HH:mm:ss})";
            }
            catch (Exception ex)
            {
                lblFooterStatus.Text = string.Format(UiTranslator.Translate("Lỗi cập nhật realtime: {0}"), ex.Message);
            }
            finally
            {
                _isRefreshingRealtime = false;
            }
        }

        private async Task LoadCheckedInListAsync()
        {
            try
            {
                var list = await _checkInService.GetTodayCheckedInTicketsAsync();
                if (IsDisposed) return;
                dgvCheckedIn.DataSource = list;
                lblCountBadge.Text = string.Format(UiTranslator.Translate("{0} hành khách"), list.Count);
            }
            catch (Exception ex)
            {
                lblFooterStatus.Text = string.Format(UiTranslator.Translate("Lỗi tải danh sách: {0}"), ex.Message);
            }
        }
    }
}
