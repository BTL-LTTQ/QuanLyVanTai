using FontAwesome.Sharp;
using QuanLyVanTai.UI.Components;

namespace QuanLyVanTai.UI.Forms
{
    partial class FrmAuth
    {
        private System.ComponentModel.IContainer components = null;

        // Layout
        private AuthPhotoPanel pnlBrandSide;
        private Panel pnlContent;
        private Panel pnlFooter;
        private Panel pnlBrandHeader;
        private AuthRoundedBox pnlBrandTile;
        private IconPictureBox picBrandLogo;
        private Label lblBrandName;
        private Label lblBrandTagline;

        // Footer
        private IconPictureBox picFooterPhone;
        private Label lblFooterHotline;
        private Label lblFooterCopyright;
        private IconPictureBox picFooterGlobe;
        private ComboBox cboLanguage;

        // Login view
        private Panel pnlViewLogin;
        private Label lblLoginTitle;
        private Label lblLoginSub;
        private AuthBanner pnlLoginBanner;
        private Label lblLoginUser;
        private AuthTextBox inpLoginUser;
        private Label lblLoginUserErr;
        private Label lblLoginPass;
        private AuthTextBox inpLoginPass;
        private Label lblLoginPassErr;
        private AuthCheckBox chkRememberMe;
        private IconButton btnForgotPassword;
        private IconButton btnSubmitLogin;
        private IconButton btnGoToRegister;

        // Register view
        private Panel pnlViewRegister;
        private Label lblRegTitle;
        private Label lblRegSub;
        private AuthBanner pnlRegBanner;
        private Label lblRegFullName;
        private AuthTextBox inpRegFullName;
        private Label lblRegFullNameErr;
        private Label lblRegUsername;
        private AuthTextBox inpRegUsername;
        private Label lblRegUsernameErr;
        private Label lblRegEmail;
        private AuthTextBox inpRegEmail;
        private Label lblRegEmailErr;
        private Label lblRegPhone;
        private AuthTextBox inpRegPhone;
        private Label lblRegPhoneErr;
        private Label lblRegPassword;
        private AuthTextBox inpRegPassword;
        private Label lblRegPassHint;
        private Label lblRegPasswordErr;
        private Label lblRegConfirmPassword;
        private AuthTextBox inpRegConfirmPassword;
        private Label lblRegConfirmPasswordErr;
        private Label lblRegSecurityQuestion;
        private AuthSelectBox cboRegSecurityQuestion;
        private Label lblRegQuestionErr;
        private Label lblRegAnswer;
        private AuthTextBox inpRegAnswer;
        private Label lblRegAnswerErr;
        private IconButton btnSubmitRegister;
        private IconButton btnGoToLogin;

        // Forgot view (2 steps)
        private Panel pnlViewForgot;
        private Panel pnlForgotStep1;
        private AuthStepper stepIndicator1;
        private Label lblForgotTitle;
        private Label lblForgotSub1;
        private Label lblForgotTarget;
        private AuthTextBox inpForgotTarget;
        private Label lblForgotTargetErr;
        private Label lblForgotMethod;
        private AuthOptionRow optMethodOtp;
        private AuthOptionRow optMethodQuestion;
        private IconButton btnForgotContinue;
        private IconButton btnBackToLogin1;

        private Panel pnlForgotStep2Otp;
        private AuthStepper stepIndicator2;
        private Label lblOtpTitle;
        private Label lblOtpSub;
        private AuthBanner pnlOtpBanner;
        private Label lblOtpCode;
        private AuthTextBox inpForgotOtp;
        private IconButton btnResendOtp;
        private Label lblOtpErr;
        private Label lblOtpNewPass;
        private AuthTextBox inpForgotNewPass;
        private Label lblOtpNewPassHint;
        private Label lblOtpNewPassErr;
        private Label lblOtpConfirmPass;
        private AuthTextBox inpForgotConfirmPass;
        private Label lblOtpConfirmErr;
        private IconButton btnResetPasswordOtp;
        private IconButton btnBackToLogin2;

        private Panel pnlForgotStep2Question;
        private AuthStepper stepIndicator3;
        private Label lblQTitle;
        private Label lblQSub;
        private AuthBanner pnlQuestionBanner;
        private AuthRoundedBox pnlQuestionBox;
        private Label lblQuestionCaption;
        private Label lblQuestionText;
        private Label lblSecurityAnswerLbl;
        private AuthTextBox inpForgotSecurityAnswer;
        private Label lblSecurityAnswerErr;
        private Label lblQNewPass;
        private AuthTextBox inpForgotNewPassQ;
        private Label lblQNewPassHint;
        private Label lblQNewPassErr;
        private Label lblQConfirmPass;
        private AuthTextBox inpForgotConfirmPassQ;
        private Label lblQConfirmErr;
        private IconButton btnResetPasswordQuestion;
        private IconButton btnBackToLogin3;

        // Providers
        private ErrorProvider epErrors;
        private ToolTip toolTipHelp;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            epErrors = new ErrorProvider(components);
            toolTipHelp = new ToolTip(components);
            pnlContent = new Panel();
            pnlBrandSide = new AuthPhotoPanel();
            pnlBrandHeader = new Panel();
            pnlBrandTile = new AuthRoundedBox();
            picBrandLogo = new IconPictureBox();
            lblBrandName = new Label();
            lblBrandTagline = new Label();
            pnlViewLogin = new Panel();
            pnlViewRegister = new Panel();
            pnlViewForgot = new Panel();
            pnlFooter = new Panel();
            picFooterPhone = new IconPictureBox();
            lblFooterHotline = new Label();
            lblFooterCopyright = new Label();
            picFooterGlobe = new IconPictureBox();
            cboLanguage = new ComboBox();

            // Login
            lblLoginTitle = new Label();
            lblLoginSub = new Label();
            pnlLoginBanner = new AuthBanner();
            lblLoginUser = new Label();
            inpLoginUser = new AuthTextBox();
            lblLoginUserErr = new Label();
            lblLoginPass = new Label();
            inpLoginPass = new AuthTextBox();
            lblLoginPassErr = new Label();
            chkRememberMe = new AuthCheckBox();
            btnForgotPassword = new IconButton();
            btnSubmitLogin = new IconButton();
            btnGoToRegister = new IconButton();

            // Register
            lblRegTitle = new Label();
            lblRegSub = new Label();
            pnlRegBanner = new AuthBanner();
            lblRegFullName = new Label();
            inpRegFullName = new AuthTextBox();
            lblRegFullNameErr = new Label();
            lblRegUsername = new Label();
            inpRegUsername = new AuthTextBox();
            lblRegUsernameErr = new Label();
            lblRegEmail = new Label();
            inpRegEmail = new AuthTextBox();
            lblRegEmailErr = new Label();
            lblRegPhone = new Label();
            inpRegPhone = new AuthTextBox();
            lblRegPhoneErr = new Label();
            lblRegPassword = new Label();
            inpRegPassword = new AuthTextBox();
            lblRegPassHint = new Label();
            lblRegPasswordErr = new Label();
            lblRegConfirmPassword = new Label();
            inpRegConfirmPassword = new AuthTextBox();
            lblRegConfirmPasswordErr = new Label();
            lblRegSecurityQuestion = new Label();
            cboRegSecurityQuestion = new AuthSelectBox();
            lblRegQuestionErr = new Label();
            lblRegAnswer = new Label();
            inpRegAnswer = new AuthTextBox();
            lblRegAnswerErr = new Label();
            btnSubmitRegister = new IconButton();
            btnGoToLogin = new IconButton();

            // Forgot step 1
            pnlForgotStep1 = new Panel();
            stepIndicator1 = new AuthStepper();
            lblForgotTitle = new Label();
            lblForgotSub1 = new Label();
            lblForgotTarget = new Label();
            inpForgotTarget = new AuthTextBox();
            lblForgotTargetErr = new Label();
            lblForgotMethod = new Label();
            optMethodOtp = new AuthOptionRow();
            optMethodQuestion = new AuthOptionRow();
            btnForgotContinue = new IconButton();
            btnBackToLogin1 = new IconButton();

            // Forgot step 2 - OTP
            pnlForgotStep2Otp = new Panel();
            stepIndicator2 = new AuthStepper();
            lblOtpTitle = new Label();
            lblOtpSub = new Label();
            pnlOtpBanner = new AuthBanner();
            lblOtpCode = new Label();
            inpForgotOtp = new AuthTextBox();
            btnResendOtp = new IconButton();
            lblOtpErr = new Label();
            lblOtpNewPass = new Label();
            inpForgotNewPass = new AuthTextBox();
            lblOtpNewPassHint = new Label();
            lblOtpNewPassErr = new Label();
            lblOtpConfirmPass = new Label();
            inpForgotConfirmPass = new AuthTextBox();
            lblOtpConfirmErr = new Label();
            btnResetPasswordOtp = new IconButton();
            btnBackToLogin2 = new IconButton();

