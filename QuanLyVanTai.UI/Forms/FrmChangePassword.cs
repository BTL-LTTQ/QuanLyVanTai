using System.ComponentModel;
using Core.Configs;
using Core.Helpers;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.Services;

namespace QuanLyVanTai.UI.Forms
{
    public partial class FrmChangePassword : Form
    {
        private readonly IAuthService? _authService;

        public FrmChangePassword()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode)
            {
                return;
            }

            _authService = new AuthService();
            SetupUi();
        }

        private void SetupUi()
        {
            ThemeConfig.StyleActionBar(flpButtons);
            ThemeConfig.StyleButton(btnSave, ButtonRole.Primary, IconChar.FloppyDisk);
            ThemeConfig.StyleButton(btnCancel, ButtonRole.Secondary, IconChar.Xmark);

            txtOldPassword.UseSystemPasswordChar = true;
            txtNewPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;

            txtOldPassword.Validating += (_, _) => ValidateOldPassword();
            txtNewPassword.Validating += (_, _) => ValidateNewPassword();
            txtConfirmPassword.Validating += (_, _) => ValidateConfirmPassword();

            txtOldPassword.TextChanged += (_, _) => errorProviderMain.SetError(txtOldPassword, string.Empty);
            txtNewPassword.TextChanged += (_, _) =>
            {
                errorProviderMain.SetError(txtNewPassword, string.Empty);
                if (!string.IsNullOrEmpty(txtConfirmPassword.Text) && txtConfirmPassword.Text == txtNewPassword.Text)
                {
                    errorProviderMain.SetError(txtConfirmPassword, string.Empty);
                }
            };
            txtConfirmPassword.TextChanged += (_, _) => errorProviderMain.SetError(txtConfirmPassword, string.Empty);

            btnSave.Click += async (_, _) => await SavePasswordAsync();
            btnCancel.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            UiTranslator.Apply(this);
        }

        private bool ValidateOldPassword()
        {
            if (string.IsNullOrEmpty(txtOldPassword.Text))
            {
                errorProviderMain.SetError(txtOldPassword, UiTranslator.Translate("Vui lòng nhập mật khẩu hiện tại"));
                return false;
            }

            errorProviderMain.SetError(txtOldPassword, string.Empty);
            return true;
        }

        private bool ValidateNewPassword()
        {
            string newPass = txtNewPassword.Text;
            if (string.IsNullOrWhiteSpace(newPass) || newPass.Length < 6)
            {
                errorProviderMain.SetError(txtNewPassword, UiTranslator.Translate("Mật khẩu mới phải có ít nhất 6 ký tự"));
                return false;
            }

            if (!string.IsNullOrEmpty(txtOldPassword.Text) && newPass == txtOldPassword.Text)
            {
                errorProviderMain.SetError(txtNewPassword, UiTranslator.Translate("Mật khẩu mới phải khác mật khẩu hiện tại"));
                return false;
            }

            errorProviderMain.SetError(txtNewPassword, string.Empty);
            return true;
        }

        private bool ValidateConfirmPassword()
        {
            if (string.IsNullOrEmpty(txtConfirmPassword.Text) || txtConfirmPassword.Text != txtNewPassword.Text)
            {
                errorProviderMain.SetError(txtConfirmPassword, UiTranslator.Translate("Mật khẩu nhập lại không khớp"));
                return false;
            }

            errorProviderMain.SetError(txtConfirmPassword, string.Empty);
            return true;
        }

        private bool ValidateForm()
        {
            bool okOld = ValidateOldPassword();
            bool okNew = ValidateNewPassword();
            bool okConfirm = ValidateConfirmPassword();

            if (!okOld)
            {
                txtOldPassword.Focus();
                return false;
            }

            if (!okNew)
            {
                txtNewPassword.Focus();
                return false;
            }

            if (!okConfirm)
            {
                txtConfirmPassword.Focus();
                return false;
            }

            return true;
        }

        private async Task SavePasswordAsync()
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
                var result = await _authService.ChangePasswordAsync(
                    currentUser.Id,
                    txtOldPassword.Text,
                    txtNewPassword.Text);

                if (!result.Success)
                {
                    if (result.IsOldPasswordIncorrect)
                    {
                        errorProviderMain.SetError(txtOldPassword, UiTranslator.Translate("Mật khẩu hiện tại không đúng"));
                        txtOldPassword.Focus();
                        txtOldPassword.SelectAll();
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
                    UiTranslator.Translate("Đổi mật khẩu thành công!"),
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
