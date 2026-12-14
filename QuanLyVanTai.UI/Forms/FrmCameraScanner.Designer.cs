namespace QuanLyVanTai.UI.Forms
{
    partial class FrmCameraScanner
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.TableLayoutPanel tlpCamera;
        private System.Windows.Forms.Label lblCamera;
        private System.Windows.Forms.ComboBox cboCamera;
        private FontAwesome.Sharp.IconButton btnStart;
        private FontAwesome.Sharp.IconButton btnStop;
        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private FontAwesome.Sharp.IconButton btnClose;
        private System.Windows.Forms.Timer previewTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _closing = true;
                ReleaseCamera();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tlpMain = new TableLayoutPanel();
            tlpCamera = new TableLayoutPanel();
            lblCamera = new Label();
            cboCamera = new ComboBox();
            btnStart = new FontAwesome.Sharp.IconButton();
            btnStop = new FontAwesome.Sharp.IconButton();
            picPreview = new PictureBox();
            lblStatus = new Label();
            flpActions = new FlowLayoutPanel();
            btnClose = new FontAwesome.Sharp.IconButton();
            previewTimer = new System.Windows.Forms.Timer(components);
            tlpMain.SuspendLayout();
            tlpCamera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            flpActions.SuspendLayout();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(tlpCamera, 0, 0);
            tlpMain.Controls.Add(picPreview, 0, 1);
            tlpMain.Controls.Add(lblStatus, 0, 2);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 0);
            tlpMain.Margin = new Padding(3, 4, 3, 4);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(14, 16, 14, 16);
            tlpMain.RowCount = 3;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 107F));
            tlpMain.Size = new Size(937, 776);
            tlpMain.TabIndex = 0;
            // 
            // tlpCamera
            // 
            tlpCamera.ColumnCount = 4;
            tlpCamera.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            tlpCamera.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCamera.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 171F));
            tlpCamera.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126F));
            tlpCamera.Controls.Add(lblCamera, 0, 0);
            tlpCamera.Controls.Add(cboCamera, 1, 0);
            tlpCamera.Controls.Add(btnStart, 2, 0);
            tlpCamera.Controls.Add(btnStop, 3, 0);
            tlpCamera.Dock = DockStyle.Fill;
            tlpCamera.Location = new Point(14, 16);
            tlpCamera.Margin = new Padding(0);
            tlpCamera.Name = "tlpCamera";
            tlpCamera.RowCount = 1;
            tlpCamera.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCamera.Size = new Size(909, 69);
            tlpCamera.TabIndex = 0;
            // 
            // lblCamera
            // 
            lblCamera.Dock = DockStyle.Fill;
            lblCamera.Location = new Point(3, 0);
            lblCamera.Name = "lblCamera";
            lblCamera.Size = new Size(74, 69);
            lblCamera.TabIndex = 0;
            lblCamera.Text = "Camera:";
            lblCamera.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboCamera
            // 
            cboCamera.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboCamera.DisplayMember = "Name";
            cboCamera.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCamera.Enabled = false;
            cboCamera.Location = new Point(83, 20);
            cboCamera.Margin = new Padding(3, 4, 3, 4);
            cboCamera.Name = "cboCamera";
            cboCamera.Size = new Size(526, 28);
            cboCamera.TabIndex = 1;
            // 
            // btnStart
            // 
            btnStart.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnStart.BackColor = Color.FromArgb(37, 99, 235);
            btnStart.Cursor = Cursors.Hand;
            btnStart.Enabled = false;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStart.ForeColor = Color.White;
            btnStart.IconChar = FontAwesome.Sharp.IconChar.CameraAlt;
            btnStart.IconColor = Color.White;
            btnStart.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnStart.IconSize = 18;
            btnStart.Location = new Point(615, 15);
            btnStart.Margin = new Padding(3, 4, 3, 4);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(165, 39);
            btnStart.TabIndex = 2;
            btnStart.Text = " Bật camera";
            btnStart.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnStart.UseVisualStyleBackColor = false;
            // 
            // btnStop
            // 
            btnStop.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnStop.BackColor = Color.White;
            btnStop.Cursor = Cursors.Hand;
            btnStop.Enabled = false;
            btnStop.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnStop.FlatStyle = FlatStyle.Flat;
            btnStop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStop.ForeColor = Color.FromArgb(71, 85, 105);
            btnStop.IconChar = FontAwesome.Sharp.IconChar.Stop;
            btnStop.IconColor = Color.FromArgb(71, 85, 105);
            btnStop.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnStop.IconSize = 18;
            btnStop.Location = new Point(786, 15);
            btnStop.Margin = new Padding(3, 4, 3, 4);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(120, 39);
            btnStop.TabIndex = 3;
            btnStop.Text = " Dừng";
            btnStop.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnStop.UseVisualStyleBackColor = false;
            // 
            // picPreview
            // 
            picPreview.BackColor = Color.FromArgb(15, 23, 42);
            picPreview.Dock = DockStyle.Fill;
            picPreview.Location = new Point(17, 96);
            picPreview.Margin = new Padding(3, 11, 3, 11);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(903, 546);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.TabIndex = 1;
            picPreview.TabStop = false;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblStatus.Location = new Point(17, 653);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new Padding(5, 8, 5, 8);
            lblStatus.Size = new Size(903, 107);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Chọn camera rồi bấm Bật camera. Đưa mã QR trên điện thoại hoặc vé giấy trước camera.\r\nĐọc được mã sẽ tự đóng cửa sổ và xử lý check-in một lần.";
            // 
            // flpActions
            // 
            flpActions.BackColor = Color.White;
            flpActions.Controls.Add(btnClose);
            flpActions.Dock = DockStyle.Bottom;
            flpActions.FlowDirection = FlowDirection.RightToLeft;
            flpActions.Location = new Point(0, 776);
            flpActions.Margin = new Padding(0);
            flpActions.Name = "flpActions";
            flpActions.Padding = new Padding(14, 13, 14, 11);
            flpActions.Size = new Size(937, 77);
            flpActions.TabIndex = 1;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.White;
            btnClose.Cursor = Cursors.Hand;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(71, 85, 105);
            btnClose.IconChar = FontAwesome.Sharp.IconChar.Close;
            btnClose.IconColor = Color.FromArgb(71, 85, 105);
            btnClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnClose.IconSize = 18;
            btnClose.Location = new Point(780, 17);
            btnClose.Margin = new Padding(3, 4, 3, 4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(126, 51);
            btnClose.TabIndex = 0;
            btnClose.Text = " Đóng";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = false;
            // 
            // FrmCameraScanner
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            CancelButton = btnClose;
            ClientSize = new Size(937, 853);
            Controls.Add(tlpMain);
            Controls.Add(flpActions);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(820, 704);
            Name = "FrmCameraScanner";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quét mã QR bằng camera";
            tlpMain.ResumeLayout(false);
            tlpCamera.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            flpActions.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
