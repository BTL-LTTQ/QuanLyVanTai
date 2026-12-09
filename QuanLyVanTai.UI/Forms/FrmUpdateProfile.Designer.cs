namespace QuanLyVanTai.UI.Forms
{
    partial class FrmUpdateProfile
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            tlpForm = new TableLayoutPanel();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblRole = new Label();
            txtRole = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            flpButtons = new FlowLayoutPanel();
            btnCancel = new FontAwesome.Sharp.IconButton();
            btnSave = new FontAwesome.Sharp.IconButton();
            errorProviderMain = new ErrorProvider(components);
            pnlHeader.SuspendLayout();
            tlpForm.SuspendLayout();
            flpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(248, 250, 252);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(24, 16, 24, 12);
            pnlHeader.Size = new Size(484, 78);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Dock = DockStyle.Bottom;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 46);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(436, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Cập nhật họ tên, số điện thoại và địa chỉ email của bạn.";
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(37, 99, 235);
            lblTitle.Location = new Point(24, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(436, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CẬP NHẬT HỒ SƠ CÁ NHÂN";
            // 
            // tlpForm
            // 
            tlpForm.ColumnCount = 2;
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpForm.Controls.Add(lblUsername, 0, 0);
            tlpForm.Controls.Add(lblRole, 1, 0);
            tlpForm.Controls.Add(txtUsername, 0, 1);
            tlpForm.Controls.Add(txtRole, 1, 1);
            tlpForm.Controls.Add(lblFullName, 0, 2);
            tlpForm.Controls.Add(txtFullName, 0, 3);
            tlpForm.Controls.Add(lblPhone, 0, 4);
            tlpForm.Controls.Add(txtPhone, 0, 5);
            tlpForm.Controls.Add(lblEmail, 0, 6);
            tlpForm.Controls.Add(txtEmail, 0, 7);
            tlpForm.Dock = DockStyle.Fill;
            tlpForm.Location = new Point(0, 78);
            tlpForm.Name = "tlpForm";
            tlpForm.Padding = new Padding(24, 10, 24, 8);
            tlpForm.RowCount = 8;
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpForm.Size = new Size(484, 282);
            tlpForm.TabIndex = 1;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Dock = DockStyle.Fill;
            lblUsername.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(51, 65, 85);
            lblUsername.Location = new Point(24, 10);
            lblUsername.Margin = new Padding(0, 0, 12, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(206, 24);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Tên đăng nhập:";
            lblUsername.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Dock = DockStyle.Fill;
            lblRole.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRole.ForeColor = Color.FromArgb(51, 65, 85);
            lblRole.Location = new Point(242, 10);
            lblRole.Margin = new Padding(0);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(218, 24);
            lblRole.TabIndex = 1;
            lblRole.Text = "Vai trò:";
            lblRole.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(241, 245, 249);
            txtUsername.Dock = DockStyle.Top;
            txtUsername.Font = new Font("Segoe UI", 9.5F);
            txtUsername.Location = new Point(24, 38);
            txtUsername.Margin = new Padding(0, 4, 16, 4);
            txtUsername.Name = "txtUsername";
            txtUsername.ReadOnly = true;
            txtUsername.Size = new Size(202, 29);
            txtUsername.TabIndex = 2;
            txtUsername.TabStop = false;
            // 
            // txtRole
            // 
            txtRole.BackColor = Color.FromArgb(241, 245, 249);
            txtRole.Dock = DockStyle.Top;
            txtRole.Font = new Font("Segoe UI", 9.5F);
            txtRole.Location = new Point(242, 38);
            txtRole.Margin = new Padding(0, 4, 28, 4);
            txtRole.Name = "txtRole";
            txtRole.ReadOnly = true;
            txtRole.Size = new Size(190, 29);
            txtRole.TabIndex = 3;
            txtRole.TabStop = false;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            tlpForm.SetColumnSpan(lblFullName, 2);
            lblFullName.Dock = DockStyle.Fill;
            lblFullName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFullName.ForeColor = Color.FromArgb(51, 65, 85);
            lblFullName.Location = new Point(24, 74);
            lblFullName.Margin = new Padding(0);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(436, 24);
            lblFullName.TabIndex = 4;
            lblFullName.Text = "Họ và tên *:";
            lblFullName.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtFullName
            // 
            tlpForm.SetColumnSpan(txtFullName, 2);
            txtFullName.Dock = DockStyle.Top;
            txtFullName.Font = new Font("Segoe UI", 10F);
            txtFullName.Location = new Point(24, 102);
            txtFullName.Margin = new Padding(0, 4, 28, 4);
            txtFullName.MaxLength = 100;
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(408, 29);
            txtFullName.TabIndex = 5;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            tlpForm.SetColumnSpan(lblPhone, 2);
            lblPhone.Dock = DockStyle.Fill;
            lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPhone.ForeColor = Color.FromArgb(51, 65, 85);
            lblPhone.Location = new Point(24, 138);
            lblPhone.Margin = new Padding(0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(436, 24);
            lblPhone.TabIndex = 6;
            lblPhone.Text = "Số điện thoại:";
            lblPhone.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtPhone
            // 
            tlpForm.SetColumnSpan(txtPhone, 2);
            txtPhone.Dock = DockStyle.Top;
            txtPhone.Font = new Font("Segoe UI", 10F);
            txtPhone.Location = new Point(24, 166);
            txtPhone.Margin = new Padding(0, 4, 28, 4);
            txtPhone.MaxLength = 15;
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(408, 29);
            txtPhone.TabIndex = 7;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            tlpForm.SetColumnSpan(lblEmail, 2);
            lblEmail.Dock = DockStyle.Fill;
            lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(51, 65, 85);
            lblEmail.Location = new Point(24, 202);
            lblEmail.Margin = new Padding(0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(436, 24);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email:";
            lblEmail.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtEmail
            // 
            tlpForm.SetColumnSpan(txtEmail, 2);
            txtEmail.Dock = DockStyle.Top;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(24, 230);
            txtEmail.Margin = new Padding(0, 4, 28, 4);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(408, 29);
            txtEmail.TabIndex = 9;
            // 
            // flpButtons
            // 
            flpButtons.BackColor = Color.White;
            flpButtons.Controls.Add(btnSave);
            flpButtons.Controls.Add(btnCancel);
            flpButtons.Dock = DockStyle.Bottom;
            flpButtons.FlowDirection = FlowDirection.RightToLeft;
            flpButtons.Location = new Point(0, 362);
            flpButtons.Name = "flpButtons";
            flpButtons.Padding = new Padding(12, 10, 12, 8);
            flpButtons.Size = new Size(484, 58);
            flpButtons.TabIndex = 2;
            flpButtons.WrapContents = true;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.CausesValidation = false;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancel.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            btnCancel.IconColor = Color.FromArgb(71, 85, 105);
            btnCancel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCancel.IconSize = 18;
            btnCancel.Location = new Point(209, 10);
            btnCancel.Margin = new Padding(0, 0, 8, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 38);
            btnCancel.TabIndex = 1;
            btnCancel.Text = " Hủy";
            btnCancel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            btnSave.IconColor = Color.White;
            btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSave.IconSize = 18;
            btnSave.Location = new Point(327, 10);
            btnSave.Margin = new Padding(0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(145, 38);
            btnSave.TabIndex = 0;
            btnSave.Text = " Lưu thay đổi";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
            // 
            // errorProviderMain
            // 
            errorProviderMain.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProviderMain.ContainerControl = this;
            // 
            // FrmUpdateProfile
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(484, 420);
            Controls.Add(tlpForm);
            Controls.Add(flpButtons);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(480, 420);
            Name = "FrmUpdateProfile";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Hồ sơ cá nhân";
            pnlHeader.ResumeLayout(false);
            tlpForm.ResumeLayout(false);
            tlpForm.PerformLayout();
            flpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private TableLayoutPanel tlpForm;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblRole;
        private TextBox txtRole;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private FlowLayoutPanel flpButtons;
        private FontAwesome.Sharp.IconButton btnSave;
        private FontAwesome.Sharp.IconButton btnCancel;
        private ErrorProvider errorProviderMain;
    }
}
