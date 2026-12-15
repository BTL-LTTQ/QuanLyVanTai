using System.ComponentModel;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Core.Configs;
using Core.Helpers;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.UI.Utils;

namespace QuanLyVanTai.UI.Forms
{
    public partial class FrmUpdateProfile : Form
    {
        private readonly IAuthService? _authService;

        public FrmUpdateProfile()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode)
            {
                return;
            }

            _authService = AppServices.GetRequiredService<IAuthService>();
            SetupUi();
        }

        private void SetupUi()
        {
            ThemeConfig.StyleActionBar(flpButtons);
            ThemeConfig.StyleButton(btnSave, ButtonRole.Primary, IconChar.FloppyDisk);
            ThemeConfig.StyleButton(btnCancel, ButtonRole.Secondary, IconChar.Xmark);

            txtFullName.Validating += (_, _) => ValidateFullName();
            txtPhone.Validating += (_, _) => ValidatePhone();
            txtEmail.Validating += (_, _) => ValidateEmail();

            txtFullName.TextChanged += (_, _) => errorProviderMain.SetError(txtFullName, string.Empty);
            txtPhone.TextChanged += (_, _) => errorProviderMain.SetError(txtPhone, string.Empty);
            txtEmail.TextChanged += (_, _) => errorProviderMain.SetError(txtEmail, string.Empty);

            btnSave.Click += async (_, _) => await SaveProfileAsync();
            btnCancel.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            Load += async (_, _) => await LoadProfileAsync();
            UiTranslator.Apply(this);
        }

        private async Task LoadProfileAsync()
        {
            var currentUser = SessionManager.CurrentUser;
            if (currentUser == null)
                return;

            txtUsername.Text = currentUser.Username;
            txtRole.Text = UiTranslator.Translate(currentUser.Role);
            txtFullName.Text = currentUser.FullName;
            txtPhone.Text = currentUser.PhoneNumber ?? string.Empty;
            txtEmail.Text = currentUser.Email ?? string.Empty;

            if (_authService == null)
                return;

            try
            {
                var profile = await _authService.GetProfileAsync(currentUser.Id);
                if (profile != null)
                {
                    txtUsername.Text = profile.Username;
                    txtRole.Text = UiTranslator.Translate(profile.Role);
                    txtFullName.Text = profile.FullName;
                    txtPhone.Text = profile.PhoneNumber ?? string.Empty;
                    txtEmail.Text = profile.Email ?? string.Empty;
                }
            }
            catch
            {
                // Giữ thông tin từ phiên hiện tại nếu tải DB gặp lỗi tạm thời
            }
            finally
            {
                errorProviderMain.Clear();
            }
        }

        private bool ValidateFullName()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                errorProviderMain.SetError(txtFullName, UiTranslator.Translate("Vui lòng nhập họ và tên"));
                return false;
            }

            errorProviderMain.SetError(txtFullName, string.Empty);
            return true;
        }

        private bool ValidatePhone()
        {
            string phone = txtPhone.Text.Trim();
            if (!string.IsNullOrEmpty(phone) && !Regex.IsMatch(phone, @"^\d{9,11}$"))
            {
                errorProviderMain.SetError(txtPhone, UiTranslator.Translate("Số điện thoại không hợp lệ"));
                return false;
            }

            errorProviderMain.SetError(txtPhone, string.Empty);
            return true;
        }

        private bool ValidateEmail()
        {
            string email = txtEmail.Text.Trim();
            if (!string.IsNullOrEmpty(email) &&
                (!MailAddress.TryCreate(email, out var mailAddress) ||
                 !string.Equals(mailAddress.Address, email, StringComparison.OrdinalIgnoreCase)))
            {
                errorProviderMain.SetError(txtEmail, UiTranslator.Translate("Email không hợp lệ"));
                return false;
            }

            errorProviderMain.SetError(txtEmail, string.Empty);
            return true;
        }

        private bool ValidateForm()
        {
            bool okName = ValidateFullName();
            bool okPhone = ValidatePhone();
            bool okEmail = ValidateEmail();

            if (!okName)
            {
                txtFullName.Focus();
                return false;
            }

            if (!okPhone)
            {
                txtPhone.Focus();
                return false;
            }

            if (!okEmail)
            {
                txtEmail.Focus();
                return false;
            }

            return true;
        }

        private async Task SaveProfileAsync()
        {
            if (!ValidateForm())
                return;

            var currentUser = SessionManager.CurrentUser;
            if (currentUser == null || _authService == null)
            {
                MessageBox.Show(
                    UiTranslator.Translate("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại."),
                    UiTranslator.Translate("Lỗi"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
                return;
            }

            btnSave.Enabled = false;
            btnCancel.Enabled = false;
            try
            {
                var result = await _authService.UpdateProfileAsync(
                    currentUser.Id,
                    txtFullName.Text,
                    txtPhone.Text,
                    txtEmail.Text);

                if (!result.Success)
                {
                    if (result.Message.Contains("Email", StringComparison.OrdinalIgnoreCase))
                    {
                        errorProviderMain.SetError(txtEmail, UiTranslator.Translate(result.Message));
                        txtEmail.Focus();
                    }
                    else
                    {
                        MessageBox.Show(
                            UiTranslator.Translate(result.Message),
                            UiTranslator.Translate("Lỗi"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                    return;
                }

                errorProviderMain.Clear();
                MessageBox.Show(
                    UiTranslator.Translate("Cập nhật hồ sơ cá nhân thành công!"),
                    UiTranslator.Translate("Thông báo"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            finally
            {
                btnSave.Enabled = true;
                btnCancel.Enabled = true;
            }
        }
    }
}
