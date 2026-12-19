using Core.Helpers;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.UI.Components;
using QuanLyVanTai.UI.Utils;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;

namespace QuanLyVanTai.UI.Forms
{
    public partial class FrmAuth : Form
    {
        private enum AuthView
        {
            Login,
            Register,
            Forgot
        }

        private enum LoginNoticeKind
        {
            None,
            Attempts,
            Locked,
            LocalizedSuccess,
            Raw
        }

        private enum RegBannerState
        {
            None,
            Validation,
            Server,
            Info
        }

        private const string WarningGlyph = "\u26A0 ";

        private readonly IAuthService _authService;
        private bool _isLoaded;
        private bool _shown;
        private float _scale = 1f;
        private readonly Image? _authPhoto = LoadAuthPhoto();

        private AuthView _currentView = AuthView.Login;

        // Trạng thái banner / thông báo động (để dịch lại khi đổi ngôn ngữ)
        private LoginNoticeKind _loginNotice = LoginNoticeKind.None;
        private int _loginNoticeArg;
        private string _loginNoticeKey = string.Empty;
        private string _loginNoticeRaw = string.Empty;

        private RegBannerState _regBannerState = RegBannerState.None;
        private string _regBannerRaw = string.Empty;

        private int _forgotStep = 1;
        private string _forgotTarget = string.Empty;

        private bool _showOtpBanner;
        private AuthBannerKind _otpBannerKind = AuthBannerKind.Success;
        private string _otpBannerText = string.Empty;

        private bool _showResetBanner;
        private string _resetBannerText = string.Empty;

        private DateTime? _regOtpCooldownUntil;
        private DateTime? _forgotOtpCooldownUntil;
        private bool _regOtpSent;
        private bool _regOtpSending;
        private bool _forgotOtpSending;
        private System.Windows.Forms.Timer? _otpCooldownTimer;

        private string _footerCopyrightLong = string.Empty;
        private string _footerCopyrightShort = string.Empty;

        public FrmAuth()
        {
            InitializeComponent();
            _authService = AppServices.GetRequiredService<IAuthService>();

            ApplyThemeStyles();
            SetupLanguageSelector();
            SetupTooltips();
            RegisterHandlers();
            SetupOtpCooldownTimer();
            LoadUserPreferences();

            CultureHelper.CultureChanged += OnCultureChanged;
            _isLoaded = true;

            UpdateLocalizedTexts();
            ShowView(AuthView.Login);
        }

        private static string T(string key) => CultureHelper.GetString(key);

        private int Sc(float logical) => (int)Math.Round(logical * _scale);

        // ==========================================
        // 1. THEME & KHỞI TẠO
        // ==========================================
        private void ApplyThemeStyles()
        {
            Font = new Font("Segoe UI", 9.5F);
            BackColor = Color.White;
            pnlContent.BackColor = Color.White;
            pnlFooter.BackColor = AuthPalette.FooterBg;
            lblBrandName.ForeColor = Color.White;
            lblBrandTagline.ForeColor = Color.FromArgb(226, 232, 240);
            pnlBrandSide.Paint += PnlBrandSide_Paint;

            foreach (var btn in new[] { btnSubmitLogin, btnSubmitRegister, btnForgotContinue, btnResetPasswordOtp, btnVerifyOtp })
            {
                AuthStyle.ApplyPrimaryButton(btn);
            }
            btnForgotContinue.TextImageRelation = TextImageRelation.TextBeforeImage;

            foreach (var btn in new[] { btnGoToRegister, btnGoToLogin, btnResendOtp, btnRegSendOtp })
            {
                AuthStyle.ApplyOutlineButton(btn, accent: true);
            }
            foreach (var btn in new[] { btnForgotPassword, btnBackToLogin1, btnBackToLogin2, btnBackToLogin3 })
            {
                AuthStyle.ApplyOutlineButton(btn, accent: false);
            }

            AuthStyle.ApplyRoundRegion(cboLanguage, 5);

            pnlFooter.Paint += PnlFooter_Paint;
        }

        private void PnlFooter_Paint(object? sender, PaintEventArgs e)
        {
            using var pen = new Pen(AuthPalette.FooterLine, 1f);
            e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
        }

        private void PnlBrandSide_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            int w = pnlBrandSide.Width;
            int h = pnlBrandSide.Height;
            if (w <= 0 || h <= 0) return;

            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            if (_authPhoto != null)
            {
                // Giữ tỉ lệ theo bề ngang để xe không bị phóng to khi panel cao lên (ở màn Đăng ký)
                float ratio = w / (float)_authPhoto.Width;
                float dh = _authPhoto.Height * ratio;
                float y = h - dh;
                if (y > 0)
                {
                    // Lấp phần dư phía trên bằng cách kéo giãn dải trời trên cùng của ảnh
                    float band = Math.Max(1f, _authPhoto.Height / 100f);
                    g.DrawImage(_authPhoto, new RectangleF(0, 0, w, y + 1), new RectangleF(0, 0, _authPhoto.Width, band), GraphicsUnit.Pixel);
                }
                // Neo đáy để xe nằm cùng một vị trí ở mọi màn hình
                g.DrawImage(_authPhoto, 0f, y, w, dh);
            }
            else
            {
                using var fallback = new SolidBrush(AuthPalette.Accent);
                g.FillRectangle(fallback, 0, 0, w, h);
            }

            // Lớp tối phía trên để tiêu đề thương hiệu màu trắng luôn đọc được
            int shadeH = Math.Max(1, h * 40 / 100);
            using var shade = new LinearGradientBrush(
                new Rectangle(0, 0, w, shadeH),
                Color.FromArgb(205, 15, 23, 42),
                Color.FromArgb(0, 15, 23, 42),
                LinearGradientMode.Vertical);
            g.FillRectangle(shade, 0, 0, w, shadeH);
        }

        private static Image? LoadAuthPhoto()
        {
            try
            {
                using var stream = typeof(FrmAuth).Assembly
                    .GetManifestResourceStream("QuanLyVanTai.UI.Images.auth_bus.jpg");
                if (stream == null) return null;
                using var img = Image.FromStream(stream);
                return new Bitmap(img);
            }
            catch
            {
                return null;
            }
        }

        private void SetupLanguageSelector()
        {
            cboLanguage.DisplayMember = "DisplayName";
            cboLanguage.ValueMember = "Code";
            cboLanguage.DataSource = CultureHelper.SupportedCultures
                .Select(c => new { Code = c.Code, DisplayName = c.DisplayName })
                .ToList();

            SyncLanguageCombo();

            cboLanguage.SelectedIndexChanged += (_, _) =>
            {
                if (!_isLoaded || cboLanguage.SelectedValue == null) return;
                string selectedLang = cboLanguage.SelectedValue.ToString()!;
                CultureHelper.SetCulture(selectedLang, savePreference: true);
            };
        }

