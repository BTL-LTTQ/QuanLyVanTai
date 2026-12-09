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
            tlpMain = new System.Windows.Forms.TableLayoutPanel();
            tlpCamera = new System.Windows.Forms.TableLayoutPanel();
            lblCamera = new System.Windows.Forms.Label();
            cboCamera = new System.Windows.Forms.ComboBox();
            btnStart = new FontAwesome.Sharp.IconButton();
            btnStop = new FontAwesome.Sharp.IconButton();
            picPreview = new System.Windows.Forms.PictureBox();
            lblStatus = new System.Windows.Forms.Label();
            flpActions = new System.Windows.Forms.FlowLayoutPanel();
            btnClose = new FontAwesome.Sharp.IconButton();
            previewTimer = new System.Windows.Forms.Timer(components);
            tlpMain.SuspendLayout();
            tlpCamera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            flpActions.SuspendLayout();
            SuspendLayout();

            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpMain.Controls.Add(tlpCamera, 0, 0);
            tlpMain.Controls.Add(picPreview, 0, 1);
            tlpMain.Controls.Add(lblStatus, 0, 2);
            tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new System.Windows.Forms.Padding(12);
            tlpMain.RowCount = 3;
            tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            tlpMain.Size = new System.Drawing.Size(820, 582);
            tlpMain.TabIndex = 0;

            tlpCamera.ColumnCount = 4;
            tlpCamera.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            tlpCamera.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpCamera.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            tlpCamera.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            tlpCamera.Controls.Add(lblCamera, 0, 0);
            tlpCamera.Controls.Add(cboCamera, 1, 0);
            tlpCamera.Controls.Add(btnStart, 2, 0);
            tlpCamera.Controls.Add(btnStop, 3, 0);
            tlpCamera.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpCamera.Margin = new System.Windows.Forms.Padding(0);
            tlpCamera.Name = "tlpCamera";
            tlpCamera.RowCount = 1;
            tlpCamera.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpCamera.TabIndex = 0;

            lblCamera.Dock = System.Windows.Forms.DockStyle.Fill;
            lblCamera.Name = "lblCamera";
            lblCamera.Text = "Camera:";
            lblCamera.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblCamera.TabIndex = 0;

            cboCamera.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cboCamera.DisplayMember = "Name";
            cboCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboCamera.Enabled = false;
            cboCamera.Name = "cboCamera";
            cboCamera.TabIndex = 1;

            btnStart.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnStart.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            btnStart.Enabled = false;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnStart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnStart.ForeColor = System.Drawing.Color.White;
            btnStart.IconChar = FontAwesome.Sharp.IconChar.Camera;
            btnStart.IconColor = System.Drawing.Color.White;
            btnStart.IconSize = 18;
            btnStart.Name = "btnStart";
            btnStart.Size = new System.Drawing.Size(144, 38);
            btnStart.TabIndex = 2;
            btnStart.Text = " Bật camera";
            btnStart.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnStart.UseVisualStyleBackColor = false;

            btnStop.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnStop.BackColor = System.Drawing.Color.White;
            btnStop.Cursor = System.Windows.Forms.Cursors.Hand;
            btnStop.Enabled = false;
            btnStop.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnStop.FlatAppearance.BorderSize = 1;
            btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnStop.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnStop.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            btnStop.IconChar = FontAwesome.Sharp.IconChar.Stop;
            btnStop.IconColor = System.Drawing.Color.FromArgb(71, 85, 105);
            btnStop.IconSize = 18;
            btnStop.Name = "btnStop";
            btnStop.Size = new System.Drawing.Size(104, 38);
            btnStop.TabIndex = 3;
            btnStop.Text = " Dừng";
            btnStop.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnStop.UseVisualStyleBackColor = false;

            picPreview.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            picPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            picPreview.Margin = new System.Windows.Forms.Padding(3, 8, 3, 8);
            picPreview.Name = "picPreview";
            picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picPreview.TabIndex = 1;
            picPreview.TabStop = false;

            lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new System.Windows.Forms.Padding(4, 6, 4, 6);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Chọn camera rồi bấm Bật camera. Đưa mã QR trên điện thoại hoặc vé giấy trước camera.\r\nĐọc được mã sẽ tự đóng cửa sổ và xử lý check-in một lần.";

            flpActions.BackColor = System.Drawing.Color.White;
            flpActions.Controls.Add(btnClose);
            flpActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            flpActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            flpActions.Height = 58;
            flpActions.Margin = new System.Windows.Forms.Padding(0);
            flpActions.Name = "flpActions";
            flpActions.Padding = new System.Windows.Forms.Padding(12, 10, 12, 8);
            flpActions.TabIndex = 1;
            flpActions.WrapContents = true;

            btnClose.BackColor = System.Drawing.Color.White;
            btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnClose.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            btnClose.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            btnClose.IconColor = System.Drawing.Color.FromArgb(71, 85, 105);
            btnClose.IconSize = 18;
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(110, 38);
            btnClose.TabIndex = 0;
            btnClose.Text = " Đóng";
            btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = false;

            previewTimer.Interval = 100;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            CancelButton = btnClose;
            ClientSize = new System.Drawing.Size(820, 640);
            Controls.Add(tlpMain);
            Controls.Add(flpActions);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            MinimumSize = new System.Drawing.Size(720, 540);
            Name = "FrmCameraScanner";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Quét mã QR bằng camera";
            tlpMain.ResumeLayout(false);
            tlpCamera.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            flpActions.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