            // Forgot step 2 - Security question
            pnlForgotStep2Question = new Panel();
            stepIndicator3 = new AuthStepper();
            lblQTitle = new Label();
            lblQSub = new Label();
            pnlQuestionBanner = new AuthBanner();
            pnlQuestionBox = new AuthRoundedBox();
            lblQuestionCaption = new Label();
            lblQuestionText = new Label();
            lblSecurityAnswerLbl = new Label();
            inpForgotSecurityAnswer = new AuthTextBox();
            lblSecurityAnswerErr = new Label();
            lblQNewPass = new Label();
            inpForgotNewPassQ = new AuthTextBox();
            lblQNewPassHint = new Label();
            lblQNewPassErr = new Label();
            lblQConfirmPass = new Label();
            inpForgotConfirmPassQ = new AuthTextBox();
            lblQConfirmErr = new Label();
            btnResetPasswordQuestion = new IconButton();
            btnBackToLogin3 = new IconButton();

            ((System.ComponentModel.ISupportInitialize)epErrors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBrandLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picFooterPhone).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picFooterGlobe).BeginInit();
            pnlBrandSide.SuspendLayout();
            pnlBrandHeader.SuspendLayout();
            pnlBrandTile.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlViewLogin.SuspendLayout();
            pnlViewRegister.SuspendLayout();
            pnlViewForgot.SuspendLayout();
            pnlForgotStep1.SuspendLayout();
            pnlForgotStep2Otp.SuspendLayout();
            pnlForgotStep2Question.SuspendLayout();
            pnlQuestionBox.SuspendLayout();
            SuspendLayout();

            // ============================================================
            // Providers
            // ============================================================
            epErrors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            epErrors.ContainerControl = this;

            // ============================================================
            // Brand header (logo + tên ứng dụng) - nằm trong panel ảnh bên trái
            // ============================================================
            pnlBrandHeader.BackColor = Color.Transparent;
            pnlBrandHeader.Controls.Add(pnlBrandTile);
            pnlBrandHeader.Controls.Add(lblBrandName);
            pnlBrandHeader.Controls.Add(lblBrandTagline);
            pnlBrandHeader.Location = new Point(18, 22);
            pnlBrandHeader.Name = "pnlBrandHeader";
            pnlBrandHeader.Size = new Size(380, 42);

            pnlBrandTile.BorderWidth = 0f;
            pnlBrandTile.Controls.Add(picBrandLogo);
            pnlBrandTile.CornerRadius = 11;
            pnlBrandTile.FillColor = AuthPalette.Accent;
            pnlBrandTile.Location = new Point(0, 1);
            pnlBrandTile.Name = "pnlBrandTile";
            pnlBrandTile.Size = new Size(40, 40);

            picBrandLogo.BackColor = AuthPalette.Accent;
            picBrandLogo.IconChar = IconChar.Bus;
            picBrandLogo.IconColor = Color.White;
            picBrandLogo.IconFont = IconFont.Auto;
            picBrandLogo.IconSize = 21;
            picBrandLogo.Location = new Point(9, 9);
            picBrandLogo.Name = "picBrandLogo";
            picBrandLogo.Size = new Size(21, 21);
            picBrandLogo.TabStop = false;

            lblBrandName.AutoSize = true;
            lblBrandName.BackColor = Color.Transparent;
            lblBrandName.Font = AuthPalette.BrandName;
            lblBrandName.ForeColor = AuthPalette.Ink;
            lblBrandName.Location = new Point(52, 0);
            lblBrandName.Name = "lblBrandName";
            lblBrandName.Text = "Quản Lý Vận Tải";

            lblBrandTagline.AutoSize = true;
            lblBrandTagline.BackColor = Color.Transparent;
            lblBrandTagline.Font = AuthPalette.BrandSub;
            lblBrandTagline.ForeColor = AuthPalette.Hint;
            lblBrandTagline.Location = new Point(52, 22);
            lblBrandTagline.Name = "lblBrandTagline";
            lblBrandTagline.Text = "Bán vé & điều hành vận tải hành khách";

            // ============================================================
            // Content host
            // ============================================================
            pnlBrandSide.Controls.Add(pnlBrandHeader);
            pnlBrandSide.Location = new Point(0, 0);
            pnlBrandSide.Name = "pnlBrandSide";
            pnlBrandSide.Size = new Size(340, 600);

            pnlContent.BackColor = Color.White;
            pnlContent.Controls.Add(pnlBrandSide);
            pnlContent.Controls.Add(pnlViewLogin);
            pnlContent.Controls.Add(pnlViewRegister);
            pnlContent.Controls.Add(pnlViewForgot);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(452, 640);

            // ============================================================
            // LOGIN VIEW
            // ============================================================
            pnlViewLogin.BackColor = Color.White;
            pnlViewLogin.Controls.Add(lblLoginTitle);
            pnlViewLogin.Controls.Add(lblLoginSub);
            pnlViewLogin.Controls.Add(pnlLoginBanner);
            pnlViewLogin.Controls.Add(lblLoginUser);
            pnlViewLogin.Controls.Add(inpLoginUser);
            pnlViewLogin.Controls.Add(lblLoginUserErr);
            pnlViewLogin.Controls.Add(lblLoginPass);
            pnlViewLogin.Controls.Add(inpLoginPass);
            pnlViewLogin.Controls.Add(lblLoginPassErr);
            pnlViewLogin.Controls.Add(chkRememberMe);
            pnlViewLogin.Controls.Add(btnForgotPassword);
            pnlViewLogin.Controls.Add(btnSubmitLogin);
            pnlViewLogin.Controls.Add(btnGoToRegister);
            pnlViewLogin.Location = new Point(36, 88);
            pnlViewLogin.Name = "pnlViewLogin";
            pnlViewLogin.Size = new Size(380, 430);

            lblLoginTitle.AutoSize = true;
            lblLoginTitle.BackColor = Color.Transparent;
            lblLoginTitle.Font = AuthPalette.Title;
            lblLoginTitle.ForeColor = AuthPalette.Ink;
            lblLoginTitle.Location = new Point(0, 0);
            lblLoginTitle.Name = "lblLoginTitle";
            lblLoginTitle.Text = "Đăng nhập";

            lblLoginSub.AutoSize = true;
            lblLoginSub.BackColor = Color.Transparent;
            lblLoginSub.Font = AuthPalette.Subtitle;
            lblLoginSub.ForeColor = AuthPalette.Muted;
            lblLoginSub.Location = new Point(0, 32);
            lblLoginSub.Name = "lblLoginSub";
            lblLoginSub.Text = "Chào mừng bạn quay trở lại. Nhập thông tin xác thực để tiếp tục.";

            pnlLoginBanner.BorderWidth = 1f;
            pnlLoginBanner.CornerRadius = 8;
            pnlLoginBanner.Kind = AuthBannerKind.Warning;
            pnlLoginBanner.Location = new Point(0, 70);
            pnlLoginBanner.Name = "pnlLoginBanner";
            pnlLoginBanner.Size = new Size(380, 38);
            pnlLoginBanner.Visible = false;

            lblLoginUser.AutoSize = true;
            lblLoginUser.BackColor = Color.Transparent;
            lblLoginUser.Font = AuthPalette.FieldLabel;
            lblLoginUser.ForeColor = AuthPalette.LabelInk;
            lblLoginUser.Location = new Point(0, 72);
            lblLoginUser.Name = "lblLoginUser";
            lblLoginUser.Text = "Tên đăng nhập hoặc Email *";

            inpLoginUser.IconChar = IconChar.User;
            inpLoginUser.InputName = "txtLoginUsername";
            inpLoginUser.Location = new Point(0, 93);
            inpLoginUser.Name = "inpLoginUser";
            inpLoginUser.Placeholder = "Nhập tên đăng nhập hoặc email";
            inpLoginUser.Size = new Size(380, 42);
            inpLoginUser.TabIndex = 1;

            lblLoginUserErr.AutoSize = false;
            lblLoginUserErr.BackColor = Color.Transparent;
            lblLoginUserErr.Font = AuthPalette.Small;
            lblLoginUserErr.ForeColor = AuthPalette.Danger;
            lblLoginUserErr.Location = new Point(0, 139);
            lblLoginUserErr.Name = "lblLoginUserErr";
            lblLoginUserErr.Size = new Size(380, 16);
            lblLoginUserErr.Visible = false;

            lblLoginPass.AutoSize = true;
            lblLoginPass.BackColor = Color.Transparent;
            lblLoginPass.Font = AuthPalette.FieldLabel;
            lblLoginPass.ForeColor = AuthPalette.LabelInk;
            lblLoginPass.Location = new Point(0, 155);
            lblLoginPass.Name = "lblLoginPass";
            lblLoginPass.Text = "Mật khẩu *";