        private void SyncLanguageCombo()
        {
            string current = CultureHelper.CurrentCulture.Name;
            var match = CultureHelper.SupportedCultures.FirstOrDefault(c => c.Code.Equals(current, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(match.Code))
            {
                cboLanguage.SelectedValue = match.Code;
            }
        }

        private void OnCultureChanged()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(OnCultureChanged));
                return;
            }
            UpdateLocalizedTexts();
        }

        private void SetupTooltips()
        {
            toolTipHelp.ToolTipTitle = T("TipTitle");
            toolTipHelp.IsBalloon = true;
            toolTipHelp.ToolTipIcon = ToolTipIcon.Info;

            toolTipHelp.SetToolTip(inpLoginUser, T("TipUsername"));
            toolTipHelp.SetToolTip(inpLoginPass, T("TipPassword"));
            toolTipHelp.SetToolTip(inpRegFullName, T("TipFullName"));
            toolTipHelp.SetToolTip(inpRegUsername, T("TipUsername"));
            toolTipHelp.SetToolTip(inpRegEmail, T("TipEmail"));
            toolTipHelp.SetToolTip(inpRegPhone, T("TipPhone"));
            toolTipHelp.SetToolTip(inpRegPassword, T("TipPassword"));
            toolTipHelp.SetToolTip(inpRegConfirmPassword, T("TipConfirmPassword"));
            toolTipHelp.SetToolTip(inpRegOtp, T("TipOtp"));
            toolTipHelp.SetToolTip(inpForgotOtp, T("TipOtp"));
        }

        private void LoadUserPreferences()
        {
            try
            {
                var prefs = SessionManager.LoadPreferences();
                if (prefs.RememberMe && !string.IsNullOrEmpty(prefs.SavedUsername))
                {
                    inpLoginUser.Text = prefs.SavedUsername;
                    chkRememberMe.Checked = true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi nạp preferences: {ex.Message}");
            }
        }

        // ==========================================
        // 2. ĐA NGÔN NGỮ
        // ==========================================
        private void UpdateLocalizedTexts()
        {
            if (!_isLoaded) return;

            Text = T("AuthWindowTitle");

            lblBrandName.Text = T("BrandName");
            lblBrandTagline.Text = T("BrandTagline");

            lblFooterHotline.Text = T("FooterHotline");
            string ver = GetAppVersion();
            _footerCopyrightLong = string.Format(T("FooterCopyrightFormat"), ver);
            _footerCopyrightShort = string.Format(T("FooterCopyrightShortFormat"), ver);
            lblFooterCopyright.Text = _footerCopyrightLong;

            if (cboLanguage.SelectedValue?.ToString() != CultureHelper.CurrentCulture.Name)
            {
                SyncLanguageCombo();
            }

            // --- Login ---
            lblLoginTitle.Text = T("TabLogin");
            lblLoginSub.Text = T("LoginSubtitle");
            lblLoginUser.Text = T("UsernameOrEmail") + " *";
            inpLoginUser.Placeholder = T("LoginUserPlaceholder");
            lblLoginPass.Text = T("Password") + " *";
            inpLoginPass.Placeholder = T("LoginPassPlaceholder");
            chkRememberMe.Text = T("RememberMe");
            btnForgotPassword.Text = T("ForgotPasswordLink");
            btnSubmitLogin.Text = " " + T("TabLogin");
            btnGoToRegister.Text = T("BtnRegisterText");

            // --- Register ---
            lblRegTitle.Text = T("RegisterTitle");
            lblRegFullName.Text = T("FullName") + " *";
            lblRegUsername.Text = T("Username") + " *";
            lblRegEmail.Text = T("EmailShort") + " *";
            lblRegPhone.Text = T("PhoneNumber") + " *";
            lblRegOtp.Text = T("RegOtpLabel") + " *";
            lblRegPassword.Text = T("Password") + " *";
            lblRegConfirmPassword.Text = T("ConfirmPassword") + " *";
            inpRegFullName.Placeholder = T("RegFullNamePlaceholder");
            inpRegUsername.Placeholder = T("RegUsernamePlaceholder");
            inpRegEmail.Placeholder = T("RegEmailPlaceholder");
            inpRegPhone.Placeholder = T("RegPhonePlaceholder");
            inpRegOtp.Placeholder = T("RegOtpPlaceholder");
            inpRegPassword.Placeholder = T("RegPasswordPlaceholder");
            inpRegConfirmPassword.Placeholder = T("RegConfirmPlaceholder");
            lblRegPassHint.Text = T("HintPassword");
            btnSubmitRegister.Text = " " + T("BtnRegisterText");
            btnGoToLogin.Text = T("HaveAccountPrompt") + " " + T("LoginNow");
            ApplyRegBanner();

            // --- Forgot: stepper + step 1 ---
            stepIndicator1.Step1Text = T("Step1Label");
            stepIndicator1.Step2Text = T("Step2Label");
            stepIndicator2.Step1Text = T("Step1Label");
            stepIndicator2.Step2Text = T("Step2Label");
            stepIndicator3.Step1Text = T("Step1Label");
            stepIndicator3.Step2Text = T("Step2Label");

            lblForgotTitle.Text = T("ForgotTitle");
            lblForgotSub1.Text = T("ForgotSubtitleStep1");
            lblForgotTarget.Text = T("UsernameOrEmail") + " *";
            inpForgotTarget.Placeholder = T("LoginUserPlaceholder");
            btnForgotContinue.Text = " " + T("BtnContinue");

            string backText = " " + T("BackToLogin");
            foreach (var btn in new[] { btnBackToLogin1, btnBackToLogin2, btnBackToLogin3 })
            {
                btn.Text = backText;
            }

            // --- Forgot: step 2 (OTP) ---
            lblOtpVerifyTitle.Text = T("ForgotOtpTitle");
            lblOtpVerifySub.Text = T("ForgotSubtitleStep2Otp");
            lblOtpCode.Text = T("ForgotOtpLabel") + " *";
            inpForgotOtp.Placeholder = T("ForgotOtpPlaceholder");
            btnVerifyOtp.Text = " " + T("BtnVerifyOtp");

            // --- Forgot: step 3 (new password) ---
            lblOtpTitle.Text = T("Step2Label");
            lblOtpSub.Text = T("ForgotSubtitleStep3Password");
            lblOtpNewPass.Text = T("NewPassword") + " *";
            inpForgotNewPass.Placeholder = T("RegPasswordPlaceholder");
            lblOtpNewPassHint.Text = T("HintPassword");
            lblOtpConfirmPass.Text = T("ConfirmNewPassword") + " *";
            inpForgotConfirmPass.Placeholder = T("ConfirmNewPlaceholder");
            btnResetPasswordOtp.Text = " " + T("BtnResetPasswordText");

            ApplyLoginNotice();
            ApplyResetBanner();
            RefreshOtpCooldownUi();
            SetupTooltips();

            ClearAllFieldErrors();
            LayoutCurrentView();
        }

        private static string GetAppVersion()
        {
            string raw = Application.ProductVersion ?? string.Empty;
            int plus = raw.IndexOf('+');
            if (plus >= 0) raw = raw.Substring(0, plus);
            if (string.IsNullOrWhiteSpace(raw)) return "1.0.0";
            var parts = raw.Split('.');
            return parts.Length >= 3 ? $"{parts[0]}.{parts[1]}.{parts[2]}" : raw;
        }

        // ==========================================
        // 3. CHUYỂN MÀN HÌNH
        // ==========================================
        private void ShowView(AuthView view)
        {
            _currentView = view;

            if (view != AuthView.Register && _regBannerState != RegBannerState.None)
            {
                _regBannerState = RegBannerState.None;
                _regBannerRaw = string.Empty;
                ApplyRegBanner();
            }

            if (view == AuthView.Forgot)
            {
                string prefill = inpLoginUser.Text.Trim();
                ResetForgotForms();
                if (!string.IsNullOrEmpty(prefill)) inpForgotTarget.Text = prefill;
                ClearAllFieldErrors();
                ShowForgotStep(1);
            }
            else
            {
                ClearAllFieldErrors();
            }

            pnlViewLogin.Visible = view == AuthView.Login;
            pnlViewRegister.Visible = view == AuthView.Register;
            pnlViewForgot.Visible = view == AuthView.Forgot;

            if (view == AuthView.Login)
            {
                ApplyLoginNotice();
                AcceptButton = btnSubmitLogin;
            }
            else if (view == AuthView.Register)
            {
                AcceptButton = btnSubmitRegister;
            }

            LayoutCurrentView();
            FocusDefaultForCurrentView();
        }

        private void ShowForgotStep(int step)
        {
            _forgotStep = step;
            pnlForgotStep1.Visible = step == 1;
            pnlForgotStep2Otp.Visible = step == 2;
            pnlForgotStep3Password.Visible = step == 3;

            AcceptButton = step == 1 ? btnForgotContinue : step == 2 ? btnVerifyOtp : btnResetPasswordOtp;

            if (_currentView == AuthView.Forgot)
            {
                LayoutCurrentView();
                FocusDefaultForCurrentView();
            }
        }

        private void BackToLoginFromForgot()
        {
            ClearLoginNotice();
            ShowView(AuthView.Login);
        }

        private void FocusDefaultForCurrentView()
        {
            if (!Visible && !IsHandleCreated) return;
            switch (_currentView)
            {
                case AuthView.Login:
                    if (string.IsNullOrEmpty(inpLoginUser.Text)) inpLoginUser.FocusInput();
                    else inpLoginPass.FocusInput();
                    break;
                case AuthView.Register:
                    inpRegFullName.FocusInput();
                    break;
                case AuthView.Forgot:
                    if (pnlForgotStep1.Visible) inpForgotTarget.FocusInput();
                    else if (pnlForgotStep2Otp.Visible) inpForgotOtp.FocusInput();
                    else
                    {
                        if (string.IsNullOrEmpty(inpForgotNewPass.Text)) inpForgotNewPass.FocusInput();
                        else inpForgotConfirmPass.FocusInput();
                    }
                    break;
            }
        }

        // ==========================================
        // 4. BANNER / THÔNG BÁO
        // ==========================================
        private void ClearLoginNotice()
        {
            _loginNotice = LoginNoticeKind.None;
            _loginNoticeArg = 0;
            _loginNoticeKey = string.Empty;
            _loginNoticeRaw = string.Empty;
            pnlLoginBanner.Visible = false;
        }

        private void ApplyLoginNotice()
        {
            switch (_loginNotice)
            {
                case LoginNoticeKind.Attempts:
                    pnlLoginBanner.SetMessage(AuthBannerKind.Warning,
                        string.Format(T("LoginAttemptsWarnFormat"), _loginNoticeArg));
                    pnlLoginBanner.Visible = true;
                    break;
                case LoginNoticeKind.Locked:
                    pnlLoginBanner.SetMessage(AuthBannerKind.Error,
                        string.Format(T("LoginLockedBannerFormat"), _loginNoticeArg));
                    pnlLoginBanner.Visible = true;
                    break;
                case LoginNoticeKind.LocalizedSuccess:
                    pnlLoginBanner.SetMessage(AuthBannerKind.Success, T(_loginNoticeKey));
                    pnlLoginBanner.Visible = true;
                    break;
                case LoginNoticeKind.Raw:
                    pnlLoginBanner.SetMessage(AuthBannerKind.Error, _loginNoticeRaw);
                    pnlLoginBanner.Visible = true;
                    break;
                default:
                    pnlLoginBanner.Visible = false;
                    break;
            }
        }

        private void ApplyRegBanner()
        {
            switch (_regBannerState)
            {
                case RegBannerState.Validation:
                    pnlRegBanner.SetMessage(AuthBannerKind.Error, T("RegisterErrorBanner"));
                    pnlRegBanner.Visible = true;
                    lblRegSub.Text = T("RegisterSubtitleError");
                    break;
                case RegBannerState.Server:
                    pnlRegBanner.SetMessage(AuthBannerKind.Error, _regBannerRaw);
                    pnlRegBanner.Visible = true;
                    lblRegSub.Text = T("RegisterSubtitle");
                    break;
                case RegBannerState.Info:
                    pnlRegBanner.SetMessage(AuthBannerKind.Success, _regBannerRaw);
                    pnlRegBanner.Visible = true;
                    lblRegSub.Text = T("RegisterSubtitle");
                    break;
                default:
                    pnlRegBanner.Visible = false;
                    lblRegSub.Text = T("RegisterSubtitle");
                    break;
            }
        }

        private void ApplyOtpBanner()
        {
            pnlOtpBanner.Visible = _showOtpBanner;
            if (_showOtpBanner)
            {
                pnlOtpBanner.SetMessage(_otpBannerKind, _otpBannerText);
            }
        }

        private void ApplyResetBanner()
        {
            pnlResetBanner.Visible = _showResetBanner;
            if (_showResetBanner)
            {
                pnlResetBanner.SetMessage(AuthBannerKind.Error, _resetBannerText);
            }
        }

        // ==========================================
        // 5. VALIDATE + INLINE ERROR
        // ==========================================
        private void ShowFieldError(AuthTextBox box, Label errLabel, string message)
        {
            box.HasError = true;
            errLabel.Text = WarningGlyph + message;
            errLabel.Visible = true;
        }

        private void ClearFieldError(AuthTextBox box, Label errLabel)
        {
            if (box.HasError) box.HasError = false;
            errLabel.Visible = false;
            errLabel.Text = string.Empty;
        }

        private void RefreshRegValidationBanner()
        {
            if (_regBannerState != RegBannerState.Validation) return;
            bool hasErrors = inpRegFullName.HasError || inpRegUsername.HasError || inpRegEmail.HasError
                || inpRegPhone.HasError || inpRegOtp.HasError || inpRegPassword.HasError || inpRegConfirmPassword.HasError;
            if (hasErrors) return;
            _regBannerState = RegBannerState.None;
            ApplyRegBanner();
        }

        private void ClearRegisterErrors()
        {
            ClearFieldError(inpRegFullName, lblRegFullNameErr);
            ClearFieldError(inpRegUsername, lblRegUsernameErr);
            ClearFieldError(inpRegEmail, lblRegEmailErr);
            ClearFieldError(inpRegPhone, lblRegPhoneErr);
            ClearFieldError(inpRegOtp, lblRegOtpErr);
            ClearFieldError(inpRegPassword, lblRegPasswordErr);
            ClearFieldError(inpRegConfirmPassword, lblRegConfirmPasswordErr);
        }

        private void ClearForgotStep2OtpErrors()
        {
            ClearFieldError(inpForgotOtp, lblOtpErr);
            ClearForgotPasswordErrors();
        }

        private void ClearForgotPasswordErrors()
        {
            ClearFieldError(inpForgotNewPass, lblOtpNewPassErr);
            ClearFieldError(inpForgotConfirmPass, lblOtpConfirmErr);
        }

        private void ClearAllFieldErrors()
        {
            epErrors.Clear();
            ClearFieldError(inpLoginUser, lblLoginUserErr);
            ClearFieldError(inpLoginPass, lblLoginPassErr);
            ClearRegisterErrors();
            ClearFieldError(inpForgotTarget, lblForgotTargetErr);
            ClearForgotStep2OtpErrors();
        }

        // ----- Login -----
        private bool ValidateLoginUsername(bool show)
        {
            string val = inpLoginUser.Text.Trim();
            if (val.Length == 0)
            {
                if (show || inpLoginUser.HasError) ShowFieldError(inpLoginUser, lblLoginUserErr, T("ValRequired"));
                return false;
            }
            if (val.Length < 3)
            {
                ShowFieldError(inpLoginUser, lblLoginUserErr, T("ValUsernameLength"));
                return false;
            }
            ClearFieldError(inpLoginUser, lblLoginUserErr);
            return true;
        }

        private bool ValidateLoginPassword(bool show)
        {
            string val = inpLoginPass.Text;
            if (val.Length == 0)
            {
                if (show || inpLoginPass.HasError) ShowFieldError(inpLoginPass, lblLoginPassErr, T("ValRequired"));
                return false;
            }
            if (val.Length < 6)
            {
                ShowFieldError(inpLoginPass, lblLoginPassErr, T("ValPasswordLength"));
                return false;
            }
            ClearFieldError(inpLoginPass, lblLoginPassErr);
            return true;
        }

        // ----- Register -----
        private bool ValidateRegFullName(bool show)
        {
            string val = inpRegFullName.Text.Trim();
            if (val.Length == 0)
            {
                if (show || inpRegFullName.HasError) ShowFieldError(inpRegFullName, lblRegFullNameErr, T("ValRequired"));
                return false;
            }
            if (val.Length < 2)
            {
                ShowFieldError(inpRegFullName, lblRegFullNameErr, T("ValFullNameLength"));
                return false;
            }
            ClearFieldError(inpRegFullName, lblRegFullNameErr);
            return true;
        }

        private bool ValidateRegUsername(bool show)
        {
            string val = inpRegUsername.Text.Trim();
            if (val.Length == 0)
            {
                if (show || inpRegUsername.HasError) ShowFieldError(inpRegUsername, lblRegUsernameErr, T("ValRequired"));
                return false;
            }
            if (val.Length < 4 || val.Length > 50)
            {
                ShowFieldError(inpRegUsername, lblRegUsernameErr, T("ValUsernameLength"));
                return false;
            }
            if (!Regex.IsMatch(val, @"^[a-zA-Z0-9_]+$"))
            {
                ShowFieldError(inpRegUsername, lblRegUsernameErr, T("ValUsernameFormat"));
                return false;
            }
            ClearFieldError(inpRegUsername, lblRegUsernameErr);
            return true;
        }

        private bool ValidateRegEmail(bool show)
        {
            string val = inpRegEmail.Text.Trim();
            if (val.Length == 0)
            {
                if (show || inpRegEmail.HasError) ShowFieldError(inpRegEmail, lblRegEmailErr, T("ValRequired"));
                return false;
            }
            if (!Regex.IsMatch(val, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ShowFieldError(inpRegEmail, lblRegEmailErr, T("ValEmailFormat"));
                return false;
            }
            ClearFieldError(inpRegEmail, lblRegEmailErr);
            return true;
        }

        private bool ValidateRegPhone(bool show)
        {
            string val = inpRegPhone.Text.Trim();
            if (val.Length == 0)
            {
                if (show || inpRegPhone.HasError) ShowFieldError(inpRegPhone, lblRegPhoneErr, T("ValRequired"));
                return false;
            }
            if (!Regex.IsMatch(val, @"^0\d{9}$"))
            {
                ShowFieldError(inpRegPhone, lblRegPhoneErr, T("ValPhoneFormat"));
                return false;
            }
            ClearFieldError(inpRegPhone, lblRegPhoneErr);
            return true;
        }

        private bool ValidateRegOtp(bool show)
        {
            string val = inpRegOtp.Text.Trim();
            if (val.Length == 0)
            {
                if (show || inpRegOtp.HasError) ShowFieldError(inpRegOtp, lblRegOtpErr, T("ValRequired"));
                return false;
            }
            if (!Regex.IsMatch(val, @"^\d{6}$"))
            {
                ShowFieldError(inpRegOtp, lblRegOtpErr, T("ValOtpFormat"));
                return false;
            }
            ClearFieldError(inpRegOtp, lblRegOtpErr);
            return true;
        }

        private bool ValidateRegPassword(bool show)
        {
            string val = inpRegPassword.Text;
            if (val.Length == 0)
            {
                if (show || inpRegPassword.HasError) ShowFieldError(inpRegPassword, lblRegPasswordErr, T("ValRequired"));
                return false;
            }
            if (val.Length < 6)
            {
                ShowFieldError(inpRegPassword, lblRegPasswordErr, T("ValPasswordLength"));
                return false;
            }
            ClearFieldError(inpRegPassword, lblRegPasswordErr);
            return true;
        }

        private bool ValidateRegConfirmPassword(bool show)
        {
            string val = inpRegConfirmPassword.Text;
            if (val.Length == 0)
            {
                if (show || inpRegConfirmPassword.HasError) ShowFieldError(inpRegConfirmPassword, lblRegConfirmPasswordErr, T("ValRequired"));
                return false;
            }
            if (val != inpRegPassword.Text)
            {
                ShowFieldError(inpRegConfirmPassword, lblRegConfirmPasswordErr, T("ValPasswordMatch"));
                return false;
            }
            ClearFieldError(inpRegConfirmPassword, lblRegConfirmPasswordErr);
            return true;
        }

        // ----- Forgot -----
        private bool ValidateForgotTarget(bool show)
        {
            string val = inpForgotTarget.Text.Trim();
            if (val.Length == 0)
            {
                if (show || inpForgotTarget.HasError) ShowFieldError(inpForgotTarget, lblForgotTargetErr, T("ValRequired"));
                return false;
            }
            ClearFieldError(inpForgotTarget, lblForgotTargetErr);
            return true;
        }

        private bool ValidateForgotOtp(bool show)
        {
            string val = inpForgotOtp.Text.Trim();
            if (val.Length == 0)
            {
                if (show || inpForgotOtp.HasError) ShowFieldError(inpForgotOtp, lblOtpErr, T("ValRequired"));
                return false;
            }
            if (!Regex.IsMatch(val, @"^\d{6}$"))
            {
                ShowFieldError(inpForgotOtp, lblOtpErr, T("ValOtpFormat"));
                return false;
            }
            ClearFieldError(inpForgotOtp, lblOtpErr);
            return true;
        }

        private bool ValidateNewPassword(AuthTextBox box, Label errLabel, bool show)
        {
            string val = box.Text;
            if (val.Length == 0)
            {
                if (show || box.HasError) ShowFieldError(box, errLabel, T("ValRequired"));
                return false;
            }
            if (val.Length < 6)
            {
                ShowFieldError(box, errLabel, T("ValPasswordLength"));
                return false;
            }
            ClearFieldError(box, errLabel);
            return true;
        }

        private bool ValidateConfirmPassword(AuthTextBox newPassBox, AuthTextBox confirmBox, Label errLabel, bool show)
        {
            string val = confirmBox.Text;
            if (val.Length == 0)
            {
                if (show || confirmBox.HasError) ShowFieldError(confirmBox, errLabel, T("ValRequired"));
                return false;
            }
            if (val != newPassBox.Text)
            {
                ShowFieldError(confirmBox, errLabel, T("ValPasswordMatch"));
                return false;
            }
            ClearFieldError(confirmBox, errLabel);
            return true;
        }

        // ==========================================
        // 6. ĐĂNG KÝ SỰ KIỆN + VALIDATE REAL-TIME
        // ==========================================
        private void RegisterHandlers()
        {
            btnGoToRegister.Click += (_, _) => ShowView(AuthView.Register);
            btnGoToLogin.Click += (_, _) => ShowView(AuthView.Login);
            btnForgotPassword.Click += (_, _) => ShowView(AuthView.Forgot);
            btnBackToLogin1.Click += (_, _) => BackToLoginFromForgot();
            btnBackToLogin2.Click += (_, _) => BackToLoginFromForgot();
            btnBackToLogin3.Click += (_, _) => BackToLoginFromForgot();

            btnSubmitLogin.Click += BtnSubmitLogin_Click;
            btnSubmitRegister.Click += BtnSubmitRegister_Click;
            btnRegSendOtp.Click += BtnRegSendOtp_Click;
            btnForgotContinue.Click += BtnForgotContinue_Click;
            btnVerifyOtp.Click += BtnVerifyOtp_Click;
            btnResetPasswordOtp.Click += BtnResetPasswordOtp_Click;

            btnResendOtp.Click += (_, _) => BtnResendOtp_Click();

            inpLoginUser.ValueChanged += (_, _) => LiveValidate(inpLoginUser, ValidateLoginUsername);
            inpLoginPass.ValueChanged += (_, _) => LiveValidate(inpLoginPass, ValidateLoginPassword);

            inpRegFullName.ValueChanged += (_, _) => LiveValidate(inpRegFullName, ValidateRegFullName);
            inpRegUsername.ValueChanged += (_, _) => LiveValidate(inpRegUsername, ValidateRegUsername);
            inpRegEmail.ValueChanged += (_, _) => LiveValidate(inpRegEmail, ValidateRegEmail);
            inpRegPhone.ValueChanged += (_, _) => LiveValidate(inpRegPhone, ValidateRegPhone);
            inpRegOtp.ValueChanged += (_, _) => LiveValidate(inpRegOtp, ValidateRegOtp);
            inpRegPassword.ValueChanged += (_, _) =>
            {
                LiveValidate(inpRegPassword, ValidateRegPassword);
                if (inpRegConfirmPassword.HasError) LiveValidate(inpRegConfirmPassword, ValidateRegConfirmPassword);
            };
            inpRegConfirmPassword.ValueChanged += (_, _) => LiveValidate(inpRegConfirmPassword, ValidateRegConfirmPassword);

            inpForgotTarget.ValueChanged += (_, _) => LiveValidate(inpForgotTarget, ValidateForgotTarget);
            inpForgotOtp.ValueChanged += (_, _) => LiveValidate(inpForgotOtp, ValidateForgotOtp);
            inpForgotNewPass.ValueChanged += (_, _) =>
            {
                LiveValidate(inpForgotNewPass, b => ValidateNewPassword(inpForgotNewPass, lblOtpNewPassErr, b));
                if (inpForgotConfirmPass.HasError)
                {
                    LiveValidate(inpForgotConfirmPass, b => ValidateConfirmPassword(inpForgotNewPass, inpForgotConfirmPass, lblOtpConfirmErr, b));
                }
            };
            inpForgotConfirmPass.ValueChanged += (_, _) =>
                LiveValidate(inpForgotConfirmPass, b => ValidateConfirmPassword(inpForgotNewPass, inpForgotConfirmPass, lblOtpConfirmErr, b));
        }

        private void LiveValidate(AuthTextBox box, Func<bool, bool> validator)
        {
            if (!box.HasError) return;
            if (validator(false))
            {
                RefreshRegValidationBanner();
                LayoutCurrentView();
            }
        }

        // ==========================================
        // 7. XỬ LÝ NGHIỆP VỤ
        // ==========================================
        private void SetupOtpCooldownTimer()
        {
            _otpCooldownTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _otpCooldownTimer.Tick += (_, _) =>
            {
                RefreshOtpCooldownUi();
                LayoutCurrentView();
            };
        }

        private static int RemainingCooldownSeconds(DateTime? until)
        {
            if (!until.HasValue) return 0;
            double left = (until.Value - DateTime.UtcNow).TotalSeconds;
            return left > 0 ? (int)Math.Ceiling(left) : 0;
        }

        private void StartOtpCooldown(bool register, int seconds)
        {
            if (seconds <= 0) seconds = 60;
            DateTime until = DateTime.UtcNow.AddSeconds(seconds);
            if (register)
            {
                _regOtpSent = true;
                _regOtpCooldownUntil = until;
            }
            else
            {
                _forgotOtpCooldownUntil = until;
            }
            RefreshOtpCooldownUi();
            _otpCooldownTimer?.Start();
        }

        private void RefreshOtpCooldownUi()
        {
            if (!_isLoaded) return;

            int regRem = RemainingCooldownSeconds(_regOtpCooldownUntil);
            if (regRem == 0) _regOtpCooldownUntil = null;
            string regText = regRem > 0
                ? string.Format(T("OtpResendCountdownFormat"), regRem)
                : T(_regOtpSent ? "ResendOtp" : "SendOtp");
            btnRegSendOtp.Text = " " + regText;
            btnRegSendOtp.Enabled = !_regOtpSending && regRem == 0;

            int forgotRem = RemainingCooldownSeconds(_forgotOtpCooldownUntil);
            if (forgotRem == 0) _forgotOtpCooldownUntil = null;
            string forgotText = forgotRem > 0
                ? string.Format(T("OtpResendCountdownFormat"), forgotRem)
                : T("ResendOtp");
            btnResendOtp.Text = " " + forgotText;
            btnResendOtp.Enabled = !_forgotOtpSending && forgotRem == 0;

            if (_regOtpCooldownUntil == null && _forgotOtpCooldownUntil == null)
            {
                _otpCooldownTimer?.Stop();
            }
        }

        private int OtpActionButtonWidth(Control btn)
        {
            var font = btn.Font;
            int maxW = Math.Max(
                TextRenderer.MeasureText(" " + T("SendOtp"), font).Width,
                TextRenderer.MeasureText(" " + T("ResendOtp"), font).Width);
            maxW = Math.Max(maxW, TextRenderer.MeasureText(" " + string.Format(T("OtpResendCountdownFormat"), 60), font).Width);
            return Math.Min(Sc(220), maxW + Sc(64));
        }

        private void SetBusy(Control control, bool busy)
        {
            control.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        private async void BtnSubmitLogin_Click(object? sender, EventArgs e)
        {
            if (!btnSubmitLogin.Enabled) return;
            try
            {
                ClearLoginNotice();
                bool uValid = ValidateLoginUsername(true);
                bool pValid = ValidateLoginPassword(true);
                if (!uValid || !pValid)
                {
                    LayoutCurrentView();
                    return;
                }

                SetBusy(btnSubmitLogin, true);

                var req = new LoginRequestDto
                {
                    Username = inpLoginUser.Text.Trim(),
                    Password = inpLoginPass.Text,
                    RememberMe = chkRememberMe.Checked
                };

                var result = await _authService.LoginAsync(req);

                if (result.Success)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }

                if (result.IsLocked)
                {
                    if (result.LockoutRemainingMinutes > 0)
                    {
                        _loginNotice = LoginNoticeKind.Locked;
                        _loginNoticeArg = result.LockoutRemainingMinutes;
                        ClearFieldError(inpLoginPass, lblLoginPassErr);
                    }
                    else
                    {
                        _loginNotice = LoginNoticeKind.Raw;
                        _loginNoticeRaw = result.Message;
                    }
                }
                else if (result.RemainingAttempts > 0 && result.RemainingAttempts < 5)
                {
                    _loginNotice = LoginNoticeKind.Attempts;
                    _loginNoticeArg = result.RemainingAttempts;
                    ShowFieldError(inpLoginPass, lblLoginPassErr, T("LoginWrongCredentials"));
                }
                else
                {
                    ShowFieldError(inpLoginPass, lblLoginPassErr, result.Message);
                }

                ApplyLoginNotice();
                LayoutCurrentView();
            }
            catch (Exception ex)
            {
                _loginNotice = LoginNoticeKind.Raw;
                _loginNoticeRaw = ex.Message;
                ApplyLoginNotice();
                LayoutCurrentView();
            }
            finally
            {
                SetBusy(btnSubmitLogin, false);
            }
        }

        private async void BtnRegSendOtp_Click(object? sender, EventArgs e)
        {
            if (!btnRegSendOtp.Enabled || _regOtpSending) return;
            try
            {
                bool vName = ValidateRegFullName(true);
                bool vUser = ValidateRegUsername(true);
                bool vEmail = ValidateRegEmail(true);
                bool vPhone = ValidateRegPhone(true);
                bool vPass = ValidateRegPassword(true);
                bool vConf = ValidateRegConfirmPassword(true);
                if (!vName || !vUser || !vEmail || !vPhone || !vPass || !vConf)
                {
                    _regBannerState = RegBannerState.Validation;
                    ApplyRegBanner();
                    LayoutCurrentView();
                    return;
                }

                if (_regBannerState == RegBannerState.Info)
                {
                    _regBannerState = RegBannerState.None;
                    _regBannerRaw = string.Empty;
                    ApplyRegBanner();
                }

                _regOtpSending = true;
                btnRegSendOtp.Enabled = false;
                Cursor = Cursors.WaitCursor;

                var result = await _authService.RequestRegistrationOtpAsync(inpRegEmail.Text.Trim(), inpRegUsername.Text.Trim());
                if (result.Success)
                {
                    inpRegOtp.Clear();
                    ClearFieldError(inpRegOtp, lblRegOtpErr);
                    _regBannerState = RegBannerState.Info;
                    _regBannerRaw = result.Message;
                    ApplyRegBanner();
                    StartOtpCooldown(true, result.ResendAfterSeconds > 0 ? result.ResendAfterSeconds : 60);
                }
                else if (result.ResendAfterSeconds > 0)
                {
                    _regBannerState = RegBannerState.Server;
                    _regBannerRaw = result.Message;
                    ApplyRegBanner();
                    StartOtpCooldown(true, result.ResendAfterSeconds);
                }
                else if (result.Message.Contains("Tên đăng nhập", StringComparison.OrdinalIgnoreCase))
                {
                    ShowFieldError(inpRegUsername, lblRegUsernameErr, result.Message);
                }
                else
                {
                    ShowFieldError(inpRegEmail, lblRegEmailErr, result.Message);
                }
            }
            catch (Exception ex)
            {
                _regBannerState = RegBannerState.Server;
                _regBannerRaw = ex.Message;
                ApplyRegBanner();
            }
            finally
            {
                _regOtpSending = false;
                Cursor = Cursors.Default;
                RefreshOtpCooldownUi();
                LayoutCurrentView();
            }
        }

        private async void BtnSubmitRegister_Click(object? sender, EventArgs e)
        {
            if (!btnSubmitRegister.Enabled) return;
            try
            {
                if (_regBannerState != RegBannerState.None)
                {
                    _regBannerState = RegBannerState.None;
                    _regBannerRaw = string.Empty;
                    ApplyRegBanner();
                }

                bool vName = ValidateRegFullName(true);
                bool vUser = ValidateRegUsername(true);
                bool vEmail = ValidateRegEmail(true);
                bool vPhone = ValidateRegPhone(true);
                bool vOtp = ValidateRegOtp(true);
                bool vPass = ValidateRegPassword(true);
                bool vConf = ValidateRegConfirmPassword(true);

                if (!vName || !vUser || !vEmail || !vPhone || !vOtp || !vPass || !vConf)
                {
                    _regBannerState = RegBannerState.Validation;
                    ApplyRegBanner();
                    LayoutCurrentView();
                    return;
                }

                SetBusy(btnSubmitRegister, true);

                var req = new RegisterRequestDto
                {
                    FullName = inpRegFullName.Text.Trim(),
                    Username = inpRegUsername.Text.Trim(),
                    Email = inpRegEmail.Text.Trim(),
                    PhoneNumber = inpRegPhone.Text.Trim(),
                    Otp = inpRegOtp.Text.Trim(),
                    Password = inpRegPassword.Text,
                    ConfirmPassword = inpRegConfirmPassword.Text
                };

                var result = await _authService.RegisterAsync(req);

                if (result.Success)
                {
                    _loginNotice = LoginNoticeKind.LocalizedSuccess;
                    _loginNoticeKey = "RegisterSuccessBanner";
                    _loginNoticeRaw = string.Empty;

                    ResetRegisterForm();
                    ClearLoginNoticeFields();
                    inpLoginUser.Text = req.Username;
                    inpLoginPass.Clear();

                    ShowView(AuthView.Login);
                    return;
                }

                if (result.Message.Contains("OTP", StringComparison.OrdinalIgnoreCase))
                {
                    ShowFieldError(inpRegOtp, lblRegOtpErr, result.Message);
                }
                else if (result.Message.Contains("Tên đăng nhập", StringComparison.OrdinalIgnoreCase))
                {
                    ShowFieldError(inpRegUsername, lblRegUsernameErr, result.Message);
                }
                else if (result.Message.Contains("Email này đã được đăng ký", StringComparison.OrdinalIgnoreCase))
                {
                    ShowFieldError(inpRegEmail, lblRegEmailErr, result.Message);
                }
                else
                {
                    _regBannerState = RegBannerState.Server;
                    _regBannerRaw = result.Message;
                    ApplyRegBanner();
                }
                LayoutCurrentView();
            }
            catch (Exception ex)
            {
                _regBannerState = RegBannerState.Server;
                _regBannerRaw = ex.Message;
                ApplyRegBanner();
                LayoutCurrentView();
            }
            finally
            {
                SetBusy(btnSubmitRegister, false);
            }
        }

        private async void BtnForgotContinue_Click(object? sender, EventArgs e)
        {
            if (!btnForgotContinue.Enabled) return;
            try
            {
                if (!ValidateForgotTarget(true))
                {
                    LayoutCurrentView();
                    return;
                }

                string target = inpForgotTarget.Text.Trim();
                SetBusy(btnForgotContinue, true);

                var result = await _authService.RequestPasswordResetOtpAsync(target);
                if (result.Success)
                {
                    _forgotTarget = target;
                    inpForgotOtp.Clear();
                    ClearForgotStep2OtpErrors();
                    _showOtpBanner = true;
                    _otpBannerKind = AuthBannerKind.Success;
                    _otpBannerText = result.Message;
                    ApplyOtpBanner();
                    StartOtpCooldown(false, result.ResendAfterSeconds > 0 ? result.ResendAfterSeconds : 60);
                    ShowForgotStep(2);
                }
                else if (result.ResendAfterSeconds > 0)
                {
                    _forgotTarget = target;
                    ClearForgotStep2OtpErrors();
                    _showOtpBanner = true;
                    _otpBannerKind = AuthBannerKind.Error;
                    _otpBannerText = result.Message;
                    ApplyOtpBanner();
                    StartOtpCooldown(false, result.ResendAfterSeconds);
                    ShowForgotStep(2);
                }
                else
                {
                    ShowFieldError(inpForgotTarget, lblForgotTargetErr, result.Message);
                    LayoutCurrentView();
                }
            }
            catch (Exception ex)
            {
                ShowFieldError(inpForgotTarget, lblForgotTargetErr, ex.Message);
                LayoutCurrentView();
            }
            finally
            {
                SetBusy(btnForgotContinue, false);
            }
        }

        private async void BtnResendOtp_Click()
        {
            if (string.IsNullOrWhiteSpace(_forgotTarget) || !btnResendOtp.Enabled || _forgotOtpSending) return;
            try
            {
                _forgotOtpSending = true;
                btnResendOtp.Enabled = false;
                Cursor = Cursors.WaitCursor;

                var result = await _authService.RequestPasswordResetOtpAsync(_forgotTarget);
                if (result.Success)
                {
                    inpForgotOtp.Clear();
                    ClearFieldError(inpForgotOtp, lblOtpErr);
                    _showOtpBanner = true;
                    _otpBannerKind = AuthBannerKind.Success;
                    _otpBannerText = result.Message;
                    ApplyOtpBanner();
                    StartOtpCooldown(false, result.ResendAfterSeconds > 0 ? result.ResendAfterSeconds : 60);
                }
                else if (result.ResendAfterSeconds > 0)
                {
                    _showOtpBanner = true;
                    _otpBannerKind = AuthBannerKind.Error;
                    _otpBannerText = result.Message;
                    ApplyOtpBanner();
                    StartOtpCooldown(false, result.ResendAfterSeconds);
                }
                else
                {
                    _showOtpBanner = true;
                    _otpBannerKind = AuthBannerKind.Error;
                    _otpBannerText = result.Message;
                    ApplyOtpBanner();
                }
            }
            catch (Exception ex)
            {
                _showOtpBanner = true;
                _otpBannerKind = AuthBannerKind.Error;
                _otpBannerText = ex.Message;
                ApplyOtpBanner();
            }
            finally
            {
                _forgotOtpSending = false;
                Cursor = Cursors.Default;
                RefreshOtpCooldownUi();
                LayoutCurrentView();
            }
        }

        private async void BtnVerifyOtp_Click(object? sender, EventArgs e)
        {
            if (!btnVerifyOtp.Enabled) return;
            try
            {
                if (!ValidateForgotOtp(true))
                {
                    LayoutCurrentView();
                    return;
                }

                SetBusy(btnVerifyOtp, true);
                var result = await _authService.VerifyPasswordResetOtpAsync(_forgotTarget, inpForgotOtp.Text.Trim());

                if (result.Success)
                {
                    ClearFieldError(inpForgotOtp, lblOtpErr);
                    ClearForgotPasswordErrors();
                    _showResetBanner = false;
                    _resetBannerText = string.Empty;
                    ApplyResetBanner();
                    ShowForgotStep(3);
                    return;
                }

                ShowFieldError(inpForgotOtp, lblOtpErr, result.Message);
                LayoutCurrentView();
            }
            catch (Exception ex)
            {
                ShowFieldError(inpForgotOtp, lblOtpErr, ex.Message);
                LayoutCurrentView();
            }
            finally
            {
                SetBusy(btnVerifyOtp, false);
            }
        }

        private async void BtnResetPasswordOtp_Click(object? sender, EventArgs e)
        {
            if (!btnResetPasswordOtp.Enabled) return;
            try
            {
                bool vNew = ValidateNewPassword(inpForgotNewPass, lblOtpNewPassErr, true);
                bool vConf = ValidateConfirmPassword(inpForgotNewPass, inpForgotConfirmPass, lblOtpConfirmErr, true);
                if (!vNew || !vConf)
                {
                    LayoutCurrentView();
                    return;
                }

                _showResetBanner = false;
                _resetBannerText = string.Empty;
                ApplyResetBanner();

                SetBusy(btnResetPasswordOtp, true);
                var result = await _authService.ResetPasswordWithOtpAsync(_forgotTarget, inpForgotOtp.Text.Trim(), inpForgotNewPass.Text);

                if (result.Success)
                {
                    CompletePasswordReset();
                    return;
                }

                if (result.Message.Contains("OTP", StringComparison.OrdinalIgnoreCase))
                {
                    _showOtpBanner = false;
                    _otpBannerText = string.Empty;
                    ApplyOtpBanner();
                    ShowFieldError(inpForgotOtp, lblOtpErr, result.Message);
                    ShowForgotStep(2);
                }
                else
                {
                    _showResetBanner = true;
                    _resetBannerText = result.Message;
                    ApplyResetBanner();
                    LayoutCurrentView();
                }
            }
            catch (Exception ex)
            {
                _showResetBanner = true;
                _resetBannerText = ex.Message;
                ApplyResetBanner();
                LayoutCurrentView();
            }
            finally
            {
                SetBusy(btnResetPasswordOtp, false);
            }
        }

        private void CompletePasswordReset()
        {
            _loginNotice = LoginNoticeKind.LocalizedSuccess;
            _loginNoticeKey = "ResetSuccessBanner";
            _loginNoticeRaw = string.Empty;

            string target = _forgotTarget;
            ResetForgotForms();
            ClearLoginNoticeFields();
            inpLoginUser.Text = target;
            inpLoginPass.Clear();
            ShowView(AuthView.Login);
        }

        // ==========================================
        // 8. RESET FORM
        // ==========================================
        private void ClearLoginNoticeFields()
        {
            ClearFieldError(inpLoginUser, lblLoginUserErr);
            ClearFieldError(inpLoginPass, lblLoginPassErr);
        }

        private void ResetRegisterForm()
        {
            inpRegFullName.Clear();
            inpRegUsername.Clear();
            inpRegEmail.Clear();
            inpRegPhone.Clear();
            inpRegOtp.Clear();
            inpRegPassword.Clear();
            inpRegConfirmPassword.Clear();
            ClearRegisterErrors();
            _regBannerState = RegBannerState.None;
            _regBannerRaw = string.Empty;
            _regOtpSent = false;
            _regOtpCooldownUntil = null;
            ApplyRegBanner();
            RefreshOtpCooldownUi();
        }

        private void ResetForgotForms()
        {
            inpForgotTarget.Clear();
            inpForgotOtp.Clear();
            inpForgotNewPass.Clear();
            inpForgotConfirmPass.Clear();

            _forgotTarget = string.Empty;
            _forgotOtpCooldownUntil = null;

            _showOtpBanner = false;
            _otpBannerText = string.Empty;
            pnlOtpBanner.Visible = false;

            _showResetBanner = false;
            _resetBannerText = string.Empty;
            pnlResetBanner.Visible = false;

            ClearFieldError(inpForgotTarget, lblForgotTargetErr);
            ClearForgotStep2OtpErrors();
            RefreshOtpCooldownUi();
        }

        // ==========================================
        // 9. LAYOUT ĐỘNG (Responsive theo view + DPI)
        // ==========================================
        private bool RegHasErrors()
        {
            return ErrShown(lblRegFullNameErr) || ErrShown(lblRegUsernameErr) || ErrShown(lblRegEmailErr)
                || ErrShown(lblRegPhoneErr) || ErrShown(lblRegOtpErr) || ErrShown(lblRegPasswordErr) || ErrShown(lblRegConfirmPasswordErr);
        }

        private static bool ErrShown(Label label) => label.Visible && !string.IsNullOrWhiteSpace(label.Text);

        private int MeasureWrapped(Label label, int width, string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return Sc(16);
            var measured = TextRenderer.MeasureText(text, label.Font, new Size(Math.Max(10, width), int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix);
            return Math.Max(Sc(16), measured.Height + Sc(2));
        }

        private int LayoutFieldBlock(Label label, AuthTextBox box, Label errLabel, int x, int y, int width, Label? hintLabel = null, bool compact = false)
        {
            label.Location = new Point(x, y);
            int labelH = label.PreferredHeight > 0 ? label.PreferredHeight : Sc(16);
            y += labelH + (compact ? Sc(3) : Sc(5));

            box.Location = new Point(x, y);
            box.Size = new Size(width, Sc(42));
            y += Sc(42);

            bool hasErrText = errLabel.Visible && !string.IsNullOrWhiteSpace(errLabel.Text);
            if (hintLabel != null)
            {
                // Ô đang báo lỗi thì ẩn gợi ý để đỡ một dòng
                bool showHint = !(compact && hasErrText);
                hintLabel.Visible = showHint;
                if (showHint)
                {
                    y += Sc(3);
                    hintLabel.Location = new Point(x + Sc(2), y);
                    hintLabel.Size = new Size(width - Sc(4), Sc(16));
                    y += Sc(16);
                }
            }

            if (hasErrText)
            {
                int errH = MeasureWrapped(errLabel, width, errLabel.Text);
                int errGap = compact ? Sc(2) : Sc(3);
                errLabel.Location = new Point(x, y + errGap);
                errLabel.Size = new Size(width, errH);
                y += errGap + errH;
            }
            return y;
        }

        private void LayoutCurrentView()
        {
            if (!_isLoaded) return;

            _scale = DeviceDpi > 0 ? DeviceDpi / 96f : 1f;
            int padX = Sc(36);
            bool compactReg = _currentView == AuthView.Register && RegHasErrors();
            int top = Sc(compactReg ? 14 : 24);
            int bottom = Sc(compactReg ? 12 : 20);
            int footerH = Sc(40);
            int sideW = Sc(340);

            // Brand header nằm trong panel ảnh bên trái
            pnlBrandHeader.Location = new Point(Sc(18), Sc(22));
            pnlBrandHeader.Size = new Size(sideW - Sc(36), Sc(44));
            pnlBrandTile.Size = new Size(Sc(40), Sc(40));
            picBrandLogo.IconSize = Sc(21);
            picBrandLogo.Size = new Size(Sc(21), Sc(21));
            picBrandLogo.Location = new Point(Sc(9), Sc(9));
            lblBrandName.Location = new Point(Sc(52), 0);
            lblBrandTagline.Location = new Point(Sc(52), Sc(23));

            int contentW;
            int contentBottom;
            int contentX = sideW + padX;

            if (_currentView == AuthView.Login)
            {
                contentW = Sc(380);
                pnlViewLogin.Location = new Point(contentX, top);
                int h = LayoutLogin();
                contentBottom = top + h;
            }
            else if (_currentView == AuthView.Register)
            {
                contentW = Sc(588);
                pnlViewRegister.Location = new Point(contentX, top);
                int h = LayoutRegister();
                contentBottom = top + h;
            }
            else
            {
                contentW = Sc(380);
                pnlViewForgot.Location = new Point(contentX, top);
                int h = LayoutForgot();
                contentBottom = top + h;
            }

            int formW = sideW + contentW + 2 * padX;
            int formH = contentBottom + bottom + footerH;

            Point? keepCenter = _shown ? new Point(Left + Width / 2, Top + Height / 2) : null;

            pnlFooter.Height = footerH;
            ClientSize = new Size(formW, formH);
            pnlBrandSide.Location = new Point(0, 0);
            pnlBrandSide.Size = new Size(sideW, Math.Max(0, formH - footerH));
            LayoutFooter(formW, footerH);

            if (keepCenter.HasValue)
            {
                var wa = Screen.FromControl(this).WorkingArea;
                int nx = keepCenter.Value.X - Width / 2;
                int ny = keepCenter.Value.Y - Height / 2;
                nx = Math.Max(wa.Left, Math.Min(nx, wa.Right - Width));
                ny = Math.Max(wa.Top, Math.Min(ny, wa.Bottom - Height));
                Location = new Point(nx, Math.Max(wa.Top, ny));
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _shown = true;
            FocusDefaultForCurrentView();
        }

        private int LayoutLogin()
        {
            Panel p = pnlViewLogin;
            int W = Sc(380);
            p.Width = W;
            int y = 0;

            lblLoginTitle.Location = new Point(0, y);
            y += (lblLoginTitle.PreferredHeight > 0 ? lblLoginTitle.PreferredHeight : Sc(30)) + Sc(2);
            lblLoginSub.Location = new Point(0, y);
            lblLoginSub.MaximumSize = new Size(W, 0);
            y += (lblLoginSub.PreferredHeight > 0 ? lblLoginSub.PreferredHeight : Sc(20)) + Sc(18);

            if (pnlLoginBanner.Visible)
            {
                pnlLoginBanner.Width = W;
                pnlLoginBanner.Height = pnlLoginBanner.ComputeHeight(W);
                pnlLoginBanner.Location = new Point(0, y);
                y += pnlLoginBanner.Height + Sc(14);
            }

            y = LayoutFieldBlock(lblLoginUser, inpLoginUser, lblLoginUserErr, 0, y, W);
            y += Sc(14);
            y = LayoutFieldBlock(lblLoginPass, inpLoginPass, lblLoginPassErr, 0, y, W);
            y += Sc(10);

            int rowY = y;
            int forgotBtnH = Sc(36);
            int forgotBtnW = Math.Min(W, TextRenderer.MeasureText(btnForgotPassword.Text, btnForgotPassword.Font).Width + Sc(44));
            btnForgotPassword.Size = new Size(forgotBtnW, forgotBtnH);
            btnForgotPassword.Location = new Point(W - forgotBtnW, rowY);
            chkRememberMe.Location = new Point(0, rowY + (forgotBtnH - Sc(22)) / 2);
            chkRememberMe.Size = new Size(Sc(180), Sc(22));
            y = rowY + forgotBtnH + Sc(16);

            btnSubmitLogin.Location = new Point(0, y);
            btnSubmitLogin.Size = new Size(W, Sc(44));
            y += Sc(44) + Sc(14);

            btnGoToRegister.Location = new Point(0, y);
            btnGoToRegister.Size = new Size(W, Sc(44));
            y += Sc(44);

            p.Height = y;
            return y;
        }

        private int LayoutRegister()
        {
            Panel p = pnlViewRegister;
            int W = Sc(588);
            p.Width = W;
            int y = 0;

            // Đang hiện lỗi thì thu gọn khoảng cách để form không dài quá màn hình
            bool compact = RegHasErrors();
            int rowGap = compact ? Sc(8) : Sc(14);

            lblRegTitle.Location = new Point(0, y);
            y += (lblRegTitle.PreferredHeight > 0 ? lblRegTitle.PreferredHeight : Sc(30)) + Sc(2);
            lblRegSub.Location = new Point(0, y);
            lblRegSub.MaximumSize = new Size(W, 0);
            y += (lblRegSub.PreferredHeight > 0 ? lblRegSub.PreferredHeight : Sc(20)) + (compact ? Sc(10) : Sc(16));

            if (pnlRegBanner.Visible)
            {
                pnlRegBanner.Width = W;
                pnlRegBanner.Height = pnlRegBanner.ComputeHeight(W);
                pnlRegBanner.Location = new Point(0, y);
                y += pnlRegBanner.Height + (compact ? Sc(10) : Sc(14));
            }

            int col1 = 0;
            int col2 = Sc(303);
            int colW = Sc(285);

            // Row 1: Họ và tên | Tên đăng nhập
            int y1 = LayoutFieldBlock(lblRegFullName, inpRegFullName, lblRegFullNameErr, col1, y, colW, null, compact);
            int y2 = LayoutFieldBlock(lblRegUsername, inpRegUsername, lblRegUsernameErr, col2, y, colW, null, compact);
            y = Math.Max(y1, y2) + rowGap;

            // Row 2: Email | Số điện thoại
            y1 = LayoutFieldBlock(lblRegEmail, inpRegEmail, lblRegEmailErr, col1, y, colW, null, compact);
            y2 = LayoutFieldBlock(lblRegPhone, inpRegPhone, lblRegPhoneErr, col2, y, colW, null, compact);
            y = Math.Max(y1, y2) + rowGap;

            // Row 3: Mật khẩu | Xác nhận mật khẩu
            y1 = LayoutFieldBlock(lblRegPassword, inpRegPassword, lblRegPasswordErr, col1, y, colW, lblRegPassHint, compact);
            y2 = LayoutFieldBlock(lblRegConfirmPassword, inpRegConfirmPassword, lblRegConfirmPasswordErr, col2, y, colW, null, compact);
            y = Math.Max(y1, y2) + rowGap;

            // Row 4: Mã OTP xác thực email + nút gửi mã
            lblRegOtp.Location = new Point(col1, y);
            y += (lblRegOtp.PreferredHeight > 0 ? lblRegOtp.PreferredHeight : Sc(16)) + (compact ? Sc(3) : Sc(5));
            int sendW = OtpActionButtonWidth(btnRegSendOtp);
            int sendGap = Sc(10);
            inpRegOtp.Location = new Point(col1, y);
            inpRegOtp.Size = new Size(W - sendW - sendGap, Sc(42));
            btnRegSendOtp.Location = new Point(W - sendW, y);
            btnRegSendOtp.Size = new Size(sendW, Sc(42));
            y += Sc(42);
            if (lblRegOtpErr.Visible && !string.IsNullOrWhiteSpace(lblRegOtpErr.Text))
            {
                int errGap = compact ? Sc(2) : Sc(3);
                int errH = MeasureWrapped(lblRegOtpErr, W, lblRegOtpErr.Text);
                lblRegOtpErr.Location = new Point(col1, y + errGap);
                lblRegOtpErr.Size = new Size(W, errH);
                y += errGap + errH;
            }
            y += (compact ? Sc(10) : Sc(18));

            btnSubmitRegister.Location = new Point(0, y);
            btnSubmitRegister.Size = new Size(W, Sc(44));
            y += Sc(44) + Sc(12);

            btnGoToLogin.Location = new Point(0, y);
            btnGoToLogin.Size = new Size(W, Sc(44));
            y += Sc(44);

            p.Height = y;
            return y;
        }

        private int LayoutForgot()
        {
            int W = Sc(380);
            pnlViewForgot.Width = W;
            int h1 = LayoutForgotStep1();
            int h2 = LayoutForgotStep2Otp();
            int h3 = LayoutForgotStep3Password();

            // Chọn theo bước đã đặt thay vì .Visible: lúc panel cha còn ẩn, .Visible của panel con luôn false
            int h = _forgotStep == 1 ? h1 : _forgotStep == 2 ? h2 : h3;
            pnlViewForgot.Height = h;
            return h;
        }

        private int LayoutForgotStep1()
        {
            Panel p = pnlForgotStep1;
            int W = Sc(380);
            p.Width = W;
            int y = 0;

            stepIndicator1.Location = new Point(0, 0);
            stepIndicator1.Size = new Size(W, Sc(28));
            y += Sc(28) + Sc(18);

            lblForgotTitle.Location = new Point(0, y);
            y += (lblForgotTitle.PreferredHeight > 0 ? lblForgotTitle.PreferredHeight : Sc(30)) + Sc(2);
            lblForgotSub1.Location = new Point(0, y);
            lblForgotSub1.MaximumSize = new Size(W, 0);
            y += (lblForgotSub1.PreferredHeight > 0 ? lblForgotSub1.PreferredHeight : Sc(20)) + Sc(18);

            y = LayoutFieldBlock(lblForgotTarget, inpForgotTarget, lblForgotTargetErr, 0, y, W);
            y += Sc(18);

            btnForgotContinue.Location = new Point(0, y);
            btnForgotContinue.Size = new Size(W, Sc(44));
            y += Sc(44) + Sc(12);

            btnBackToLogin1.Location = new Point(0, y);
            btnBackToLogin1.Size = new Size(W, Sc(40));
            y += Sc(40);

            p.Height = y;
            return y;
        }

        private int LayoutForgotStep2Otp()
        {
            Panel p = pnlForgotStep2Otp;
            int W = Sc(380);
            p.Width = W;
            int y = 0;

            stepIndicator2.Location = new Point(0, 0);
            stepIndicator2.Size = new Size(W, Sc(28));
            y += Sc(28) + Sc(18);

            lblOtpVerifyTitle.Location = new Point(0, y);
            y += (lblOtpVerifyTitle.PreferredHeight > 0 ? lblOtpVerifyTitle.PreferredHeight : Sc(30)) + Sc(2);
            lblOtpVerifySub.Location = new Point(0, y);
            lblOtpVerifySub.MaximumSize = new Size(W, 0);
            y += (lblOtpVerifySub.PreferredHeight > 0 ? lblOtpVerifySub.PreferredHeight : Sc(20)) + Sc(16);

            if (pnlOtpBanner.Visible)
            {
                pnlOtpBanner.Width = W;
                pnlOtpBanner.Height = pnlOtpBanner.ComputeHeight(W);
                pnlOtpBanner.Location = new Point(0, y);
                y += pnlOtpBanner.Height + Sc(14);
            }

            lblOtpCode.Location = new Point(0, y);
            y += (lblOtpCode.PreferredHeight > 0 ? lblOtpCode.PreferredHeight : Sc(16)) + Sc(5);
            int resendW = OtpActionButtonWidth(btnResendOtp);
            int resendGap = Sc(10);
            inpForgotOtp.Location = new Point(0, y);
            inpForgotOtp.Size = new Size(W - resendW - resendGap, Sc(42));
            btnResendOtp.Location = new Point(W - resendW, y);
            btnResendOtp.Size = new Size(resendW, Sc(42));
            y += Sc(42);
            if (lblOtpErr.Visible && !string.IsNullOrWhiteSpace(lblOtpErr.Text))
            {
                int errH = MeasureWrapped(lblOtpErr, W, lblOtpErr.Text);
                lblOtpErr.Location = new Point(0, y + Sc(3));
                lblOtpErr.Size = new Size(W, errH);
                y += Sc(3) + errH;
            }
            y += Sc(18);

            btnVerifyOtp.Location = new Point(0, y);
            btnVerifyOtp.Size = new Size(W, Sc(44));
            y += Sc(44) + Sc(12);

            btnBackToLogin2.Location = new Point(0, y);
            btnBackToLogin2.Size = new Size(W, Sc(40));
            y += Sc(40);

            p.Height = y;
            return y;
        }

        private int LayoutForgotStep3Password()
        {
            Panel p = pnlForgotStep3Password;
            int W = Sc(380);
            p.Width = W;
            int y = 0;

            stepIndicator3.Location = new Point(0, 0);
            stepIndicator3.Size = new Size(W, Sc(28));
            y += Sc(28) + Sc(18);

            lblOtpTitle.Location = new Point(0, y);
            y += (lblOtpTitle.PreferredHeight > 0 ? lblOtpTitle.PreferredHeight : Sc(30)) + Sc(2);
            lblOtpSub.Location = new Point(0, y);
            lblOtpSub.MaximumSize = new Size(W, 0);
            y += (lblOtpSub.PreferredHeight > 0 ? lblOtpSub.PreferredHeight : Sc(20)) + Sc(16);

            if (_showResetBanner)
            {
                pnlResetBanner.Width = W;
                pnlResetBanner.Height = pnlResetBanner.ComputeHeight(W);
                pnlResetBanner.Location = new Point(0, y);
                y += pnlResetBanner.Height + Sc(14);
            }

            y = LayoutFieldBlock(lblOtpNewPass, inpForgotNewPass, lblOtpNewPassErr, 0, y, W, lblOtpNewPassHint);
            y += Sc(14);
            y = LayoutFieldBlock(lblOtpConfirmPass, inpForgotConfirmPass, lblOtpConfirmErr, 0, y, W);
            y += Sc(18);

            btnResetPasswordOtp.Location = new Point(0, y);
            btnResetPasswordOtp.Size = new Size(W, Sc(44));
            y += Sc(44) + Sc(12);

            btnBackToLogin3.Location = new Point(0, y);
            btnBackToLogin3.Size = new Size(W, Sc(40));
            y += Sc(40);

            p.Height = y;
            return y;
        }

        private void LayoutFooter(int formW, int footerH)
        {
            int cy = footerH / 2;

            picFooterPhone.IconSize = Sc(12);
            picFooterPhone.Size = new Size(Sc(12), Sc(12));
            picFooterPhone.Location = new Point(Sc(12), cy - Sc(6));

            lblFooterHotline.Location = new Point(Sc(29), cy - lblFooterHotline.PreferredHeight / 2);
            int hotlineRight = lblFooterHotline.Right;

            int comboW = Sc(86);
            cboLanguage.Width = comboW;
            int comboH = cboLanguage.Height > 0 ? cboLanguage.Height : Sc(21);
            picFooterGlobe.IconSize = Sc(13);
            picFooterGlobe.Size = new Size(Sc(13), Sc(13));

            int globeX = formW - Sc(12) - comboW - Sc(4) - Sc(13);
            picFooterGlobe.Location = new Point(globeX, cy - Sc(13) / 2);
            cboLanguage.Location = new Point(globeX + Sc(18), cy - comboH / 2);

            int leftBound = hotlineRight + Sc(6);
            int rightBound = globeX - Sc(4);
            int available = Math.Max(Sc(40), rightBound - leftBound);
            lblFooterCopyright.Text = _footerCopyrightLong;
            if (lblFooterCopyright.PreferredWidth > available)
            {
                lblFooterCopyright.Text = _footerCopyrightShort;
            }
            int copyW = lblFooterCopyright.PreferredWidth;
            int copyX = leftBound + Math.Max(0, (available - copyW) / 2);
            lblFooterCopyright.Location = new Point(copyX, cy - lblFooterCopyright.PreferredHeight / 2);
        }

        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            if (_isLoaded)
            {
                LayoutCurrentView();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            CultureHelper.CultureChanged -= OnCultureChanged;
            _otpCooldownTimer?.Stop();
            _otpCooldownTimer?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
