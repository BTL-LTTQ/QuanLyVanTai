namespace QuanLyVanTai.UI.Forms
{
    partial class FrmAuth
    {
        private System.ComponentModel.IContainer components = null;

        // Container panels
        private Panel pnlBrand;
        private Panel pnlRight;
        private Panel pnlTopNav;
        private Panel pnlContentContainer;

        // Brand controls
        private FontAwesome.Sharp.IconPictureBox picLogo;
        private Label lblBrandTitle;
        private Label lblBrandSubtitle;
        private Panel pnlBrandDivider;
        private Label lblFeature1;
        private Label lblFeature2;
        private Label lblFeature3;
        private Panel pnlLocaleCard;
        private Label lblLocaleDemoTitle;
        private Label lblLocaleCurrent;
        private Label lblLocaleDate;
        private Label lblLocalePrice;
        private Label lblLanguageTitle;
        private ComboBox cboLanguage;

        // Nav tabs
        private Button btnNavLogin;
        private Button btnNavRegister;
        private Button btnNavForgot;

        // Login View controls
        private Panel pnlViewLogin;
        private Label lblLoginHeading;
        private Label lblLoginSubheading;
        private Label lblLoginUserTitle;
        private TextBox txtLoginUsername;
        private Label lblLoginPassTitle;
        private TextBox txtLoginPassword;
        private Button btnToggleLoginPass;
        private CheckBox chkRememberMe;
        private LinkLabel lnkForgotPassword;
        private FontAwesome.Sharp.IconButton btnSubmitLogin;
        private Label lblLoginLockoutStatus;
        private Label lblNoAccountPrompt;
        private LinkLabel lnkGoToRegister;

        // Register View controls
        private Panel pnlViewRegister;
        private Label lblRegHeading;
        private Label lblRegSubheading;
        private Label lblRegFullName;
        private TextBox txtRegFullName;
        private Label lblRegUsername;
        private TextBox txtRegUsername;
        private Label lblRegEmail;
        private TextBox txtRegEmail;
        private Label lblRegPhone;
        private TextBox txtRegPhone;
        private Label lblRegPassword;
        private TextBox txtRegPassword;
        private Button btnToggleRegPass;
        private Label lblRegConfirmPassword;
        private TextBox txtRegConfirmPassword;
        private Label lblRegSecurityQuestion;
        private ComboBox cboRegSecurityQuestion;
        private Label lblRegSecurityAnswer;
        private TextBox txtRegSecurityAnswer;
        private FontAwesome.Sharp.IconButton btnSubmitRegister;
        private Label lblHaveAccountPrompt;
        private LinkLabel lnkGoToLogin;

        // Forgot Password View controls
        private Panel pnlViewForgot;
        private Label lblForgotHeading;
        private Label lblForgotSubheading;
        private Label lblForgotUserOrEmail;
        private TextBox txtForgotUserOrEmail;
        private Label lblRecoveryMethodTitle;
        private RadioButton radMethodEmail;
        private RadioButton radMethodQuestion;
        private Panel pnlMethodEmail;
        private FontAwesome.Sharp.IconButton btnSendOtp;
        private Label lblOtpPrompt;
        private TextBox txtForgotOtp;
        private Panel pnlMethodQuestion;
        private FontAwesome.Sharp.IconButton btnCheckQuestion;
        private Label lblDisplayQuestion;
        private TextBox txtForgotSecurityAnswer;
        private Panel pnlNewPasswordSection;
        private Label lblForgotNewPass;
        private TextBox txtForgotNewPass;
        private Label lblForgotConfirmPass;
        private TextBox txtForgotConfirmPass;
        private FontAwesome.Sharp.IconButton btnSubmitResetPassword;
        private LinkLabel lnkBackToLogin;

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
            pnlBrand = new Panel();
            picLogo = new FontAwesome.Sharp.IconPictureBox();
            lblBrandTitle = new Label();
            lblBrandSubtitle = new Label();
            pnlBrandDivider = new Panel();
            lblFeature1 = new Label();
            lblFeature2 = new Label();
            lblFeature3 = new Label();
            pnlLocaleCard = new Panel();
            lblLocaleDemoTitle = new Label();
            lblLocaleCurrent = new Label();
            lblLocaleDate = new Label();
            lblLocalePrice = new Label();
            lblLanguageTitle = new Label();
            cboLanguage = new ComboBox();
            pnlRight = new Panel();
            pnlContentContainer = new Panel();
            pnlViewForgot = new Panel();
            lblForgotHeading = new Label();
            lblForgotSubheading = new Label();
            lblForgotUserOrEmail = new Label();
            txtForgotUserOrEmail = new TextBox();
            lblRecoveryMethodTitle = new Label();
            radMethodEmail = new RadioButton();
            radMethodQuestion = new RadioButton();
            pnlMethodEmail = new Panel();
            btnSendOtp = new FontAwesome.Sharp.IconButton();
            lblOtpPrompt = new Label();
            txtForgotOtp = new TextBox();
            pnlMethodQuestion = new Panel();
            btnCheckQuestion = new FontAwesome.Sharp.IconButton();
            lblDisplayQuestion = new Label();
            txtForgotSecurityAnswer = new TextBox();
            pnlNewPasswordSection = new Panel();
            lblForgotNewPass = new Label();
            txtForgotNewPass = new TextBox();
            lblForgotConfirmPass = new Label();
            txtForgotConfirmPass = new TextBox();
            btnSubmitResetPassword = new FontAwesome.Sharp.IconButton();
            lnkBackToLogin = new LinkLabel();
            pnlViewRegister = new Panel();
            lblRegHeading = new Label();
            lblRegSubheading = new Label();
            lblRegFullName = new Label();
            txtRegFullName = new TextBox();
            lblRegUsername = new Label();
            txtRegUsername = new TextBox();
            lblRegEmail = new Label();
            txtRegEmail = new TextBox();
            lblRegPhone = new Label();
            txtRegPhone = new TextBox();
            lblRegPassword = new Label();
            txtRegPassword = new TextBox();
            btnToggleRegPass = new Button();
            lblRegConfirmPassword = new Label();
            txtRegConfirmPassword = new TextBox();
            lblRegSecurityQuestion = new Label();
            cboRegSecurityQuestion = new ComboBox();
            lblRegSecurityAnswer = new Label();
            txtRegSecurityAnswer = new TextBox();
            btnSubmitRegister = new FontAwesome.Sharp.IconButton();
            lblHaveAccountPrompt = new Label();
            lnkGoToLogin = new LinkLabel();
            pnlViewLogin = new Panel();
            lblLoginHeading = new Label();
            lblLoginSubheading = new Label();
            lblLoginUserTitle = new Label();
            txtLoginUsername = new TextBox();
            lblLoginPassTitle = new Label();
            txtLoginPassword = new TextBox();
            btnToggleLoginPass = new Button();
            chkRememberMe = new CheckBox();
            lnkForgotPassword = new LinkLabel();
            btnSubmitLogin = new FontAwesome.Sharp.IconButton();
            lblLoginLockoutStatus = new Label();
            lblNoAccountPrompt = new Label();
            lnkGoToRegister = new LinkLabel();
            pnlTopNav = new Panel();
            btnNavLogin = new Button();
            btnNavRegister = new Button();
            btnNavForgot = new Button();
            ((System.ComponentModel.ISupportInitialize)epErrors).BeginInit();
            pnlBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlLocaleCard.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlContentContainer.SuspendLayout();
            pnlViewForgot.SuspendLayout();
            pnlMethodEmail.SuspendLayout();
            pnlMethodQuestion.SuspendLayout();
            pnlNewPasswordSection.SuspendLayout();
            pnlViewRegister.SuspendLayout();
            pnlViewLogin.SuspendLayout();
            pnlTopNav.SuspendLayout();
            SuspendLayout();
            // 
            // epErrors
            // 
            epErrors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            epErrors.ContainerControl = this;
            // 
            // pnlBrand
            // 
            pnlBrand.Controls.Add(picLogo);
            pnlBrand.Controls.Add(lblBrandTitle);
            pnlBrand.Controls.Add(lblBrandSubtitle);
            pnlBrand.Controls.Add(pnlBrandDivider);
            pnlBrand.Controls.Add(lblFeature1);
            pnlBrand.Controls.Add(lblFeature2);
            pnlBrand.Controls.Add(lblFeature3);
            pnlBrand.Controls.Add(pnlLocaleCard);
            pnlBrand.Controls.Add(lblLanguageTitle);
            pnlBrand.Controls.Add(cboLanguage);
            pnlBrand.Dock = DockStyle.Left;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Padding = new Padding(24);
            pnlBrand.Size = new Size(330, 700);
            pnlBrand.TabIndex = 1;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.IconChar = FontAwesome.Sharp.IconChar.Bus;
            picLogo.IconColor = Color.White;
            picLogo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            picLogo.IconSize = 64;
            picLogo.Location = new Point(24, 28);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(64, 64);
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblBrandTitle
            // 
            lblBrandTitle.ForeColor = Color.White;
            lblBrandTitle.Location = new Point(24, 100);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(282, 50);
            lblBrandTitle.TabIndex = 1;
            lblBrandTitle.Text = "HỆ THỐNG QUẢN LÝ VẬN TẢI";
            // 
            // lblBrandSubtitle
            // 
            lblBrandSubtitle.ForeColor = Color.FromArgb(224, 231, 255);
            lblBrandSubtitle.Location = new Point(24, 155);
            lblBrandSubtitle.Name = "lblBrandSubtitle";
            lblBrandSubtitle.Size = new Size(282, 45);
            lblBrandSubtitle.TabIndex = 2;
            lblBrandSubtitle.Text = "Giải pháp vận tải hành khách liên tỉnh tiện lợi, an toàn và hiện đại.";
            // 
            // pnlBrandDivider
            // 
            pnlBrandDivider.BackColor = Color.FromArgb(80, 255, 255, 255);
            pnlBrandDivider.Location = new Point(24, 208);
            pnlBrandDivider.Name = "pnlBrandDivider";
            pnlBrandDivider.Size = new Size(282, 1);
            pnlBrandDivider.TabIndex = 3;
            // 
            // lblFeature1
            // 
            lblFeature1.ForeColor = Color.White;
            lblFeature1.Location = new Point(24, 225);
            lblFeature1.Name = "lblFeature1";
            lblFeature1.Size = new Size(282, 28);
            lblFeature1.TabIndex = 4;
            lblFeature1.Text = "✔ Bảo mật chuẩn Hash + Salt (PBKDF2)";
            // 
            // lblFeature2
            // 
            lblFeature2.ForeColor = Color.White;
            lblFeature2.Location = new Point(24, 258);
            lblFeature2.Name = "lblFeature2";
            lblFeature2.Size = new Size(282, 28);
            lblFeature2.TabIndex = 5;
            lblFeature2.Text = "✔ Tự động khóa chống Brute-force";
            // 
            // lblFeature3
            // 
            lblFeature3.ForeColor = Color.White;
            lblFeature3.Location = new Point(24, 291);
            lblFeature3.Name = "lblFeature3";
            lblFeature3.Size = new Size(282, 28);
            lblFeature3.TabIndex = 6;
            lblFeature3.Text = "✔ Khôi phục qua Email OTP / Bí mật";
            // 
            // pnlLocaleCard
            // 
            pnlLocaleCard.BackColor = Color.FromArgb(30, 255, 255, 255);
            pnlLocaleCard.Controls.Add(lblLocaleDemoTitle);
            pnlLocaleCard.Controls.Add(lblLocaleCurrent);
            pnlLocaleCard.Controls.Add(lblLocaleDate);
            pnlLocaleCard.Controls.Add(lblLocalePrice);
            pnlLocaleCard.Location = new Point(20, 335);
            pnlLocaleCard.Name = "pnlLocaleCard";
            pnlLocaleCard.Padding = new Padding(12);
            pnlLocaleCard.Size = new Size(290, 160);
            pnlLocaleCard.TabIndex = 7;
            // 
            // lblLocaleDemoTitle
            // 
            lblLocaleDemoTitle.ForeColor = Color.White;
            lblLocaleDemoTitle.Location = new Point(12, 10);
            lblLocaleDemoTitle.Name = "lblLocaleDemoTitle";
            lblLocaleDemoTitle.Size = new Size(266, 24);
            lblLocaleDemoTitle.TabIndex = 0;
            lblLocaleDemoTitle.Text = "🌐 Định dạng vùng (Locale Info):";
            // 
            // lblLocaleCurrent
            // 
            lblLocaleCurrent.ForeColor = Color.FromArgb(240, 244, 255);
            lblLocaleCurrent.Location = new Point(12, 38);
            lblLocaleCurrent.Name = "lblLocaleCurrent";
            lblLocaleCurrent.Size = new Size(266, 22);
            lblLocaleCurrent.TabIndex = 1;
            lblLocaleCurrent.Text = "Vùng hiện tại: vi-VN (Tiếng Việt)";
            // 
            // lblLocaleDate
            // 
            lblLocaleDate.ForeColor = Color.FromArgb(240, 244, 255);
            lblLocaleDate.Location = new Point(12, 65);
            lblLocaleDate.Name = "lblLocaleDate";
            lblLocaleDate.Size = new Size(266, 40);
            lblLocaleDate.TabIndex = 2;
            lblLocaleDate.Text = "Thời gian: ...";
            // 
            // lblLocalePrice
            // 
            lblLocalePrice.ForeColor = Color.FromArgb(254, 240, 138);
            lblLocalePrice.Location = new Point(12, 110);
            lblLocalePrice.Name = "lblLocalePrice";
            lblLocalePrice.Size = new Size(266, 40);
            lblLocalePrice.TabIndex = 3;
            lblLocalePrice.Text = "Giá vé mẫu: 250.000 ₫";
            // 
            // lblLanguageTitle
            // 
            lblLanguageTitle.ForeColor = Color.White;
            lblLanguageTitle.Location = new Point(24, 515);
            lblLanguageTitle.Name = "lblLanguageTitle";
            lblLanguageTitle.Size = new Size(282, 24);
            lblLanguageTitle.TabIndex = 8;
            lblLanguageTitle.Text = "Lựa chọn ngôn ngữ / Language:";
            // 
            // cboLanguage
            // 
            cboLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLanguage.Location = new Point(24, 545);
            cboLanguage.Name = "cboLanguage";
            cboLanguage.Size = new Size(282, 28);
            cboLanguage.TabIndex = 9;
            // 
            // pnlRight
            // 
            pnlRight.Controls.Add(pnlContentContainer);
            pnlRight.Controls.Add(pnlTopNav);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(330, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(24, 16, 24, 16);
            pnlRight.Size = new Size(670, 700);
            pnlRight.TabIndex = 0;
            // 
            // pnlContentContainer
            // 
            pnlContentContainer.AutoScroll = true;
            pnlContentContainer.Controls.Add(pnlViewForgot);
            pnlContentContainer.Controls.Add(pnlViewRegister);
            pnlContentContainer.Controls.Add(pnlViewLogin);
            pnlContentContainer.Dock = DockStyle.Fill;
            pnlContentContainer.Location = new Point(24, 66);
            pnlContentContainer.Name = "pnlContentContainer";
            pnlContentContainer.Size = new Size(622, 618);
            pnlContentContainer.TabIndex = 0;
            // 
            // pnlViewForgot
            // 
            pnlViewForgot.AutoScroll = true;
            pnlViewForgot.Controls.Add(lblForgotHeading);
            pnlViewForgot.Controls.Add(lblForgotSubheading);
            pnlViewForgot.Controls.Add(lblForgotUserOrEmail);
            pnlViewForgot.Controls.Add(txtForgotUserOrEmail);
            pnlViewForgot.Controls.Add(lblRecoveryMethodTitle);
            pnlViewForgot.Controls.Add(radMethodEmail);
            pnlViewForgot.Controls.Add(radMethodQuestion);
            pnlViewForgot.Controls.Add(pnlMethodEmail);
            pnlViewForgot.Controls.Add(pnlMethodQuestion);
            pnlViewForgot.Controls.Add(pnlNewPasswordSection);
            pnlViewForgot.Controls.Add(lnkBackToLogin);
            pnlViewForgot.Dock = DockStyle.Fill;
            pnlViewForgot.Location = new Point(0, 0);
            pnlViewForgot.Name = "pnlViewForgot";
            pnlViewForgot.Padding = new Padding(20);
            pnlViewForgot.Size = new Size(622, 618);
            pnlViewForgot.TabIndex = 0;
            // 
            // lblForgotHeading
            // 
            lblForgotHeading.Location = new Point(20, 15);
            lblForgotHeading.Name = "lblForgotHeading";
            lblForgotHeading.Size = new Size(560, 32);
            lblForgotHeading.TabIndex = 0;
            lblForgotHeading.Text = "KHÔI PHỤC MẬT KHẨU";
            // 
            // lblForgotSubheading
            // 
            lblForgotSubheading.Location = new Point(20, 50);
            lblForgotSubheading.Name = "lblForgotSubheading";
            lblForgotSubheading.Size = new Size(560, 22);
            lblForgotSubheading.TabIndex = 1;
            lblForgotSubheading.Text = "Chọn phương thức khôi phục thuận tiện nhất cho bạn.";
            // 
            // lblForgotUserOrEmail
            // 
            lblForgotUserOrEmail.Location = new Point(20, 85);
            lblForgotUserOrEmail.Name = "lblForgotUserOrEmail";
            lblForgotUserOrEmail.Size = new Size(540, 22);
            lblForgotUserOrEmail.TabIndex = 2;
            lblForgotUserOrEmail.Text = "Tên đăng nhập hoặc Email đăng ký *:";
            // 
            // txtForgotUserOrEmail
            // 
            txtForgotUserOrEmail.Location = new Point(20, 110);
            txtForgotUserOrEmail.Name = "txtForgotUserOrEmail";
            txtForgotUserOrEmail.Size = new Size(540, 27);
            txtForgotUserOrEmail.TabIndex = 3;
            // 
            // lblRecoveryMethodTitle
            // 
            lblRecoveryMethodTitle.Location = new Point(20, 155);
            lblRecoveryMethodTitle.Name = "lblRecoveryMethodTitle";
            lblRecoveryMethodTitle.Size = new Size(540, 22);
            lblRecoveryMethodTitle.TabIndex = 4;
            lblRecoveryMethodTitle.Text = "Phương thức khôi phục:";
            // 
            // radMethodEmail
            // 
            radMethodEmail.Checked = true;
            radMethodEmail.Cursor = Cursors.Hand;
            radMethodEmail.Location = new Point(20, 180);
            radMethodEmail.Name = "radMethodEmail";
            radMethodEmail.Size = new Size(250, 28);
            radMethodEmail.TabIndex = 5;
            radMethodEmail.TabStop = true;
            radMethodEmail.Text = "Qua Email (Mã OTP)";
            // 
            // radMethodQuestion
            // 
            radMethodQuestion.Cursor = Cursors.Hand;
            radMethodQuestion.Location = new Point(290, 180);
            radMethodQuestion.Name = "radMethodQuestion";
            radMethodQuestion.Size = new Size(270, 28);
            radMethodQuestion.TabIndex = 6;
            radMethodQuestion.Text = "Qua Câu hỏi bảo mật";
            // 
            // pnlMethodEmail
            // 
            pnlMethodEmail.Controls.Add(btnSendOtp);
            pnlMethodEmail.Controls.Add(lblOtpPrompt);
            pnlMethodEmail.Controls.Add(txtForgotOtp);
            pnlMethodEmail.Location = new Point(20, 215);
            pnlMethodEmail.Name = "pnlMethodEmail";
            pnlMethodEmail.Size = new Size(540, 70);
            pnlMethodEmail.TabIndex = 7;
            // 
            // btnSendOtp
            // 
            btnSendOtp.BackColor = Color.White;
            btnSendOtp.Cursor = Cursors.Hand;
            btnSendOtp.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnSendOtp.FlatStyle = FlatStyle.Flat;
            btnSendOtp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSendOtp.ForeColor = Color.FromArgb(37, 99, 235);
            btnSendOtp.IconChar = FontAwesome.Sharp.IconChar.PaperPlane;
            btnSendOtp.IconColor = Color.FromArgb(37, 99, 235);
            btnSendOtp.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSendOtp.IconSize = 18;
            btnSendOtp.Location = new Point(0, 15);
            btnSendOtp.Name = "btnSendOtp";
            btnSendOtp.Size = new Size(180, 38);
            btnSendOtp.TabIndex = 0;
            btnSendOtp.Text = " Gửi mã OTP";
            btnSendOtp.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSendOtp.UseVisualStyleBackColor = false;
            // 
            // lblOtpPrompt
            // 
            lblOtpPrompt.Location = new Point(200, 0);
            lblOtpPrompt.Name = "lblOtpPrompt";
            lblOtpPrompt.Size = new Size(340, 20);
            lblOtpPrompt.TabIndex = 1;
            lblOtpPrompt.Text = "Nhập mã OTP 6 số đã nhận *:";
            // 
            // txtForgotOtp
            // 
            txtForgotOtp.Location = new Point(200, 22);
            txtForgotOtp.Name = "txtForgotOtp";
            txtForgotOtp.Size = new Size(340, 27);
            txtForgotOtp.TabIndex = 2;
            // 
            // pnlMethodQuestion
            // 
            pnlMethodQuestion.Controls.Add(btnCheckQuestion);
            pnlMethodQuestion.Controls.Add(lblDisplayQuestion);
            pnlMethodQuestion.Controls.Add(txtForgotSecurityAnswer);
            pnlMethodQuestion.Location = new Point(20, 215);
            pnlMethodQuestion.Name = "pnlMethodQuestion";
            pnlMethodQuestion.Size = new Size(540, 85);
            pnlMethodQuestion.TabIndex = 8;
            pnlMethodQuestion.Visible = false;
            // 
            // btnCheckQuestion
            // 
            btnCheckQuestion.BackColor = Color.White;
            btnCheckQuestion.Cursor = Cursors.Hand;
            btnCheckQuestion.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnCheckQuestion.FlatStyle = FlatStyle.Flat;
            btnCheckQuestion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCheckQuestion.ForeColor = Color.FromArgb(37, 99, 235);
            btnCheckQuestion.IconChar = FontAwesome.Sharp.IconChar.Question;
            btnCheckQuestion.IconColor = Color.FromArgb(37, 99, 235);
            btnCheckQuestion.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCheckQuestion.IconSize = 18;
            btnCheckQuestion.Location = new Point(0, 10);
            btnCheckQuestion.Name = "btnCheckQuestion";
            btnCheckQuestion.Size = new Size(180, 38);
            btnCheckQuestion.TabIndex = 0;
            btnCheckQuestion.Text = " Lấy câu hỏi";
            btnCheckQuestion.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCheckQuestion.UseVisualStyleBackColor = false;
            // 
            // lblDisplayQuestion
            // 
            lblDisplayQuestion.Location = new Point(190, 10);
            lblDisplayQuestion.Name = "lblDisplayQuestion";
            lblDisplayQuestion.Size = new Size(350, 36);
            lblDisplayQuestion.TabIndex = 1;
            lblDisplayQuestion.Text = "Nhấn 'Lấy câu hỏi' để hiển thị câu hỏi bảo mật của tài khoản.";
            // 
            // txtForgotSecurityAnswer
            // 
            txtForgotSecurityAnswer.Location = new Point(0, 52);
            txtForgotSecurityAnswer.Name = "txtForgotSecurityAnswer";
            txtForgotSecurityAnswer.Size = new Size(540, 27);
            txtForgotSecurityAnswer.TabIndex = 2;
            // 
            // pnlNewPasswordSection
            // 
            pnlNewPasswordSection.Controls.Add(lblForgotNewPass);
            pnlNewPasswordSection.Controls.Add(txtForgotNewPass);
            pnlNewPasswordSection.Controls.Add(lblForgotConfirmPass);
            pnlNewPasswordSection.Controls.Add(txtForgotConfirmPass);
            pnlNewPasswordSection.Controls.Add(btnSubmitResetPassword);
            pnlNewPasswordSection.Location = new Point(20, 295);
            pnlNewPasswordSection.Name = "pnlNewPasswordSection";
            pnlNewPasswordSection.Size = new Size(540, 120);
            pnlNewPasswordSection.TabIndex = 9;
            // 
            // lblForgotNewPass
            // 
            lblForgotNewPass.Location = new Point(0, 5);
            lblForgotNewPass.Name = "lblForgotNewPass";
            lblForgotNewPass.Size = new Size(260, 20);
            lblForgotNewPass.TabIndex = 0;
            lblForgotNewPass.Text = "Mật khẩu mới *:";
            // 
            // txtForgotNewPass
            // 
            txtForgotNewPass.Location = new Point(0, 28);
            txtForgotNewPass.Name = "txtForgotNewPass";
            txtForgotNewPass.Size = new Size(260, 27);
            txtForgotNewPass.TabIndex = 1;
            txtForgotNewPass.UseSystemPasswordChar = true;
            // 
            // lblForgotConfirmPass
            // 
            lblForgotConfirmPass.Location = new Point(280, 5);
            lblForgotConfirmPass.Name = "lblForgotConfirmPass";
            lblForgotConfirmPass.Size = new Size(260, 20);
            lblForgotConfirmPass.TabIndex = 2;
            lblForgotConfirmPass.Text = "Xác nhận mật khẩu mới *:";
            // 
            // txtForgotConfirmPass
            // 
            txtForgotConfirmPass.Location = new Point(280, 28);
            txtForgotConfirmPass.Name = "txtForgotConfirmPass";
            txtForgotConfirmPass.Size = new Size(260, 27);
            txtForgotConfirmPass.TabIndex = 3;
            txtForgotConfirmPass.UseSystemPasswordChar = true;
            // 
            // btnSubmitResetPassword
            // 
            btnSubmitResetPassword.BackColor = Color.FromArgb(37, 99, 235);
            btnSubmitResetPassword.Cursor = Cursors.Hand;
            btnSubmitResetPassword.FlatAppearance.BorderSize = 0;
            btnSubmitResetPassword.FlatStyle = FlatStyle.Flat;
            btnSubmitResetPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSubmitResetPassword.ForeColor = Color.White;
            btnSubmitResetPassword.IconChar = FontAwesome.Sharp.IconChar.Key;
            btnSubmitResetPassword.IconColor = Color.White;
            btnSubmitResetPassword.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSubmitResetPassword.IconSize = 18;
            btnSubmitResetPassword.Location = new Point(0, 72);
            btnSubmitResetPassword.Name = "btnSubmitResetPassword";
            btnSubmitResetPassword.Size = new Size(540, 44);
            btnSubmitResetPassword.TabIndex = 4;
            btnSubmitResetPassword.Text = " ĐẶT LẠI MẬT KHẨU";
            btnSubmitResetPassword.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSubmitResetPassword.UseVisualStyleBackColor = false;
            // 
            // lnkBackToLogin
            // 
            lnkBackToLogin.Cursor = Cursors.Hand;
            lnkBackToLogin.Location = new Point(20, 425);
            lnkBackToLogin.Name = "lnkBackToLogin";
            lnkBackToLogin.Size = new Size(540, 26);
            lnkBackToLogin.TabIndex = 10;
            lnkBackToLogin.TabStop = true;
            lnkBackToLogin.Text = "← Quay lại Đăng nhập";
            lnkBackToLogin.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlViewRegister
            // 
            pnlViewRegister.AutoScroll = true;
            pnlViewRegister.Controls.Add(lblRegHeading);
            pnlViewRegister.Controls.Add(lblRegSubheading);
            pnlViewRegister.Controls.Add(lblRegFullName);
            pnlViewRegister.Controls.Add(txtRegFullName);
            pnlViewRegister.Controls.Add(lblRegUsername);
            pnlViewRegister.Controls.Add(txtRegUsername);
            pnlViewRegister.Controls.Add(lblRegEmail);
            pnlViewRegister.Controls.Add(txtRegEmail);
            pnlViewRegister.Controls.Add(lblRegPhone);
            pnlViewRegister.Controls.Add(txtRegPhone);
            pnlViewRegister.Controls.Add(lblRegPassword);
            pnlViewRegister.Controls.Add(txtRegPassword);
            pnlViewRegister.Controls.Add(btnToggleRegPass);
            pnlViewRegister.Controls.Add(lblRegConfirmPassword);
            pnlViewRegister.Controls.Add(txtRegConfirmPassword);
            pnlViewRegister.Controls.Add(lblRegSecurityQuestion);
            pnlViewRegister.Controls.Add(cboRegSecurityQuestion);
            pnlViewRegister.Controls.Add(lblRegSecurityAnswer);
            pnlViewRegister.Controls.Add(txtRegSecurityAnswer);
            pnlViewRegister.Controls.Add(btnSubmitRegister);
            pnlViewRegister.Controls.Add(lblHaveAccountPrompt);
            pnlViewRegister.Controls.Add(lnkGoToLogin);
            pnlViewRegister.Dock = DockStyle.Fill;
            pnlViewRegister.Location = new Point(0, 0);
            pnlViewRegister.Name = "pnlViewRegister";
            pnlViewRegister.Padding = new Padding(20);
            pnlViewRegister.Size = new Size(622, 618);
            pnlViewRegister.TabIndex = 1;
            // 
            // lblRegHeading
            // 
            lblRegHeading.Location = new Point(20, 10);
            lblRegHeading.Name = "lblRegHeading";
            lblRegHeading.Size = new Size(560, 32);
            lblRegHeading.TabIndex = 0;
            lblRegHeading.Text = "TẠO TÀI KHOẢN MỚI";
            // 
            // lblRegSubheading
            // 
            lblRegSubheading.Location = new Point(20, 44);
            lblRegSubheading.Name = "lblRegSubheading";
            lblRegSubheading.Size = new Size(560, 22);
            lblRegSubheading.TabIndex = 1;
            lblRegSubheading.Text = "Điền đầy đủ các thông tin bên dưới để đăng ký tài khoản nhân viên.";
            // 
            // lblRegFullName
            // 
            lblRegFullName.Location = new Point(20, 75);
            lblRegFullName.Name = "lblRegFullName";
            lblRegFullName.Size = new Size(260, 20);
            lblRegFullName.TabIndex = 2;
            lblRegFullName.Text = "Họ và tên đầy đủ *:";
            // 
            // txtRegFullName
            // 
            txtRegFullName.Location = new Point(20, 98);
            txtRegFullName.Name = "txtRegFullName";
            txtRegFullName.Size = new Size(260, 27);
            txtRegFullName.TabIndex = 3;
            // 
            // lblRegUsername
            // 
            lblRegUsername.Location = new Point(300, 75);
            lblRegUsername.Name = "lblRegUsername";
            lblRegUsername.Size = new Size(260, 20);
            lblRegUsername.TabIndex = 4;
            lblRegUsername.Text = "Tên đăng nhập *:";
            // 
            // txtRegUsername
            // 
            txtRegUsername.Location = new Point(300, 98);
            txtRegUsername.Name = "txtRegUsername";
            txtRegUsername.Size = new Size(260, 27);
            txtRegUsername.TabIndex = 5;
            // 
            // lblRegEmail
            // 
            lblRegEmail.Location = new Point(20, 140);
            lblRegEmail.Name = "lblRegEmail";
            lblRegEmail.Size = new Size(260, 20);
            lblRegEmail.TabIndex = 6;
            lblRegEmail.Text = "Địa chỉ Email *:";
            // 
            // txtRegEmail
            // 
            txtRegEmail.Location = new Point(20, 163);
            txtRegEmail.Name = "txtRegEmail";
            txtRegEmail.Size = new Size(260, 27);
            txtRegEmail.TabIndex = 7;
            // 
            // lblRegPhone
            // 
            lblRegPhone.Location = new Point(300, 140);
            lblRegPhone.Name = "lblRegPhone";
            lblRegPhone.Size = new Size(260, 20);
            lblRegPhone.TabIndex = 8;
            lblRegPhone.Text = "Số điện thoại *:";
            // 
            // txtRegPhone
            // 
            txtRegPhone.Location = new Point(300, 163);
            txtRegPhone.Name = "txtRegPhone";
            txtRegPhone.Size = new Size(260, 27);
            txtRegPhone.TabIndex = 9;
            // 
            // lblRegPassword
            // 
            lblRegPassword.Location = new Point(20, 205);
            lblRegPassword.Name = "lblRegPassword";
            lblRegPassword.Size = new Size(260, 20);
            lblRegPassword.TabIndex = 10;
            lblRegPassword.Text = "Mật khẩu *:";
            // 
            // txtRegPassword
            // 
            txtRegPassword.Location = new Point(20, 228);
            txtRegPassword.Name = "txtRegPassword";
            txtRegPassword.Size = new Size(215, 27);
            txtRegPassword.TabIndex = 11;
            txtRegPassword.UseSystemPasswordChar = true;
            // 
            // btnToggleRegPass
            // 
            btnToggleRegPass.Cursor = Cursors.Hand;
            btnToggleRegPass.FlatStyle = FlatStyle.Flat;
            btnToggleRegPass.Location = new Point(240, 227);
            btnToggleRegPass.Name = "btnToggleRegPass";
            btnToggleRegPass.Size = new Size(40, 31);
            btnToggleRegPass.TabIndex = 12;
            btnToggleRegPass.Text = "👁";
            // 
            // lblRegConfirmPassword
            // 
            lblRegConfirmPassword.Location = new Point(300, 205);
            lblRegConfirmPassword.Name = "lblRegConfirmPassword";
            lblRegConfirmPassword.Size = new Size(260, 20);
            lblRegConfirmPassword.TabIndex = 13;
            lblRegConfirmPassword.Text = "Xác nhận mật khẩu *:";
            // 
            // txtRegConfirmPassword
            // 
            txtRegConfirmPassword.Location = new Point(300, 228);
            txtRegConfirmPassword.Name = "txtRegConfirmPassword";
            txtRegConfirmPassword.Size = new Size(260, 27);
            txtRegConfirmPassword.TabIndex = 14;
            txtRegConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblRegSecurityQuestion
            // 
            lblRegSecurityQuestion.Location = new Point(20, 270);
            lblRegSecurityQuestion.Name = "lblRegSecurityQuestion";
            lblRegSecurityQuestion.Size = new Size(540, 20);
            lblRegSecurityQuestion.TabIndex = 15;
            lblRegSecurityQuestion.Text = "Câu hỏi bảo mật (dùng để khôi phục tài khoản) *:";
            // 
            // cboRegSecurityQuestion
            // 
            cboRegSecurityQuestion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRegSecurityQuestion.Location = new Point(20, 293);
            cboRegSecurityQuestion.Name = "cboRegSecurityQuestion";
            cboRegSecurityQuestion.Size = new Size(540, 28);
            cboRegSecurityQuestion.TabIndex = 16;
            // 
            // lblRegSecurityAnswer
            // 
            lblRegSecurityAnswer.Location = new Point(20, 335);
            lblRegSecurityAnswer.Name = "lblRegSecurityAnswer";
            lblRegSecurityAnswer.Size = new Size(540, 20);
            lblRegSecurityAnswer.TabIndex = 17;
            lblRegSecurityAnswer.Text = "Câu trả lời bí mật *:";
            // 
            // txtRegSecurityAnswer
            // 
            txtRegSecurityAnswer.Location = new Point(20, 358);
            txtRegSecurityAnswer.Name = "txtRegSecurityAnswer";
            txtRegSecurityAnswer.Size = new Size(540, 27);
            txtRegSecurityAnswer.TabIndex = 18;
            // 
            // btnSubmitRegister
            // 
            btnSubmitRegister.BackColor = Color.FromArgb(16, 185, 129);
            btnSubmitRegister.Cursor = Cursors.Hand;
            btnSubmitRegister.FlatAppearance.BorderSize = 0;
            btnSubmitRegister.FlatStyle = FlatStyle.Flat;
            btnSubmitRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSubmitRegister.ForeColor = Color.White;
            btnSubmitRegister.IconChar = FontAwesome.Sharp.IconChar.UserPlus;
            btnSubmitRegister.IconColor = Color.White;
            btnSubmitRegister.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSubmitRegister.IconSize = 18;
            btnSubmitRegister.Location = new Point(20, 410);
            btnSubmitRegister.Name = "btnSubmitRegister";
            btnSubmitRegister.Size = new Size(540, 44);
            btnSubmitRegister.TabIndex = 19;
            btnSubmitRegister.Text = " ĐĂNG KÝ TÀI KHOẢN";
            btnSubmitRegister.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSubmitRegister.UseVisualStyleBackColor = false;
            // 
            // lblHaveAccountPrompt
            // 
            lblHaveAccountPrompt.Location = new Point(140, 470);
            lblHaveAccountPrompt.Name = "lblHaveAccountPrompt";
            lblHaveAccountPrompt.Size = new Size(180, 24);
            lblHaveAccountPrompt.TabIndex = 20;
            lblHaveAccountPrompt.Text = "Đã có tài khoản?";
            lblHaveAccountPrompt.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lnkGoToLogin
            // 
            lnkGoToLogin.Cursor = Cursors.Hand;
            lnkGoToLogin.Location = new Point(325, 470);
            lnkGoToLogin.Name = "lnkGoToLogin";
            lnkGoToLogin.Size = new Size(160, 24);
            lnkGoToLogin.TabIndex = 21;
            lnkGoToLogin.TabStop = true;
            lnkGoToLogin.Text = "Đăng nhập ngay";
            lnkGoToLogin.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlViewLogin
            // 
            pnlViewLogin.Controls.Add(lblLoginHeading);
            pnlViewLogin.Controls.Add(lblLoginSubheading);
            pnlViewLogin.Controls.Add(lblLoginUserTitle);
            pnlViewLogin.Controls.Add(txtLoginUsername);
            pnlViewLogin.Controls.Add(lblLoginPassTitle);
            pnlViewLogin.Controls.Add(txtLoginPassword);
            pnlViewLogin.Controls.Add(btnToggleLoginPass);
            pnlViewLogin.Controls.Add(chkRememberMe);
            pnlViewLogin.Controls.Add(lnkForgotPassword);
            pnlViewLogin.Controls.Add(btnSubmitLogin);
            pnlViewLogin.Controls.Add(lblLoginLockoutStatus);
            pnlViewLogin.Controls.Add(lblNoAccountPrompt);
            pnlViewLogin.Controls.Add(lnkGoToRegister);
            pnlViewLogin.Dock = DockStyle.Fill;
            pnlViewLogin.Location = new Point(0, 0);
            pnlViewLogin.Name = "pnlViewLogin";
            pnlViewLogin.Padding = new Padding(20);
            pnlViewLogin.Size = new Size(622, 618);
            pnlViewLogin.TabIndex = 2;
            // 
            // lblLoginHeading
            // 
            lblLoginHeading.Location = new Point(20, 20);
            lblLoginHeading.Name = "lblLoginHeading";
            lblLoginHeading.Size = new Size(560, 36);
            lblLoginHeading.TabIndex = 0;
            lblLoginHeading.Text = "ĐĂNG NHẬP";
            // 
            // lblLoginSubheading
            // 
            lblLoginSubheading.Location = new Point(20, 58);
            lblLoginSubheading.Name = "lblLoginSubheading";
            lblLoginSubheading.Size = new Size(560, 24);
            lblLoginSubheading.TabIndex = 1;
            lblLoginSubheading.Text = "Chào mừng bạn quay trở lại. Vui lòng nhập thông tin xác thực.";
            // 
            // lblLoginUserTitle
            // 
            lblLoginUserTitle.Location = new Point(20, 100);
            lblLoginUserTitle.Name = "lblLoginUserTitle";
            lblLoginUserTitle.Size = new Size(540, 22);
            lblLoginUserTitle.TabIndex = 2;
            lblLoginUserTitle.Text = "Tên đăng nhập hoặc Email:";
            // 
            // txtLoginUsername
            // 
            txtLoginUsername.Location = new Point(20, 125);
            txtLoginUsername.Name = "txtLoginUsername";
            txtLoginUsername.Size = new Size(540, 27);
            txtLoginUsername.TabIndex = 3;
            // 
            // lblLoginPassTitle
            // 
            lblLoginPassTitle.Location = new Point(20, 175);
            lblLoginPassTitle.Name = "lblLoginPassTitle";
            lblLoginPassTitle.Size = new Size(540, 22);
            lblLoginPassTitle.TabIndex = 4;
            lblLoginPassTitle.Text = "Mật khẩu:";
            // 
            // txtLoginPassword
            // 
            txtLoginPassword.Location = new Point(20, 200);
            txtLoginPassword.Name = "txtLoginPassword";
            txtLoginPassword.Size = new Size(490, 27);
            txtLoginPassword.TabIndex = 5;
            txtLoginPassword.UseSystemPasswordChar = true;
            // 
            // btnToggleLoginPass
            // 
            btnToggleLoginPass.Cursor = Cursors.Hand;
            btnToggleLoginPass.FlatStyle = FlatStyle.Flat;
            btnToggleLoginPass.Location = new Point(515, 199);
            btnToggleLoginPass.Name = "btnToggleLoginPass";
            btnToggleLoginPass.Size = new Size(45, 33);
            btnToggleLoginPass.TabIndex = 6;
            btnToggleLoginPass.Text = "👁";
            // 
            // chkRememberMe
            // 
            chkRememberMe.Cursor = Cursors.Hand;
            chkRememberMe.Location = new Point(20, 250);
            chkRememberMe.Name = "chkRememberMe";
            chkRememberMe.Size = new Size(260, 28);
            chkRememberMe.TabIndex = 7;
            chkRememberMe.Text = "Ghi nhớ đăng nhập";
            // 
            // lnkForgotPassword
            // 
            lnkForgotPassword.Cursor = Cursors.Hand;
            lnkForgotPassword.Location = new Point(360, 253);
            lnkForgotPassword.Name = "lnkForgotPassword";
            lnkForgotPassword.Size = new Size(200, 24);
            lnkForgotPassword.TabIndex = 8;
            lnkForgotPassword.TabStop = true;
            lnkForgotPassword.Text = "Quên mật khẩu?";
            lnkForgotPassword.TextAlign = ContentAlignment.TopRight;
            // 
            // btnSubmitLogin
            // 
            btnSubmitLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnSubmitLogin.Cursor = Cursors.Hand;
            btnSubmitLogin.FlatAppearance.BorderSize = 0;
            btnSubmitLogin.FlatStyle = FlatStyle.Flat;
            btnSubmitLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSubmitLogin.ForeColor = Color.White;
            btnSubmitLogin.IconChar = FontAwesome.Sharp.IconChar.RightToBracket;
            btnSubmitLogin.IconColor = Color.White;
            btnSubmitLogin.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSubmitLogin.IconSize = 18;
            btnSubmitLogin.Location = new Point(20, 295);
            btnSubmitLogin.Name = "btnSubmitLogin";
            btnSubmitLogin.Size = new Size(540, 44);
            btnSubmitLogin.TabIndex = 9;
            btnSubmitLogin.Text = " ĐĂNG NHẬP";
            btnSubmitLogin.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSubmitLogin.UseVisualStyleBackColor = false;
            // 
            // lblLoginLockoutStatus
            // 
            lblLoginLockoutStatus.Location = new Point(20, 355);
            lblLoginLockoutStatus.Name = "lblLoginLockoutStatus";
            lblLoginLockoutStatus.Size = new Size(540, 45);
            lblLoginLockoutStatus.TabIndex = 10;
            lblLoginLockoutStatus.Visible = false;
            // 
            // lblNoAccountPrompt
            // 
            lblNoAccountPrompt.Location = new Point(140, 415);
            lblNoAccountPrompt.Name = "lblNoAccountPrompt";
            lblNoAccountPrompt.Size = new Size(180, 24);
            lblNoAccountPrompt.TabIndex = 11;
            lblNoAccountPrompt.Text = "Chưa có tài khoản?";
            lblNoAccountPrompt.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lnkGoToRegister
            // 
            lnkGoToRegister.Cursor = Cursors.Hand;
            lnkGoToRegister.Location = new Point(325, 415);
            lnkGoToRegister.Name = "lnkGoToRegister";
            lnkGoToRegister.Size = new Size(160, 24);
            lnkGoToRegister.TabIndex = 12;
            lnkGoToRegister.TabStop = true;
            lnkGoToRegister.Text = "Đăng ký ngay";
            lnkGoToRegister.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTopNav
            // 
            pnlTopNav.Controls.Add(btnNavLogin);
            pnlTopNav.Controls.Add(btnNavRegister);
            pnlTopNav.Controls.Add(btnNavForgot);
            pnlTopNav.Dock = DockStyle.Top;
            pnlTopNav.Location = new Point(24, 16);
            pnlTopNav.Name = "pnlTopNav";
            pnlTopNav.Size = new Size(622, 50);
            pnlTopNav.TabIndex = 1;
            // 
            // btnNavLogin
            // 
            btnNavLogin.Cursor = Cursors.Hand;
            btnNavLogin.FlatAppearance.BorderSize = 0;
            btnNavLogin.FlatStyle = FlatStyle.Flat;
            btnNavLogin.Location = new Point(0, 5);
            btnNavLogin.Name = "btnNavLogin";
            btnNavLogin.Size = new Size(180, 40);
            btnNavLogin.TabIndex = 0;
            btnNavLogin.Text = "Đăng nhập";
            // 
            // btnNavRegister
            // 
            btnNavRegister.Cursor = Cursors.Hand;
            btnNavRegister.FlatAppearance.BorderSize = 0;
            btnNavRegister.FlatStyle = FlatStyle.Flat;
            btnNavRegister.Location = new Point(190, 5);
            btnNavRegister.Name = "btnNavRegister";
            btnNavRegister.Size = new Size(180, 40);
            btnNavRegister.TabIndex = 1;
            btnNavRegister.Text = "Đăng ký tài khoản";
            // 
            // btnNavForgot
            // 
            btnNavForgot.Cursor = Cursors.Hand;
            btnNavForgot.FlatAppearance.BorderSize = 0;
            btnNavForgot.FlatStyle = FlatStyle.Flat;
            btnNavForgot.Location = new Point(380, 5);
            btnNavForgot.Name = "btnNavForgot";
            btnNavForgot.Size = new Size(180, 40);
            btnNavForgot.TabIndex = 2;
            btnNavForgot.Text = "Quên mật khẩu";
            // 
            // FrmAuth
            // 
            ClientSize = new Size(1000, 700);
            Controls.Add(pnlRight);
            Controls.Add(pnlBrand);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimumSize = new Size(960, 680);
            Name = "FrmAuth";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Quản Lý Vận Tải - Xác Thực Người Dùng";
            ((System.ComponentModel.ISupportInitialize)epErrors).EndInit();
            pnlBrand.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlLocaleCard.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlContentContainer.ResumeLayout(false);
            pnlViewForgot.ResumeLayout(false);
            pnlViewForgot.PerformLayout();
            pnlMethodEmail.ResumeLayout(false);
            pnlMethodEmail.PerformLayout();
            pnlMethodQuestion.ResumeLayout(false);
            pnlMethodQuestion.PerformLayout();
            pnlNewPasswordSection.ResumeLayout(false);
            pnlNewPasswordSection.PerformLayout();
            pnlViewRegister.ResumeLayout(false);
            pnlViewRegister.PerformLayout();
            pnlViewLogin.ResumeLayout(false);
            pnlViewLogin.PerformLayout();
            pnlTopNav.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