            inpLoginPass.IconChar = IconChar.Lock;
            inpLoginPass.InputName = "txtLoginPassword";
            inpLoginPass.IsPassword = true;
            inpLoginPass.Location = new Point(0, 176);
            inpLoginPass.Name = "inpLoginPass";
            inpLoginPass.Placeholder = "Nhập mật khẩu";
            inpLoginPass.Size = new Size(380, 42);
            inpLoginPass.TabIndex = 2;

            lblLoginPassErr.AutoSize = false;
            lblLoginPassErr.BackColor = Color.Transparent;
            lblLoginPassErr.Font = AuthPalette.Small;
            lblLoginPassErr.ForeColor = AuthPalette.Danger;
            lblLoginPassErr.Location = new Point(0, 222);
            lblLoginPassErr.Name = "lblLoginPassErr";
            lblLoginPassErr.Size = new Size(380, 16);
            lblLoginPassErr.Visible = false;

            chkRememberMe.BackColor = Color.White;
            chkRememberMe.Font = AuthPalette.Subtitle;
            chkRememberMe.ForeColor = AuthPalette.LabelInk;
            chkRememberMe.Location = new Point(0, 239);
            chkRememberMe.Name = "chkRememberMe";
            chkRememberMe.Size = new Size(160, 22);
            chkRememberMe.TabIndex = 3;
            chkRememberMe.Text = "Ghi nhớ đăng nhập";

            btnForgotPassword.BackColor = Color.White;
            btnForgotPassword.Cursor = Cursors.Hand;
            btnForgotPassword.FlatStyle = FlatStyle.Flat;
            btnForgotPassword.Font = AuthPalette.Link;
            btnForgotPassword.ForeColor = AuthPalette.Ink;
            btnForgotPassword.IconChar = IconChar.None;
            btnForgotPassword.IconColor = AuthPalette.Ink;
            btnForgotPassword.IconSize = 12;
            btnForgotPassword.Location = new Point(262, 237);
            btnForgotPassword.Name = "btnForgotPassword";
            btnForgotPassword.Size = new Size(118, 36);
            btnForgotPassword.TabIndex = 4;
            btnForgotPassword.Text = "Quên mật khẩu";
            btnForgotPassword.TextAlign = ContentAlignment.MiddleCenter;

            btnSubmitLogin.IconChar = IconChar.RightToBracket;
            btnSubmitLogin.IconFont = IconFont.Auto;
            btnSubmitLogin.IconSize = 16;
            btnSubmitLogin.Location = new Point(0, 281);
            btnSubmitLogin.Name = "btnSubmitLogin";
            btnSubmitLogin.Size = new Size(380, 44);
            btnSubmitLogin.TabIndex = 5;
            btnSubmitLogin.Text = "Đăng nhập";

            btnGoToRegister.BackColor = Color.White;
            btnGoToRegister.Cursor = Cursors.Hand;
            btnGoToRegister.FlatStyle = FlatStyle.Flat;
            btnGoToRegister.Font = AuthPalette.Button;
            btnGoToRegister.ForeColor = AuthPalette.Accent;
            btnGoToRegister.IconChar = IconChar.None;
            btnGoToRegister.IconColor = AuthPalette.Accent;
            btnGoToRegister.IconSize = 14;
            btnGoToRegister.Location = new Point(0, 343);
            btnGoToRegister.Name = "btnGoToRegister";
            btnGoToRegister.Size = new Size(380, 44);
            btnGoToRegister.TabIndex = 6;
            btnGoToRegister.Text = "Đăng ký tài khoản";
            btnGoToRegister.TextAlign = ContentAlignment.MiddleCenter;

            // ============================================================
            // REGISTER VIEW
            // ============================================================
            pnlViewRegister.BackColor = Color.White;
            pnlViewRegister.Controls.Add(lblRegTitle);
            pnlViewRegister.Controls.Add(lblRegSub);
            pnlViewRegister.Controls.Add(pnlRegBanner);
            pnlViewRegister.Controls.Add(lblRegFullName);
            pnlViewRegister.Controls.Add(inpRegFullName);
            pnlViewRegister.Controls.Add(lblRegFullNameErr);
            pnlViewRegister.Controls.Add(lblRegUsername);
            pnlViewRegister.Controls.Add(inpRegUsername);
            pnlViewRegister.Controls.Add(lblRegUsernameErr);
            pnlViewRegister.Controls.Add(lblRegEmail);
            pnlViewRegister.Controls.Add(inpRegEmail);
            pnlViewRegister.Controls.Add(lblRegEmailErr);
            pnlViewRegister.Controls.Add(lblRegPhone);
            pnlViewRegister.Controls.Add(inpRegPhone);
            pnlViewRegister.Controls.Add(lblRegPhoneErr);
            pnlViewRegister.Controls.Add(lblRegPassword);
            pnlViewRegister.Controls.Add(inpRegPassword);
            pnlViewRegister.Controls.Add(lblRegPassHint);
            pnlViewRegister.Controls.Add(lblRegPasswordErr);
            pnlViewRegister.Controls.Add(lblRegConfirmPassword);
            pnlViewRegister.Controls.Add(inpRegConfirmPassword);
            pnlViewRegister.Controls.Add(lblRegConfirmPasswordErr);
            pnlViewRegister.Controls.Add(lblRegSecurityQuestion);
            pnlViewRegister.Controls.Add(cboRegSecurityQuestion);
            pnlViewRegister.Controls.Add(lblRegQuestionErr);
            pnlViewRegister.Controls.Add(lblRegAnswer);
            pnlViewRegister.Controls.Add(inpRegAnswer);
            pnlViewRegister.Controls.Add(lblRegAnswerErr);
            pnlViewRegister.Controls.Add(btnSubmitRegister);
            pnlViewRegister.Controls.Add(btnGoToLogin);
            pnlViewRegister.Location = new Point(36, 88);
            pnlViewRegister.Name = "pnlViewRegister";
            pnlViewRegister.Size = new Size(588, 520);
            pnlViewRegister.Visible = false;

            lblRegTitle.AutoSize = true;
            lblRegTitle.BackColor = Color.Transparent;
            lblRegTitle.Font = AuthPalette.Title;
            lblRegTitle.ForeColor = AuthPalette.Ink;
            lblRegTitle.Location = new Point(0, 0);
            lblRegTitle.Name = "lblRegTitle";
            lblRegTitle.Text = "Tạo tài khoản khách hàng";

            lblRegSub.AutoSize = true;
            lblRegSub.BackColor = Color.Transparent;
            lblRegSub.Font = AuthPalette.Subtitle;
            lblRegSub.ForeColor = AuthPalette.Muted;
            lblRegSub.Location = new Point(0, 32);
            lblRegSub.Name = "lblRegSub";
            lblRegSub.Text = "Điền đầy đủ thông tin bên dưới để đặt vé và nhận vé điện tử.";

            pnlRegBanner.BorderWidth = 1f;
            pnlRegBanner.CornerRadius = 8;
            pnlRegBanner.Kind = AuthBannerKind.Error;
            pnlRegBanner.Location = new Point(0, 64);
            pnlRegBanner.Name = "pnlRegBanner";
            pnlRegBanner.Size = new Size(588, 38);
            pnlRegBanner.Visible = false;

            lblRegFullName.AutoSize = true;
            lblRegFullName.BackColor = Color.Transparent;
            lblRegFullName.Font = AuthPalette.FieldLabel;
            lblRegFullName.ForeColor = AuthPalette.LabelInk;
            lblRegFullName.Location = new Point(0, 70);
            lblRegFullName.Name = "lblRegFullName";
            lblRegFullName.Text = "Họ và tên *";

            inpRegFullName.IconChar = IconChar.User;
            inpRegFullName.InputName = "txtRegFullName";
            inpRegFullName.Location = new Point(0, 91);
            inpRegFullName.Name = "inpRegFullName";
            inpRegFullName.Placeholder = "Nhập họ và tên";
            inpRegFullName.Size = new Size(285, 42);
            inpRegFullName.TabIndex = 1;

            lblRegFullNameErr.AutoSize = false;
            lblRegFullNameErr.BackColor = Color.Transparent;
            lblRegFullNameErr.Font = AuthPalette.Small;
            lblRegFullNameErr.ForeColor = AuthPalette.Danger;
            lblRegFullNameErr.Location = new Point(0, 137);
            lblRegFullNameErr.Name = "lblRegFullNameErr";
            lblRegFullNameErr.Size = new Size(285, 16);
            lblRegFullNameErr.Visible = false;

            lblRegUsername.AutoSize = true;
            lblRegUsername.BackColor = Color.Transparent;
            lblRegUsername.Font = AuthPalette.FieldLabel;
            lblRegUsername.ForeColor = AuthPalette.LabelInk;
            lblRegUsername.Location = new Point(303, 70);
            lblRegUsername.Name = "lblRegUsername";
            lblRegUsername.Text = "Tên đăng nhập *";

