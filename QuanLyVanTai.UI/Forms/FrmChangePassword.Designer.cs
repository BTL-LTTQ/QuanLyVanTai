namespace QuanLyVanTai.UI.Forms
{
    partial class FrmChangePassword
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
            lblOldPassword = new Label();
            txtOldPassword = new TextBox();
            lblNewPassword = new Label();
            txtNewPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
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
            pnlHeader.Size = new Size(464, 78);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Dock = DockStyle.Bottom;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 46);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(416, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Nhập mật khẩu hiện tại và mật khẩu mới (tối thiểu 6 ký tự).";
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(37, 99, 235);
            lblTitle.Location = new Point(24, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(416, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐỔI MẬT KHẨU TÀI KHOẢN";
            // 
            // tlpForm
            // 
            tlpForm.ColumnCount = 1;
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpForm.Controls.Add(lblOldPassword, 0, 0);
            tlpForm.Controls.Add(txtOldPassword, 0, 1);
            tlpForm.Controls.Add(lblNewPassword, 0, 2);
            tlpForm.Controls.Add(txtNewPassword, 0, 3);
            tlpForm.Controls.Add(lblConfirmPassword, 0, 4);
            tlpForm.Controls.Add(txtConfirmPassword, 0, 5);
            tlpForm.Dock = DockStyle.Fill;
            tlpForm.Location = new Point(0, 78);
            tlpForm.Name = "tlpForm";
            tlpForm.Padding = new Padding(24, 12, 24, 8);
            tlpForm.RowCount = 6;
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpForm.Size = new Size(464, 222);
            tlpForm.TabIndex = 1;
            // 
            // lblOldPassword
            // 
            lblOldPassword.AutoSize = true;
            lblOldPassword.Dock = DockStyle.Fill;
            lblOldPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOldPassword.ForeColor = Color.FromArgb(51, 65, 85);
            lblOldPassword.Location = new Point(24, 12);
            lblOldPassword.Margin = new Padding(0);
            lblOldPassword.Name = "lblOldPassword";
            lblOldPassword.Size = new Size(416, 26);
            lblOldPassword.TabIndex = 0;
            lblOldPassword.Text = "Mật khẩu hiện tại *:";
            lblOldPassword.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtOldPassword
            // 
            txtOldPassword.Dock = DockStyle.Top;
            txtOldPassword.Font = new Font("Segoe UI", 10F);
            txtOldPassword.Location = new Point(24, 42);
            txtOldPassword.Margin = new Padding(0, 4, 28, 6);
            txtOldPassword.Name = "txtOldPassword";
            txtOldPassword.Size = new Size(388, 29);
            txtOldPassword.TabIndex = 1;
            txtOldPassword.UseSystemPasswordChar = true;
            // 
            // lblNewPassword
            // 
            lblNewPassword.AutoSize = true;
            lblNewPassword.Dock = DockStyle.Fill;
            lblNewPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNewPassword.ForeColor = Color.FromArgb(51, 65, 85);
            lblNewPassword.Location = new Point(24, 80);
            lblNewPassword.Margin = new Padding(0);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Size = new Size(416, 26);
            lblNewPassword.TabIndex = 2;
            lblNewPassword.Text = "Mật khẩu mới *:";
            lblNewPassword.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtNewPassword
            // 
            txtNewPassword.Dock = DockStyle.Top;
            txtNewPassword.Font = new Font("Segoe UI", 10F);
            txtNewPassword.Location = new Point(24, 110);
            txtNewPassword.Margin = new Padding(0, 4, 28, 6);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(388, 29);
            txtNewPassword.TabIndex = 3;
            txtNewPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Dock = DockStyle.Fill;
            lblConfirmPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblConfirmPassword.ForeColor = Color.FromArgb(51, 65, 85);
            lblConfirmPassword.Location = new Point(24, 148);
            lblConfirmPassword.Margin = new Padding(0);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(416, 26);
            lblConfirmPassword.TabIndex = 4;
            lblConfirmPassword.Text = "Nhập lại mật khẩu mới *:";
            lblConfirmPassword.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Dock = DockStyle.Top;
            txtConfirmPassword.Font = new Font("Segoe UI", 10F);
            txtConfirmPassword.Location = new Point(24, 178);
            txtConfirmPassword.Margin = new Padding(0, 4, 28, 6);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(388, 29);
            txtConfirmPassword.TabIndex = 5;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // flpButtons
            // 
            flpButtons.BackColor = Color.White;
            flpButtons.Controls.Add(btnSave);
            flpButtons.Controls.Add(btnCancel);
            flpButtons.Dock = DockStyle.Bottom;
            flpButtons.FlowDirection = FlowDirection.RightToLeft;
            flpButtons.Location = new Point(0, 302);
            flpButtons.Name = "flpButtons";
            flpButtons.Padding = new Padding(12, 10, 12, 8);
            flpButtons.Size = new Size(464, 58);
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
            btnCancel.Location = new Point(179, 10);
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
            btnSave.Location = new Point(297, 10);
            btnSave.Margin = new Padding(0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(155, 38);
            btnSave.TabIndex = 0;
            btnSave.Text = " Lưu mật khẩu";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
            // 
            // errorProviderMain
            // 
            errorProviderMain.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProviderMain.ContainerControl = this;
            // 
            // FrmChangePassword
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(464, 360);
            Controls.Add(tlpForm);
            Controls.Add(flpButtons);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(460, 360);
            Name = "FrmChangePassword";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đổi mật khẩu";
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
        private Label lblOldPassword;
        private TextBox txtOldPassword;
        private Label lblNewPassword;
        private TextBox txtNewPassword;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private FlowLayoutPanel flpButtons;
        private FontAwesome.Sharp.IconButton btnSave;
        private FontAwesome.Sharp.IconButton btnCancel;
        private ErrorProvider errorProviderMain;
    }
}
