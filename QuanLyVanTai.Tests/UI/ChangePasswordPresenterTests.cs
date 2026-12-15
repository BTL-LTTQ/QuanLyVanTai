using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.UI.Presenters;

namespace QuanLyVanTai.Tests.UI;

public class ChangePasswordPresenterTests
{
    private sealed class FakeView : IChangePasswordView
    {
        public string OldPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;

        public Dictionary<ChangePasswordField, string> Errors { get; } = new();
        public List<ChangePasswordField> FocusedFields { get; } = new();
        public List<ChangePasswordField> SelectedFields { get; } = new();
        public List<(string Message, string Title, ChangePasswordMessageKind Kind)> Messages { get; } = new();
        public List<bool> BusyStates { get; } = new();
        public List<bool> CloseResults { get; } = new();
        public bool ErrorsCleared { get; private set; }

        public void SetFieldError(ChangePasswordField field, string message) => Errors[field] = message;

        public void ClearErrors()
        {
            Errors.Clear();
            ErrorsCleared = true;
        }

        public void FocusField(ChangePasswordField field) => FocusedFields.Add(field);

        public void SelectFieldText(ChangePasswordField field) => SelectedFields.Add(field);

        public void SetBusy(bool isBusy) => BusyStates.Add(isBusy);

        public void ShowMessage(string message, string title, ChangePasswordMessageKind kind)
            => Messages.Add((message, title, kind));

        public void CloseWithResult(bool success) => CloseResults.Add(success);
    }

    private sealed class FakeAuthService : IAuthService
    {
        public Func<int, string, string, ChangePasswordResultDto>? OnChangePassword { get; set; }
        public int ChangePasswordCalls { get; private set; }
        public int LastAccountId { get; private set; }
        public string? LastOldPassword { get; private set; }
        public string? LastNewPassword { get; private set; }

        public Task<ChangePasswordResultDto> ChangePasswordAsync(int accountId, string oldPassword, string newPassword)
        {
            ChangePasswordCalls++;
            LastAccountId = accountId;
            LastOldPassword = oldPassword;
            LastNewPassword = newPassword;
            var result = OnChangePassword?.Invoke(accountId, oldPassword, newPassword)
                         ?? new ChangePasswordResultDto { Success = true };
            return Task.FromResult(result);
        }

        public Task<LoginResultDto> LoginAsync(LoginRequestDto request) => throw new NotImplementedException();
        public Task<RegisterResultDto> RegisterAsync(RegisterRequestDto request) => throw new NotImplementedException();
        public Task<PasswordResetResultDto> RequestPasswordResetOtpAsync(string email) => throw new NotImplementedException();
        public Task<PasswordResetResultDto> ResetPasswordWithOtpAsync(string email, string otp, string newPassword) => throw new NotImplementedException();
        public Task<SecurityQuestionResultDto> GetSecurityQuestionAsync(string usernameOrEmail) => throw new NotImplementedException();
        public Task<PasswordResetResultDto> ResetPasswordWithSecurityQuestionAsync(string usernameOrEmail, string answer, string newPassword) => throw new NotImplementedException();
        public Task<UserProfileDto?> GetProfileAsync(int accountId) => throw new NotImplementedException();
        public Task<ProfileUpdateResultDto> UpdateProfileAsync(int accountId, string fullName, string? phone, string? email) => throw new NotImplementedException();
    }

    private static ChangePasswordPresenter CreateValid(FakeView view, FakeAuthService auth)
    {
        view.OldPassword = "oldpass";
        view.NewPassword = "newpass";
        view.ConfirmPassword = "newpass";
        return new ChangePasswordPresenter(auth, view);
    }

    [Fact]
    public void Validate_EmptyOldPassword_SetsErrorAndFocusesOldField()
    {
        var view = new FakeView { OldPassword = "", NewPassword = "newpass", ConfirmPassword = "newpass" };
        var presenter = new ChangePasswordPresenter(new FakeAuthService(), view);

        Assert.False(presenter.Validate());
        Assert.False(string.IsNullOrEmpty(view.Errors[ChangePasswordField.OldPassword]));
        Assert.Equal(ChangePasswordField.OldPassword, Assert.Single(view.FocusedFields));
    }

    [Fact]
    public void Validate_NewPasswordTooShort_SetsErrorAndFocusesNewField()
    {
        var view = new FakeView { OldPassword = "oldpass", NewPassword = "12345", ConfirmPassword = "12345" };
        var presenter = new ChangePasswordPresenter(new FakeAuthService(), view);

        Assert.False(presenter.Validate());
        Assert.False(string.IsNullOrEmpty(view.Errors[ChangePasswordField.NewPassword]));
        Assert.Equal(ChangePasswordField.NewPassword, Assert.Single(view.FocusedFields));
    }

    [Fact]
    public void Validate_NewPasswordSameAsOld_SetsError()
    {
        var view = new FakeView { OldPassword = "samepass", NewPassword = "samepass", ConfirmPassword = "samepass" };
        var presenter = new ChangePasswordPresenter(new FakeAuthService(), view);

        Assert.False(presenter.ValidateNewPassword());
        Assert.False(string.IsNullOrEmpty(view.Errors[ChangePasswordField.NewPassword]));
    }

