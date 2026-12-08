namespace QuanLyVanTai.UI.Forms
{
    partial class FrmSearchTrips
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cboPrice;
        private FontAwesome.Sharp.IconButton btnReset;
        private System.Windows.Forms.DataGridView dgvTrips;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private System.Windows.Forms.Label lblResultCount;
        private FontAwesome.Sharp.IconButton btnSelect;
        private FontAwesome.Sharp.IconButton btnClose;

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
            lblHeaderSubtitle = new System.Windows.Forms.Label();
            lblHeaderTitle = new System.Windows.Forms.Label();
            pnlToolbar = new System.Windows.Forms.Panel();
            btnReset = new FontAwesome.Sharp.IconButton();
            cboPrice = new System.Windows.Forms.ComboBox();
            dtpDate = new System.Windows.Forms.DateTimePicker();
            txtKeyword = new System.Windows.Forms.TextBox();
            dgvTrips = new System.Windows.Forms.DataGridView();
            pnlFooter = new System.Windows.Forms.Panel();
            flpActions = new System.Windows.Forms.FlowLayoutPanel();
            btnClose = new FontAwesome.Sharp.IconButton();
            btnSelect = new FontAwesome.Sharp.IconButton();
            lblResultCount = new System.Windows.Forms.Label();
            pnlHeader.SuspendLayout();
            pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrips).BeginInit();
            pnlFooter.SuspendLayout();
            flpActions.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblHeaderSubtitle);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            pnlHeader.Size = new System.Drawing.Size(920, 68);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            lblHeaderSubtitle.Location = new System.Drawing.Point(20, 38);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new System.Drawing.Size(564, 20);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.Text = "Lọc real-time gõ đến đâu lọc đến đó (debounce 300ms), kết hợp lọc ngày, giá & highlight.";
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            lblHeaderTitle.Location = new System.Drawing.Point(20, 10);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new System.Drawing.Size(374, 28);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "🔍 TÌM KIẾM CHUYẾN XE KHẢ DỤNG";
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = System.Drawing.Color.White;
            pnlToolbar.Controls.Add(btnReset);
            pnlToolbar.Controls.Add(cboPrice);
            pnlToolbar.Controls.Add(dtpDate);
            pnlToolbar.Controls.Add(txtKeyword);
            pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            pnlToolbar.Location = new System.Drawing.Point(0, 68);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            pnlToolbar.Size = new System.Drawing.Size(920, 56);
            pnlToolbar.TabIndex = 1;
            // 
            // btnReset
            // 
            btnReset.BackColor = System.Drawing.Color.White;
            btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            btnReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnReset.FlatAppearance.BorderSize = 1;
            btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnReset.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnReset.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            btnReset.IconChar = FontAwesome.Sharp.IconChar.RotateLeft;
            btnReset.IconColor = System.Drawing.Color.FromArgb(71, 85, 105);
            btnReset.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnReset.IconSize = 18;
            btnReset.Location = new System.Drawing.Point(740, 9);
            btnReset.Name = "btnReset";
            btnReset.Size = new System.Drawing.Size(115, 38);
            btnReset.TabIndex = 3;
            btnReset.Text = " Đặt lại";
            btnReset.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnReset.UseVisualStyleBackColor = false;
            // 
            // cboPrice
            // 
            cboPrice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboPrice.FormattingEnabled = true;
            cboPrice.Location = new System.Drawing.Point(535, 12);
            cboPrice.Name = "cboPrice";
            cboPrice.Size = new System.Drawing.Size(190, 28);
            cboPrice.TabIndex = 2;
            // 
            // dtpDate
            // 
            dtpDate.CustomFormat = "dd/MM/yyyy";
            dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpDate.Location = new System.Drawing.Point(365, 13);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new System.Drawing.Size(155, 27);
            dtpDate.TabIndex = 1;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new System.Drawing.Point(16, 13);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "🔍 Nhập tuyến đường, bến xe, biển số...";
            txtKeyword.Size = new System.Drawing.Size(335, 27);
            txtKeyword.TabIndex = 0;
            // 
            // dgvTrips
            // 
            dgvTrips.AllowUserToAddRows = false;
            dgvTrips.AllowUserToDeleteRows = false;
            dgvTrips.BackgroundColor = System.Drawing.Color.White;
            dgvTrips.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvTrips.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTrips.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvTrips.Location = new System.Drawing.Point(0, 124);
            dgvTrips.Name = "dgvTrips";
            dgvTrips.ReadOnly = true;
            dgvTrips.RowHeadersVisible = false;
            dgvTrips.RowHeadersWidth = 51;
            dgvTrips.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvTrips.Size = new System.Drawing.Size(920, 412);
            dgvTrips.TabIndex = 2;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = System.Drawing.Color.White;
            pnlFooter.Controls.Add(lblResultCount);
            pnlFooter.Controls.Add(flpActions);
            pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlFooter.Location = new System.Drawing.Point(0, 532);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            pnlFooter.Size = new System.Drawing.Size(920, 58);
            pnlFooter.TabIndex = 3;
            // 
            // flpActions
            // 
            flpActions.AutoSize = true;
            flpActions.BackColor = System.Drawing.Color.White;
            flpActions.Controls.Add(btnSelect);
            flpActions.Controls.Add(btnClose);
            flpActions.Dock = System.Windows.Forms.DockStyle.Right;
            flpActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            flpActions.Name = "flpActions";
            flpActions.Padding = new System.Windows.Forms.Padding(12, 10, 12, 8);
            flpActions.TabIndex = 1;
            flpActions.WrapContents = true;
            // 
            // btnClose
            // 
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
            btnClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnClose.IconSize = 18;
            btnClose.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(110, 38);
            btnClose.TabIndex = 1;
            btnClose.Text = " Đóng";
            btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = false;
            // 
            // btnSelect
            // 
            btnSelect.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnSelect.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSelect.FlatAppearance.BorderSize = 0;
            btnSelect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSelect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnSelect.ForeColor = System.Drawing.Color.White;
            btnSelect.IconChar = FontAwesome.Sharp.IconChar.Check;
            btnSelect.IconColor = System.Drawing.Color.White;
            btnSelect.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSelect.IconSize = 18;
            btnSelect.Margin = new System.Windows.Forms.Padding(0);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new System.Drawing.Size(170, 38);
            btnSelect.TabIndex = 0;
            btnSelect.Text = " Chọn chuyến này";
            btnSelect.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnSelect.UseVisualStyleBackColor = false;
            // 
            // lblResultCount
            // 
            lblResultCount.Dock = System.Windows.Forms.DockStyle.Fill;
            lblResultCount.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            lblResultCount.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblResultCount.Name = "lblResultCount";
            lblResultCount.TabIndex = 0;
            lblResultCount.Text = "Tìm thấy: 0 chuyến khả dụng";
            lblResultCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmSearchTrips
            // 
            AcceptButton = btnSelect;
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new System.Drawing.Size(920, 590);
            Controls.Add(dgvTrips);
            Controls.Add(pnlFooter);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            MinimumSize = new System.Drawing.Size(860, 500);
            Name = "FrmSearchTrips";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Tìm Kiếm Chuyến Xe";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrips).EndInit();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            flpActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}
