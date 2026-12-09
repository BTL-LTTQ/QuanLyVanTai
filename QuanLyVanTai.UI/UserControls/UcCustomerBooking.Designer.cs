namespace QuanLyVanTai.UI.UserControls
{
    partial class UcCustomerBooking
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
            components = new System.ComponentModel.Container();
            splitMain = new SplitContainer();
            pnlLeftScroll = new Panel();
            flpButtons = new FlowLayoutPanel();
            btnDatVe = new FontAwesome.Sharp.IconButton();
            btnHuyChon = new FontAwesome.Sharp.IconButton();
            btnXemLichSu = new FontAwesome.Sharp.IconButton();
            grpThanhToan = new GroupBox();
            tlpThanhToan = new TableLayoutPanel();
            lblDanhSachGheTitle = new Label();
            lblDanhSachGhe = new Label();
            lblDonGiaTitle = new Label();
            lblDonGia = new Label();
            lblMaKhuyenMai = new Label();
            pnlKhuyenMaiBox = new Panel();
            txtMaKhuyenMai = new TextBox();
            btnApDungKhuyenMai = new Button();
            lblTienGiamTitle = new Label();
            lblTienGiam = new Label();
            lblTongTienTitle = new Label();
            lblTongTien = new Label();
            lblPhuongThucTitle = new Label();
            cboPhuongThucThanhToan = new ComboBox();
            grpThongTinKhach = new GroupBox();
            tlpKhachHang = new TableLayoutPanel();
            lblTenKhachHang = new Label();
            txtTenKhachHang = new TextBox();
            lblSoDienThoai = new Label();
            txtSoDienThoai = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblGhiChu = new Label();
            txtGhiChu = new TextBox();
            grpTimChuyen = new GroupBox();
            tlpTimChuyen = new TableLayoutPanel();
            lblTimChuyen = new Label();
            txtTimChuyen = new TextBox();
            lblTuyenXe = new Label();
            cboTuyenXe = new ComboBox();
            lblNgayDi = new Label();
            dtpNgayDi = new DateTimePicker();
            lblChuyenXe = new Label();
            cboChuyenXe = new ComboBox();
            flpTripButtons = new FlowLayoutPanel();
            btnTimChuyen = new FontAwesome.Sharp.IconButton();
            btnXemBanDo = new FontAwesome.Sharp.IconButton();
            pnlRight = new Panel();
            seatMapControl = new QuanLyVanTai.UI.Components.SeatMapControl();
            pnlTripInfo = new Panel();
            tlpTripInfo = new TableLayoutPanel();
            lblInfoHeading = new Label();
            lblInfoTuyenTitle = new Label();
            lblInfoTuyen = new Label();
            lblInfoChuyenTitle = new Label();
            lblInfoChuyen = new Label();
            lblInfoXeTitle = new Label();
            lblInfoXe = new Label();
            lblInfoGiaTitle = new Label();
            lblInfoGia = new Label();
            lblInfoGheTitle = new Label();
            lblInfoGhe = new Label();
            pnlInfoDivider = new Panel();
            lblInfoGuideTitle = new Label();
            lblInfoGuideBody = new Label();
            pnlLegend = new Panel();
            flpLegend = new FlowLayoutPanel();
            pnlLegendAvailColor = new Panel();
            lblLegendAvail = new Label();
            pnlLegendSelColor = new Panel();
            lblLegendSel = new Label();
            pnlLegendBookedColor = new Panel();
            lblLegendBooked = new Label();
            lblLegendSteering = new Label();
            errorProviderMain = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            pnlLeftScroll.SuspendLayout();
            flpButtons.SuspendLayout();
            grpThanhToan.SuspendLayout();
            tlpThanhToan.SuspendLayout();
            pnlKhuyenMaiBox.SuspendLayout();
            grpThongTinKhach.SuspendLayout();
            tlpKhachHang.SuspendLayout();
            grpTimChuyen.SuspendLayout();
            tlpTimChuyen.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlTripInfo.SuspendLayout();
            tlpTripInfo.SuspendLayout();
            pnlLegend.SuspendLayout();
            flpLegend.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).BeginInit();
            SuspendLayout();
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel1;
            splitMain.Location = new Point(0, 0);
            splitMain.Margin = new Padding(3, 4, 3, 4);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.BackColor = Color.FromArgb(248, 250, 252);
            splitMain.Panel1.Controls.Add(pnlLeftScroll);
            splitMain.Panel1MinSize = 420;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.BackColor = Color.FromArgb(241, 245, 249);
            splitMain.Panel2.Controls.Add(pnlRight);
            splitMain.Panel2MinSize = 500;
            splitMain.Size = new Size(1300, 850);
            splitMain.SplitterDistance = 480;
            splitMain.SplitterWidth = 6;
            splitMain.TabIndex = 0;
            // 
            // pnlLeftScroll
            // 
            pnlLeftScroll.AutoScroll = true;
            pnlLeftScroll.Controls.Add(flpButtons);
            pnlLeftScroll.Controls.Add(grpThanhToan);
            pnlLeftScroll.Controls.Add(grpThongTinKhach);
            pnlLeftScroll.Controls.Add(grpTimChuyen);
            pnlLeftScroll.Dock = DockStyle.Fill;
            pnlLeftScroll.Location = new Point(0, 0);
            pnlLeftScroll.Margin = new Padding(3, 4, 3, 4);
            pnlLeftScroll.Name = "pnlLeftScroll";
            pnlLeftScroll.Padding = new Padding(14, 16, 14, 16);
            pnlLeftScroll.Size = new Size(480, 850);
            pnlLeftScroll.TabIndex = 0;
            // 
            // flpButtons
            // 
            flpButtons.Controls.Add(btnDatVe);
            flpButtons.Controls.Add(btnHuyChon);
            flpButtons.Controls.Add(btnXemLichSu);
            flpButtons.Dock = DockStyle.Top;
            flpButtons.Location = new Point(14, 788);
            flpButtons.Margin = new Padding(3, 4, 3, 4);
            flpButtons.Name = "flpButtons";
            flpButtons.Padding = new Padding(0, 10, 0, 0);
            flpButtons.Size = new Size(431, 120);
            flpButtons.TabIndex = 3;
            // 
            // btnDatVe
            // 
            btnDatVe.BackColor = Color.FromArgb(16, 185, 129);
            btnDatVe.Cursor = Cursors.Hand;
            btnDatVe.FlatAppearance.BorderSize = 0;
            btnDatVe.FlatStyle = FlatStyle.Flat;
            btnDatVe.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnDatVe.ForeColor = Color.White;
            btnDatVe.IconChar = FontAwesome.Sharp.IconChar.Ticket;
            btnDatVe.IconColor = Color.White;
            btnDatVe.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnDatVe.IconSize = 22;
            btnDatVe.ImageAlign = ContentAlignment.MiddleLeft;
            btnDatVe.Location = new Point(3, 14);
            btnDatVe.Margin = new Padding(3, 4, 8, 4);
            btnDatVe.Name = "btnDatVe";
            btnDatVe.Padding = new Padding(12, 0, 16, 0);
            btnDatVe.Size = new Size(239, 42);
            btnDatVe.TabIndex = 0;
            btnDatVe.Text = "  Xác Nhận & Thanh Toán";
            btnDatVe.TextAlign = ContentAlignment.MiddleRight;
            btnDatVe.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDatVe.UseVisualStyleBackColor = false;
            // 
            // btnHuyChon
            // 
            btnHuyChon.BackColor = Color.FromArgb(241, 245, 249);
            btnHuyChon.Cursor = Cursors.Hand;
            btnHuyChon.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnHuyChon.FlatStyle = FlatStyle.Flat;
            btnHuyChon.Font = new Font("Segoe UI", 9F);
            btnHuyChon.ForeColor = Color.FromArgb(71, 85, 105);
            btnHuyChon.IconChar = FontAwesome.Sharp.IconChar.RotateBack;
            btnHuyChon.IconColor = Color.FromArgb(71, 85, 105);
            btnHuyChon.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnHuyChon.IconSize = 18;
            btnHuyChon.ImageAlign = ContentAlignment.MiddleLeft;
            btnHuyChon.Location = new Point(253, 14);
            btnHuyChon.Margin = new Padding(3, 4, 8, 4);
            btnHuyChon.Name = "btnHuyChon";
            btnHuyChon.Padding = new Padding(8, 0, 10, 0);
            btnHuyChon.Size = new Size(134, 42);
            btnHuyChon.TabIndex = 1;
            btnHuyChon.Text = " Bỏ chọn";
            btnHuyChon.TextAlign = ContentAlignment.MiddleRight;
            btnHuyChon.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHuyChon.UseVisualStyleBackColor = false;
            // 
            // btnXemLichSu
            // 
            btnXemLichSu.BackColor = Color.FromArgb(238, 242, 255);
            btnXemLichSu.Cursor = Cursors.Hand;
            btnXemLichSu.FlatAppearance.BorderColor = Color.FromArgb(199, 210, 254);
            btnXemLichSu.FlatStyle = FlatStyle.Flat;
            btnXemLichSu.Font = new Font("Segoe UI", 9F);
            btnXemLichSu.ForeColor = Color.FromArgb(67, 56, 202);
            btnXemLichSu.IconChar = FontAwesome.Sharp.IconChar.ClockRotateLeft;
            btnXemLichSu.IconColor = Color.FromArgb(67, 56, 202);
            btnXemLichSu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnXemLichSu.IconSize = 18;
            btnXemLichSu.ImageAlign = ContentAlignment.MiddleLeft;
            btnXemLichSu.Location = new Point(3, 64);
            btnXemLichSu.Margin = new Padding(3, 4, 8, 4);
            btnXemLichSu.Name = "btnXemLichSu";
            btnXemLichSu.Padding = new Padding(10, 0, 12, 0);
            btnXemLichSu.Size = new Size(190, 38);
            btnXemLichSu.TabIndex = 2;
            btnXemLichSu.Text = "  Lịch sử vé của tôi";
            btnXemLichSu.TextAlign = ContentAlignment.MiddleRight;
            btnXemLichSu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXemLichSu.UseVisualStyleBackColor = false;
            // 
            // grpThanhToan
            // 
            grpThanhToan.BackColor = Color.White;
            grpThanhToan.Controls.Add(tlpThanhToan);
            grpThanhToan.Dock = DockStyle.Top;
            grpThanhToan.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            grpThanhToan.ForeColor = Color.FromArgb(15, 23, 42);
            grpThanhToan.Location = new Point(14, 490);
            grpThanhToan.Margin = new Padding(3, 4, 3, 10);
            grpThanhToan.Name = "grpThanhToan";
            grpThanhToan.Padding = new Padding(12);
            grpThanhToan.Size = new Size(431, 298);
            grpThanhToan.TabIndex = 2;
            grpThanhToan.TabStop = false;
            grpThanhToan.Text = " 3. Chi Tiết Thanh Toán ";
            // 
            // tlpThanhToan
            // 
            tlpThanhToan.ColumnCount = 2;
            tlpThanhToan.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpThanhToan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpThanhToan.Controls.Add(lblDanhSachGheTitle, 0, 0);
            tlpThanhToan.Controls.Add(lblDanhSachGhe, 1, 0);
            tlpThanhToan.Controls.Add(lblDonGiaTitle, 0, 1);
            tlpThanhToan.Controls.Add(lblDonGia, 1, 1);
            tlpThanhToan.Controls.Add(lblMaKhuyenMai, 0, 2);
            tlpThanhToan.Controls.Add(pnlKhuyenMaiBox, 1, 2);
            tlpThanhToan.Controls.Add(lblTienGiamTitle, 0, 3);
            tlpThanhToan.Controls.Add(lblTienGiam, 1, 3);
            tlpThanhToan.Controls.Add(lblTongTienTitle, 0, 4);
            tlpThanhToan.Controls.Add(lblTongTien, 1, 4);
            tlpThanhToan.Controls.Add(lblPhuongThucTitle, 0, 5);
            tlpThanhToan.Controls.Add(cboPhuongThucThanhToan, 1, 5);
            tlpThanhToan.Dock = DockStyle.Fill;
            tlpThanhToan.Location = new Point(12, 34);
            tlpThanhToan.Name = "tlpThanhToan";
            tlpThanhToan.RowCount = 6;
            tlpThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpThanhToan.Size = new Size(407, 252);
            tlpThanhToan.TabIndex = 0;
            // 
            // lblDanhSachGheTitle
            // 
            lblDanhSachGheTitle.Anchor = AnchorStyles.Left;
            lblDanhSachGheTitle.AutoSize = true;
            lblDanhSachGheTitle.Font = new Font("Segoe UI", 9F);
            lblDanhSachGheTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblDanhSachGheTitle.Location = new Point(3, 8);
            lblDanhSachGheTitle.Name = "lblDanhSachGheTitle";
            lblDanhSachGheTitle.Size = new Size(74, 20);
            lblDanhSachGheTitle.TabIndex = 0;
            lblDanhSachGheTitle.Text = "Ghế chọn:";
            // 
            // lblDanhSachGhe
            // 
            lblDanhSachGhe.Anchor = AnchorStyles.Left;
            lblDanhSachGhe.AutoSize = true;
            lblDanhSachGhe.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDanhSachGhe.ForeColor = Color.FromArgb(37, 99, 235);
            lblDanhSachGhe.Location = new Point(133, 7);
            lblDanhSachGhe.Name = "lblDanhSachGhe";
            lblDanhSachGhe.Size = new Size(119, 21);
            lblDanhSachGhe.TabIndex = 1;
            lblDanhSachGhe.Text = "Chưa chọn ghế";
            // 
            // lblDonGiaTitle
            // 
            lblDonGiaTitle.Anchor = AnchorStyles.Left;
            lblDonGiaTitle.AutoSize = true;
            lblDonGiaTitle.Font = new Font("Segoe UI", 9F);
            lblDonGiaTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblDonGiaTitle.Location = new Point(3, 44);
            lblDonGiaTitle.Name = "lblDonGiaTitle";
            lblDonGiaTitle.Size = new Size(65, 20);
            lblDonGiaTitle.TabIndex = 2;
            lblDonGiaTitle.Text = "Đơn giá:";
            // 
            // lblDonGia
            // 
            lblDonGia.Anchor = AnchorStyles.Left;
            lblDonGia.AutoSize = true;
            lblDonGia.Font = new Font("Segoe UI", 9.5F);
            lblDonGia.ForeColor = Color.FromArgb(30, 41, 59);
            lblDonGia.Location = new Point(133, 43);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(56, 21);
            lblDonGia.TabIndex = 3;
            lblDonGia.Text = "0 VNĐ";
            // 
            // lblMaKhuyenMai
            // 
            lblMaKhuyenMai.Anchor = AnchorStyles.Left;
            lblMaKhuyenMai.AutoSize = true;
            lblMaKhuyenMai.Font = new Font("Segoe UI", 9F);
            lblMaKhuyenMai.ForeColor = Color.FromArgb(71, 85, 105);
            lblMaKhuyenMai.Location = new Point(3, 83);
            lblMaKhuyenMai.Name = "lblMaKhuyenMai";
            lblMaKhuyenMai.Size = new Size(89, 20);
            lblMaKhuyenMai.TabIndex = 4;
            lblMaKhuyenMai.Text = "Khuyến mãi:";
            // 
            // pnlKhuyenMaiBox
            // 
            pnlKhuyenMaiBox.Controls.Add(txtMaKhuyenMai);
            pnlKhuyenMaiBox.Controls.Add(btnApDungKhuyenMai);
            pnlKhuyenMaiBox.Dock = DockStyle.Fill;
            pnlKhuyenMaiBox.Location = new Point(133, 75);
            pnlKhuyenMaiBox.Name = "pnlKhuyenMaiBox";
            pnlKhuyenMaiBox.Size = new Size(271, 36);
            pnlKhuyenMaiBox.TabIndex = 5;
            // 
            // txtMaKhuyenMai
            // 
            txtMaKhuyenMai.CharacterCasing = CharacterCasing.Upper;
            txtMaKhuyenMai.Dock = DockStyle.Fill;
            txtMaKhuyenMai.Font = new Font("Segoe UI", 9F);
            txtMaKhuyenMai.Location = new Point(0, 0);
            txtMaKhuyenMai.Name = "txtMaKhuyenMai";
            txtMaKhuyenMai.PlaceholderText = "Nhập mã KM...";
            txtMaKhuyenMai.Size = new Size(186, 27);
            txtMaKhuyenMai.TabIndex = 0;
            // 
            // btnApDungKhuyenMai
            // 
            btnApDungKhuyenMai.BackColor = Color.FromArgb(37, 99, 235);
            btnApDungKhuyenMai.Cursor = Cursors.Hand;
            btnApDungKhuyenMai.Dock = DockStyle.Right;
            btnApDungKhuyenMai.FlatAppearance.BorderSize = 0;
            btnApDungKhuyenMai.FlatStyle = FlatStyle.Flat;
            btnApDungKhuyenMai.Font = new Font("Segoe UI", 8.5F);
            btnApDungKhuyenMai.ForeColor = Color.White;
            btnApDungKhuyenMai.Location = new Point(186, 0);
            btnApDungKhuyenMai.Name = "btnApDungKhuyenMai";
            btnApDungKhuyenMai.Size = new Size(85, 36);
            btnApDungKhuyenMai.TabIndex = 1;
            btnApDungKhuyenMai.Text = "Áp dụng";
            btnApDungKhuyenMai.UseVisualStyleBackColor = false;
            // 
            // lblTienGiamTitle
            // 
            lblTienGiamTitle.Anchor = AnchorStyles.Left;
            lblTienGiamTitle.AutoSize = true;
            lblTienGiamTitle.Font = new Font("Segoe UI", 9F);
            lblTienGiamTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblTienGiamTitle.Location = new Point(3, 122);
            lblTienGiamTitle.Name = "lblTienGiamTitle";
            lblTienGiamTitle.Size = new Size(72, 20);
            lblTienGiamTitle.TabIndex = 6;
            lblTienGiamTitle.Text = "Giảm giá:";
            // 
            // lblTienGiam
            // 
            lblTienGiam.Anchor = AnchorStyles.Left;
            lblTienGiam.AutoSize = true;
            lblTienGiam.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTienGiam.ForeColor = Color.FromArgb(220, 38, 38);
            lblTienGiam.Location = new Point(133, 121);
            lblTienGiam.Name = "lblTienGiam";
            lblTienGiam.Size = new Size(62, 21);
            lblTienGiam.TabIndex = 7;
            lblTienGiam.Text = "-0 VNĐ";
            // 
            // lblTongTienTitle
            // 
            lblTongTienTitle.Anchor = AnchorStyles.Left;
            lblTongTienTitle.AutoSize = true;
            lblTongTienTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblTongTienTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTongTienTitle.Location = new Point(3, 159);
            lblTongTienTitle.Name = "lblTongTienTitle";
            lblTongTienTitle.Size = new Size(97, 25);
            lblTongTienTitle.TabIndex = 8;
            lblTongTienTitle.Text = "Tổng tiền:";
            // 
            // lblTongTien
            // 
            lblTongTien.Anchor = AnchorStyles.Left;
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.FromArgb(16, 185, 129);
            lblTongTien.Location = new Point(133, 157);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(80, 30);
            lblTongTien.TabIndex = 9;
            lblTongTien.Text = "0 VNĐ";
            // 
            // lblPhuongThucTitle
            // 
            lblPhuongThucTitle.Anchor = AnchorStyles.Left;
            lblPhuongThucTitle.AutoSize = true;
            lblPhuongThucTitle.Font = new Font("Segoe UI", 9F);
            lblPhuongThucTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblPhuongThucTitle.Location = new Point(3, 213);
            lblPhuongThucTitle.Name = "lblPhuongThucTitle";
            lblPhuongThucTitle.Size = new Size(96, 20);
            lblPhuongThucTitle.TabIndex = 10;
            lblPhuongThucTitle.Text = "Phương thức:";
            // 
            // cboPhuongThucThanhToan
            // 
            cboPhuongThucThanhToan.Dock = DockStyle.Fill;
            cboPhuongThucThanhToan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhuongThucThanhToan.Font = new Font("Segoe UI", 9F);
            cboPhuongThucThanhToan.FormattingEnabled = true;
            cboPhuongThucThanhToan.Location = new Point(133, 197);
            cboPhuongThucThanhToan.Name = "cboPhuongThucThanhToan";
            cboPhuongThucThanhToan.Size = new Size(271, 28);
            cboPhuongThucThanhToan.TabIndex = 11;
            // 
            // grpThongTinKhach
            // 
            grpThongTinKhach.BackColor = Color.White;
            grpThongTinKhach.Controls.Add(tlpKhachHang);
            grpThongTinKhach.Dock = DockStyle.Top;
            grpThongTinKhach.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            grpThongTinKhach.ForeColor = Color.FromArgb(15, 23, 42);
            grpThongTinKhach.Location = new Point(14, 236);
            grpThongTinKhach.Margin = new Padding(3, 4, 3, 10);
            grpThongTinKhach.Name = "grpThongTinKhach";
            grpThongTinKhach.Padding = new Padding(12);
            grpThongTinKhach.Size = new Size(431, 254);
            grpThongTinKhach.TabIndex = 1;
            grpThongTinKhach.TabStop = false;
            grpThongTinKhach.Text = " 2. Thông Tin Khách Hàng ";
            // 
            // tlpKhachHang
            // 
            tlpKhachHang.ColumnCount = 2;
            tlpKhachHang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpKhachHang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpKhachHang.Controls.Add(lblTenKhachHang, 0, 0);
            tlpKhachHang.Controls.Add(txtTenKhachHang, 1, 0);
            tlpKhachHang.Controls.Add(lblSoDienThoai, 0, 1);
            tlpKhachHang.Controls.Add(txtSoDienThoai, 1, 1);
            tlpKhachHang.Controls.Add(lblEmail, 0, 2);
            tlpKhachHang.Controls.Add(txtEmail, 1, 2);
            tlpKhachHang.Controls.Add(lblGhiChu, 0, 3);
            tlpKhachHang.Controls.Add(txtGhiChu, 1, 3);
            tlpKhachHang.Dock = DockStyle.Fill;
            tlpKhachHang.Location = new Point(12, 34);
            tlpKhachHang.Name = "tlpKhachHang";
            tlpKhachHang.RowCount = 4;
            tlpKhachHang.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpKhachHang.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpKhachHang.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpKhachHang.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            tlpKhachHang.Size = new Size(407, 208);
            tlpKhachHang.TabIndex = 0;
            // 
            // lblTenKhachHang
            // 
            lblTenKhachHang.Anchor = AnchorStyles.Left;
            lblTenKhachHang.AutoSize = true;
            lblTenKhachHang.Font = new Font("Segoe UI", 9F);
            lblTenKhachHang.ForeColor = Color.FromArgb(71, 85, 105);
            lblTenKhachHang.Location = new Point(3, 13);
            lblTenKhachHang.Name = "lblTenKhachHang";
            lblTenKhachHang.Size = new Size(76, 20);
            lblTenKhachHang.TabIndex = 0;
            lblTenKhachHang.Text = "Họ và tên:";
            // 
            // txtTenKhachHang
            // 
            txtTenKhachHang.Dock = DockStyle.Fill;
            txtTenKhachHang.Font = new Font("Segoe UI", 9F);
            txtTenKhachHang.Location = new Point(133, 8);
            txtTenKhachHang.Margin = new Padding(3, 8, 3, 3);
            txtTenKhachHang.Name = "txtTenKhachHang";
            txtTenKhachHang.PlaceholderText = "Nhập họ tên hành khách...";
            txtTenKhachHang.Size = new Size(271, 27);
            txtTenKhachHang.TabIndex = 1;
            // 
            // lblSoDienThoai
            // 
            lblSoDienThoai.Anchor = AnchorStyles.Left;
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Font = new Font("Segoe UI", 9F);
            lblSoDienThoai.ForeColor = Color.FromArgb(71, 85, 105);
            lblSoDienThoai.Location = new Point(3, 59);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Size = new Size(100, 20);
            lblSoDienThoai.TabIndex = 2;
            lblSoDienThoai.Text = "Số điện thoại:";
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Dock = DockStyle.Fill;
            txtSoDienThoai.Font = new Font("Segoe UI", 9F);
            txtSoDienThoai.Location = new Point(133, 54);
            txtSoDienThoai.Margin = new Padding(3, 8, 3, 3);
            txtSoDienThoai.MaxLength = 10;
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.PlaceholderText = "09xxxxxxxx (10 chữ số)";
            txtSoDienThoai.Size = new Size(271, 27);
            txtSoDienThoai.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.Anchor = AnchorStyles.Left;
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F);
            lblEmail.ForeColor = Color.FromArgb(71, 85, 105);
            lblEmail.Location = new Point(3, 105);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(104, 20);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email nhận vé:";
            // 
            // txtEmail
            // 
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Font = new Font("Segoe UI", 9F);
            txtEmail.Location = new Point(133, 100);
            txtEmail.Margin = new Padding(3, 8, 3, 3);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "khachhang@gmail.com...";
            txtEmail.Size = new Size(271, 27);
            txtEmail.TabIndex = 4;
            // 
            // lblGhiChu
            // 
            lblGhiChu.Anchor = AnchorStyles.Left;
            lblGhiChu.AutoSize = true;
            lblGhiChu.Font = new Font("Segoe UI", 9F);
            lblGhiChu.ForeColor = Color.FromArgb(71, 85, 105);
            lblGhiChu.Location = new Point(3, 163);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(61, 20);
            lblGhiChu.TabIndex = 5;
            lblGhiChu.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Dock = DockStyle.Fill;
            txtGhiChu.Font = new Font("Segoe UI", 9F);
            txtGhiChu.Location = new Point(133, 146);
            txtGhiChu.Margin = new Padding(3, 8, 3, 3);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.PlaceholderText = "Điểm đón, yêu cầu đặc biệt...";
            txtGhiChu.Size = new Size(271, 59);
            txtGhiChu.TabIndex = 6;
            // 
            // grpTimChuyen
            // 
            grpTimChuyen.BackColor = Color.White;
            grpTimChuyen.Controls.Add(tlpTimChuyen);
            grpTimChuyen.Dock = DockStyle.Top;
            grpTimChuyen.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            grpTimChuyen.ForeColor = Color.FromArgb(15, 23, 42);
            grpTimChuyen.Location = new Point(14, 16);
            grpTimChuyen.Margin = new Padding(3, 4, 3, 10);
            grpTimChuyen.Name = "grpTimChuyen";
            grpTimChuyen.Padding = new Padding(12);
            grpTimChuyen.Size = new Size(452, 260);
            grpTimChuyen.TabIndex = 0;
            grpTimChuyen.TabStop = false;
            grpTimChuyen.Text = " 1. Chọn Tuyến & Chuyến Xe ";
            // 
            // tlpTimChuyen
            // 
            tlpTimChuyen.ColumnCount = 2;
            tlpTimChuyen.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpTimChuyen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTimChuyen.Controls.Add(lblTimChuyen, 0, 0);
            tlpTimChuyen.Controls.Add(txtTimChuyen, 1, 0);
            tlpTimChuyen.Controls.Add(lblTuyenXe, 0, 1);
            tlpTimChuyen.Controls.Add(cboTuyenXe, 1, 1);
            tlpTimChuyen.Controls.Add(lblNgayDi, 0, 2);
            tlpTimChuyen.Controls.Add(dtpNgayDi, 1, 2);
            tlpTimChuyen.Controls.Add(lblChuyenXe, 0, 3);
            tlpTimChuyen.Controls.Add(cboChuyenXe, 1, 3);
            tlpTimChuyen.Controls.Add(flpTripButtons, 0, 4);
            tlpTimChuyen.SetColumnSpan(flpTripButtons, 2);
            tlpTimChuyen.Dock = DockStyle.Fill;
            tlpTimChuyen.Location = new Point(12, 34);
            tlpTimChuyen.Name = "tlpTimChuyen";
            tlpTimChuyen.RowCount = 5;
            tlpTimChuyen.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpTimChuyen.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpTimChuyen.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpTimChuyen.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpTimChuyen.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpTimChuyen.Size = new Size(428, 214);
            tlpTimChuyen.TabIndex = 0;
            // 
            // lblTimChuyen
            // 
            lblTimChuyen.Anchor = AnchorStyles.Left;
            lblTimChuyen.AutoSize = true;
            lblTimChuyen.Font = new Font("Segoe UI", 9F);
            lblTimChuyen.ForeColor = Color.FromArgb(71, 85, 105);
            lblTimChuyen.Location = new Point(3, 11);
            lblTimChuyen.Name = "lblTimChuyen";
            lblTimChuyen.Size = new Size(73, 20);
            lblTimChuyen.TabIndex = 0;
            lblTimChuyen.Text = "Tìm kiếm:";
            // 
            // txtTimChuyen
            // 
            txtTimChuyen.Dock = DockStyle.Fill;
            txtTimChuyen.Font = new Font("Segoe UI", 9F);
            txtTimChuyen.Location = new Point(133, 6);
            txtTimChuyen.Margin = new Padding(3, 6, 3, 3);
            txtTimChuyen.Name = "txtTimChuyen";
            txtTimChuyen.PlaceholderText = "🔍 Tìm bến đi, đến, loại xe...";
            txtTimChuyen.Size = new Size(292, 27);
            txtTimChuyen.TabIndex = 1;
            // 
            // lblTuyenXe
            // 
            lblTuyenXe.Anchor = AnchorStyles.Left;
            lblTuyenXe.AutoSize = true;
            lblTuyenXe.Font = new Font("Segoe UI", 9F);
            lblTuyenXe.ForeColor = Color.FromArgb(71, 85, 105);
            lblTuyenXe.Location = new Point(3, 53);
            lblTuyenXe.Name = "lblTuyenXe";
            lblTuyenXe.Size = new Size(70, 20);
            lblTuyenXe.TabIndex = 2;
            lblTuyenXe.Text = "Tuyến xe:";
            // 
            // cboTuyenXe
            // 
            cboTuyenXe.Dock = DockStyle.Fill;
            cboTuyenXe.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTuyenXe.Font = new Font("Segoe UI", 9F);
            cboTuyenXe.FormattingEnabled = true;
            cboTuyenXe.Location = new Point(133, 48);
            cboTuyenXe.Margin = new Padding(3, 6, 3, 3);
            cboTuyenXe.Name = "cboTuyenXe";
            cboTuyenXe.Size = new Size(292, 28);
            cboTuyenXe.TabIndex = 3;
            // 
            // lblNgayDi
            // 
            lblNgayDi.Anchor = AnchorStyles.Left;
            lblNgayDi.AutoSize = true;
            lblNgayDi.Font = new Font("Segoe UI", 9F);
            lblNgayDi.ForeColor = Color.FromArgb(71, 85, 105);
            lblNgayDi.Location = new Point(3, 95);
            lblNgayDi.Name = "lblNgayDi";
            lblNgayDi.Size = new Size(64, 20);
            lblNgayDi.TabIndex = 4;
            lblNgayDi.Text = "Ngày đi:";
            // 
            // dtpNgayDi
            // 
            dtpNgayDi.CustomFormat = "dd/MM/yyyy";
            dtpNgayDi.Dock = DockStyle.Fill;
            dtpNgayDi.Font = new Font("Segoe UI", 9F);
            dtpNgayDi.Format = DateTimePickerFormat.Custom;
            dtpNgayDi.Location = new Point(133, 90);
            dtpNgayDi.Margin = new Padding(3, 6, 3, 3);
            dtpNgayDi.MinDate = new DateTime(2025, 1, 1, 0, 0, 0, 0);
            dtpNgayDi.Name = "dtpNgayDi";
            dtpNgayDi.Size = new Size(292, 27);
            dtpNgayDi.TabIndex = 5;
            // 
            // lblChuyenXe
            // 
            lblChuyenXe.Anchor = AnchorStyles.Left;
            lblChuyenXe.AutoSize = true;
            lblChuyenXe.Font = new Font("Segoe UI", 9F);
            lblChuyenXe.ForeColor = Color.FromArgb(71, 85, 105);
            lblChuyenXe.Location = new Point(3, 137);
            lblChuyenXe.Name = "lblChuyenXe";
            lblChuyenXe.Size = new Size(79, 20);
            lblChuyenXe.TabIndex = 6;
            lblChuyenXe.Text = "Chuyến xe:";
            // 
            // cboChuyenXe
            // 
            cboChuyenXe.Dock = DockStyle.Fill;
            cboChuyenXe.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChuyenXe.Font = new Font("Segoe UI", 9F);
            cboChuyenXe.FormattingEnabled = true;
            cboChuyenXe.Location = new Point(133, 132);
            cboChuyenXe.Margin = new Padding(3, 6, 3, 3);
            cboChuyenXe.Name = "cboChuyenXe";
            cboChuyenXe.Size = new Size(292, 28);
            cboChuyenXe.TabIndex = 7;
            // 
            // flpTripButtons
            // 
            flpTripButtons.Controls.Add(btnTimChuyen);
            flpTripButtons.Controls.Add(btnXemBanDo);
            flpTripButtons.Dock = DockStyle.Fill;
            flpTripButtons.Location = new Point(3, 171);
            flpTripButtons.Name = "flpTripButtons";
            flpTripButtons.Size = new Size(422, 38);
            flpTripButtons.TabIndex = 8;
            // 
            // btnTimChuyen
            // 
            btnTimChuyen.BackColor = Color.FromArgb(14, 165, 233);
            btnTimChuyen.Cursor = Cursors.Hand;
            btnTimChuyen.FlatAppearance.BorderSize = 0;
            btnTimChuyen.FlatStyle = FlatStyle.Flat;
            btnTimChuyen.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnTimChuyen.ForeColor = Color.White;
            btnTimChuyen.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            btnTimChuyen.IconColor = Color.White;
            btnTimChuyen.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnTimChuyen.IconSize = 14;
            btnTimChuyen.ImageAlign = ContentAlignment.MiddleLeft;
            btnTimChuyen.Location = new Point(0, 2);
            btnTimChuyen.Margin = new Padding(0, 2, 6, 2);
            btnTimChuyen.Name = "btnTimChuyen";
            btnTimChuyen.Padding = new Padding(6, 0, 8, 0);
            btnTimChuyen.Size = new Size(145, 34);
            btnTimChuyen.TabIndex = 0;
            btnTimChuyen.Text = " Bảng chuyến";
            btnTimChuyen.TextAlign = ContentAlignment.MiddleRight;
            btnTimChuyen.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTimChuyen.UseVisualStyleBackColor = false;
            // 
            // btnXemBanDo
            // 
            btnXemBanDo.BackColor = Color.FromArgb(238, 242, 255);
            btnXemBanDo.Cursor = Cursors.Hand;
            btnXemBanDo.FlatAppearance.BorderColor = Color.FromArgb(199, 210, 254);
            btnXemBanDo.FlatStyle = FlatStyle.Flat;
            btnXemBanDo.Font = new Font("Segoe UI", 8.5F);
            btnXemBanDo.ForeColor = Color.FromArgb(67, 56, 202);
            btnXemBanDo.IconChar = FontAwesome.Sharp.IconChar.MapLocationDot;
            btnXemBanDo.IconColor = Color.FromArgb(67, 56, 202);
            btnXemBanDo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnXemBanDo.IconSize = 16;
            btnXemBanDo.ImageAlign = ContentAlignment.MiddleLeft;
            btnXemBanDo.Location = new Point(151, 2);
            btnXemBanDo.Margin = new Padding(0, 2, 6, 2);
            btnXemBanDo.Name = "btnXemBanDo";
            btnXemBanDo.Padding = new Padding(6, 0, 8, 0);
            btnXemBanDo.Size = new Size(180, 34);
            btnXemBanDo.TabIndex = 1;
            btnXemBanDo.Text = "  Xem Bản đồ";
            btnXemBanDo.TextAlign = ContentAlignment.MiddleRight;
            btnXemBanDo.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXemBanDo.UseVisualStyleBackColor = false;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.FromArgb(241, 245, 249);
            pnlRight.Controls.Add(seatMapControl);
            pnlRight.Controls.Add(pnlTripInfo);
            pnlRight.Controls.Add(pnlLegend);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(0, 0);
            pnlRight.Margin = new Padding(3, 4, 3, 4);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(12);
            pnlRight.Size = new Size(814, 850);
            pnlRight.TabIndex = 0;
            // 
            // seatMapControl
            // 
            seatMapControl.AutoScroll = true;
            seatMapControl.BackColor = Color.FromArgb(248, 250, 252);
            seatMapControl.Dock = DockStyle.Fill;
            seatMapControl.Location = new Point(12, 54);
            seatMapControl.Margin = new Padding(3, 4, 3, 4);
            seatMapControl.Name = "seatMapControl";
            seatMapControl.Size = new Size(790, 784);
            seatMapControl.TabIndex = 1;
            // 
            // pnlTripInfo
            // 
            pnlTripInfo.BackColor = Color.White;
            pnlTripInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlTripInfo.Controls.Add(tlpTripInfo);
            pnlTripInfo.Dock = DockStyle.Right;
            pnlTripInfo.Location = new Point(802, 54);
            pnlTripInfo.Name = "pnlTripInfo";
            pnlTripInfo.Padding = new Padding(18);
            pnlTripInfo.Size = new Size(320, 784);
            pnlTripInfo.TabIndex = 2;
            // 
            // tlpTripInfo
            // 
            tlpTripInfo.ColumnCount = 1;
            tlpTripInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTripInfo.Controls.Add(lblInfoHeading, 0, 0);
            tlpTripInfo.Controls.Add(lblInfoTuyenTitle, 0, 1);
            tlpTripInfo.Controls.Add(lblInfoTuyen, 0, 2);
            tlpTripInfo.Controls.Add(lblInfoChuyenTitle, 0, 3);
            tlpTripInfo.Controls.Add(lblInfoChuyen, 0, 4);
            tlpTripInfo.Controls.Add(lblInfoXeTitle, 0, 5);
            tlpTripInfo.Controls.Add(lblInfoXe, 0, 6);
            tlpTripInfo.Controls.Add(lblInfoGiaTitle, 0, 7);
            tlpTripInfo.Controls.Add(lblInfoGia, 0, 8);
            tlpTripInfo.Controls.Add(lblInfoGheTitle, 0, 9);
            tlpTripInfo.Controls.Add(lblInfoGhe, 0, 10);
            tlpTripInfo.Controls.Add(pnlInfoDivider, 0, 11);
            tlpTripInfo.Controls.Add(lblInfoGuideTitle, 0, 12);
            tlpTripInfo.Controls.Add(lblInfoGuideBody, 0, 13);
            tlpTripInfo.Dock = DockStyle.Fill;
            tlpTripInfo.Location = new Point(18, 18);
            tlpTripInfo.Name = "tlpTripInfo";
            tlpTripInfo.RowCount = 14;
            tlpTripInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpTripInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpTripInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpTripInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpTripInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpTripInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpTripInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpTripInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpTripInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpTripInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpTripInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpTripInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            tlpTripInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpTripInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTripInfo.Size = new Size(282, 746);
            tlpTripInfo.TabIndex = 0;
            // 
            // lblInfoHeading
            // 
            lblInfoHeading.Dock = DockStyle.Fill;
            lblInfoHeading.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblInfoHeading.ForeColor = Color.FromArgb(15, 23, 42);
            lblInfoHeading.Location = new Point(3, 0);
            lblInfoHeading.Name = "lblInfoHeading";
            lblInfoHeading.Size = new Size(276, 42);
            lblInfoHeading.TabIndex = 0;
            lblInfoHeading.Text = "THÔNG TIN CHUYẾN XE";
            lblInfoHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblInfoTuyenTitle
            // 
            lblInfoTuyenTitle.Dock = DockStyle.Fill;
            lblInfoTuyenTitle.Font = new Font("Segoe UI", 8.5F);
            lblInfoTuyenTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblInfoTuyenTitle.Location = new Point(3, 42);
            lblInfoTuyenTitle.Name = "lblInfoTuyenTitle";
            lblInfoTuyenTitle.Size = new Size(276, 22);
            lblInfoTuyenTitle.TabIndex = 1;
            lblInfoTuyenTitle.Text = "TUYẾN XE";
            lblInfoTuyenTitle.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblInfoTuyen
            // 
            lblInfoTuyen.AutoEllipsis = true;
            lblInfoTuyen.Dock = DockStyle.Fill;
            lblInfoTuyen.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblInfoTuyen.ForeColor = Color.FromArgb(30, 41, 59);
            lblInfoTuyen.Location = new Point(3, 64);
            lblInfoTuyen.Name = "lblInfoTuyen";
            lblInfoTuyen.Size = new Size(276, 36);
            lblInfoTuyen.TabIndex = 2;
            lblInfoTuyen.Text = "Chưa chọn tuyến";
            lblInfoTuyen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblInfoChuyenTitle
            // 
            lblInfoChuyenTitle.Dock = DockStyle.Fill;
            lblInfoChuyenTitle.Font = new Font("Segoe UI", 8.5F);
            lblInfoChuyenTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblInfoChuyenTitle.Location = new Point(3, 100);
            lblInfoChuyenTitle.Name = "lblInfoChuyenTitle";
            lblInfoChuyenTitle.Size = new Size(276, 22);
            lblInfoChuyenTitle.TabIndex = 3;
            lblInfoChuyenTitle.Text = "KHỞI HÀNH";
            lblInfoChuyenTitle.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblInfoChuyen
            // 
            lblInfoChuyen.AutoEllipsis = true;
            lblInfoChuyen.Dock = DockStyle.Fill;
            lblInfoChuyen.Font = new Font("Segoe UI", 9.5F);
            lblInfoChuyen.ForeColor = Color.FromArgb(30, 41, 59);
            lblInfoChuyen.Location = new Point(3, 122);
            lblInfoChuyen.Name = "lblInfoChuyen";
            lblInfoChuyen.Size = new Size(276, 34);
            lblInfoChuyen.TabIndex = 4;
            lblInfoChuyen.Text = "Chưa chọn chuyến";
            lblInfoChuyen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblInfoXeTitle
            // 
            lblInfoXeTitle.Dock = DockStyle.Fill;
            lblInfoXeTitle.Font = new Font("Segoe UI", 8.5F);
            lblInfoXeTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblInfoXeTitle.Location = new Point(3, 156);
            lblInfoXeTitle.Name = "lblInfoXeTitle";
            lblInfoXeTitle.Size = new Size(276, 22);
            lblInfoXeTitle.TabIndex = 5;
            lblInfoXeTitle.Text = "XE PHỤC VỤ";
            lblInfoXeTitle.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblInfoXe
            // 
            lblInfoXe.Dock = DockStyle.Fill;
            lblInfoXe.Font = new Font("Segoe UI", 9.5F);
            lblInfoXe.ForeColor = Color.FromArgb(30, 41, 59);
            lblInfoXe.Location = new Point(3, 178);
            lblInfoXe.Name = "lblInfoXe";
            lblInfoXe.Size = new Size(276, 50);
            lblInfoXe.TabIndex = 6;
            lblInfoXe.Text = "—";
            lblInfoXe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblInfoGiaTitle
            // 
            lblInfoGiaTitle.Dock = DockStyle.Fill;
            lblInfoGiaTitle.Font = new Font("Segoe UI", 8.5F);
            lblInfoGiaTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblInfoGiaTitle.Location = new Point(3, 228);
            lblInfoGiaTitle.Name = "lblInfoGiaTitle";
            lblInfoGiaTitle.Size = new Size(276, 22);
            lblInfoGiaTitle.TabIndex = 7;
            lblInfoGiaTitle.Text = "GIÁ VÉ";
            lblInfoGiaTitle.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblInfoGia
            // 
            lblInfoGia.Dock = DockStyle.Fill;
            lblInfoGia.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblInfoGia.ForeColor = Color.FromArgb(16, 185, 129);
            lblInfoGia.Location = new Point(3, 250);
            lblInfoGia.Name = "lblInfoGia";
            lblInfoGia.Size = new Size(276, 34);
            lblInfoGia.TabIndex = 8;
            lblInfoGia.Text = "0 VNĐ";
            lblInfoGia.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblInfoGheTitle
            // 
            lblInfoGheTitle.Dock = DockStyle.Fill;
            lblInfoGheTitle.Font = new Font("Segoe UI", 8.5F);
            lblInfoGheTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblInfoGheTitle.Location = new Point(3, 284);
            lblInfoGheTitle.Name = "lblInfoGheTitle";
            lblInfoGheTitle.Size = new Size(276, 22);
            lblInfoGheTitle.TabIndex = 9;
            lblInfoGheTitle.Text = "GHẾ ĐANG CHỌN";
            lblInfoGheTitle.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblInfoGhe
            // 
            lblInfoGhe.Dock = DockStyle.Fill;
            lblInfoGhe.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblInfoGhe.ForeColor = Color.FromArgb(71, 85, 105);
            lblInfoGhe.Location = new Point(3, 306);
            lblInfoGhe.Name = "lblInfoGhe";
            lblInfoGhe.Size = new Size(276, 40);
            lblInfoGhe.TabIndex = 10;
            lblInfoGhe.Text = "Chưa chọn ghế";
            lblInfoGhe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlInfoDivider
            // 
            pnlInfoDivider.BackColor = Color.FromArgb(226, 232, 240);
            pnlInfoDivider.Dock = DockStyle.Fill;
            pnlInfoDivider.Location = new Point(3, 354);
            pnlInfoDivider.Margin = new Padding(0, 8, 0, 8);
            pnlInfoDivider.Name = "pnlInfoDivider";
            pnlInfoDivider.Size = new Size(276, 2);
            pnlInfoDivider.TabIndex = 11;
            // 
            // lblInfoGuideTitle
            // 
            lblInfoGuideTitle.Dock = DockStyle.Fill;
            lblInfoGuideTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblInfoGuideTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblInfoGuideTitle.Location = new Point(3, 372);
            lblInfoGuideTitle.Name = "lblInfoGuideTitle";
            lblInfoGuideTitle.Size = new Size(276, 32);
            lblInfoGuideTitle.TabIndex = 12;
            lblInfoGuideTitle.Text = "HƯỚNG DẪN ĐẶT VÉ";
            lblInfoGuideTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblInfoGuideBody
            // 
            lblInfoGuideBody.Dock = DockStyle.Fill;
            lblInfoGuideBody.Font = new Font("Segoe UI", 9F);
            lblInfoGuideBody.ForeColor = Color.FromArgb(71, 85, 105);
            lblInfoGuideBody.Location = new Point(3, 404);
            lblInfoGuideBody.Name = "lblInfoGuideBody";
            lblInfoGuideBody.Padding = new Padding(0, 6, 0, 0);
            lblInfoGuideBody.Size = new Size(276, 339);
            lblInfoGuideBody.TabIndex = 13;
            lblInfoGuideBody.Text = "1. Chọn ghế trống màu xanh trên sơ đồ.\r\n2. Ghế đã chọn chuyển màu cam.\r\n3. Điền họ tên và số điện thoại.\r\n4. Nhập mã khuyến mãi nếu có.\r\n5. Bấm Xác Nhận & Thanh Toán.";
            // 
            // pnlLegend
            // 
            pnlLegend.BackColor = Color.White;
            pnlLegend.Controls.Add(flpLegend);
            pnlLegend.Dock = DockStyle.Top;
            pnlLegend.Location = new Point(12, 12);
            pnlLegend.Margin = new Padding(3, 4, 3, 4);
            pnlLegend.Name = "pnlLegend";
            pnlLegend.Padding = new Padding(8, 6, 8, 6);
            pnlLegend.Size = new Size(790, 42);
            pnlLegend.TabIndex = 0;
            // 
            // flpLegend
            // 
            flpLegend.Controls.Add(pnlLegendAvailColor);
            flpLegend.Controls.Add(lblLegendAvail);
            flpLegend.Controls.Add(pnlLegendSelColor);
            flpLegend.Controls.Add(lblLegendSel);
            flpLegend.Controls.Add(pnlLegendBookedColor);
            flpLegend.Controls.Add(lblLegendBooked);
            flpLegend.Controls.Add(lblLegendSteering);
            flpLegend.Dock = DockStyle.Fill;
            flpLegend.Font = new Font("Segoe UI", 9F);
            flpLegend.Location = new Point(8, 6);
            flpLegend.Margin = new Padding(3, 4, 3, 4);
            flpLegend.Name = "flpLegend";
            flpLegend.Size = new Size(774, 30);
            flpLegend.TabIndex = 0;
            // 
            // pnlLegendAvailColor
            // 
            pnlLegendAvailColor.BackColor = Color.FromArgb(224, 242, 254);
            pnlLegendAvailColor.BorderStyle = BorderStyle.FixedSingle;
            pnlLegendAvailColor.Location = new Point(3, 5);
            pnlLegendAvailColor.Margin = new Padding(3, 5, 3, 3);
            pnlLegendAvailColor.Name = "pnlLegendAvailColor";
            pnlLegendAvailColor.Size = new Size(20, 20);
            pnlLegendAvailColor.TabIndex = 0;
            // 
            // lblLegendAvail
            // 
            lblLegendAvail.AutoSize = true;
            lblLegendAvail.ForeColor = Color.FromArgb(51, 65, 85);
            lblLegendAvail.Location = new Point(29, 4);
            lblLegendAvail.Margin = new Padding(3, 4, 18, 0);
            lblLegendAvail.Name = "lblLegendAvail";
            lblLegendAvail.Size = new Size(75, 20);
            lblLegendAvail.TabIndex = 1;
            lblLegendAvail.Text = "Ghế trống";
            // 
            // pnlLegendSelColor
            // 
            pnlLegendSelColor.BackColor = Color.FromArgb(249, 115, 22);
            pnlLegendSelColor.BorderStyle = BorderStyle.FixedSingle;
            pnlLegendSelColor.Location = new Point(125, 5);
            pnlLegendSelColor.Margin = new Padding(3, 5, 3, 3);
            pnlLegendSelColor.Name = "pnlLegendSelColor";
            pnlLegendSelColor.Size = new Size(20, 20);
            pnlLegendSelColor.TabIndex = 2;
            // 
            // lblLegendSel
            // 
            lblLegendSel.AutoSize = true;
            lblLegendSel.ForeColor = Color.FromArgb(51, 65, 85);
            lblLegendSel.Location = new Point(151, 4);
            lblLegendSel.Margin = new Padding(3, 4, 18, 0);
            lblLegendSel.Name = "lblLegendSel";
            lblLegendSel.Size = new Size(81, 20);
            lblLegendSel.TabIndex = 3;
            lblLegendSel.Text = "Đang chọn";
            // 
            // pnlLegendBookedColor
            // 
            pnlLegendBookedColor.BackColor = Color.FromArgb(148, 163, 184);
            pnlLegendBookedColor.BorderStyle = BorderStyle.FixedSingle;
            pnlLegendBookedColor.Location = new Point(253, 5);
            pnlLegendBookedColor.Margin = new Padding(3, 5, 3, 3);
            pnlLegendBookedColor.Name = "pnlLegendBookedColor";
            pnlLegendBookedColor.Size = new Size(20, 20);
            pnlLegendBookedColor.TabIndex = 4;
            // 
            // lblLegendBooked
            // 
            lblLegendBooked.AutoSize = true;
            lblLegendBooked.ForeColor = Color.FromArgb(51, 65, 85);
            lblLegendBooked.Location = new Point(279, 4);
            lblLegendBooked.Margin = new Padding(3, 4, 18, 0);
            lblLegendBooked.Name = "lblLegendBooked";
            lblLegendBooked.Size = new Size(57, 20);
            lblLegendBooked.TabIndex = 5;
            lblLegendBooked.Text = "Đã bán";
            // 
            // lblLegendSteering
            // 
            lblLegendSteering.AutoSize = true;
            lblLegendSteering.ForeColor = Color.FromArgb(100, 116, 139);
            lblLegendSteering.Location = new Point(357, 4);
            lblLegendSteering.Margin = new Padding(3, 4, 3, 0);
            lblLegendSteering.Name = "lblLegendSteering";
            lblLegendSteering.Size = new Size(80, 20);
            lblLegendSteering.TabIndex = 6;
            lblLegendSteering.Text = "\U0001f6de Đầu xe";
            // 
            // errorProviderMain
            // 
            errorProviderMain.ContainerControl = this;
            // 
            // UcCustomerBooking
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(splitMain);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            Name = "UcCustomerBooking";
            Size = new Size(1300, 850);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            pnlLeftScroll.ResumeLayout(false);
            flpButtons.ResumeLayout(false);
            grpThanhToan.ResumeLayout(false);
            tlpThanhToan.ResumeLayout(false);
            tlpThanhToan.PerformLayout();
            pnlKhuyenMaiBox.ResumeLayout(false);
            pnlKhuyenMaiBox.PerformLayout();
            grpThongTinKhach.ResumeLayout(false);
            tlpKhachHang.ResumeLayout(false);
            tlpKhachHang.PerformLayout();
            grpTimChuyen.ResumeLayout(false);
            tlpTimChuyen.ResumeLayout(false);
            tlpTimChuyen.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlTripInfo.ResumeLayout(false);
            tlpTripInfo.ResumeLayout(false);
            tlpTripInfo.PerformLayout();
            pnlLegend.ResumeLayout(false);
            flpLegend.ResumeLayout(false);
            flpLegend.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitMain;
        private Panel pnlLeftScroll;
        private GroupBox grpTimChuyen;
        private TableLayoutPanel tlpTimChuyen;
        private Label lblTimChuyen;
        private TextBox txtTimChuyen;
        private Label lblTuyenXe;
        private ComboBox cboTuyenXe;
        private Label lblNgayDi;
        private DateTimePicker dtpNgayDi;
        private Label lblChuyenXe;
        private ComboBox cboChuyenXe;
        private FlowLayoutPanel flpTripButtons;
        private FontAwesome.Sharp.IconButton btnTimChuyen;
        private FontAwesome.Sharp.IconButton btnXemBanDo;
        private GroupBox grpThongTinKhach;
        private TableLayoutPanel tlpKhachHang;
        private Label lblTenKhachHang;
        private TextBox txtTenKhachHang;
        private Label lblSoDienThoai;
        private TextBox txtSoDienThoai;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblGhiChu;
        private TextBox txtGhiChu;
        private GroupBox grpThanhToan;
        private TableLayoutPanel tlpThanhToan;
        private Label lblDanhSachGheTitle;
        private Label lblDanhSachGhe;
        private Label lblDonGiaTitle;
        private Label lblDonGia;
        private Label lblMaKhuyenMai;
        private Panel pnlKhuyenMaiBox;
        private TextBox txtMaKhuyenMai;
        private Button btnApDungKhuyenMai;
        private Label lblTienGiamTitle;
        private Label lblTienGiam;
        private Label lblTongTienTitle;
        private Label lblTongTien;
        private Label lblPhuongThucTitle;
        private ComboBox cboPhuongThucThanhToan;
        private FlowLayoutPanel flpButtons;
        private FontAwesome.Sharp.IconButton btnDatVe;
        private FontAwesome.Sharp.IconButton btnHuyChon;
        private FontAwesome.Sharp.IconButton btnXemLichSu;
        private Panel pnlRight;
        private Components.SeatMapControl seatMapControl;
        private Panel pnlTripInfo;
        private TableLayoutPanel tlpTripInfo;
        private Label lblInfoHeading;
        private Label lblInfoTuyenTitle;
        private Label lblInfoTuyen;
        private Label lblInfoChuyenTitle;
        private Label lblInfoChuyen;
        private Label lblInfoXeTitle;
        private Label lblInfoXe;
        private Label lblInfoGiaTitle;
        private Label lblInfoGia;
        private Label lblInfoGheTitle;
        private Label lblInfoGhe;
        private Panel pnlInfoDivider;
        private Label lblInfoGuideTitle;
        private Label lblInfoGuideBody;
        private Panel pnlLegend;
        private FlowLayoutPanel flpLegend;
        private Panel pnlLegendAvailColor;
        private Label lblLegendAvail;
        private Panel pnlLegendSelColor;
        private Label lblLegendSel;
        private Panel pnlLegendBookedColor;
        private Label lblLegendBooked;
        private Label lblLegendSteering;
        private ErrorProvider errorProviderMain;
    }
}
