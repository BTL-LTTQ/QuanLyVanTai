using Core.Helpers;
using QuanLyVanTai.BLL.Services;

namespace QuanLyVanTai.UI.Presenters
{
    public class ChangePasswordPresenter
    {
        private readonly IAuthService _authService;
        private readonly IChangePasswordView _view;

        public ChangePasswordPresenter(IAuthService authService, IChangePasswordView view)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _view = view ?? throw new ArgumentNullException(nameof(view));
        }

        public bool ValidateOldPassword()
        {
            if (string.IsNullOrEmpty(_view.OldPassword))
            {
                _view.SetFieldError(ChangePasswordField.OldPassword, UiTranslator.Translate("Vui lòng nhập mật khẩu hiện tại"));
                return false;
            }

            _view.SetFieldError(ChangePasswordField.OldPassword, string.Empty);
            return true;
        }

        public bool ValidateNewPassword()
        {
            string newPass = _view.NewPassword;
            if (string.IsNullOrWhiteSpace(newPass) || newPass.Length < 6)
            {
                _view.SetFieldError(ChangePasswordField.NewPassword, UiTranslator.Translate("Mật khẩu mới phải có ít nhất 6 ký tự"));
                return false;
            }

            if (!string.IsNullOrEmpty(_view.OldPassword) && newPass == _view.OldPassword)
            {
                _view.SetFieldError(ChangePasswordField.NewPassword, UiTranslator.Translate("Mật khẩu mới phải khác mật khẩu hiện tại"));
                return false;
            }

            _view.SetFieldError(ChangePasswordField.NewPassword, string.Empty);
            return true;
        }

        public bool ValidateConfirmPassword()
        {
            if (string.IsNullOrEmpty(_view.ConfirmPassword) || _view.ConfirmPassword != _view.NewPassword)
            {
                _view.SetFieldError(ChangePasswordField.ConfirmPassword, UiTranslator.Translate("Mật khẩu nhập lại không khớp"));
                return false;
            }

            _view.SetFieldError(ChangePasswordField.ConfirmPassword, string.Empty);
            return true;
        }

        public bool Validate()
        {
            bool okOld = ValidateOldPassword();
            bool okNew = ValidateNewPassword();
            bool okConfirm = ValidateConfirmPassword();

            if (!okOld)
            {
                _view.FocusField(ChangePasswordField.OldPassword);
                return false;
            }

            if (!okNew)
            {
                _view.FocusField(ChangePasswordField.NewPassword);
                return false;
            }

            if (!okConfirm)
            {
                _view.FocusField(ChangePasswordField.ConfirmPassword);
                return false;
            }

            return true;
        }

        public async Task SubmitAsync(int? userId)
        {
            if (!Validate())
                return;

            if (!userId.HasValue)
            {
                _view.ShowMessage(
                    UiTranslator.Translate("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại."),
                    UiTranslator.Translate("Lỗi"),
                    ChangePasswordMessageKind.Error);
                _view.CloseWithResult(false);
                return;
            }

            _view.SetBusy(true);
            try
            {
                var result = await _authService.ChangePasswordAsync(
                    userId.Value,
                    _view.OldPassword,
                    _view.NewPassword);

                if (!result.Success)
                {
                    if (result.IsOldPasswordIncorrect)
                    {
                        _view.SetFieldError(ChangePasswordField.OldPassword, UiTranslator.Translate("Mật khẩu hiện tại không đúng"));
                        _view.FocusField(ChangePasswordField.OldPassword);
                        _view.SelectFieldText(ChangePasswordField.OldPassword);
                    }
                    else
                    {
                        _view.ShowMessage(
                            UiTranslator.Translate(result.Message),
                            UiTranslator.Translate("Lỗi"),
                            ChangePasswordMessageKind.Warning);
                    }
                    return;
                }

                _view.ClearErrors();
                _view.ShowMessage(
                    UiTranslator.Translate("Đổi mật khẩu thành công!"),
                    UiTranslator.Translate("Thông báo"),
                    ChangePasswordMessageKind.Information);
                _view.CloseWithResult(true);
            }
            finally
            {
                _view.SetBusy(false);
            }
        }
    }
}
