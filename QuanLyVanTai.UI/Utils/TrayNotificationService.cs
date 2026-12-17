using Core.Logging;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;

namespace QuanLyVanTai.UI.Utils
{
    /// <summary>
    /// Dịch vụ thông báo nổi trên System Tray (NotifyIcon) cho các shell chính.
    /// Tự động lắng nghe sự kiện gửi vé/email/SMS/OTP và callback thanh toán để hiện balloon tip.
    /// </summary>
    public sealed class TrayNotificationService : IDisposable
    {
        private readonly Form _ownerForm;
        private readonly NotifyIcon _notifyIcon;
        private readonly ContextMenuStrip _contextMenu;
        private readonly Icon? _ownedIcon;
        private bool _disposed;

        public TrayNotificationService(Form ownerForm, string roleLabel)
        {
            _ownerForm = ownerForm ?? throw new ArgumentNullException(nameof(ownerForm));

            Icon iconToUse;
            try
            {
                iconToUse = ownerForm.Icon ?? Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? SystemIcons.Application;
                if (ownerForm.Icon == null && !ReferenceEquals(iconToUse, SystemIcons.Application))
                {
                    _ownedIcon = iconToUse;
                }
            }
            catch
            {
                iconToUse = SystemIcons.Application;
            }

            _contextMenu = new ContextMenuStrip();
            var mnuOpen = new ToolStripMenuItem("Mở ứng dụng", null, (_, _) => RestoreOwnerForm());
            var mnuTest = new ToolStripMenuItem("Thông báo thử", null, (_, _) =>
                ShowNotification("Quản Lý Vận Tải", "Thông báo System Tray đang hoạt động."));
            var mnuExit = new ToolStripMenuItem("Thoát", null, (_, _) => Application.Exit());

            _contextMenu.Items.AddRange(new ToolStripItem[]
            {
                mnuOpen,
                mnuTest,
                new ToolStripSeparator(),
                mnuExit
            });

            string tooltipText = string.IsNullOrWhiteSpace(roleLabel)
                ? "Quản Lý Vận Tải"
                : $"QLVT - {roleLabel.Trim()}";
            if (tooltipText.Length > 63)
            {
                tooltipText = tooltipText[..63];
            }

            _notifyIcon = new NotifyIcon
            {
                Icon = iconToUse,
                Text = tooltipText,
                ContextMenuStrip = _contextMenu,
                Visible = true
            };
            _notifyIcon.DoubleClick += (_, _) => RestoreOwnerForm();
            _notifyIcon.BalloonTipClicked += (_, _) => RestoreOwnerForm();

            NotificationEventBus.NotificationRaised += OnBusinessNotificationRaised;
            PaymentCallbackServer.OnCallbackReceived += OnPaymentCallbackReceived;
        }

        public void ShowNotification(string title, string message, ToolTipIcon icon = ToolTipIcon.Info, int timeoutMs = 4000)
        {
            if (_disposed || _ownerForm.IsDisposed || string.IsNullOrWhiteSpace(message))
                return;

            void ShowOnUi()
            {
                if (_disposed || _ownerForm.IsDisposed)
                    return;

                try
                {
                    string safeTitle = string.IsNullOrWhiteSpace(title) ? "Quản Lý Vận Tải" : title.Trim();
                    string safeMsg = message.Trim();
                    if (safeTitle.Length > 63) safeTitle = safeTitle[..63];
                    if (safeMsg.Length > 250) safeMsg = safeMsg[..247] + "...";

                    _notifyIcon.ShowBalloonTip(timeoutMs, safeTitle, safeMsg, icon);
                }
                catch (Exception ex)
                {
                    LoggerService.Warning("[TrayNotificationService] Không thể hiển thị balloon tip: {Msg}", ex.Message);
                }
            }

            if (_ownerForm.InvokeRequired)
            {
                if (_ownerForm.IsHandleCreated)
                {
                    try
                    {
                        _ownerForm.BeginInvoke(ShowOnUi);
                    }
                    catch (ObjectDisposedException) { }
                    catch (InvalidOperationException) { }
                }
            }
            else
            {
                ShowOnUi();
            }
        }

        private void OnBusinessNotificationRaised(TrayAlertMessage alert)
        {
            ShowNotification(
                alert.Title,
                alert.Message,
                alert.IsError ? ToolTipIcon.Warning : ToolTipIcon.Info);
        }

        private void OnPaymentCallbackReceived(PaymentCallbackResultDto result)
        {
            string title = result.Success
                ? $"Thanh toán {result.Gateway} thành công"
                : $"Thanh toán {result.Gateway} thất bại";
            string msg = result.Success
                ? $"Đơn {result.OrderCode} ({result.Amount:N0} đ) đã được ghi nhận."
                : $"Đơn {result.OrderCode}: {result.Message}";

            ShowNotification(title, msg, result.Success ? ToolTipIcon.Info : ToolTipIcon.Warning);
        }

        private void RestoreOwnerForm()
        {
            if (_disposed || _ownerForm.IsDisposed)
                return;

            void RestoreOnUi()
            {
                if (_disposed || _ownerForm.IsDisposed)
                    return;

                if (_ownerForm.WindowState == FormWindowState.Minimized)
                {
                    _ownerForm.WindowState = FormWindowState.Normal;
                }
                _ownerForm.Show();
                _ownerForm.BringToFront();
                _ownerForm.Activate();
            }

            if (_ownerForm.InvokeRequired && _ownerForm.IsHandleCreated)
            {
                _ownerForm.BeginInvoke(RestoreOnUi);
            }
            else
            {
                RestoreOnUi();
            }
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            NotificationEventBus.NotificationRaised -= OnBusinessNotificationRaised;
            PaymentCallbackServer.OnCallbackReceived -= OnPaymentCallbackReceived;

            try
            {
                _notifyIcon.Visible = false;
                _notifyIcon.Dispose();
            }
            catch { }

            try
            {
                _contextMenu.Dispose();
            }
            catch { }

            _ownedIcon?.Dispose();
        }
    }
}
