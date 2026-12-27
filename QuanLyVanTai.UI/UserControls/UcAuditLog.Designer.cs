namespace QuanLyVanTai.UI.UserControls
{
    partial class UcAuditLog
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlFilter = new Panel();
            flpFilter = new FlowLayoutPanel();
            label1 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label2 = new Label();
            dateTimePicker2 = new DateTimePicker();
            label3 = new Label();
            comboBox1 = new ComboBox();
            btnTimKiem = new FontAwesome.Sharp.IconButton();
            pnlGridHost = new Panel();
            dgvAuditLog = new DataGridView();
            colThoiGian = new DataGridViewTextBoxColumn();
            colNguoiDung = new DataGridViewTextBoxColumn();
            colVaiTro = new DataGridViewTextBoxColumn();
            colHanhDong = new DataGridViewTextBoxColumn();
            colDoiTuong = new DataGridViewTextBoxColumn();
            colDiaChiIP = new DataGridViewTextBoxColumn();
            pnlActions = new FlowLayoutPanel();
            btnXuat = new FontAwesome.Sharp.IconButton();
            pnlPagination = new FlowLayoutPanel();
            lblPageInfo = new Label();
            btnPrevPage = new FontAwesome.Sharp.IconButton();
            btnNextPage = new FontAwesome.Sharp.IconButton();
            pnlFilter.SuspendLayout();
            flpFilter.SuspendLayout();
            pnlGridHost.SuspendLayout();
            pnlPagination.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAuditLog).BeginInit();
            pnlActions.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFilter
            // 
            pnlFilter.BackColor = Color.White;
            pnlFilter.Controls.Add(flpFilter);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(0, 0);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Padding = new Padding(16, 12, 16, 12);
            pnlFilter.Size = new Size(960, 68);
            pnlFilter.TabIndex = 0;
            // 
            // flpFilter
            // 
            flpFilter.BackColor = Color.White;
            flpFilter.Controls.Add(label1);
            flpFilter.Controls.Add(dateTimePicker1);
            flpFilter.Controls.Add(label2);
            flpFilter.Controls.Add(dateTimePicker2);
            flpFilter.Controls.Add(label3);
            flpFilter.Controls.Add(comboBox1);
            flpFilter.Controls.Add(btnTimKiem);
            flpFilter.Dock = DockStyle.Fill;
            flpFilter.Location = new Point(16, 12);
            flpFilter.Name = "flpFilter";
            flpFilter.Size = new Size(928, 44);
            flpFilter.TabIndex = 0;
            flpFilter.WrapContents = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F);
            label1.ForeColor = Color.FromArgb(71, 85, 105);
            label1.Location = new Point(0, 12);
            label1.Margin = new Padding(0, 12, 6, 3);
            label1.Name = "label1";
            label1.Size = new Size(62, 20);
            label1.TabIndex = 0;
            label1.Text = "Từ ngày:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
            dateTimePicker1.Font = new Font("Segoe UI", 9.5F);
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(68, 8);
            dateTimePicker1.Margin = new Padding(0, 8, 16, 3);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(140, 29);
            dateTimePicker1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.ForeColor = Color.FromArgb(71, 85, 105);
            label2.Location = new Point(224, 12);
            label2.Margin = new Padding(0, 12, 6, 3);
            label2.Name = "label2";
            label2.Size = new Size(72, 20);
            label2.TabIndex = 2;
            label2.Text = "Đến ngày:";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.CustomFormat = "dd/MM/yyyy";
            dateTimePicker2.Font = new Font("Segoe UI", 9.5F);
            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.Location = new Point(302, 8);
            dateTimePicker2.Margin = new Padding(0, 8, 16, 3);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(140, 29);
            dateTimePicker2.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.ForeColor = Color.FromArgb(71, 85, 105);
            label3.Location = new Point(458, 12);
            label3.Margin = new Padding(0, 12, 6, 3);
            label3.Name = "label3";
            label3.Size = new Size(89, 20);
            label3.TabIndex = 4;
            label3.Text = "Người dùng:";
            label3.Click += label3_Click;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Segoe UI", 9.5F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(553, 8);
            comboBox1.Margin = new Padding(0, 8, 16, 3);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(160, 29);
            comboBox1.TabIndex = 5;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(234, 88, 12);
            btnTimKiem.Cursor = Cursors.Hand;
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.IconChar = FontAwesome.Sharp.IconChar.Search;
            btnTimKiem.IconColor = Color.White;
            btnTimKiem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnTimKiem.IconSize = 18;
            btnTimKiem.ImageAlign = ContentAlignment.MiddleCenter;
            btnTimKiem.Location = new Point(729, 3);
            btnTimKiem.Margin = new Padding(0, 3, 6, 3);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Padding = new Padding(8, 0, 10, 0);
            btnTimKiem.Size = new Size(124, 38);
            btnTimKiem.TabIndex = 6;
            btnTimKiem.Text = " Tìm kiếm";
            btnTimKiem.TextAlign = ContentAlignment.MiddleCenter;
            btnTimKiem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // pnlGridHost
            // 
            pnlGridHost.BackColor = Color.FromArgb(248, 250, 252);
            pnlGridHost.Controls.Add(dgvAuditLog);
            pnlGridHost.Controls.Add(pnlPagination);
            pnlGridHost.Dock = DockStyle.Fill;
            pnlGridHost.Location = new Point(0, 68);
            pnlGridHost.Name = "pnlGridHost";
            pnlGridHost.Padding = new Padding(16, 12, 16, 12);
            pnlGridHost.Size = new Size(960, 561);
            pnlGridHost.TabIndex = 1;
            // 
            // dgvAuditLog
            // 
            dgvAuditLog.AllowUserToAddRows = false;
            dgvAuditLog.AllowUserToDeleteRows = false;
            dgvAuditLog.AllowUserToResizeColumns = false;
            dgvAuditLog.AllowUserToResizeRows = false;
            dgvAuditLog.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvAuditLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAuditLog.BackgroundColor = Color.White;
            dgvAuditLog.BorderStyle = BorderStyle.None;
            dgvAuditLog.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvAuditLog.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvAuditLog.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvAuditLog.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvAuditLog.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvAuditLog.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgvAuditLog.ColumnHeadersHeight = 46;
            dgvAuditLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAuditLog.Columns.AddRange(new DataGridViewColumn[] { colThoiGian, colNguoiDung, colVaiTro, colHanhDong, colDoiTuong, colDiaChiIP });
            dgvAuditLog.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvAuditLog.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 237, 213);
            dgvAuditLog.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvAuditLog.Dock = DockStyle.Fill;
            dgvAuditLog.EnableHeadersVisualStyles = false;
            dgvAuditLog.GridColor = Color.FromArgb(226, 232, 240);
            dgvAuditLog.Location = new Point(16, 12);
            dgvAuditLog.MultiSelect = false;
            dgvAuditLog.Name = "dgvAuditLog";
            dgvAuditLog.ReadOnly = true;
            dgvAuditLog.RowHeadersVisible = false;
            dgvAuditLog.RowHeadersWidth = 51;
            dgvAuditLog.RowTemplate.Height = 36;
            dgvAuditLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAuditLog.Size = new Size(928, 537);
            dgvAuditLog.TabIndex = 0;
            // 
            // colThoiGian
            // 
            colThoiGian.FillWeight = 16F;
            colThoiGian.HeaderText = "Thời Gian";
            colThoiGian.MinimumWidth = 110;
            colThoiGian.Name = "colThoiGian";
            // 
            // colNguoiDung
            // 
            colNguoiDung.FillWeight = 14F;
            colNguoiDung.HeaderText = "Người Dùng";
            colNguoiDung.MinimumWidth = 95;
            colNguoiDung.Name = "colNguoiDung";
            // 
            // colVaiTro
            // 
            colVaiTro.FillWeight = 12F;
            colVaiTro.HeaderText = "Vai Trò";
            colVaiTro.MinimumWidth = 85;
            colVaiTro.Name = "colVaiTro";
            // 
            // colHanhDong
            // 
            colHanhDong.FillWeight = 15F;
            colHanhDong.HeaderText = "Hành Động";
            colHanhDong.MinimumWidth = 100;
            colHanhDong.Name = "colHanhDong";
            // 
            // colDoiTuong
            // 
            colDoiTuong.FillWeight = 31F;
            colDoiTuong.HeaderText = "Đối Tượng";
            colDoiTuong.MinimumWidth = 160;
            colDoiTuong.Name = "colDoiTuong";
            // 
            // colDiaChiIP
            // 
            colDiaChiIP.FillWeight = 12F;
            colDiaChiIP.HeaderText = "IP";
            colDiaChiIP.MinimumWidth = 85;
            colDiaChiIP.Name = "colDiaChiIP";
            // 
            // pnlPagination
            // 
            pnlPagination.BackColor = Color.FromArgb(248, 250, 252);
            pnlPagination.Controls.Add(btnNextPage);
            pnlPagination.Controls.Add(lblPageInfo);
            pnlPagination.Controls.Add(btnPrevPage);
            pnlPagination.Dock = DockStyle.Bottom;
            pnlPagination.FlowDirection = FlowDirection.RightToLeft;
            pnlPagination.Location = new Point(16, 503);
            pnlPagination.Name = "pnlPagination";
            pnlPagination.Padding = new Padding(0, 7, 0, 7);
            pnlPagination.Size = new Size(928, 46);
            pnlPagination.TabIndex = 1;
            pnlPagination.WrapContents = false;
            // 
            // lblPageInfo
            // 
            lblPageInfo.AutoSize = true;
            lblPageInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPageInfo.ForeColor = Color.FromArgb(71, 85, 105);
            lblPageInfo.Margin = new Padding(8, 6, 8, 0);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.TabIndex = 1;
            lblPageInfo.Text = "Trang 1/1 • 0 bản ghi";
            // 
            // btnPrevPage
            // 
            btnPrevPage.BackColor = Color.White;
            btnPrevPage.Cursor = Cursors.Hand;
            btnPrevPage.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnPrevPage.FlatStyle = FlatStyle.Flat;
            btnPrevPage.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnPrevPage.ForeColor = Color.FromArgb(71, 85, 105);
            btnPrevPage.IconChar = FontAwesome.Sharp.IconChar.ChevronLeft;
            btnPrevPage.IconColor = Color.FromArgb(71, 85, 105);
            btnPrevPage.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnPrevPage.IconSize = 16;
            btnPrevPage.Name = "btnPrevPage";
            btnPrevPage.Padding = new Padding(6, 0, 8, 0);
            btnPrevPage.Size = new Size(118, 32);
            btnPrevPage.TabIndex = 2;
            btnPrevPage.Text = " Trang trước";
            btnPrevPage.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPrevPage.UseVisualStyleBackColor = false;
            // 
            // btnNextPage
            // 
            btnNextPage.BackColor = Color.White;
            btnNextPage.Cursor = Cursors.Hand;
            btnNextPage.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnNextPage.FlatStyle = FlatStyle.Flat;
            btnNextPage.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnNextPage.ForeColor = Color.FromArgb(71, 85, 105);
            btnNextPage.IconChar = FontAwesome.Sharp.IconChar.ChevronRight;
            btnNextPage.IconColor = Color.FromArgb(71, 85, 105);
            btnNextPage.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnNextPage.IconSize = 16;
            btnNextPage.Margin = new Padding(6, 0, 0, 0);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Padding = new Padding(6, 0, 8, 0);
            btnNextPage.Size = new Size(112, 32);
            btnNextPage.TabIndex = 0;
            btnNextPage.Text = " Trang sau";
            btnNextPage.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNextPage.UseVisualStyleBackColor = false;
            // 
            // pnlActions
            // 
            pnlActions.BackColor = Color.White;
            pnlActions.Controls.Add(btnXuat);
            pnlActions.Dock = DockStyle.Bottom;
            pnlActions.FlowDirection = FlowDirection.RightToLeft;
            pnlActions.Location = new Point(0, 629);
            pnlActions.Name = "pnlActions";
            pnlActions.Padding = new Padding(12, 10, 12, 8);
            pnlActions.Size = new Size(960, 58);
            pnlActions.TabIndex = 2;
            pnlActions.WrapContents = true;
            // 
            // btnXuat
            // 
            btnXuat.BackColor = Color.White;
            btnXuat.Cursor = Cursors.Hand;
            btnXuat.FlatAppearance.BorderColor = Color.FromArgb(253, 186, 116);
            btnXuat.FlatAppearance.BorderSize = 1;
            btnXuat.FlatStyle = FlatStyle.Flat;
            btnXuat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXuat.ForeColor = Color.FromArgb(234, 88, 12);
            btnXuat.IconChar = FontAwesome.Sharp.IconChar.FileExport;
            btnXuat.IconColor = Color.FromArgb(234, 88, 12);
            btnXuat.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnXuat.IconSize = 18;
            btnXuat.ImageAlign = ContentAlignment.MiddleCenter;
            btnXuat.Location = new Point(812, 10);
            btnXuat.Margin = new Padding(4, 0, 4, 0);
            btnXuat.Name = "btnXuat";
            btnXuat.Padding = new Padding(8, 0, 10, 0);
            btnXuat.Size = new Size(132, 38);
            btnXuat.TabIndex = 0;
            btnXuat.Text = " Xuất Excel";
            btnXuat.TextAlign = ContentAlignment.MiddleCenter;
            btnXuat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXuat.UseVisualStyleBackColor = false;
            // 
            // UcAuditLog
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(pnlGridHost);
            Controls.Add(pnlActions);
            Controls.Add(pnlFilter);
            Font = new Font("Segoe UI", 9F);
            Name = "UcAuditLog";
            Size = new Size(960, 687);
            pnlFilter.ResumeLayout(false);
            flpFilter.ResumeLayout(false);
            flpFilter.PerformLayout();
            pnlGridHost.ResumeLayout(false);
            pnlPagination.ResumeLayout(false);
            pnlPagination.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAuditLog).EndInit();
            pnlActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFilter;
        private FlowLayoutPanel flpFilter;
        private Label label1;
        private Label label2;
        private Label label3;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private ComboBox comboBox1;
        private FontAwesome.Sharp.IconButton btnTimKiem;
        private Panel pnlGridHost;
        private DataGridView dgvAuditLog;
        private FlowLayoutPanel pnlPagination;
        private Label lblPageInfo;
        private FontAwesome.Sharp.IconButton btnPrevPage;
        private FontAwesome.Sharp.IconButton btnNextPage;
        private DataGridViewTextBoxColumn colThoiGian;
        private DataGridViewTextBoxColumn colNguoiDung;
        private DataGridViewTextBoxColumn colVaiTro;
        private DataGridViewTextBoxColumn colHanhDong;
        private DataGridViewTextBoxColumn colDoiTuong;
        private DataGridViewTextBoxColumn colDiaChiIP;
        private FlowLayoutPanel pnlActions;
        private FontAwesome.Sharp.IconButton btnXuat;
    }
}
