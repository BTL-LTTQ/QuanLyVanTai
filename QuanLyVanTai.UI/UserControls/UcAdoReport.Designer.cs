namespace QuanLyVanTai.UI.UserControls
{
    partial class UcAdoReport
    {
        private System.ComponentModel.IContainer components = null;

        // ── Controls ──────────────────────────────────────────────────────────
        private System.Windows.Forms.Panel      pnlTop;
        private System.Windows.Forms.Label      lblTitle;
        private System.Windows.Forms.FlowLayoutPanel flpFilter;
        private System.Windows.Forms.Label      lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label      lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private FontAwesome.Sharp.IconButton    btnLoad;
        private FontAwesome.Sharp.IconButton    btnCancelLoad;
        private System.Windows.Forms.ProgressBar progressBar;

        private System.Windows.Forms.SplitContainer splitMain;

        private System.Windows.Forms.GroupBox   grpMonthly;
        private System.Windows.Forms.DataGridView dgvMonthly;

        private System.Windows.Forms.GroupBox   grpRoutes;
        private System.Windows.Forms.DataGridView dgvRoutes;

        private System.Windows.Forms.Panel      pnlBottom;
        private System.Windows.Forms.Label      lblTotal;
        private System.Windows.Forms.Label      lblNote;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            flpFilter = new FlowLayoutPanel();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            btnLoad = new FontAwesome.Sharp.IconButton();
            btnCancelLoad = new FontAwesome.Sharp.IconButton();
            progressBar = new ProgressBar();
            lblTitle = new Label();
            splitMain = new SplitContainer();
            grpMonthly = new GroupBox();
            dgvMonthly = BuildDgv();
            grpRoutes = new GroupBox();
            dgvRoutes = BuildDgv();
            pnlBottom = new Panel();
            lblTotal = new Label();
            lblNote = new Label();
            pnlTop.SuspendLayout();
            flpFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            grpMonthly.SuspendLayout();
            grpRoutes.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(flpFilter);
            pnlTop.Controls.Add(progressBar);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(16, 10, 16, 4);
            pnlTop.Size = new Size(960, 96);
            pnlTop.TabIndex = 2;
            // 
            // flpFilter
            // 
            flpFilter.BackColor = Color.White;
            flpFilter.Controls.Add(lblFrom);
            flpFilter.Controls.Add(dtpFrom);
            flpFilter.Controls.Add(lblTo);
            flpFilter.Controls.Add(dtpTo);
            flpFilter.Controls.Add(btnLoad);
            flpFilter.Controls.Add(btnCancelLoad);
            flpFilter.Dock = DockStyle.Fill;
            flpFilter.Location = new Point(16, 38);
            flpFilter.Name = "flpFilter";
            flpFilter.Padding = new Padding(0, 6, 0, 0);
            flpFilter.Size = new Size(928, 50);
            flpFilter.TabIndex = 0;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Segoe UI", 9F);
            lblFrom.ForeColor = Color.FromArgb(71, 85, 105);
            lblFrom.Location = new Point(0, 16);
            lblFrom.Margin = new Padding(0, 10, 6, 3);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(65, 20);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "Từ ngày:";
            // 
            // dtpFrom
            // 
            dtpFrom.CustomFormat = "dd/MM/yyyy";
            dtpFrom.Font = new Font("Segoe UI", 9.5F);
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.Location = new Point(71, 12);
            dtpFrom.Margin = new Padding(0, 6, 16, 3);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(130, 29);
            dtpFrom.TabIndex = 1;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Segoe UI", 9F);
            lblTo.ForeColor = Color.FromArgb(71, 85, 105);
            lblTo.Location = new Point(217, 16);
            lblTo.Margin = new Padding(0, 10, 6, 3);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(75, 20);
            lblTo.TabIndex = 2;
            lblTo.Text = "Đến ngày:";
            // 
            // dtpTo
            // 
            dtpTo.CustomFormat = "dd/MM/yyyy";
            dtpTo.Font = new Font("Segoe UI", 9.5F);
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.Location = new Point(298, 12);
            dtpTo.Margin = new Padding(0, 6, 16, 3);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(130, 29);
            dtpTo.TabIndex = 3;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.FromArgb(37, 99, 235);
            btnLoad.Cursor = Cursors.Hand;
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLoad.ForeColor = Color.White;
            btnLoad.IconChar = FontAwesome.Sharp.IconChar.Search;
            btnLoad.IconColor = Color.White;
            btnLoad.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnLoad.IconSize = 18;
            btnLoad.Location = new Point(444, 8);
            btnLoad.Margin = new Padding(0, 2, 6, 2);
            btnLoad.Name = "btnLoad";
            btnLoad.Padding = new Padding(8, 0, 10, 0);
            btnLoad.Size = new Size(126, 37);
            btnLoad.TabIndex = 4;
            btnLoad.Text = " Truy Vấn";
            btnLoad.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += BtnLoad_Click;
            // 
            // btnCancelLoad
            // 
            btnCancelLoad.BackColor = Color.FromArgb(220, 38, 38);
            btnCancelLoad.Cursor = Cursors.Hand;
            btnCancelLoad.Enabled = false;
            btnCancelLoad.FlatAppearance.BorderSize = 0;
            btnCancelLoad.FlatStyle = FlatStyle.Flat;
            btnCancelLoad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelLoad.ForeColor = Color.White;
            btnCancelLoad.IconChar = FontAwesome.Sharp.IconChar.Stop;
            btnCancelLoad.IconColor = Color.White;
            btnCancelLoad.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCancelLoad.IconSize = 18;
            btnCancelLoad.Location = new Point(576, 8);
            btnCancelLoad.Margin = new Padding(0, 2, 6, 2);
            btnCancelLoad.Name = "btnCancelLoad";
            btnCancelLoad.Padding = new Padding(8, 0, 10, 0);
            btnCancelLoad.Size = new Size(110, 37);
            btnCancelLoad.TabIndex = 5;
            btnCancelLoad.Text = " Hủy";
            btnCancelLoad.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancelLoad.UseVisualStyleBackColor = false;
            // 
            // progressBar
            // 
            progressBar.Dock = DockStyle.Bottom;
            progressBar.Location = new Point(16, 88);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(928, 4);
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.TabIndex = 1;
            progressBar.Visible = false;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(16, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(928, 28);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Báo Cáo Doanh Thu — ADO.NET thuần (SqlCommand / SqlDataReader / SqlDataAdapter)";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 96);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(grpMonthly);
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(grpRoutes);
            splitMain.Size = new Size(960, 406);
            splitMain.SplitterDistance = 320;
            splitMain.TabIndex = 0;
            // 
            // grpMonthly
            // 
            grpMonthly.BackColor = Color.White;
            grpMonthly.Dock = DockStyle.Fill;
            grpMonthly.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpMonthly.ForeColor = Color.FromArgb(15, 23, 42);
            grpMonthly.Location = new Point(0, 0);
            grpMonthly.Name = "grpMonthly";
            grpMonthly.Padding = new Padding(8);
            grpMonthly.Size = new Size(320, 406);
            grpMonthly.TabIndex = 0;
            grpMonthly.TabStop = false;
            grpMonthly.Text = " Doanh thu theo Tháng  [SqlCommand + SqlDataReader] ";
            grpMonthly.Controls.Add(dgvMonthly);
            // 
            // grpRoutes
            // 
            grpRoutes.BackColor = Color.White;
            grpRoutes.Dock = DockStyle.Fill;
            grpRoutes.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpRoutes.ForeColor = Color.FromArgb(15, 23, 42);
            grpRoutes.Location = new Point(0, 0);
            grpRoutes.Name = "grpRoutes";
            grpRoutes.Padding = new Padding(8);
            grpRoutes.Size = new Size(636, 406);
            grpRoutes.TabIndex = 0;
            grpRoutes.TabStop = false;
            grpRoutes.Text = " Doanh thu theo Tuyến  [SqlDataAdapter + DataTable] ";
            grpRoutes.Controls.Add(dgvRoutes);
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.White;
            pnlBottom.Controls.Add(lblTotal);
            pnlBottom.Controls.Add(lblNote);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 502);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(16, 6, 16, 6);
            pnlBottom.Size = new Size(960, 58);
            pnlBottom.TabIndex = 1;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(16, 185, 129);
            lblTotal.Location = new Point(16, 6);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(256, 23);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Tổng doanh thu (ADO.NET): —";
            // 
            // lblNote
            // 
            lblNote.Dock = DockStyle.Bottom;
            lblNote.Font = new Font("Segoe UI", 8.5F);
            lblNote.ForeColor = Color.FromArgb(71, 85, 105);
            lblNote.Location = new Point(16, 30);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(928, 22);
            lblNote.TabIndex = 1;
            lblNote.Text = "Nhấn \"Truy Vấn\" để nạp dữ liệu.";
            // 
            // UcAdoReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(splitMain);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
            Name = "UcAdoReport";
            Size = new Size(960, 560);
            pnlTop.ResumeLayout(false);
            flpFilter.ResumeLayout(false);
            flpFilter.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            grpMonthly.ResumeLayout(false);
            grpRoutes.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            ResumeLayout(false);
        }

        /// <summary>Tạo DataGridView chuẩn style dùng lại cho cả hai bảng.</summary>
        private static System.Windows.Forms.DataGridView BuildDgv()
        {
            var dgv = new System.Windows.Forms.DataGridView
            {
                Dock                  = System.Windows.Forms.DockStyle.Fill,
                ReadOnly              = true,
                AutoSizeColumnsMode   = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows    = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible     = false,
                SelectionMode         = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor       = System.Drawing.Color.White,
                BorderStyle           = System.Windows.Forms.BorderStyle.None,
                GridColor             = System.Drawing.Color.FromArgb(226, 232, 240),
                Font                  = new System.Drawing.Font("Segoe UI", 9F)
            };

            Core.Configs.ThemeConfig.StyleDataGridView(dgv, rowHeight: 34, headerHeight: 38);
            return dgv;
        }
    }
}
