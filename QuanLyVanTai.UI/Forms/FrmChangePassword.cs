using System.ComponentModel;
using Core.Configs;
using Core.Helpers;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.UI.Presenters;
using QuanLyVanTai.UI.Utils;

namespace QuanLyVanTai.UI.Forms
{
    public partial class FrmChangePassword : Form, IChangePasswordView
    {
        private readonly ChangePasswordPresenter _presenter;

        public FrmChangePassword()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode)
            {
                _presenter = null!;
                return;
            }

            _presenter = new ChangePasswordPresenter(AppServices.GetRequiredService<IAuthService>(), this);
            SetupUi();
        }

        public string OldPassword => txtOldPassword.Text;
        public string NewPassword => txtNewPassword.Text;
        public string ConfirmPassword => txtConfirmPassword.Text;

        private void SetupUi()
        {
            ThemeConfig.StyleActionBar(flpButtons);
            ThemeConfig.StyleButton(btnSave, ButtonRole.Primary, IconChar.FloppyDisk);
            ThemeConfig.StyleButton(btnCancel, ButtonRole.Secondary, IconChar.Xmark);

            txtOldPassword.UseSystemPasswordChar = true;
            txtNewPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;

            txtOldPassword.Validating += (_, _) => _presenter.ValidateOldPassword();
            txtNewPassword.Validating += (_, _) => _presenter.ValidateNewPassword();
            txtConfirmPassword.Validating += (_, _) => _presenter.ValidateConfirmPassword();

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

            btnSave.Click += async (_, _) => await _presenter.SubmitAsync(SessionManager.CurrentUser?.Id);
            btnCancel.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            UiTranslator.Apply(this);
        }

        public void SetFieldError(ChangePasswordField field, string message)
        {
            var control = field switch
            {
                ChangePasswordField.OldPassword => txtOldPassword,
                ChangePasswordField.NewPassword => txtNewPassword,
                ChangePasswordField.ConfirmPassword => txtConfirmPassword,
                _ => throw new ArgumentOutOfRangeException(nameof(field))
            };
            errorProviderMain.SetError(control, message);
        }

        public void ClearErrors() => errorProviderMain.Clear();

        public void FocusField(ChangePasswordField field)
        {
            switch (field)
            {
                case ChangePasswordField.OldPassword:
                    txtOldPassword.Focus();
                    break;
                case ChangePasswordField.NewPassword:
                    txtNewPassword.Focus();
                    break;
                case ChangePasswordField.ConfirmPassword:
                    txtConfirmPassword.Focus();
                    break;
            }
        }

        public void SelectFieldText(ChangePasswordField field)
        {
            switch (field)
            {
                case ChangePasswordField.OldPassword:
                    txtOldPassword.SelectAll();
                    break;
                case ChangePasswordField.NewPassword:
                    txtNewPassword.SelectAll();
                    break;
                case ChangePasswordField.ConfirmPassword:
                    txtConfirmPassword.SelectAll();
                    break;
            }
        }

        public void SetBusy(bool isBusy)
        {
            btnSave.Enabled = !isBusy;
            btnCancel.Enabled = !isBusy;
        }

        public void ShowMessage(string message, string title, ChangePasswordMessageKind kind)
        {
            var icon = kind switch
            {
                ChangePasswordMessageKind.Information => MessageBoxIcon.Information,
                ChangePasswordMessageKind.Warning => MessageBoxIcon.Warning,
                ChangePasswordMessageKind.Error => MessageBoxIcon.Error,
                _ => MessageBoxIcon.None
            };
            MessageBox.Show(message, title, MessageBoxButtons.OK, icon);
        }

        public void CloseWithResult(bool success)
        {
            if (success)
                DialogResult = DialogResult.OK;
            Close();
        }
    }
}
