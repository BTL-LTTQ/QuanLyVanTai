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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblHeaderTitle = new Label();
            pnlStats = new Panel();
            pnlToolbar = new Panel();
            btnThemKhuyenMai = new FontAwesome.Sharp.IconButton();
            cboTrangThai = new ComboBox();
            txtKeyword = new TextBox();
            splitMain = new SplitContainer();
            dgvKhuyenMai = new DataGridView();
            colMa = new DataGridViewTextBoxColumn();
            colTen = new DataGridViewTextBoxColumn();
            colLoai = new DataGridViewTextBoxColumn();
            colGiaTri = new DataGridViewTextBoxColumn();
            colThoiGian = new DataGridViewTextBoxColumn();
            ColTrangThai = new DataGridViewTextBoxColumn();
            pnlDetail = new Panel();
            flpDetailActions = new FlowLayoutPanel();
            btnSua = new FontAwesome.Sharp.IconButton();
            btnLuu = new FontAwesome.Sharp.IconButton();
            btnHuy = new FontAwesome.Sharp.IconButton();
            btnXoa = new FontAwesome.Sharp.IconButton();
            errorProviderMain = new ErrorProvider(components);
            cboDetailTrangThai = new ComboBox();
            lblDetailTrangThai = new Label();
            dtpDetailDenNgay = new DateTimePicker();
            lblDetailDenNgay = new Label();
            dtpDetailTuNgay = new DateTimePicker();
            lblDetailTuNgay = new Label();
            txtDetailGiaTri = new TextBox();
            lblDetailGiaTri = new Label();
            cboDetailLoai = new ComboBox();
            lblDetailLoai = new Label();
            txtDetailMa = new TextBox();
            lblDetailMa = new Label();
            txtDetailTen = new TextBox();
            lblDetailTen = new Label();
            lblDetailTitle = new Label();
            pnlHeader.SuspendLayout();
            pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhuyenMai).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).BeginInit();
            pnlDetail.SuspendLayout();
            flpDetailActions.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20, 12, 20, 8);
            pnlHeader.Size = new Size(1200, 50);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Dock = DockStyle.Fill;
            lblHeaderTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblHeaderTitle.Location = new Point(20, 12);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(1160, 30);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "🎁 QUẢN LÝ CHƯƠNG TRÌNH KHUYẾN MÃI";
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlStats
            // 
            pnlStats.BackColor = Color.FromArgb(248, 250, 252);
            pnlStats.Dock = DockStyle.Top;
            pnlStats.Location = new Point(0, 50);
            pnlStats.Name = "pnlStats";
            pnlStats.Padding = new Padding(15, 8, 15, 8);
            pnlStats.Size = new Size(1200, 80);
            pnlStats.TabIndex = 1;
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(btnThemKhuyenMai);
            pnlToolbar.Controls.Add(cboTrangThai);
            pnlToolbar.Controls.Add(txtKeyword);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 130);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(15, 8, 15, 8);
            pnlToolbar.Size = new Size(1200, 56);
            pnlToolbar.TabIndex = 2;
            // 
            // btnThemKhuyenMai
            // 
            btnThemKhuyenMai.BackColor = Color.FromArgb(16, 185, 129);
            btnThemKhuyenMai.Cursor = Cursors.Hand;
            btnThemKhuyenMai.FlatAppearance.BorderSize = 0;
            btnThemKhuyenMai.FlatStyle = FlatStyle.Flat;
            btnThemKhuyenMai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThemKhuyenMai.ForeColor = Color.White;
            btnThemKhuyenMai.IconChar = FontAwesome.Sharp.IconChar.Add;
            btnThemKhuyenMai.IconColor = Color.White;
            btnThemKhuyenMai.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnThemKhuyenMai.IconSize = 16;
            btnThemKhuyenMai.Location = new Point(475, 10);
            btnThemKhuyenMai.Name = "btnThemKhuyenMai";
            btnThemKhuyenMai.Size = new Size(190, 32);
            btnThemKhuyenMai.TabIndex = 2;
            btnThemKhuyenMai.Text = " Thêm khuyến mãi";
            btnThemKhuyenMai.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThemKhuyenMai.UseVisualStyleBackColor = false;
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang áp dụng", "Đã kết thúc" });
            cboTrangThai.Location = new Point(285, 12);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(170, 28);
            cboTrangThai.TabIndex = 1;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(15, 12);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "🔍 Tên chương trình khuyến mãi...";
            txtKeyword.Size = new Size(260, 27);
            txtKeyword.TabIndex = 0;
            // 
            // splitMain
            // 
            splitMain.BackColor = Color.FromArgb(226, 232, 240);
            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel2;
            splitMain.Location = new Point(0, 186);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(dgvKhuyenMai);
            splitMain.Panel1MinSize = 450;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(pnlDetail);
            splitMain.Panel2MinSize = 380;
            splitMain.Size = new Size(1200, 514);
            splitMain.SplitterDistance = 748;
            splitMain.SplitterWidth = 6;
            splitMain.TabIndex = 3;
            // 
            // dgvKhuyenMai
            // 
            dgvKhuyenMai.AllowUserToAddRows = false;
            dgvKhuyenMai.AllowUserToDeleteRows = false;
            dgvKhuyenMai.AllowUserToResizeRows = false;
            dgvKhuyenMai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhuyenMai.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvKhuyenMai.BackgroundColor = Color.White;
            dgvKhuyenMai.BorderStyle = BorderStyle.None;
            dgvKhuyenMai.ColumnHeadersHeight = 29;
            dgvKhuyenMai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKhuyenMai.Columns.AddRange(new DataGridViewColumn[] { colMa, colTen, colLoai, colGiaTri, colThoiGian, ColTrangThai });
            dgvKhuyenMai.Dock = DockStyle.Fill;
            dgvKhuyenMai.Location = new Point(0, 0);
            dgvKhuyenMai.MultiSelect = false;
            dgvKhuyenMai.Name = "dgvKhuyenMai";
            dgvKhuyenMai.ReadOnly = true;
            dgvKhuyenMai.RowHeadersVisible = false;
            dgvKhuyenMai.RowHeadersWidth = 51;
            dgvKhuyenMai.RowTemplate.Height = 46;
            dgvKhuyenMai.RowTemplate.MinimumHeight = 46;
            dgvKhuyenMai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhuyenMai.Size = new Size(748, 514);
            dgvKhuyenMai.TabIndex = 0;
            // 
            // colMa
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            colMa.DefaultCellStyle = dataGridViewCellStyle1;
            colMa.FillWeight = 12F;
            colMa.HeaderText = "Mã";
            colMa.MinimumWidth = 100;
            colMa.Name = "colMa";
            colMa.ReadOnly = true;
            // 
            // colTen
            // 
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            colTen.DefaultCellStyle = dataGridViewCellStyle2;
            colTen.FillWeight = 36F;
            colTen.HeaderText = "Tên Khuyến Mãi";
            colTen.MinimumWidth = 140;
            colTen.Name = "colTen";
            colTen.ReadOnly = true;
            // 
            // colLoai
            // 
            colLoai.FillWeight = 15F;
            colLoai.HeaderText = "Loại";
            colLoai.MinimumWidth = 100;
            colLoai.Name = "colLoai";
            colLoai.ReadOnly = true;
            // 
            // colGiaTri
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colGiaTri.DefaultCellStyle = dataGridViewCellStyle3;
            colGiaTri.FillWeight = 11F;
            colGiaTri.HeaderText = "Giá trị";
            colGiaTri.MinimumWidth = 80;
            colGiaTri.Name = "colGiaTri";
            colGiaTri.ReadOnly = true;
            // 
            // colThoiGian
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colThoiGian.DefaultCellStyle = dataGridViewCellStyle4;
            colThoiGian.FillWeight = 22F;
            colThoiGian.HeaderText = "Thời Gian";
            colThoiGian.MinimumWidth = 180;
            colThoiGian.Name = "colThoiGian";
            colThoiGian.ReadOnly = true;
            // 
            // ColTrangThai
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            ColTrangThai.DefaultCellStyle = dataGridViewCellStyle5;
            ColTrangThai.FillWeight = 14F;
            ColTrangThai.HeaderText = "Trạng Thái";
            ColTrangThai.MinimumWidth = 110;
            ColTrangThai.Name = "ColTrangThai";
            ColTrangThai.ReadOnly = true;
            // 
            // pnlDetail
            // 
            pnlDetail.AutoScroll = true;
            pnlDetail.BackColor = Color.White;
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
            pnlDetail.Dock = DockStyle.Fill;
            pnlDetail.Location = new Point(0, 0);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Padding = new Padding(18);
            pnlDetail.Size = new Size(446, 514);
            pnlDetail.TabIndex = 0;
            // 
            // flpDetailActions
            // 
            flpDetailActions.Controls.Add(btnSua);
            flpDetailActions.Controls.Add(btnLuu);
            flpDetailActions.Controls.Add(btnHuy);
            flpDetailActions.Controls.Add(btnXoa);
            flpDetailActions.Location = new Point(15, 416);
            flpDetailActions.Name = "flpDetailActions";
            flpDetailActions.Size = new Size(400, 92);
            flpDetailActions.TabIndex = 13;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(59, 130, 246);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.IconChar = FontAwesome.Sharp.IconChar.Edit;
            btnSua.IconColor = Color.White;
            btnSua.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSua.IconSize = 15;
            btnSua.Location = new Point(3, 3);
            btnSua.Margin = new Padding(3, 3, 6, 6);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(102, 36);
            btnSua.TabIndex = 0;
            btnSua.Text = " Sửa";
            btnSua.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(37, 99, 235);
            btnLuu.Cursor = Cursors.Hand;
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.IconChar = FontAwesome.Sharp.IconChar.Save;
            btnLuu.IconColor = Color.White;
            btnLuu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnLuu.IconSize = 15;
            btnLuu.Location = new Point(114, 3);
            btnLuu.Margin = new Padding(3, 3, 6, 6);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(88, 36);
            btnLuu.TabIndex = 1;
            btnLuu.Text = " Lưu";
            btnLuu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLuu.UseVisualStyleBackColor = false;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.FromArgb(100, 116, 139);
            btnHuy.CausesValidation = false;
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHuy.ForeColor = Color.White;
            btnHuy.IconChar = FontAwesome.Sharp.IconChar.Close;
            btnHuy.IconColor = Color.White;
            btnHuy.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnHuy.IconSize = 15;
            btnHuy.Location = new Point(211, 3);
            btnHuy.Margin = new Padding(3, 3, 6, 6);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(88, 36);
            btnHuy.TabIndex = 2;
            btnHuy.Text = " Hủy";
            btnHuy.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHuy.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(239, 68, 68);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.IconChar = FontAwesome.Sharp.IconChar.Trash;
            btnXoa.IconColor = Color.White;
            btnXoa.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnXoa.IconSize = 15;
            btnXoa.Location = new Point(3, 48);
            btnXoa.Margin = new Padding(3, 3, 6, 6);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(88, 36);
            btnXoa.TabIndex = 3;
            btnXoa.Text = " Xóa";
            btnXoa.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // cboDetailTrangThai
            // 
            cboDetailTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDetailTrangThai.FormattingEnabled = true;
            cboDetailTrangThai.Items.AddRange(new object[] { "Đang áp dụng", "Đã kết thúc" });
            cboDetailTrangThai.Location = new Point(18, 372);
            cboDetailTrangThai.Name = "cboDetailTrangThai";
            cboDetailTrangThai.Size = new Size(330, 28);
            cboDetailTrangThai.TabIndex = 12;
            // 
            // lblDetailTrangThai
            // 
            lblDetailTrangThai.AutoSize = true;
            lblDetailTrangThai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailTrangThai.Location = new Point(18, 350);
            lblDetailTrangThai.Name = "lblDetailTrangThai";
            lblDetailTrangThai.Size = new Size(87, 20);
            lblDetailTrangThai.TabIndex = 11;
            lblDetailTrangThai.Text = "Trạng Thái:";
            // 
            // dtpDetailDenNgay
            // 
            dtpDetailDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDetailDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDetailDenNgay.Location = new Point(195, 312);
            dtpDetailDenNgay.Name = "dtpDetailDenNgay";
            dtpDetailDenNgay.Size = new Size(153, 27);
            dtpDetailDenNgay.TabIndex = 10;
            // 
            // lblDetailDenNgay
            // 
            lblDetailDenNgay.AutoSize = true;
            lblDetailDenNgay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailDenNgay.Location = new Point(195, 290);
            lblDetailDenNgay.Name = "lblDetailDenNgay";
            lblDetailDenNgay.Size = new Size(82, 20);
            lblDetailDenNgay.TabIndex = 9;
            lblDetailDenNgay.Text = "Đến Ngày:";
            // 
            // dtpDetailTuNgay
            // 
            dtpDetailTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpDetailTuNgay.Format = DateTimePickerFormat.Custom;
            dtpDetailTuNgay.Location = new Point(18, 312);
            dtpDetailTuNgay.Name = "dtpDetailTuNgay";
            dtpDetailTuNgay.Size = new Size(160, 27);
            dtpDetailTuNgay.TabIndex = 8;
            // 
            // lblDetailTuNgay
            // 
            lblDetailTuNgay.AutoSize = true;
            lblDetailTuNgay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailTuNgay.Location = new Point(18, 290);
            lblDetailTuNgay.Name = "lblDetailTuNgay";
            lblDetailTuNgay.Size = new Size(73, 20);
            lblDetailTuNgay.TabIndex = 7;
            lblDetailTuNgay.Text = "Từ Ngày:";
            // 
            // txtDetailGiaTri
            // 
            txtDetailGiaTri.Location = new Point(18, 252);
            txtDetailGiaTri.Name = "txtDetailGiaTri";
            txtDetailGiaTri.PlaceholderText = "VD: 10% hoặc 50.000đ";
            txtDetailGiaTri.Size = new Size(160, 27);
            txtDetailGiaTri.TabIndex = 6;
            // 
            // lblDetailGiaTri
            // 
            lblDetailGiaTri.AutoSize = true;
            lblDetailGiaTri.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailGiaTri.Location = new Point(18, 230);
            lblDetailGiaTri.Name = "lblDetailGiaTri";
            lblDetailGiaTri.Size = new Size(69, 20);
            lblDetailGiaTri.TabIndex = 5;
            lblDetailGiaTri.Text = "Giá Trị *:";
            // 
            // cboDetailLoai
            // 
            cboDetailLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDetailLoai.FormattingEnabled = true;
            cboDetailLoai.Items.AddRange(new object[] { "Giảm giá %", "Giảm giá tiền" });
            cboDetailLoai.Location = new Point(18, 192);
            cboDetailLoai.Name = "cboDetailLoai";
            cboDetailLoai.Size = new Size(330, 28);
            cboDetailLoai.TabIndex = 4;
            // 
            // lblDetailLoai
            // 
            lblDetailLoai.AutoSize = true;
            lblDetailLoai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailLoai.Location = new Point(18, 170);
            lblDetailLoai.Name = "lblDetailLoai";
            lblDetailLoai.Size = new Size(140, 20);
            lblDetailLoai.TabIndex = 3;
            lblDetailLoai.Text = "Loại Khuyến Mãi *:";
            // 
            // txtDetailMa
            // 
            txtDetailMa.CharacterCasing = CharacterCasing.Upper;
            txtDetailMa.Location = new Point(18, 72);
            txtDetailMa.MaxLength = 30;
            txtDetailMa.Name = "txtDetailMa";
            txtDetailMa.PlaceholderText = "VD: TET2026";
            txtDetailMa.Size = new Size(160, 27);
            txtDetailMa.TabIndex = 15;
            // 
            // lblDetailMa
            // 
            lblDetailMa.AutoSize = true;
            lblDetailMa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailMa.Location = new Point(18, 50);
            lblDetailMa.Name = "lblDetailMa";
            lblDetailMa.Size = new Size(133, 20);
            lblDetailMa.TabIndex = 14;
            lblDetailMa.Text = "Mã Khuyến Mãi *:";
            // 
            // txtDetailTen
            // 
            txtDetailTen.Location = new Point(18, 132);
            txtDetailTen.Name = "txtDetailTen";
            txtDetailTen.PlaceholderText = "VD: Giảm 20% vé Tết";
            txtDetailTen.Size = new Size(330, 27);
            txtDetailTen.TabIndex = 2;
            // 
            // lblDetailTen
            // 
            lblDetailTen.AutoSize = true;
            lblDetailTen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailTen.Location = new Point(18, 110);
            lblDetailTen.Name = "lblDetailTen";
            lblDetailTen.Size = new Size(148, 20);
            lblDetailTen.TabIndex = 1;
            lblDetailTen.Text = "Tên Chương Trình *:";
            // 
            // lblDetailTitle
            // 
            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblDetailTitle.Location = new Point(18, 15);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new Size(213, 25);
            lblDetailTitle.TabIndex = 0;
            lblDetailTitle.Text = "CHI TIẾT KHUYẾN MÃI";
            // 
            // errorProviderMain
            // 
            errorProviderMain.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProviderMain.ContainerControl = this;
            // 
            // UcManagePromotion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(splitMain);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlStats);
            Controls.Add(pnlHeader);
            Name = "UcManagePromotion";
            Size = new Size(1200, 700);
            pnlHeader.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKhuyenMai).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).EndInit();
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            flpDetailActions.ResumeLayout(false);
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
        private System.Windows.Forms.ErrorProvider errorProviderMain;
    }
}