            inpRegUsername.IconChar = IconChar.IdCard;
            inpRegUsername.InputName = "txtRegUsername";
            inpRegUsername.Location = new Point(303, 91);
            inpRegUsername.Name = "inpRegUsername";
            inpRegUsername.Placeholder = "Từ 4 đến 50 ký tự";
            inpRegUsername.Size = new Size(285, 42);
            inpRegUsername.TabIndex = 2;

            lblRegUsernameErr.AutoSize = false;
            lblRegUsernameErr.BackColor = Color.Transparent;
            lblRegUsernameErr.Font = AuthPalette.Small;
            lblRegUsernameErr.ForeColor = AuthPalette.Danger;
            lblRegUsernameErr.Location = new Point(303, 137);
            lblRegUsernameErr.Name = "lblRegUsernameErr";
            lblRegUsernameErr.Size = new Size(285, 16);
            lblRegUsernameErr.Visible = false;

            lblRegEmail.AutoSize = true;
            lblRegEmail.BackColor = Color.Transparent;
            lblRegEmail.Font = AuthPalette.FieldLabel;
            lblRegEmail.ForeColor = AuthPalette.LabelInk;
            lblRegEmail.Location = new Point(0, 160);
            lblRegEmail.Name = "lblRegEmail";
            lblRegEmail.Text = "Email *";

            inpRegEmail.IconChar = IconChar.Envelope;
            inpRegEmail.InputName = "txtRegEmail";
            inpRegEmail.Location = new Point(0, 181);
            inpRegEmail.Name = "inpRegEmail";
            inpRegEmail.Placeholder = "hoten@gmail.com";
            inpRegEmail.Size = new Size(285, 42);
            inpRegEmail.TabIndex = 3;

            lblRegEmailErr.AutoSize = false;
            lblRegEmailErr.BackColor = Color.Transparent;
            lblRegEmailErr.Font = AuthPalette.Small;
            lblRegEmailErr.ForeColor = AuthPalette.Danger;
            lblRegEmailErr.Location = new Point(0, 227);
            lblRegEmailErr.Name = "lblRegEmailErr";
            lblRegEmailErr.Size = new Size(285, 16);
            lblRegEmailErr.Visible = false;

            lblRegPhone.AutoSize = true;
            lblRegPhone.BackColor = Color.Transparent;
            lblRegPhone.Font = AuthPalette.FieldLabel;
            lblRegPhone.ForeColor = AuthPalette.LabelInk;
            lblRegPhone.Location = new Point(303, 160);
            lblRegPhone.Name = "lblRegPhone";
            lblRegPhone.Text = "Số điện thoại *";

            inpRegPhone.IconChar = IconChar.Phone;
            inpRegPhone.InputName = "txtRegPhone";
            inpRegPhone.Location = new Point(303, 181);
            inpRegPhone.Name = "inpRegPhone";
            inpRegPhone.Placeholder = "09xx xxx xxx";
            inpRegPhone.Size = new Size(285, 42);
            inpRegPhone.TabIndex = 4;

            lblRegPhoneErr.AutoSize = false;
            lblRegPhoneErr.BackColor = Color.Transparent;
            lblRegPhoneErr.Font = AuthPalette.Small;
            lblRegPhoneErr.ForeColor = AuthPalette.Danger;
            lblRegPhoneErr.Location = new Point(303, 227);
            lblRegPhoneErr.Name = "lblRegPhoneErr";
            lblRegPhoneErr.Size = new Size(285, 16);
            lblRegPhoneErr.Visible = false;

            lblRegPassword.AutoSize = true;
            lblRegPassword.BackColor = Color.Transparent;
            lblRegPassword.Font = AuthPalette.FieldLabel;
            lblRegPassword.ForeColor = AuthPalette.LabelInk;
            lblRegPassword.Location = new Point(0, 250);
            lblRegPassword.Name = "lblRegPassword";
            lblRegPassword.Text = "Mật khẩu *";

            inpRegPassword.IconChar = IconChar.Lock;
            inpRegPassword.InputName = "txtRegPassword";
            inpRegPassword.IsPassword = true;
            inpRegPassword.Location = new Point(0, 271);
            inpRegPassword.Name = "inpRegPassword";
            inpRegPassword.Placeholder = "Tối thiểu 6 ký tự";
            inpRegPassword.Size = new Size(285, 42);
            inpRegPassword.TabIndex = 5;

            lblRegPassHint.AutoSize = false;
            lblRegPassHint.BackColor = Color.Transparent;
            lblRegPassHint.Font = AuthPalette.HintFont;
            lblRegPassHint.ForeColor = AuthPalette.Hint;
            lblRegPassHint.Location = new Point(2, 316);
            lblRegPassHint.Name = "lblRegPassHint";
            lblRegPassHint.Size = new Size(283, 16);
            lblRegPassHint.Text = "Tối thiểu 6 ký tự.";

            lblRegPasswordErr.AutoSize = false;
            lblRegPasswordErr.BackColor = Color.Transparent;
            lblRegPasswordErr.Font = AuthPalette.Small;
            lblRegPasswordErr.ForeColor = AuthPalette.Danger;
            lblRegPasswordErr.Location = new Point(0, 334);
            lblRegPasswordErr.Name = "lblRegPasswordErr";
            lblRegPasswordErr.Size = new Size(285, 16);
            lblRegPasswordErr.Visible = false;

            lblRegConfirmPassword.AutoSize = true;
            lblRegConfirmPassword.BackColor = Color.Transparent;
            lblRegConfirmPassword.Font = AuthPalette.FieldLabel;
            lblRegConfirmPassword.ForeColor = AuthPalette.LabelInk;
            lblRegConfirmPassword.Location = new Point(303, 250);
            lblRegConfirmPassword.Name = "lblRegConfirmPassword";
            lblRegConfirmPassword.Text = "Xác nhận mật khẩu *";

            inpRegConfirmPassword.IconChar = IconChar.Lock;
            inpRegConfirmPassword.InputName = "txtRegConfirmPassword";
            inpRegConfirmPassword.IsPassword = true;
            inpRegConfirmPassword.Location = new Point(303, 271);
            inpRegConfirmPassword.Name = "inpRegConfirmPassword";
            inpRegConfirmPassword.Placeholder = "Nhập lại mật khẩu";
            inpRegConfirmPassword.Size = new Size(285, 42);
            inpRegConfirmPassword.TabIndex = 6;

            lblRegConfirmPasswordErr.AutoSize = false;
            lblRegConfirmPasswordErr.BackColor = Color.Transparent;
            lblRegConfirmPasswordErr.Font = AuthPalette.Small;
            lblRegConfirmPasswordErr.ForeColor = AuthPalette.Danger;
            lblRegConfirmPasswordErr.Location = new Point(303, 316);
            lblRegConfirmPasswordErr.Name = "lblRegConfirmPasswordErr";
            lblRegConfirmPasswordErr.Size = new Size(285, 16);
            lblRegConfirmPasswordErr.Visible = false;

            lblRegSecurityQuestion.AutoSize = true;
            lblRegSecurityQuestion.BackColor = Color.Transparent;
            lblRegSecurityQuestion.Font = AuthPalette.FieldLabel;
            lblRegSecurityQuestion.ForeColor = AuthPalette.LabelInk;
            lblRegSecurityQuestion.Location = new Point(0, 340);
            lblRegSecurityQuestion.Name = "lblRegSecurityQuestion";
            lblRegSecurityQuestion.Text = "Câu hỏi bảo mật *";

            cboRegSecurityQuestion.BackColor = Color.Transparent;
            cboRegSecurityQuestion.Font = AuthPalette.Input;
            cboRegSecurityQuestion.Location = new Point(0, 360);
            cboRegSecurityQuestion.Name = "cboRegSecurityQuestion";
            cboRegSecurityQuestion.Size = new Size(285, 42);
            cboRegSecurityQuestion.TabIndex = 7;

            lblRegQuestionErr.AutoSize = false;
            lblRegQuestionErr.BackColor = Color.Transparent;
            lblRegQuestionErr.Font = AuthPalette.Small;
            lblRegQuestionErr.ForeColor = AuthPalette.Danger;
            lblRegQuestionErr.Location = new Point(0, 395);
            lblRegQuestionErr.Name = "lblRegQuestionErr";
            lblRegQuestionErr.Size = new Size(285, 16);
            lblRegQuestionErr.Visible = false;

            lblRegAnswer.AutoSize = true;
            lblRegAnswer.BackColor = Color.Transparent;
            lblRegAnswer.Font = AuthPalette.FieldLabel;
            lblRegAnswer.ForeColor = AuthPalette.LabelInk;
            lblRegAnswer.Location = new Point(303, 340);
            lblRegAnswer.Name = "lblRegAnswer";
            lblRegAnswer.Text = "Trả lời bảo mật *";