    [Fact]
    public void Validate_ConfirmPasswordMismatch_SetsErrorAndFocusesConfirmField()
    {
        var view = new FakeView { OldPassword = "oldpass", NewPassword = "newpass", ConfirmPassword = "different" };
        var presenter = new ChangePasswordPresenter(new FakeAuthService(), view);

        Assert.False(presenter.Validate());
        Assert.False(string.IsNullOrEmpty(view.Errors[ChangePasswordField.ConfirmPassword]));
        Assert.Equal(ChangePasswordField.ConfirmPassword, Assert.Single(view.FocusedFields));
    }

    [Fact]
    public void Validate_AllFieldsInvalid_ReportsAllErrorsButFocusesFirstInvalid()
    {
        var view = new FakeView { OldPassword = "", NewPassword = "123", ConfirmPassword = "x" };
        var presenter = new ChangePasswordPresenter(new FakeAuthService(), view);

        Assert.False(presenter.Validate());
        Assert.False(string.IsNullOrEmpty(view.Errors[ChangePasswordField.OldPassword]));
        Assert.False(string.IsNullOrEmpty(view.Errors[ChangePasswordField.NewPassword]));
        Assert.False(string.IsNullOrEmpty(view.Errors[ChangePasswordField.ConfirmPassword]));
        Assert.Equal(ChangePasswordField.OldPassword, Assert.Single(view.FocusedFields));
    }

    [Fact]
    public void Validate_ValidInputs_ReturnsTrue()
    {
        var view = new FakeView();
        var presenter = CreateValid(view, new FakeAuthService());

        Assert.True(presenter.Validate());
        Assert.Empty(view.FocusedFields);
    }

    [Fact]
    public async Task SubmitAsync_ValidInput_CallsAuthAndClosesWithSuccess()
    {
        var view = new FakeView();
        var auth = new FakeAuthService();
        var presenter = CreateValid(view, auth);

        await presenter.SubmitAsync(42);

        Assert.Equal(1, auth.ChangePasswordCalls);
        Assert.Equal(42, auth.LastAccountId);
        Assert.Equal("oldpass", auth.LastOldPassword);
        Assert.Equal("newpass", auth.LastNewPassword);
        Assert.True(view.ErrorsCleared);
        Assert.Equal(ChangePasswordMessageKind.Information, Assert.Single(view.Messages).Kind);
        Assert.True(Assert.Single(view.CloseResults));
        Assert.Equal(new[] { true, false }, view.BusyStates);
    }

    [Fact]
    public async Task SubmitAsync_OldPasswordIncorrect_SetsOldFieldErrorAndKeepsFormOpen()
    {
        var view = new FakeView();
        var auth = new FakeAuthService
        {
            OnChangePassword = (_, _, _) => new ChangePasswordResultDto
            {
                Success = false,
                IsOldPasswordIncorrect = true,
                Message = "Mật khẩu hiện tại không đúng"
            }
        };
        var presenter = CreateValid(view, auth);

        await presenter.SubmitAsync(42);

        Assert.Equal(1, auth.ChangePasswordCalls);
        Assert.False(string.IsNullOrEmpty(view.Errors[ChangePasswordField.OldPassword]));
        Assert.Equal(ChangePasswordField.OldPassword, Assert.Single(view.FocusedFields));
        Assert.Equal(ChangePasswordField.OldPassword, Assert.Single(view.SelectedFields));
        Assert.Empty(view.Messages);
        Assert.Empty(view.CloseResults);
    }

    [Fact]
    public async Task SubmitAsync_GenericFailure_ShowsWarningAndDoesNotClose()
    {
        var view = new FakeView();
        var auth = new FakeAuthService
        {
            OnChangePassword = (_, _, _) => new ChangePasswordResultDto
            {
                Success = false,
                Message = "Không thể đổi mật khẩu"
            }
        };
        var presenter = CreateValid(view, auth);

        await presenter.SubmitAsync(42);

        var message = Assert.Single(view.Messages);
        Assert.Equal(ChangePasswordMessageKind.Warning, message.Kind);
        Assert.Equal("Không thể đổi mật khẩu", message.Message);
        Assert.Empty(view.CloseResults);
    }

    [Fact]
    public async Task SubmitAsync_MissingSession_ShowsErrorClosesAndSkipsAuth()
    {
        var view = new FakeView();
        var auth = new FakeAuthService();
        var presenter = CreateValid(view, auth);

        await presenter.SubmitAsync(null);

        Assert.Equal(0, auth.ChangePasswordCalls);
        Assert.Equal(ChangePasswordMessageKind.Error, Assert.Single(view.Messages).Kind);
        Assert.False(Assert.Single(view.CloseResults));
    }

    [Fact]
    public async Task SubmitAsync_InvalidForm_DoesNotCallAuth()
    {
        var view = new FakeView { OldPassword = "", NewPassword = "newpass", ConfirmPassword = "newpass" };
        var auth = new FakeAuthService();
        var presenter = new ChangePasswordPresenter(auth, view);

        await presenter.SubmitAsync(42);

        Assert.Equal(0, auth.ChangePasswordCalls);
        Assert.Empty(view.Messages);
        Assert.Empty(view.CloseResults);
    }
}
