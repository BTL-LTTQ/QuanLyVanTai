namespace QuanLyVanTai.UI.UserControls
{
    partial class UcManagePromotion
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlHeader = new System.Windows.Forms.Panel();
            lblHeaderTitle = new System.Windows.Forms.Label();
            pnlStats = new System.Windows.Forms.Panel();
            pnlToolbar = new System.Windows.Forms.Panel();
            txtKeyword = new System.Windows.Forms.TextBox();
            cboTrangThai = new System.Windows.Forms.ComboBox();
            pnlActions = new System.Windows.Forms.FlowLayoutPanel();
            btnThemKhuyenMai = new FontAwesome.Sharp.IconButton();
            pnlGrid = new System.Windows.Forms.Panel();
            pnlGridCard = new System.Windows.Forms.Panel();
            dgvKhuyenMai = new System.Windows.Forms.DataGridView();
            colTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colGiaTri = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colThoiGian = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ColTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colThaoTac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvKhuyenMai).BeginInit();
            pnlHeader.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlActions.SuspendLayout();
            pnlGrid.SuspendLayout();
            pnlGridCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = System.Drawing.Color.White;
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new System.Windows.Forms.Padding(20, 12, 20, 8);
            pnlHeader.Size = new System.Drawing.Size(1200, 50);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblHeaderTitle.Location = new System.Drawing.Point(20, 12);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new System.Drawing.Size(1160, 30);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "🎁 QUẢN LÝ CHƯƠNG TRÌNH KHUYẾN MÃI";
            lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlStats
            // 
            pnlStats.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            pnlStats.Dock = System.Windows.Forms.DockStyle.Top;
            pnlStats.Location = new System.Drawing.Point(0, 50);
            pnlStats.Name = "pnlStats";
            pnlStats.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            pnlStats.Size = new System.Drawing.Size(1200, 80);
            pnlStats.TabIndex = 1;
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = System.Drawing.Color.White;
            pnlToolbar.Controls.Add(cboTrangThai);
            pnlToolbar.Controls.Add(txtKeyword);
            pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            pnlToolbar.Location = new System.Drawing.Point(0, 130);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            pnlToolbar.Size = new System.Drawing.Size(1200, 56);
            pnlToolbar.TabIndex = 2;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new System.Drawing.Point(15, 12);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "🔍 Tên chương trình khuyến mãi...";
            txtKeyword.Size = new System.Drawing.Size(260, 27);
            txtKeyword.TabIndex = 0;
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang áp dụng", "Đã kết thúc" });
            cboTrangThai.Location = new System.Drawing.Point(285, 12);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new System.Drawing.Size(170, 28);
            cboTrangThai.TabIndex = 1;
            // 
            // pnlActions
            // 
            pnlActions.BackColor = System.Drawing.Color.White;
            pnlActions.Controls.Add(btnThemKhuyenMai);
            pnlActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            pnlActions.Location = new System.Drawing.Point(0, 642);
            pnlActions.Name = "pnlActions";
            pnlActions.Padding = new System.Windows.Forms.Padding(12, 10, 12, 8);
            pnlActions.Size = new System.Drawing.Size(1200, 58);
            pnlActions.TabIndex = 4;
            pnlActions.WrapContents = true;
            // 
            // btnThemKhuyenMai
            // 
            btnThemKhuyenMai.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            btnThemKhuyenMai.Cursor = System.Windows.Forms.Cursors.Hand;
            btnThemKhuyenMai.FlatAppearance.BorderSize = 0;
            btnThemKhuyenMai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnThemKhuyenMai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnThemKhuyenMai.ForeColor = System.Drawing.Color.White;
            btnThemKhuyenMai.IconChar = FontAwesome.Sharp.IconChar.Plus;
            btnThemKhuyenMai.IconColor = System.Drawing.Color.White;
            btnThemKhuyenMai.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnThemKhuyenMai.IconSize = 18;
            btnThemKhuyenMai.ImageAlign = ContentAlignment.MiddleCenter;
            btnThemKhuyenMai.Location = new System.Drawing.Point(998, 10);
            btnThemKhuyenMai.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            btnThemKhuyenMai.Name = "btnThemKhuyenMai";
            btnThemKhuyenMai.Padding = new System.Windows.Forms.Padding(8, 0, 10, 0);
            btnThemKhuyenMai.Size = new System.Drawing.Size(190, 38);
            btnThemKhuyenMai.TabIndex = 0;
            btnThemKhuyenMai.Text = " Thêm khuyến mãi";
            btnThemKhuyenMai.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnThemKhuyenMai.UseVisualStyleBackColor = false;
            // 
            // pnlGrid
            // 
            pnlGrid.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            pnlGrid.Controls.Add(pnlGridCard);
            pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlGrid.Location = new System.Drawing.Point(0, 186);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new System.Windows.Forms.Padding(12);
            pnlGrid.Size = new System.Drawing.Size(1200, 514);
            pnlGrid.TabIndex = 3;
            // 
            // pnlGridCard
            // 
            pnlGridCard.BackColor = System.Drawing.Color.White;
            pnlGridCard.Controls.Add(dgvKhuyenMai);
            pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlGridCard.Location = new System.Drawing.Point(12, 12);
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Padding = new System.Windows.Forms.Padding(8);
            pnlGridCard.Size = new System.Drawing.Size(1176, 490);
            pnlGridCard.TabIndex = 0;
            // 
            // dgvKhuyenMai
            // 
            dgvKhuyenMai.AllowUserToAddRows = false;
            dgvKhuyenMai.AllowUserToDeleteRows = false;
            dgvKhuyenMai.AllowUserToResizeRows = false;
            dgvKhuyenMai.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhuyenMai.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKhuyenMai.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colTen, colLoai, colGiaTri, colThoiGian, ColTrangThai, colThaoTac });
            dgvKhuyenMai.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvKhuyenMai.Location = new System.Drawing.Point(8, 8);
            dgvKhuyenMai.MultiSelect = false;
            dgvKhuyenMai.Name = "dgvKhuyenMai";
            dgvKhuyenMai.ReadOnly = true;
            dgvKhuyenMai.RowHeadersVisible = false;
            dgvKhuyenMai.RowHeadersWidth = 51;
            dgvKhuyenMai.RowTemplate.Height = 42;
            dgvKhuyenMai.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvKhuyenMai.Size = new System.Drawing.Size(1160, 474);
            dgvKhuyenMai.TabIndex = 0;
            dgvKhuyenMai.CellMouseClick += dgvKhuyenMai_CellMouseClick;
            dgvKhuyenMai.CellPainting += dgvKhuyenMai_CellPainting;
            // 
            // colTen
            // 
            colTen.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            colTen.HeaderText = "Tên Khuyến Mãi";
            colTen.MinimumWidth = 140;
            colTen.Name = "colTen";
            colTen.Width = 125;
            // 
            // colLoai
            // 
            colLoai.HeaderText = "Loại";
            colLoai.MinimumWidth = 100;
            colLoai.Name = "colLoai";
            colLoai.Width = 125;
            // 
            // colGiaTri
            // 
            colGiaTri.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            colGiaTri.HeaderText = "Giá trị";
            colGiaTri.MinimumWidth = 80;
            colGiaTri.Name = "colGiaTri";
            colGiaTri.Width = 125;
            // 
            // colThoiGian
            // 
            colThoiGian.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            colThoiGian.HeaderText = "Thời Gian";
            colThoiGian.MinimumWidth = 180;
            colThoiGian.Name = "colThoiGian";
            colThoiGian.Width = 125;
            // 
            // ColTrangThai
            // 
            ColTrangThai.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            ColTrangThai.HeaderText = "Trạng Thái";
            ColTrangThai.MinimumWidth = 110;
            ColTrangThai.Name = "ColTrangThai";
            ColTrangThai.Width = 125;
            // 
            // colThaoTac
            // 
            colThaoTac.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            colThaoTac.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            colThaoTac.HeaderText = "Thao Tác";
            colThaoTac.MinimumWidth = 120;
            colThaoTac.Name = "colThaoTac";
            colThaoTac.Width = 130;
            // 
            // UcManagePromotion
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            Controls.Add(pnlGrid);
            Controls.Add(pnlActions);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlStats);
            Controls.Add(pnlHeader);
            Name = "UcManagePromotion";
            Size = new System.Drawing.Size(1200, 700);
            ((System.ComponentModel.ISupportInitialize)dgvKhuyenMai).EndInit();
            pnlGridCard.ResumeLayout(false);
            pnlGrid.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.FlowLayoutPanel pnlActions;
        private FontAwesome.Sharp.IconButton btnThemKhuyenMai;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.Panel pnlGridCard;
        private System.Windows.Forms.DataGridView dgvKhuyenMai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiaTri;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThoiGian;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTrangThai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThaoTac;
    }
}
