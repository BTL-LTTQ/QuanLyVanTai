namespace QuanLyVanTai.UI.Forms
{
    partial class FrmErrorDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private FontAwesome.Sharp.IconPictureBox picIcon;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblFriendly;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private FontAwesome.Sharp.IconButton btnContinue;
        private FontAwesome.Sharp.IconButton btnOpenLogs;
        private FontAwesome.Sharp.IconButton btnToggleDetails;
        private System.Windows.Forms.TextBox txtDetails;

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
            pnlHeader = new System.Windows.Forms.Panel();
            picIcon = new FontAwesome.Sharp.IconPictureBox();
            lblHeaderTitle = new System.Windows.Forms.Label();
            lblHeaderSubtitle = new System.Windows.Forms.Label();
            pnlContent = new System.Windows.Forms.Panel();
            lblFriendly = new System.Windows.Forms.Label();
            flpActions = new System.Windows.Forms.FlowLayoutPanel();
            btnContinue = new FontAwesome.Sharp.IconButton();
            btnOpenLogs = new FontAwesome.Sharp.IconButton();
            btnToggleDetails = new FontAwesome.Sharp.IconButton();
            txtDetails = new System.Windows.Forms.TextBox();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picIcon).BeginInit();
            pnlContent.SuspendLayout();
            flpActions.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            pnlHeader.Controls.Add(picIcon);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(lblHeaderSubtitle);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(580, 65);
            pnlHeader.TabIndex = 0;
            // 
            // picIcon
            // 
            picIcon.BackColor = System.Drawing.Color.Transparent;
            picIcon.ForeColor = System.Drawing.Color.FromArgb(239, 68, 68);
            picIcon.IconChar = FontAwesome.Sharp.IconChar.TriangleExclamation;
            picIcon.IconColor = System.Drawing.Color.FromArgb(239, 68, 68);
            picIcon.IconFont = FontAwesome.Sharp.IconFont.Auto;
            picIcon.IconSize = 40;
            picIcon.Location = new System.Drawing.Point(20, 12);
            picIcon.Name = "picIcon";
            picIcon.Size = new System.Drawing.Size(40, 40);
            picIcon.TabIndex = 0;
            picIcon.TabStop = false;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(239, 68, 68);
            lblHeaderTitle.Location = new System.Drawing.Point(70, 13);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new System.Drawing.Size(437, 25);
            lblHeaderTitle.TabIndex = 1;
            lblHeaderTitle.Text = "ỨNG DỤNG ĐÃ BẢO VỆ VÀ NGĂN CHẶN CRASH";
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblHeaderSubtitle.Location = new System.Drawing.Point(70, 36);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new System.Drawing.Size(418, 20);
            lblHeaderSubtitle.TabIndex = 2;
            lblHeaderSubtitle.Text = "Cơ chế Global Exception Handler đã bắt được ngoại lệ an toàn.";
            // 
            // pnlContent
            // 
            pnlContent.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            pnlContent.Controls.Add(txtDetails);
            pnlContent.Controls.Add(lblFriendly);
            pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlContent.Location = new System.Drawing.Point(0, 65);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new System.Windows.Forms.Padding(20, 12, 20, 12);
            pnlContent.Size = new System.Drawing.Size(580, 167);
            pnlContent.TabIndex = 1;
            // 
            // lblFriendly
            // 
            lblFriendly.Dock = System.Windows.Forms.DockStyle.Top;
            lblFriendly.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblFriendly.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblFriendly.Location = new System.Drawing.Point(20, 12);
            lblFriendly.Name = "lblFriendly";
            lblFriendly.Size = new System.Drawing.Size(540, 105);
            lblFriendly.TabIndex = 0;
            lblFriendly.Text = "Thông báo lỗi thân thiện cho người dùng";
            // 
            // flpActions
            // 
            flpActions.BackColor = System.Drawing.Color.White;
            flpActions.Controls.Add(btnContinue);
            flpActions.Controls.Add(btnOpenLogs);
            flpActions.Controls.Add(btnToggleDetails);
            flpActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            flpActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            flpActions.Location = new System.Drawing.Point(0, 232);
            flpActions.Name = "flpActions";
            flpActions.Padding = new System.Windows.Forms.Padding(12, 10, 12, 8);
            flpActions.Size = new System.Drawing.Size(580, 58);
            flpActions.TabIndex = 2;
            flpActions.WrapContents = true;
            // 
            // btnContinue
            // 
            btnContinue.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnContinue.Cursor = System.Windows.Forms.Cursors.Hand;
            btnContinue.FlatAppearance.BorderSize = 0;
            btnContinue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnContinue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnContinue.ForeColor = System.Drawing.Color.White;
            btnContinue.IconChar = FontAwesome.Sharp.IconChar.Check;
            btnContinue.IconColor = System.Drawing.Color.White;
            btnContinue.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnContinue.IconSize = 18;
            btnContinue.Location = new System.Drawing.Point(438, 10);
            btnContinue.Margin = new System.Windows.Forms.Padding(0);
            btnContinue.Name = "btnContinue";
            btnContinue.Size = new System.Drawing.Size(130, 38);
            btnContinue.TabIndex = 0;
            btnContinue.Text = " Tiếp tục";
            btnContinue.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnContinue.UseVisualStyleBackColor = false;
            // 
            // btnOpenLogs
            // 
            btnOpenLogs.BackColor = System.Drawing.Color.White;
            btnOpenLogs.Cursor = System.Windows.Forms.Cursors.Hand;
            btnOpenLogs.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(147, 197, 253);
            btnOpenLogs.FlatAppearance.BorderSize = 1;
            btnOpenLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnOpenLogs.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnOpenLogs.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnOpenLogs.IconChar = FontAwesome.Sharp.IconChar.FolderOpen;
            btnOpenLogs.IconColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnOpenLogs.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnOpenLogs.IconSize = 18;
            btnOpenLogs.Location = new System.Drawing.Point(270, 10);
            btnOpenLogs.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            btnOpenLogs.Name = "btnOpenLogs";
            btnOpenLogs.Size = new System.Drawing.Size(160, 38);
            btnOpenLogs.TabIndex = 1;
            btnOpenLogs.Text = " Mở thư mục Log";
            btnOpenLogs.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnOpenLogs.UseVisualStyleBackColor = false;
            // 
            // btnToggleDetails
            // 
            btnToggleDetails.BackColor = System.Drawing.Color.White;
            btnToggleDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            btnToggleDetails.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnToggleDetails.FlatAppearance.BorderSize = 1;
            btnToggleDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnToggleDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnToggleDetails.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            btnToggleDetails.IconChar = FontAwesome.Sharp.IconChar.None;
            btnToggleDetails.IconColor = System.Drawing.Color.FromArgb(71, 85, 105);
            btnToggleDetails.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToggleDetails.IconSize = 18;
            btnToggleDetails.Location = new System.Drawing.Point(72, 10);
            btnToggleDetails.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            btnToggleDetails.Name = "btnToggleDetails";
            btnToggleDetails.Size = new System.Drawing.Size(190, 38);
            btnToggleDetails.TabIndex = 2;
            btnToggleDetails.Text = " Xem chi tiết kỹ thuật ▼";
            btnToggleDetails.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnToggleDetails.UseVisualStyleBackColor = false;
            // 
            // txtDetails
            // 
            txtDetails.BackColor = System.Drawing.Color.White;
            txtDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            txtDetails.Font = new System.Drawing.Font("Consolas", 8.5F);
            txtDetails.Location = new System.Drawing.Point(20, 117);
            txtDetails.Multiline = true;
            txtDetails.Name = "txtDetails";
            txtDetails.ReadOnly = true;
            txtDetails.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            txtDetails.Size = new System.Drawing.Size(540, 38);
            txtDetails.TabIndex = 1;
            txtDetails.Visible = false;
            // 
            // FrmErrorDialog
            // 
            AcceptButton = btnContinue;
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            CancelButton = btnContinue;
            ClientSize = new System.Drawing.Size(580, 290);
            Controls.Add(pnlContent);
            Controls.Add(flpActions);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(580, 290);
            Name = "FrmErrorDialog";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Sự Cố Hệ Thống - Cơ Chế Bắt Lỗi Toàn Cục";
            TopMost = true;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picIcon).EndInit();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            flpActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}