            inpRegAnswer.IconChar = IconChar.ShieldHalved;
            inpRegAnswer.InputName = "txtRegSecurityAnswer";
            inpRegAnswer.Location = new Point(303, 361);
            inpRegAnswer.Name = "inpRegAnswer";
            inpRegAnswer.Placeholder = "Câu trả lời của bạn";
            inpRegAnswer.Size = new Size(285, 42);
            inpRegAnswer.TabIndex = 8;

            lblRegAnswerErr.AutoSize = false;
            lblRegAnswerErr.BackColor = Color.Transparent;
            lblRegAnswerErr.Font = AuthPalette.Small;
            lblRegAnswerErr.ForeColor = AuthPalette.Danger;
            lblRegAnswerErr.Location = new Point(303, 407);
            lblRegAnswerErr.Name = "lblRegAnswerErr";
            lblRegAnswerErr.Size = new Size(285, 16);
            lblRegAnswerErr.Visible = false;

            btnSubmitRegister.IconChar = IconChar.UserPlus;
            btnSubmitRegister.IconFont = IconFont.Auto;
            btnSubmitRegister.IconSize = 16;
            btnSubmitRegister.Location = new Point(0, 430);
            btnSubmitRegister.Name = "btnSubmitRegister";
            btnSubmitRegister.Size = new Size(588, 44);
            btnSubmitRegister.TabIndex = 9;
            btnSubmitRegister.Text = "Đăng ký tài khoản";

            btnGoToLogin.BackColor = Color.White;
            btnGoToLogin.Cursor = Cursors.Hand;
            btnGoToLogin.FlatStyle = FlatStyle.Flat;
            btnGoToLogin.Font = AuthPalette.Button;
            btnGoToLogin.ForeColor = AuthPalette.Accent;
            btnGoToLogin.IconChar = IconChar.None;
            btnGoToLogin.IconColor = AuthPalette.Accent;
            btnGoToLogin.IconSize = 14;
            btnGoToLogin.Location = new Point(0, 492);
            btnGoToLogin.Name = "btnGoToLogin";
            btnGoToLogin.Size = new Size(588, 44);
            btnGoToLogin.TabIndex = 10;
            btnGoToLogin.Text = "Đã có tài khoản? Đăng nhập ngay";
            btnGoToLogin.TextAlign = ContentAlignment.MiddleCenter;

            // ============================================================
            // FORGOT VIEW (contains 3 sub-panels)
            // ============================================================
            pnlViewForgot.BackColor = Color.White;
            pnlViewForgot.Controls.Add(pnlForgotStep1);
            pnlViewForgot.Controls.Add(pnlForgotStep2Otp);
            pnlViewForgot.Controls.Add(pnlForgotStep2Question);
            pnlViewForgot.Location = new Point(36, 24);
            pnlViewForgot.Name = "pnlViewForgot";
            pnlViewForgot.Size = new Size(380, 560);
            pnlViewForgot.Visible = false;

            // --- Step 1: account + verification method ---
            pnlForgotStep1.BackColor = Color.White;
            pnlForgotStep1.Controls.Add(stepIndicator1);
            pnlForgotStep1.Controls.Add(lblForgotTitle);
            pnlForgotStep1.Controls.Add(lblForgotSub1);
            pnlForgotStep1.Controls.Add(lblForgotTarget);
            pnlForgotStep1.Controls.Add(inpForgotTarget);
            pnlForgotStep1.Controls.Add(lblForgotTargetErr);
            pnlForgotStep1.Controls.Add(lblForgotMethod);
            pnlForgotStep1.Controls.Add(optMethodOtp);
            pnlForgotStep1.Controls.Add(optMethodQuestion);
            pnlForgotStep1.Controls.Add(btnForgotContinue);
            pnlForgotStep1.Controls.Add(btnBackToLogin1);
            pnlForgotStep1.Location = new Point(0, 0);
            pnlForgotStep1.Name = "pnlForgotStep1";
            pnlForgotStep1.Size = new Size(380, 500);

            stepIndicator1.CurrentStep = 1;
            stepIndicator1.Location = new Point(0, 0);
            stepIndicator1.Name = "stepIndicator1";
            stepIndicator1.Size = new Size(380, 28);
            stepIndicator1.Step1Text = "Xác minh tài khoản";
            stepIndicator1.Step2Text = "Đặt mật khẩu mới";

            lblForgotTitle.AutoSize = true;
            lblForgotTitle.BackColor = Color.Transparent;
            lblForgotTitle.Font = AuthPalette.Title;
            lblForgotTitle.ForeColor = AuthPalette.Ink;
            lblForgotTitle.Location = new Point(0, 46);
            lblForgotTitle.Name = "lblForgotTitle";
            lblForgotTitle.Text = "Khôi phục mật khẩu";

            lblForgotSub1.AutoSize = true;
            lblForgotSub1.BackColor = Color.Transparent;
            lblForgotSub1.Font = AuthPalette.Subtitle;
            lblForgotSub1.ForeColor = AuthPalette.Muted;
            lblForgotSub1.Location = new Point(0, 78);
            lblForgotSub1.Name = "lblForgotSub1";
            lblForgotSub1.Text = "Nhập tài khoản cần khôi phục rồi chọn cách xác minh.";

            lblForgotTarget.AutoSize = true;
            lblForgotTarget.BackColor = Color.Transparent;
            lblForgotTarget.Font = AuthPalette.FieldLabel;
            lblForgotTarget.ForeColor = AuthPalette.LabelInk;
            lblForgotTarget.Location = new Point(0, 114);
            lblForgotTarget.Name = "lblForgotTarget";
            lblForgotTarget.Text = "Tên đăng nhập hoặc Email *";

            inpForgotTarget.IconChar = IconChar.User;
            inpForgotTarget.InputName = "txtForgotUserOrEmail";
            inpForgotTarget.Location = new Point(0, 135);
            inpForgotTarget.Name = "inpForgotTarget";
            inpForgotTarget.Placeholder = "Nhập tên đăng nhập hoặc email";
            inpForgotTarget.Size = new Size(380, 42);
            inpForgotTarget.TabIndex = 1;

            lblForgotTargetErr.AutoSize = false;
            lblForgotTargetErr.BackColor = Color.Transparent;
            lblForgotTargetErr.Font = AuthPalette.Small;
            lblForgotTargetErr.ForeColor = AuthPalette.Danger;
            lblForgotTargetErr.Location = new Point(0, 181);
            lblForgotTargetErr.Name = "lblForgotTargetErr";
            lblForgotTargetErr.Size = new Size(380, 16);
            lblForgotTargetErr.Visible = false;

            lblForgotMethod.AutoSize = true;
            lblForgotMethod.BackColor = Color.Transparent;
            lblForgotMethod.Font = AuthPalette.FieldLabel;
            lblForgotMethod.ForeColor = AuthPalette.LabelInk;
            lblForgotMethod.Location = new Point(0, 198);
            lblForgotMethod.Name = "lblForgotMethod";
            lblForgotMethod.Text = "Phương thức xác minh";

            optMethodOtp.Description = "Mã 6 chữ số, hiệu lực 15 phút, tối đa 5 lần nhập.";
            optMethodOtp.Location = new Point(0, 220);
            optMethodOtp.Name = "optMethodOtp";
            optMethodOtp.Selected = true;
            optMethodOtp.Size = new Size(380, 58);
            optMethodOtp.TabIndex = 2;
            optMethodOtp.Title = "Gửi mã OTP qua Email";

            optMethodQuestion.Description = "Trả lời câu hỏi đã đặt khi đăng ký tài khoản.";
            optMethodQuestion.Location = new Point(0, 288);
            optMethodQuestion.Name = "optMethodQuestion";
            optMethodQuestion.Size = new Size(380, 58);
            optMethodQuestion.TabIndex = 3;
            optMethodQuestion.Title = "Dùng câu hỏi bảo mật";

            btnForgotContinue.IconChar = IconChar.ArrowRight;
            btnForgotContinue.IconFont = IconFont.Auto;
            btnForgotContinue.IconSize = 16;
            btnForgotContinue.Location = new Point(0, 364);
            btnForgotContinue.Name = "btnForgotContinue";
            btnForgotContinue.Size = new Size(380, 44);
            btnForgotContinue.TabIndex = 4;
            btnForgotContinue.Text = "Tiếp tục";

            btnBackToLogin1.BackColor = Color.White;
            btnBackToLogin1.Cursor = Cursors.Hand;
            btnBackToLogin1.FlatStyle = FlatStyle.Flat;
            btnBackToLogin1.Font = AuthPalette.Link;
            btnBackToLogin1.ForeColor = AuthPalette.Ink;
            btnBackToLogin1.IconChar = IconChar.ArrowLeft;
            btnBackToLogin1.IconColor = AuthPalette.Ink;
            btnBackToLogin1.IconSize = 12;
            btnBackToLogin1.Location = new Point(0, 426);
            btnBackToLogin1.Name = "btnBackToLogin1";
            btnBackToLogin1.Size = new Size(380, 40);
            btnBackToLogin1.TabIndex = 5;
            btnBackToLogin1.Text = "Quay lại Đăng nhập";
            btnBackToLogin1.TextAlign = ContentAlignment.MiddleCenter;

