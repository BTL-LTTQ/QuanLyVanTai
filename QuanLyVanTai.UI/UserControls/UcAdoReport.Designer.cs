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
            components = new System.ComponentModel.Container();
            pnlTop = new System.Windows.Forms.Panel();
            flpFilter = new System.Windows.Forms.FlowLayoutPanel();
            lblFrom = new System.Windows.Forms.Label();
            dtpFrom = new System.Windows.Forms.DateTimePicker();
            lblTo = new System.Windows.Forms.Label();
            dtpTo = new System.Windows.Forms.DateTimePicker();
            btnLoad = new FontAwesome.Sharp.IconButton();
            progressBar = new System.Windows.Forms.ProgressBar();
            lblTitle = new System.Windows.Forms.Label();
            splitMain = new System.Windows.Forms.SplitContainer();
            grpMonthly = new System.Windows.Forms.GroupBox();
            dgvMonthly = BuildDgv();
            grpRoutes = new System.Windows.Forms.GroupBox();
            dgvRoutes = BuildDgv();
            pnlBottom = new System.Windows.Forms.Panel();
            lblTotal = new System.Windows.Forms.Label();
            lblNote = new System.Windows.Forms.Label();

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

            // ── pnlTop ──────────────────────────────────────────────────────
            pnlTop.BackColor = System.Drawing.Color.White;
            pnlTop.Controls.Add(flpFilter);
            pnlTop.Controls.Add(progressBar);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            pnlTop.Height = 96;
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new System.Windows.Forms.Padding(16, 10, 16, 4);

            lblTitle.AutoSize = false;
            lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblTitle.Height = 28;
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Báo Cáo Doanh Thu — ADO.NET thuần (SqlCommand / SqlDataReader / SqlDataAdapter)";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            flpFilter.BackColor = System.Drawing.Color.White;
            flpFilter.Controls.Add(lblFrom);
            flpFilter.Controls.Add(dtpFrom);
            flpFilter.Controls.Add(lblTo);
            flpFilter.Controls.Add(dtpTo);
            flpFilter.Controls.Add(btnLoad);
            flpFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            flpFilter.Name = "flpFilter";
            flpFilter.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            flpFilter.WrapContents = true;

            lblFrom.AutoSize = true;
            lblFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblFrom.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblFrom.Margin = new System.Windows.Forms.Padding(0, 10, 6, 3);
            lblFrom.Name = "lblFrom";
            lblFrom.Text = "Từ ngày:";

            dtpFrom.CustomFormat = "dd/MM/yyyy";
            dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpFrom.Margin = new System.Windows.Forms.Padding(0, 6, 16, 3);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Width = 130;

            lblTo.AutoSize = true;
            lblTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblTo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblTo.Margin = new System.Windows.Forms.Padding(0, 10, 6, 3);
            lblTo.Name = "lblTo";
            lblTo.Text = "Đến ngày:";

            dtpTo.CustomFormat = "dd/MM/yyyy";
            dtpTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpTo.Margin = new System.Windows.Forms.Padding(0, 6, 16, 3);
            dtpTo.Name = "dtpTo";
            dtpTo.Width = 130;

            btnLoad.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnLoad.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLoad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnLoad.ForeColor = System.Drawing.Color.White;
            btnLoad.IconChar = FontAwesome.Sharp.IconChar.Search;
            btnLoad.IconColor = System.Drawing.Color.White;
            btnLoad.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnLoad.IconSize = 18;
            btnLoad.ImageAlign = ContentAlignment.MiddleCenter;
            btnLoad.Margin = new System.Windows.Forms.Padding(0, 2, 6, 2);
            btnLoad.Name = "btnLoad";
            btnLoad.Padding = new System.Windows.Forms.Padding(8, 0, 10, 0);
            btnLoad.Size = new System.Drawing.Size(126, 38);
            btnLoad.Text = " Truy Vấn";
            btnLoad.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            btnLoad.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += BtnLoad_Click;

            progressBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            progressBar.Height = 4;
            progressBar.Name = "progressBar";
            progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            progressBar.Visible = false;

            // ── SplitContainer (trái = theo tháng, phải = theo tuyến) ────────
            splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            splitMain.Name = "splitMain";
            splitMain.Orientation = System.Windows.Forms.Orientation.Vertical;
            splitMain.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);

            // GroupBox trái
            grpMonthly.BackColor = System.Drawing.Color.White;
            grpMonthly.Controls.Add(dgvMonthly);
            grpMonthly.Dock = System.Windows.Forms.DockStyle.Fill;
            grpMonthly.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            grpMonthly.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            grpMonthly.Name = "grpMonthly";
            grpMonthly.Padding = new System.Windows.Forms.Padding(8);
            grpMonthly.Text = " Doanh thu theo Tháng  [SqlCommand + SqlDataReader] ";
            splitMain.Panel1.Controls.Add(grpMonthly);

            // GroupBox phải
            grpRoutes.BackColor = System.Drawing.Color.White;
            grpRoutes.Controls.Add(dgvRoutes);
            grpRoutes.Dock = System.Windows.Forms.DockStyle.Fill;
            grpRoutes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            grpRoutes.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            grpRoutes.Name = "grpRoutes";
            grpRoutes.Padding = new System.Windows.Forms.Padding(8);
            grpRoutes.Text = " Doanh thu theo Tuyến  [SqlDataAdapter + DataTable] ";
            splitMain.Panel2.Controls.Add(grpRoutes);

            // ── pnlBottom ────────────────────────────────────────────────────
            pnlBottom.BackColor = System.Drawing.Color.White;
            pnlBottom.Controls.Add(lblTotal);
            pnlBottom.Controls.Add(lblNote);
            pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlBottom.Height = 58;
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new System.Windows.Forms.Padding(16, 6, 16, 6);

            lblTotal.AutoSize = true;
            lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblTotal.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            lblTotal.Location = new System.Drawing.Point(16, 6);
            lblTotal.Name = "lblTotal";
            lblTotal.Text = "Tổng doanh thu (ADO.NET): —";

            lblNote.AutoSize = false;
            lblNote.Dock = System.Windows.Forms.DockStyle.Bottom;
            lblNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblNote.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblNote.Height = 22;
            lblNote.Name = "lblNote";
            lblNote.Text = "Nhấn \"Truy Vấn\" để nạp dữ liệu.";

            // ── Đưa vào UserControl ──────────────────────────────────────────
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            Controls.Add(splitMain);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
            Name = "UcAdoReport";
            Size = new System.Drawing.Size(960, 560);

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
