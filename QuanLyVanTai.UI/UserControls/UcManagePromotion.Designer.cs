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
            btnThemKhuyenMai = new FontAwesome.Sharp.IconButton();
            splitMain = new System.Windows.Forms.SplitContainer();
            dgvKhuyenMai = new System.Windows.Forms.DataGridView();
            colMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colGiaTri = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colThoiGian = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ColTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            pnlDetail = new System.Windows.Forms.Panel();
            lblDetailTitle = new System.Windows.Forms.Label();
            lblDetailMa = new System.Windows.Forms.Label();
            txtDetailMa = new System.Windows.Forms.TextBox();
            lblDetailTen = new System.Windows.Forms.Label();
            txtDetailTen = new System.Windows.Forms.TextBox();
            lblDetailLoai = new System.Windows.Forms.Label();
            cboDetailLoai = new System.Windows.Forms.ComboBox();
            lblDetailGiaTri = new System.Windows.Forms.Label();
            txtDetailGiaTri = new System.Windows.Forms.TextBox();
            lblDetailTuNgay = new System.Windows.Forms.Label();
            dtpDetailTuNgay = new System.Windows.Forms.DateTimePicker();
            lblDetailDenNgay = new System.Windows.Forms.Label();
            dtpDetailDenNgay = new System.Windows.Forms.DateTimePicker();
            lblDetailTrangThai = new System.Windows.Forms.Label();
            cboDetailTrangThai = new System.Windows.Forms.ComboBox();
            flpDetailActions = new System.Windows.Forms.FlowLayoutPanel();
            btnSua = new FontAwesome.Sharp.IconButton();
            btnLuu = new FontAwesome.Sharp.IconButton();
            btnHuy = new FontAwesome.Sharp.IconButton();
            btnXoa = new FontAwesome.Sharp.IconButton();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhuyenMai).BeginInit();
            pnlHeader.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlDetail.SuspendLayout();
            flpDetailActions.SuspendLayout();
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
            pnlToolbar.Controls.Add(btnThemKhuyenMai);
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
            btnThemKhuyenMai.IconSize = 16;
            btnThemKhuyenMai.Location = new System.Drawing.Point(475, 10);
            btnThemKhuyenMai.Name = "btnThemKhuyenMai";
            btnThemKhuyenMai.Size = new System.Drawing.Size(190, 32);
            btnThemKhuyenMai.TabIndex = 2;
            btnThemKhuyenMai.Text = " Thêm khuyến mãi";
            btnThemKhuyenMai.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnThemKhuyenMai.UseVisualStyleBackColor = false;
            // 
            // splitMain
            // 
            splitMain.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            splitMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            splitMain.Location = new System.Drawing.Point(0, 186);
            splitMain.Name = "splitMain";
            splitMain.Panel1MinSize = 450;
            splitMain.Panel2MinSize = 380;
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(dgvKhuyenMai);
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(pnlDetail);
            splitMain.Size = new System.Drawing.Size(1200, 514);
            splitMain.SplitterDistance = 750;
            splitMain.SplitterWidth = 6;
            splitMain.TabIndex = 3;
            // 
            // dgvKhuyenMai
            // 
            dgvKhuyenMai.AllowUserToAddRows = false;
            dgvKhuyenMai.AllowUserToDeleteRows = false;
            dgvKhuyenMai.AllowUserToResizeRows = false;
            dgvKhuyenMai.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhuyenMai.BackgroundColor = System.Drawing.Color.White;
            dgvKhuyenMai.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvKhuyenMai.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKhuyenMai.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colMa, colTen, colLoai, colGiaTri, colThoiGian, ColTrangThai });
            dgvKhuyenMai.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvKhuyenMai.Location = new System.Drawing.Point(0, 0);
            dgvKhuyenMai.MultiSelect = false;
            dgvKhuyenMai.Name = "dgvKhuyenMai";
            dgvKhuyenMai.ReadOnly = true;
            dgvKhuyenMai.RowHeadersVisible = false;
            dgvKhuyenMai.RowHeadersWidth = 51;
            dgvKhuyenMai.RowTemplate.Height = 42;
            dgvKhuyenMai.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvKhuyenMai.Size = new System.Drawing.Size(750, 514);
            dgvKhuyenMai.TabIndex = 0;
            // 
            // colMa
            //
            colMa.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            colMa.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            colMa.HeaderText = "Mã";
            colMa.MinimumWidth = 100;
            colMa.Name = "colMa";
            colMa.Width = 110;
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
            // pnlDetail
            // 
            pnlDetail.AutoScroll = true;
            pnlDetail.BackColor = System.Drawing.Color.White;
            pnlDetail.Controls.Add(flpDetailActions);
            pnlDetail.Controls.Add(cboDetailTrangThai);
            pnlDetail.Controls.Add(lblDetailTrangThai);
            pnlDetail.Controls.Add(dtpDetailDenNgay);
            pnlDetail.Controls.Add(lblDetailDenNgay);
            pnlDetail.Controls.Add(dtpDetailTuNgay);
            pnlDetail.Controls.Add(lblDetailTuNgay);
            pnlDetail.Controls.Add(txtDetailGiaTri);
            pnlDetail.Controls.Add(lblDetailGiaTri);
            pnlDetail.Controls.Add(cboDetailLoai);
            pnlDetail.Controls.Add(lblDetailLoai);
            pnlDetail.Controls.Add(txtDetailMa);
            pnlDetail.Controls.Add(lblDetailMa);
            pnlDetail.Controls.Add(txtDetailTen);
            pnlDetail.Controls.Add(lblDetailTen);
            pnlDetail.Controls.Add(lblDetailTitle);
            pnlDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlDetail.Location = new System.Drawing.Point(0, 0);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Padding = new System.Windows.Forms.Padding(18);
            pnlDetail.Size = new System.Drawing.Size(444, 514);
            pnlDetail.TabIndex = 0;
            // 
            // lblDetailTitle
            // 
            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblDetailTitle.Location = new System.Drawing.Point(18, 15);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new System.Drawing.Size(180, 25);
            lblDetailTitle.TabIndex = 0;
            lblDetailTitle.Text = "CHI TIẾT KHUYẾN MÃI";
            // 
            // lblDetailMa
            //
            lblDetailMa.AutoSize = true;
            lblDetailMa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblDetailMa.Location = new System.Drawing.Point(18, 50);
            lblDetailMa.Name = "lblDetailMa";
            lblDetailMa.Size = new System.Drawing.Size(120, 20);
            lblDetailMa.TabIndex = 14;
            lblDetailMa.Text = "Mã Khuyến Mãi *:";
            //
            // txtDetailMa
            //
            txtDetailMa.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            txtDetailMa.Location = new System.Drawing.Point(18, 72);
            txtDetailMa.MaxLength = 30;
            txtDetailMa.Name = "txtDetailMa";
            txtDetailMa.PlaceholderText = "VD: TET2026";
            txtDetailMa.Size = new System.Drawing.Size(160, 27);
            txtDetailMa.TabIndex = 15;
            //
            // lblDetailTen
            //
            lblDetailTen.AutoSize = true;
            lblDetailTen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblDetailTen.Location = new System.Drawing.Point(18, 110);
            lblDetailTen.Name = "lblDetailTen";
            lblDetailTen.Size = new System.Drawing.Size(150, 20);
            lblDetailTen.TabIndex = 1;
            lblDetailTen.Text = "Tên Chương Trình *:";
            // 
            // txtDetailTen
            // 
            txtDetailTen.Location = new System.Drawing.Point(18, 132);
            txtDetailTen.Name = "txtDetailTen";
            txtDetailTen.PlaceholderText = "VD: Giảm 20% vé Tết";
            txtDetailTen.Size = new System.Drawing.Size(330, 27);
            txtDetailTen.TabIndex = 2;
            // 
            // lblDetailLoai
            // 
            lblDetailLoai.AutoSize = true;
            lblDetailLoai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblDetailLoai.Location = new System.Drawing.Point(18, 170);
            lblDetailLoai.Name = "lblDetailLoai";
            lblDetailLoai.Size = new System.Drawing.Size(130, 20);
            lblDetailLoai.TabIndex = 3;
            lblDetailLoai.Text = "Loại Khuyến Mãi *:";
            // 
            // cboDetailLoai
            // 
            cboDetailLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboDetailLoai.FormattingEnabled = true;
            cboDetailLoai.Items.AddRange(new object[] { "Giảm giá %", "Giảm giá tiền" });
            cboDetailLoai.Location = new System.Drawing.Point(18, 192);
            cboDetailLoai.Name = "cboDetailLoai";
            cboDetailLoai.Size = new System.Drawing.Size(330, 28);
            cboDetailLoai.TabIndex = 4;
            // 
            // lblDetailGiaTri
            // 
            lblDetailGiaTri.AutoSize = true;
            lblDetailGiaTri.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblDetailGiaTri.Location = new System.Drawing.Point(18, 230);
            lblDetailGiaTri.Name = "lblDetailGiaTri";
            lblDetailGiaTri.Size = new System.Drawing.Size(90, 20);
            lblDetailGiaTri.TabIndex = 5;
            lblDetailGiaTri.Text = "Giá Trị *:";
            // 
            // txtDetailGiaTri
            // 
            txtDetailGiaTri.Location = new System.Drawing.Point(18, 252);
            txtDetailGiaTri.Name = "txtDetailGiaTri";
            txtDetailGiaTri.PlaceholderText = "VD: 10% hoặc 50.000đ";
            txtDetailGiaTri.Size = new System.Drawing.Size(160, 27);
            txtDetailGiaTri.TabIndex = 6;
            // 
            // lblDetailTuNgay
            // 
            lblDetailTuNgay.AutoSize = true;
            lblDetailTuNgay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblDetailTuNgay.Location = new System.Drawing.Point(18, 290);
            lblDetailTuNgay.Name = "lblDetailTuNgay";
            lblDetailTuNgay.Size = new System.Drawing.Size(70, 20);
            lblDetailTuNgay.TabIndex = 7;
            lblDetailTuNgay.Text = "Từ Ngày:";
            // 
            // dtpDetailTuNgay
            // 
            dtpDetailTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpDetailTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpDetailTuNgay.Location = new System.Drawing.Point(18, 312);
            dtpDetailTuNgay.Name = "dtpDetailTuNgay";
            dtpDetailTuNgay.Size = new System.Drawing.Size(160, 27);
            dtpDetailTuNgay.TabIndex = 8;
            // 
            // lblDetailDenNgay
            // 
            lblDetailDenNgay.AutoSize = true;
            lblDetailDenNgay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblDetailDenNgay.Location = new System.Drawing.Point(195, 290);
            lblDetailDenNgay.Name = "lblDetailDenNgay";
            lblDetailDenNgay.Size = new System.Drawing.Size(78, 20);
            lblDetailDenNgay.TabIndex = 9;
            lblDetailDenNgay.Text = "Đến Ngày:";
            // 
            // dtpDetailDenNgay
            // 
            dtpDetailDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDetailDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpDetailDenNgay.Location = new System.Drawing.Point(195, 312);
            dtpDetailDenNgay.Name = "dtpDetailDenNgay";
            dtpDetailDenNgay.Size = new System.Drawing.Size(153, 27);
            dtpDetailDenNgay.TabIndex = 10;
            // 
            // lblDetailTrangThai
            // 
            lblDetailTrangThai.AutoSize = true;
            lblDetailTrangThai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblDetailTrangThai.Location = new System.Drawing.Point(18, 350);
            lblDetailTrangThai.Name = "lblDetailTrangThai";
            lblDetailTrangThai.Size = new System.Drawing.Size(90, 20);
            lblDetailTrangThai.TabIndex = 11;
            lblDetailTrangThai.Text = "Trạng Thái:";
            // 
            // cboDetailTrangThai
            // 
            cboDetailTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboDetailTrangThai.FormattingEnabled = true;
            cboDetailTrangThai.Items.AddRange(new object[] { "Đang áp dụng", "Đã kết thúc" });
            cboDetailTrangThai.Location = new System.Drawing.Point(18, 372);
            cboDetailTrangThai.Name = "cboDetailTrangThai";
            cboDetailTrangThai.Size = new System.Drawing.Size(330, 28);
            cboDetailTrangThai.TabIndex = 12;
            // 
            // flpDetailActions
            // 
            flpDetailActions.Controls.Add(btnSua);
            flpDetailActions.Controls.Add(btnLuu);
            flpDetailActions.Controls.Add(btnHuy);
            flpDetailActions.Controls.Add(btnXoa);
            flpDetailActions.Location = new System.Drawing.Point(15, 416);
            flpDetailActions.Name = "flpDetailActions";
            flpDetailActions.Size = new System.Drawing.Size(400, 92);
            flpDetailActions.TabIndex = 13;
            flpDetailActions.WrapContents = true;
            // 
            // btnSua
            // 
            btnSua.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSua.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnSua.ForeColor = System.Drawing.Color.White;
            btnSua.IconChar = FontAwesome.Sharp.IconChar.PenToSquare;
            btnSua.IconColor = System.Drawing.Color.White;
            btnSua.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSua.IconSize = 15;
            btnSua.Margin = new System.Windows.Forms.Padding(3, 3, 6, 6);
            btnSua.Name = "btnSua";
            btnSua.Size = new System.Drawing.Size(102, 36);
            btnSua.TabIndex = 0;
            btnSua.Text = " Sửa";
            btnSua.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLuu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnLuu.ForeColor = System.Drawing.Color.White;
            btnLuu.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            btnLuu.IconColor = System.Drawing.Color.White;
            btnLuu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnLuu.IconSize = 15;
            btnLuu.Margin = new System.Windows.Forms.Padding(3, 3, 6, 6);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new System.Drawing.Size(88, 36);
            btnLuu.TabIndex = 1;
            btnLuu.Text = " Lưu";
            btnLuu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnLuu.UseVisualStyleBackColor = false;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            btnHuy.CausesValidation = false;
            btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnHuy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnHuy.ForeColor = System.Drawing.Color.White;
            btnHuy.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            btnHuy.IconColor = System.Drawing.Color.White;
            btnHuy.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnHuy.IconSize = 15;
            btnHuy.Margin = new System.Windows.Forms.Padding(3, 3, 6, 6);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new System.Drawing.Size(88, 36);
            btnHuy.TabIndex = 2;
            btnHuy.Text = " Hủy";
            btnHuy.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnHuy.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = System.Drawing.Color.FromArgb(239, 68, 68);
            btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnXoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnXoa.ForeColor = System.Drawing.Color.White;
            btnXoa.IconChar = FontAwesome.Sharp.IconChar.Trash;
            btnXoa.IconColor = System.Drawing.Color.White;
            btnXoa.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnXoa.IconSize = 15;
            btnXoa.Margin = new System.Windows.Forms.Padding(3, 3, 6, 6);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new System.Drawing.Size(88, 36);
            btnXoa.TabIndex = 3;
            btnXoa.Text = " Xóa";
            btnXoa.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // UcManagePromotion
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            Controls.Add(splitMain);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlStats);
            Controls.Add(pnlHeader);
            Name = "UcManagePromotion";
            Size = new System.Drawing.Size(1200, 700);
            flpDetailActions.ResumeLayout(false);
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKhuyenMai).EndInit();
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
        private FontAwesome.Sharp.IconButton btnThemKhuyenMai;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataGridView dgvKhuyenMai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiaTri;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThoiGian;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTrangThai;
        private System.Windows.Forms.Panel pnlDetail;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.Label lblDetailMa;
        private System.Windows.Forms.TextBox txtDetailMa;
        private System.Windows.Forms.Label lblDetailTen;
        private System.Windows.Forms.TextBox txtDetailTen;
        private System.Windows.Forms.Label lblDetailLoai;
        private System.Windows.Forms.ComboBox cboDetailLoai;
        private System.Windows.Forms.Label lblDetailGiaTri;
        private System.Windows.Forms.TextBox txtDetailGiaTri;
        private System.Windows.Forms.Label lblDetailTuNgay;
        private System.Windows.Forms.DateTimePicker dtpDetailTuNgay;
        private System.Windows.Forms.Label lblDetailDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDetailDenNgay;
        private System.Windows.Forms.Label lblDetailTrangThai;
        private System.Windows.Forms.ComboBox cboDetailTrangThai;
        private System.Windows.Forms.FlowLayoutPanel flpDetailActions;
        private FontAwesome.Sharp.IconButton btnSua;
        private FontAwesome.Sharp.IconButton btnLuu;
        private FontAwesome.Sharp.IconButton btnHuy;
        private FontAwesome.Sharp.IconButton btnXoa;
    }
}