            // --- Step 2 (OTP): OTP + new password ---
            pnlForgotStep2Otp.BackColor = Color.White;
            pnlForgotStep2Otp.Controls.Add(stepIndicator2);
            pnlForgotStep2Otp.Controls.Add(lblOtpTitle);
            pnlForgotStep2Otp.Controls.Add(lblOtpSub);
            pnlForgotStep2Otp.Controls.Add(pnlOtpBanner);
            pnlForgotStep2Otp.Controls.Add(lblOtpCode);
            pnlForgotStep2Otp.Controls.Add(inpForgotOtp);
            pnlForgotStep2Otp.Controls.Add(btnResendOtp);
            pnlForgotStep2Otp.Controls.Add(lblOtpErr);
            pnlForgotStep2Otp.Controls.Add(lblOtpNewPass);
            pnlForgotStep2Otp.Controls.Add(inpForgotNewPass);
            pnlForgotStep2Otp.Controls.Add(lblOtpNewPassHint);
            pnlForgotStep2Otp.Controls.Add(lblOtpNewPassErr);
            pnlForgotStep2Otp.Controls.Add(lblOtpConfirmPass);
            pnlForgotStep2Otp.Controls.Add(inpForgotConfirmPass);
            pnlForgotStep2Otp.Controls.Add(lblOtpConfirmErr);
            pnlForgotStep2Otp.Controls.Add(btnResetPasswordOtp);
            pnlForgotStep2Otp.Controls.Add(btnBackToLogin2);
            pnlForgotStep2Otp.Location = new Point(0, 0);
            pnlForgotStep2Otp.Name = "pnlForgotStep2Otp";
            pnlForgotStep2Otp.Size = new Size(380, 560);
            pnlForgotStep2Otp.Visible = false;

            stepIndicator2.CurrentStep = 2;
            stepIndicator2.Location = new Point(0, 0);
            stepIndicator2.Name = "stepIndicator2";
            stepIndicator2.Size = new Size(380, 28);
            stepIndicator2.Step1Text = "Xác minh tài khoản";
            stepIndicator2.Step2Text = "Đặt mật khẩu mới";

            lblOtpTitle.AutoSize = true;
            lblOtpTitle.BackColor = Color.Transparent;
            lblOtpTitle.Font = AuthPalette.Title;
            lblOtpTitle.ForeColor = AuthPalette.Ink;
            lblOtpTitle.Location = new Point(0, 46);
            lblOtpTitle.Name = "lblOtpTitle";
            lblOtpTitle.Text = "Đặt mật khẩu mới";

            lblOtpSub.AutoSize = true;
            lblOtpSub.BackColor = Color.Transparent;
            lblOtpSub.Font = AuthPalette.Subtitle;
            lblOtpSub.ForeColor = AuthPalette.Muted;
            lblOtpSub.Location = new Point(0, 78);
            lblOtpSub.Name = "lblOtpSub";
            lblOtpSub.Text = "Nhập mã OTP vừa nhận và mật khẩu mới của bạn.";

            pnlOtpBanner.BorderWidth = 1f;
            pnlOtpBanner.CornerRadius = 8;
            pnlOtpBanner.Kind = AuthBannerKind.Success;
            pnlOtpBanner.Location = new Point(0, 100);
            pnlOtpBanner.Name = "pnlOtpBanner";
            pnlOtpBanner.Size = new Size(380, 44);
            pnlOtpBanner.Visible = false;

            lblOtpCode.AutoSize = true;
            lblOtpCode.BackColor = Color.Transparent;
            lblOtpCode.Font = AuthPalette.FieldLabel;
            lblOtpCode.ForeColor = AuthPalette.LabelInk;
            lblOtpCode.Location = new Point(0, 112);
            lblOtpCode.Name = "lblOtpCode";
            lblOtpCode.Text = "Mã OTP 6 chữ số *";

            inpForgotOtp.InputName = "txtForgotOtp";
            inpForgotOtp.Location = new Point(0, 133);
            inpForgotOtp.Name = "inpForgotOtp";
            inpForgotOtp.Placeholder = "Nhập 6 chữ số";
            inpForgotOtp.ShowErrorBadge = false;
            inpForgotOtp.Size = new Size(380, 42);
            inpForgotOtp.TabIndex = 3;

            btnResendOtp.BackColor = Color.White;
            btnResendOtp.Cursor = Cursors.Hand;
            btnResendOtp.FlatStyle = FlatStyle.Flat;
            btnResendOtp.Font = AuthPalette.Link;
            btnResendOtp.ForeColor = AuthPalette.Accent;
            btnResendOtp.IconChar = IconChar.ArrowsRotate;
            btnResendOtp.IconColor = AuthPalette.Accent;
            btnResendOtp.IconSize = 12;
            btnResendOtp.Location = new Point(254, 183);
            btnResendOtp.Name = "btnResendOtp";
            btnResendOtp.Size = new Size(126, 36);
            btnResendOtp.TabIndex = 4;
            btnResendOtp.Text = "Gửi lại mã";
            btnResendOtp.TextAlign = ContentAlignment.MiddleCenter;

            lblOtpErr.AutoSize = false;
            lblOtpErr.BackColor = Color.Transparent;
            lblOtpErr.Font = AuthPalette.Small;
            lblOtpErr.ForeColor = AuthPalette.Danger;
            lblOtpErr.Location = new Point(0, 179);
            lblOtpErr.Name = "lblOtpErr";
            lblOtpErr.Size = new Size(380, 16);
            lblOtpErr.Visible = false;

            lblOtpNewPass.AutoSize = true;
            lblOtpNewPass.BackColor = Color.Transparent;
            lblOtpNewPass.Font = AuthPalette.FieldLabel;
            lblOtpNewPass.ForeColor = AuthPalette.LabelInk;
            lblOtpNewPass.Location = new Point(0, 195);
            lblOtpNewPass.Name = "lblOtpNewPass";
            lblOtpNewPass.Text = "Mật khẩu mới *";

            inpForgotNewPass.IconChar = IconChar.Lock;
            inpForgotNewPass.InputName = "txtForgotNewPass";
            inpForgotNewPass.IsPassword = true;
            inpForgotNewPass.Location = new Point(0, 216);
            inpForgotNewPass.Name = "inpForgotNewPass";
            inpForgotNewPass.Placeholder = "Tối thiểu 6 ký tự";
            inpForgotNewPass.Size = new Size(380, 42);
            inpForgotNewPass.TabIndex = 1;

            lblOtpNewPassHint.AutoSize = false;
            lblOtpNewPassHint.BackColor = Color.Transparent;
            lblOtpNewPassHint.Font = AuthPalette.HintFont;
            lblOtpNewPassHint.ForeColor = AuthPalette.Hint;
            lblOtpNewPassHint.Location = new Point(2, 261);
            lblOtpNewPassHint.Name = "lblOtpNewPassHint";
            lblOtpNewPassHint.Size = new Size(378, 16);
            lblOtpNewPassHint.Text = "Tối thiểu 6 ký tự.";

            lblOtpNewPassErr.AutoSize = false;
            lblOtpNewPassErr.BackColor = Color.Transparent;
            lblOtpNewPassErr.Font = AuthPalette.Small;
            lblOtpNewPassErr.ForeColor = AuthPalette.Danger;
            lblOtpNewPassErr.Location = new Point(0, 279);
            lblOtpNewPassErr.Name = "lblOtpNewPassErr";
            lblOtpNewPassErr.Size = new Size(380, 16);
            lblOtpNewPassErr.Visible = false;

            lblOtpConfirmPass.AutoSize = true;
            lblOtpConfirmPass.BackColor = Color.Transparent;
            lblOtpConfirmPass.Font = AuthPalette.FieldLabel;
            lblOtpConfirmPass.ForeColor = AuthPalette.LabelInk;
            lblOtpConfirmPass.Location = new Point(0, 295);
            lblOtpConfirmPass.Name = "lblOtpConfirmPass";
            lblOtpConfirmPass.Text = "Xác nhận mật khẩu mới *";

            inpForgotConfirmPass.IconChar = IconChar.Lock;
            inpForgotConfirmPass.InputName = "txtForgotConfirmPass";
            inpForgotConfirmPass.IsPassword = true;
            inpForgotConfirmPass.Location = new Point(0, 316);
            inpForgotConfirmPass.Name = "inpForgotConfirmPass";
            inpForgotConfirmPass.Placeholder = "Nhập lại mật khẩu mới";
            inpForgotConfirmPass.Size = new Size(380, 42);
            inpForgotConfirmPass.TabIndex = 2;

