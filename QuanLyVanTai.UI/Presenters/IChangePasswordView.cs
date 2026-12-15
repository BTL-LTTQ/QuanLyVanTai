namespace QuanLyVanTai.UI.Presenters
{
    public enum ChangePasswordField
    {
        OldPassword,
        NewPassword,
        ConfirmPassword
    }

    public enum ChangePasswordMessageKind
    {
        Information,
        Warning,
        Error
    }

    /// <summary>
    /// View abstraction cho màn Đổi mật khẩu (MVP Passive View).
    /// Presenter chỉ làm việc với interface này nên unit-test được không cần WinForms.
    /// </summary>
    public interface IChangePasswordView
    {
        string OldPassword { get; }
        string NewPassword { get; }
        string ConfirmPassword { get; }

        void SetFieldError(ChangePasswordField field, string message);
        void ClearErrors();
        void FocusField(ChangePasswordField field);
        void SelectFieldText(ChangePasswordField field);
        void SetBusy(bool isBusy);
        void ShowMessage(string message, string title, ChangePasswordMessageKind kind);
        void CloseWithResult(bool success);
    }
}