            lblOtpConfirmErr.AutoSize = false;
            lblOtpConfirmErr.BackColor = Color.Transparent;
            lblOtpConfirmErr.Font = AuthPalette.Small;
            lblOtpConfirmErr.ForeColor = AuthPalette.Danger;
            lblOtpConfirmErr.Location = new Point(0, 362);
            lblOtpConfirmErr.Name = "lblOtpConfirmErr";
            lblOtpConfirmErr.Size = new Size(380, 16);
            lblOtpConfirmErr.Visible = false;

            btnResetPasswordOtp.IconChar = IconChar.Key;
            btnResetPasswordOtp.IconFont = IconFont.Auto;
            btnResetPasswordOtp.IconSize = 16;
            btnResetPasswordOtp.Location = new Point(0, 388);
            btnResetPasswordOtp.Name = "btnResetPasswordOtp";
            btnResetPasswordOtp.Size = new Size(380, 44);
            btnResetPasswordOtp.TabIndex = 5;
            btnResetPasswordOtp.Text = "Đặt lại mật khẩu";

            btnBackToLogin2.BackColor = Color.White;
            btnBackToLogin2.Cursor = Cursors.Hand;
            btnBackToLogin2.FlatStyle = FlatStyle.Flat;
            btnBackToLogin2.Font = AuthPalette.Link;
            btnBackToLogin2.ForeColor = AuthPalette.Ink;
            btnBackToLogin2.IconChar = IconChar.ArrowLeft;
            btnBackToLogin2.IconColor = AuthPalette.Ink;
            btnBackToLogin2.IconSize = 12;
            btnBackToLogin2.Location = new Point(0, 450);
            btnBackToLogin2.Name = "btnBackToLogin2";
            btnBackToLogin2.Size = new Size(380, 40);
            btnBackToLogin2.TabIndex = 6;
            btnBackToLogin2.Text = "Quay lại Đăng nhập";
            btnBackToLogin2.TextAlign = ContentAlignment.MiddleCenter;

            // --- Step 2 (Security question): question box + answer + new password ---
            pnlForgotStep2Question.BackColor = Color.White;
            pnlForgotStep2Question.Controls.Add(stepIndicator3);
            pnlForgotStep2Question.Controls.Add(lblQTitle);
            pnlForgotStep2Question.Controls.Add(lblQSub);
            pnlForgotStep2Question.Controls.Add(pnlQuestionBanner);
            pnlForgotStep2Question.Controls.Add(pnlQuestionBox);
            pnlForgotStep2Question.Controls.Add(lblSecurityAnswerLbl);
            pnlForgotStep2Question.Controls.Add(inpForgotSecurityAnswer);
            pnlForgotStep2Question.Controls.Add(lblSecurityAnswerErr);
            pnlForgotStep2Question.Controls.Add(lblQNewPass);
            pnlForgotStep2Question.Controls.Add(inpForgotNewPassQ);
            pnlForgotStep2Question.Controls.Add(lblQNewPassHint);
            pnlForgotStep2Question.Controls.Add(lblQNewPassErr);
            pnlForgotStep2Question.Controls.Add(lblQConfirmPass);
            pnlForgotStep2Question.Controls.Add(inpForgotConfirmPassQ);
            pnlForgotStep2Question.Controls.Add(lblQConfirmErr);
            pnlForgotStep2Question.Controls.Add(btnResetPasswordQuestion);
            pnlForgotStep2Question.Controls.Add(btnBackToLogin3);
            pnlForgotStep2Question.Location = new Point(0, 0);
            pnlForgotStep2Question.Name = "pnlForgotStep2Question";
            pnlForgotStep2Question.Size = new Size(380, 560);
            pnlForgotStep2Question.Visible = false;

            stepIndicator3.CurrentStep = 2;
            stepIndicator3.Location = new Point(0, 0);
            stepIndicator3.Name = "stepIndicator3";
            stepIndicator3.Size = new Size(380, 28);
            stepIndicator3.Step1Text = "Xác minh tài khoản";
            stepIndicator3.Step2Text = "Đặt mật khẩu mới";

            lblQTitle.AutoSize = true;
            lblQTitle.BackColor = Color.Transparent;
            lblQTitle.Font = AuthPalette.Title;
            lblQTitle.ForeColor = AuthPalette.Ink;
            lblQTitle.Location = new Point(0, 46);
            lblQTitle.Name = "lblQTitle";
            lblQTitle.Text = "Đặt mật khẩu mới";

            lblQSub.AutoSize = true;
            lblQSub.BackColor = Color.Transparent;
            lblQSub.Font = AuthPalette.Subtitle;
            lblQSub.ForeColor = AuthPalette.Muted;
            lblQSub.Location = new Point(0, 78);
            lblQSub.Name = "lblQSub";
            lblQSub.Text = "Trả lời câu hỏi bảo mật của tài khoản rồi đặt mật khẩu mới.";

            pnlQuestionBanner.BorderWidth = 1f;
            pnlQuestionBanner.CornerRadius = 8;
            pnlQuestionBanner.Kind = AuthBannerKind.Error;
            pnlQuestionBanner.Location = new Point(0, 100);
            pnlQuestionBanner.Name = "pnlQuestionBanner";
            pnlQuestionBanner.Size = new Size(380, 38);
            pnlQuestionBanner.Visible = false;

            pnlQuestionBox.BorderColor = AuthPalette.SoftLine;
            pnlQuestionBox.BorderWidth = 1f;
            pnlQuestionBox.Controls.Add(lblQuestionCaption);
            pnlQuestionBox.Controls.Add(lblQuestionText);
            pnlQuestionBox.CornerRadius = 8;
            pnlQuestionBox.FillColor = AuthPalette.QBoxBg;
            pnlQuestionBox.Location = new Point(0, 106);
            pnlQuestionBox.Name = "pnlQuestionBox";
            pnlQuestionBox.Size = new Size(380, 58);

            lblQuestionCaption.AutoSize = false;
            lblQuestionCaption.BackColor = Color.Transparent;
            lblQuestionCaption.Font = AuthPalette.Small;
            lblQuestionCaption.ForeColor = AuthPalette.Muted;
            lblQuestionCaption.Location = new Point(13, 9);
            lblQuestionCaption.Name = "lblQuestionCaption";
            lblQuestionCaption.Size = new Size(354, 16);
            lblQuestionCaption.Text = "Câu hỏi bảo mật của tài khoản";

            lblQuestionText.AutoSize = false;
            lblQuestionText.BackColor = Color.Transparent;
            lblQuestionText.Font = AuthPalette.Link;
            lblQuestionText.ForeColor = AuthPalette.Ink;
            lblQuestionText.Location = new Point(13, 28);
            lblQuestionText.Name = "lblQuestionText";
            lblQuestionText.Size = new Size(354, 20);

            lblSecurityAnswerLbl.AutoSize = true;
            lblSecurityAnswerLbl.BackColor = Color.Transparent;
            lblSecurityAnswerLbl.Font = AuthPalette.FieldLabel;
            lblSecurityAnswerLbl.ForeColor = AuthPalette.LabelInk;
            lblSecurityAnswerLbl.Location = new Point(0, 180);
            lblSecurityAnswerLbl.Name = "lblSecurityAnswerLbl";
            lblSecurityAnswerLbl.Text = "Trả lời bảo mật *";

            inpForgotSecurityAnswer.IconChar = IconChar.ShieldHalved;
            inpForgotSecurityAnswer.InputName = "txtForgotSecurityAnswer";
            inpForgotSecurityAnswer.Location = new Point(0, 201);
            inpForgotSecurityAnswer.Name = "inpForgotSecurityAnswer";
            inpForgotSecurityAnswer.Placeholder = "Nhập câu trả lời";
            inpForgotSecurityAnswer.Size = new Size(380, 42);
            inpForgotSecurityAnswer.TabIndex = 1;

            lblSecurityAnswerErr.AutoSize = false;
            lblSecurityAnswerErr.BackColor = Color.Transparent;
            lblSecurityAnswerErr.Font = AuthPalette.Small;
            lblSecurityAnswerErr.ForeColor = AuthPalette.Danger;
            lblSecurityAnswerErr.Location = new Point(0, 247);
            lblSecurityAnswerErr.Name = "lblSecurityAnswerErr";
            lblSecurityAnswerErr.Size = new Size(380, 16);
            lblSecurityAnswerErr.Visible = false;

            lblQNewPass.AutoSize = true;
            lblQNewPass.BackColor = Color.Transparent;
            lblQNewPass.Font = AuthPalette.FieldLabel;
            lblQNewPass.ForeColor = AuthPalette.LabelInk;
            lblQNewPass.Location = new Point(0, 263);
            lblQNewPass.Name = "lblQNewPass";
            lblQNewPass.Text = "Mật khẩu mới *";

            inpForgotNewPassQ.IconChar = IconChar.Lock;
            inpForgotNewPassQ.InputName = "txtForgotNewPassQ";
            inpForgotNewPassQ.IsPassword = true;
            inpForgotNewPassQ.Location = new Point(0, 284);
            inpForgotNewPassQ.Name = "inpForgotNewPassQ";
            inpForgotNewPassQ.Placeholder = "Tối thiểu 6 ký tự";
            inpForgotNewPassQ.Size = new Size(380, 42);
            inpForgotNewPassQ.TabIndex = 2;

            lblQNewPassHint.AutoSize = false;
            lblQNewPassHint.BackColor = Color.Transparent;
            lblQNewPassHint.Font = AuthPalette.HintFont;
            lblQNewPassHint.ForeColor = AuthPalette.Hint;
            lblQNewPassHint.Location = new Point(2, 329);
            lblQNewPassHint.Name = "lblQNewPassHint";
            lblQNewPassHint.Size = new Size(378, 16);
            lblQNewPassHint.Text = "Tối thiểu 6 ký tự.";

            lblQNewPassErr.AutoSize = false;
            lblQNewPassErr.BackColor = Color.Transparent;
            lblQNewPassErr.Font = AuthPalette.Small;
            lblQNewPassErr.ForeColor = AuthPalette.Danger;
            lblQNewPassErr.Location = new Point(0, 347);
            lblQNewPassErr.Name = "lblQNewPassErr";
            lblQNewPassErr.Size = new Size(380, 16);
            lblQNewPassErr.Visible = false;

            lblQConfirmPass.AutoSize = true;
            lblQConfirmPass.BackColor = Color.Transparent;
            lblQConfirmPass.Font = AuthPalette.FieldLabel;
            lblQConfirmPass.ForeColor = AuthPalette.LabelInk;
            lblQConfirmPass.Location = new Point(0, 363);
            lblQConfirmPass.Name = "lblQConfirmPass";
            lblQConfirmPass.Text = "Xác nhận mật khẩu mới *";

            inpForgotConfirmPassQ.IconChar = IconChar.Lock;
            inpForgotConfirmPassQ.InputName = "txtForgotConfirmPassQ";
            inpForgotConfirmPassQ.IsPassword = true;
            inpForgotConfirmPassQ.Location = new Point(0, 384);
            inpForgotConfirmPassQ.Name = "inpForgotConfirmPassQ";
            inpForgotConfirmPassQ.Placeholder = "Nhập lại mật khẩu mới";
            inpForgotConfirmPassQ.Size = new Size(380, 42);
            inpForgotConfirmPassQ.TabIndex = 3;

            lblQConfirmErr.AutoSize = false;
            lblQConfirmErr.BackColor = Color.Transparent;
            lblQConfirmErr.Font = AuthPalette.Small;
            lblQConfirmErr.ForeColor = AuthPalette.Danger;
            lblQConfirmErr.Location = new Point(0, 430);
            lblQConfirmErr.Name = "lblQConfirmErr";
            lblQConfirmErr.Size = new Size(380, 16);
            lblQConfirmErr.Visible = false;

            btnResetPasswordQuestion.IconChar = IconChar.Key;
            btnResetPasswordQuestion.IconFont = IconFont.Auto;
            btnResetPasswordQuestion.IconSize = 16;
            btnResetPasswordQuestion.Location = new Point(0, 456);
            btnResetPasswordQuestion.Name = "btnResetPasswordQuestion";
            btnResetPasswordQuestion.Size = new Size(380, 44);
            btnResetPasswordQuestion.TabIndex = 4;
            btnResetPasswordQuestion.Text = "Đặt lại mật khẩu";

            btnBackToLogin3.BackColor = Color.White;
            btnBackToLogin3.Cursor = Cursors.Hand;
            btnBackToLogin3.FlatStyle = FlatStyle.Flat;
            btnBackToLogin3.Font = AuthPalette.Link;
            btnBackToLogin3.ForeColor = AuthPalette.Ink;
            btnBackToLogin3.IconChar = IconChar.ArrowLeft;
            btnBackToLogin3.IconColor = AuthPalette.Ink;
            btnBackToLogin3.IconSize = 12;
            btnBackToLogin3.Location = new Point(0, 518);
            btnBackToLogin3.Name = "btnBackToLogin3";
            btnBackToLogin3.Size = new Size(380, 40);
            btnBackToLogin3.TabIndex = 5;
            btnBackToLogin3.Text = "Quay lại Đăng nhập";
            btnBackToLogin3.TextAlign = ContentAlignment.MiddleCenter;

            // ============================================================
            // FOOTER
            // ============================================================
            pnlFooter.BackColor = AuthPalette.FooterBg;
            pnlFooter.Controls.Add(picFooterPhone);
            pnlFooter.Controls.Add(lblFooterHotline);
            pnlFooter.Controls.Add(lblFooterCopyright);
            pnlFooter.Controls.Add(picFooterGlobe);
            pnlFooter.Controls.Add(cboLanguage);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 600);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(452, 40);

            picFooterPhone.BackColor = AuthPalette.FooterBg;
            picFooterPhone.IconChar = IconChar.Headset;
            picFooterPhone.IconColor = AuthPalette.Faint;
            picFooterPhone.IconFont = IconFont.Auto;
            picFooterPhone.IconSize = 12;
            picFooterPhone.Location = new Point(16, 14);
            picFooterPhone.Name = "picFooterPhone";
            picFooterPhone.Size = new Size(12, 12);
            picFooterPhone.TabStop = false;

            lblFooterHotline.AutoSize = true;
            lblFooterHotline.BackColor = Color.Transparent;
            lblFooterHotline.Font = AuthPalette.Footer;
            lblFooterHotline.ForeColor = AuthPalette.Muted;
            lblFooterHotline.Location = new Point(33, 12);
            lblFooterHotline.Name = "lblFooterHotline";
            lblFooterHotline.Text = "Hotline 1900 1234";

            lblFooterCopyright.AutoSize = true;
            lblFooterCopyright.BackColor = Color.Transparent;
            lblFooterCopyright.Font = AuthPalette.Footer;
            lblFooterCopyright.ForeColor = AuthPalette.Hint;
            lblFooterCopyright.Location = new Point(120, 12);
            lblFooterCopyright.Name = "lblFooterCopyright";
            lblFooterCopyright.Text = "© 2026 Quản Lý Vận Tải · Bến xe Miền Đông · v1.2.0";

            picFooterGlobe.BackColor = AuthPalette.FooterBg;
            picFooterGlobe.IconChar = IconChar.Globe;
            picFooterGlobe.IconColor = AuthPalette.Faint;
            picFooterGlobe.IconFont = IconFont.Auto;
            picFooterGlobe.IconSize = 13;
            picFooterGlobe.Location = new Point(340, 13);
            picFooterGlobe.Name = "picFooterGlobe";
            picFooterGlobe.Size = new Size(13, 13);
            picFooterGlobe.TabStop = false;

            cboLanguage.BackColor = AuthPalette.FooterBg;
            cboLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLanguage.FlatStyle = FlatStyle.Flat;
            cboLanguage.Font = AuthPalette.FooterSmall;
            cboLanguage.ForeColor = AuthPalette.LabelInk;
            cboLanguage.FormattingEnabled = true;
            cboLanguage.Location = new Point(360, 10);
            cboLanguage.Name = "cboLanguage";
            cboLanguage.Size = new Size(82, 21);
            cboLanguage.TabIndex = 0;

            // ============================================================
            // Form
            // ============================================================
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            ClientSize = new Size(452, 640);
            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = true;
            Name = "FrmAuth";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Quản Lý Vận Tải - Xác Thực Người Dùng";

            ((System.ComponentModel.ISupportInitialize)epErrors).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBrandLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picFooterPhone).EndInit();
            ((System.ComponentModel.ISupportInitialize)picFooterGlobe).EndInit();
            pnlQuestionBox.ResumeLayout(false);
            pnlBrandTile.ResumeLayout(false);
            pnlBrandHeader.ResumeLayout(false);
            pnlBrandHeader.PerformLayout();
            pnlForgotStep1.ResumeLayout(false);
            pnlForgotStep1.PerformLayout();
            pnlForgotStep2Otp.ResumeLayout(false);
            pnlForgotStep2Otp.PerformLayout();
            pnlForgotStep2Question.ResumeLayout(false);
            pnlForgotStep2Question.PerformLayout();
            pnlViewLogin.ResumeLayout(false);
            pnlViewLogin.PerformLayout();
            pnlViewRegister.ResumeLayout(false);
            pnlViewRegister.PerformLayout();
            pnlViewForgot.ResumeLayout(false);
            pnlBrandSide.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ResumeLayout(false);
        }
    }
}
