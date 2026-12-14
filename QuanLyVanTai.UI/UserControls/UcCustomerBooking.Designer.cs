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
            pnlTopSearch = new Panel();
            tlpSearch = new TableLayoutPanel();
            lblNoiDi = new Label();
            cboNoiDi = new ComboBox();
            btnDoiChieu = new FontAwesome.Sharp.IconButton();
            lblNoiDen = new Label();
            cboNoiDen = new ComboBox();
            lblNgayDi = new Label();
            pnlDatePick = new Panel();
            dtpNgayDi = new DateTimePicker();
            btnNgaySau = new FontAwesome.Sharp.IconButton();
            btnNgayTruoc = new FontAwesome.Sharp.IconButton();
            btnTimChuyen = new FontAwesome.Sharp.IconButton();
            lblStep1Badge = new Label();
            pnlBottom = new Panel();
            lblTomTat = new Label();
            flpActions = new FlowLayoutPanel();
            btnDatVe = new FontAwesome.Sharp.IconButton();
            btnHuyChon = new FontAwesome.Sharp.IconButton();
            flpActionsLeft = new FlowLayoutPanel();
            btnXemLichSu = new FontAwesome.Sharp.IconButton();
            btnXemBanDo = new FontAwesome.Sharp.IconButton();
            splitMain = new SplitContainer();
            splitLeft = new SplitContainer();
            grpChonChuyen = new GroupBox();
            dgvChuyenXe = new DataGridView();
            lblSoChuyen = new Label();
            grpChonCho = new GroupBox();
            seatMapControl = new QuanLyVanTai.UI.Components.SeatMapControl();
            pnlLegend = new Panel();
            flpLegend = new FlowLayoutPanel();
            pnlLegendAvailColor = new Panel();
            lblLegendAvail = new Label();
            pnlLegendSelColor = new Panel();
            lblLegendSel = new Label();
            pnlLegendBookedColor = new Panel();
            lblLegendBooked = new Label();
            lblLegendSteering = new Label();
            pnlRightScroll = new Panel();
            grpThanhToan = new GroupBox();
            tlpThanhToan = new TableLayoutPanel();
            lblTTChuyenTitle = new Label();
            lblTTChuyen = new Label();
            lblTTGheTitle = new Label();
            lblTTGhe = new Label();
            lblDonGiaTitle = new Label();
            lblDonGia = new Label();
            lblMaKhuyenMai = new Label();
            pnlKhuyenMaiBox = new Panel();
            txtMaKhuyenMai = new TextBox();
            btnApDungKhuyenMai = new FontAwesome.Sharp.IconButton();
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
            errorProviderMain = new ErrorProvider(components);
            toolTipMain = new ToolTip(components);
            pnlTopSearch.SuspendLayout();
            tlpSearch.SuspendLayout();
            pnlDatePick.SuspendLayout();
            pnlBottom.SuspendLayout();
            flpActions.SuspendLayout();
            flpActionsLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitLeft).BeginInit();
            splitLeft.Panel1.SuspendLayout();
            splitLeft.Panel2.SuspendLayout();
            splitLeft.SuspendLayout();
            grpChonChuyen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChuyenXe).BeginInit();
            grpChonCho.SuspendLayout();
            pnlLegend.SuspendLayout();
            flpLegend.SuspendLayout();
            pnlRightScroll.SuspendLayout();
            grpThanhToan.SuspendLayout();
            tlpThanhToan.SuspendLayout();
            pnlKhuyenMaiBox.SuspendLayout();
            grpThongTinKhach.SuspendLayout();
            tlpKhachHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).BeginInit();
            SuspendLayout();
            // 
            // pnlTopSearch
            // 
            pnlTopSearch.BackColor = Color.White;
            pnlTopSearch.Controls.Add(tlpSearch);
            pnlTopSearch.Dock = DockStyle.Top;
            pnlTopSearch.Location = new Point(0, 0);
            pnlTopSearch.Name = "pnlTopSearch";
            pnlTopSearch.Padding = new Padding(14, 10, 14, 10);
            pnlTopSearch.Size = new Size(1300, 82);
            pnlTopSearch.TabIndex = 0;
            // 
            // tlpSearch
            // 
            tlpSearch.ColumnCount = 6;
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48F));
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 175F));
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            tlpSearch.Controls.Add(lblNoiDi, 0, 0);
            tlpSearch.Controls.Add(cboNoiDi, 0, 1);
            tlpSearch.Controls.Add(btnDoiChieu, 1, 1);
            tlpSearch.Controls.Add(lblNoiDen, 2, 0);
            tlpSearch.Controls.Add(cboNoiDen, 2, 1);
            tlpSearch.Controls.Add(lblNgayDi, 3, 0);
            tlpSearch.Controls.Add(pnlDatePick, 3, 1);
            tlpSearch.Controls.Add(btnTimChuyen, 4, 1);
            tlpSearch.Controls.Add(lblStep1Badge, 5, 1);
            tlpSearch.Dock = DockStyle.Fill;
            tlpSearch.Location = new Point(14, 10);
            tlpSearch.Name = "tlpSearch";
            tlpSearch.RowCount = 2;
            tlpSearch.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSearch.Size = new Size(1272, 62);
            tlpSearch.TabIndex = 0;
            // 
            // lblNoiDi
            // 
            lblNoiDi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblNoiDi.AutoSize = true;
            lblNoiDi.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblNoiDi.ForeColor = Color.FromArgb(37, 99, 235);
            lblNoiDi.Location = new Point(3, 2);
            lblNoiDi.Name = "lblNoiDi";
            lblNoiDi.Size = new Size(76, 20);
            lblNoiDi.TabIndex = 0;
            lblNoiDi.Text = "① NƠI ĐI";
            // 
            // cboNoiDi
            // 
            cboNoiDi.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboNoiDi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNoiDi.Font = new Font("Segoe UI", 10F);
            cboNoiDi.FormattingEnabled = true;
            cboNoiDi.Location = new Point(3, 26);
            cboNoiDi.Name = "cboNoiDi";
            cboNoiDi.Size = new Size(287, 31);
            cboNoiDi.TabIndex = 1;
            // 
            // btnDoiChieu
            // 
            btnDoiChieu.Anchor = AnchorStyles.None;
            btnDoiChieu.BackColor = Color.White;
            btnDoiChieu.Cursor = Cursors.Hand;
            btnDoiChieu.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnDoiChieu.FlatStyle = FlatStyle.Flat;
            btnDoiChieu.ForeColor = Color.FromArgb(37, 99, 235);
            btnDoiChieu.IconChar = FontAwesome.Sharp.IconChar.ExchangeAlt;
            btnDoiChieu.IconColor = Color.FromArgb(37, 99, 235);
            btnDoiChieu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnDoiChieu.IconSize = 16;
            btnDoiChieu.Location = new Point(299, 25);
            btnDoiChieu.Name = "btnDoiChieu";
            btnDoiChieu.Size = new Size(36, 34);
            btnDoiChieu.TabIndex = 2;
            toolTipMain.SetToolTip(btnDoiChieu, "Đổi chiều nơi đi / nơi đến");
            btnDoiChieu.UseVisualStyleBackColor = false;
            // 
            // lblNoiDen
            // 
            lblNoiDen.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblNoiDen.AutoSize = true;
            lblNoiDen.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblNoiDen.ForeColor = Color.FromArgb(37, 99, 235);
            lblNoiDen.Location = new Point(344, 2);
            lblNoiDen.Name = "lblNoiDen";
            lblNoiDen.Size = new Size(73, 20);
            lblNoiDen.TabIndex = 3;
            lblNoiDen.Text = "NƠI ĐẾN";
            // 
            // cboNoiDen
            // 
            cboNoiDen.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboNoiDen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNoiDen.Font = new Font("Segoe UI", 10F);
            cboNoiDen.FormattingEnabled = true;
            cboNoiDen.Location = new Point(344, 26);
            cboNoiDen.Margin = new Padding(3, 3, 8, 3);
            cboNoiDen.Name = "cboNoiDen";
            cboNoiDen.Size = new Size(282, 31);
            cboNoiDen.TabIndex = 4;
            // 
            // lblNgayDi
            // 
            lblNgayDi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblNgayDi.AutoSize = true;
            lblNgayDi.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblNgayDi.ForeColor = Color.FromArgb(71, 85, 105);
            lblNgayDi.Location = new Point(637, 2);
            lblNgayDi.Name = "lblNgayDi";
            lblNgayDi.Size = new Size(142, 20);
            lblNgayDi.TabIndex = 5;
            lblNgayDi.Text = "NGÀY KHỞI HÀNH";
            // 
            // pnlDatePick
            // 
            pnlDatePick.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlDatePick.Controls.Add(dtpNgayDi);
            pnlDatePick.Controls.Add(btnNgaySau);
            pnlDatePick.Controls.Add(btnNgayTruoc);
            pnlDatePick.Location = new Point(637, 24);
            pnlDatePick.Margin = new Padding(3, 2, 8, 2);
            pnlDatePick.Name = "pnlDatePick";
            pnlDatePick.Size = new Size(261, 36);
            pnlDatePick.TabIndex = 6;
            // 
            // dtpNgayDi
            // 
            dtpNgayDi.CustomFormat = "dd/MM/yyyy";
            dtpNgayDi.Dock = DockStyle.Fill;
            dtpNgayDi.Font = new Font("Segoe UI", 10F);
            dtpNgayDi.Format = DateTimePickerFormat.Custom;
            dtpNgayDi.Location = new Point(34, 0);
            dtpNgayDi.MinDate = new DateTime(2025, 1, 1, 0, 0, 0, 0);
            dtpNgayDi.Name = "dtpNgayDi";
            dtpNgayDi.Size = new Size(193, 30);
            dtpNgayDi.TabIndex = 1;
            // 
            // btnNgaySau
            // 
            btnNgaySau.BackColor = Color.White;
            btnNgaySau.Cursor = Cursors.Hand;
            btnNgaySau.Dock = DockStyle.Right;
            btnNgaySau.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnNgaySau.FlatStyle = FlatStyle.Flat;
            btnNgaySau.IconChar = FontAwesome.Sharp.IconChar.ChevronRight;
            btnNgaySau.IconColor = Color.FromArgb(71, 85, 105);
            btnNgaySau.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnNgaySau.IconSize = 14;
            btnNgaySau.Location = new Point(227, 0);
            btnNgaySau.Name = "btnNgaySau";
            btnNgaySau.Size = new Size(34, 36);
            btnNgaySau.TabIndex = 2;
            toolTipMain.SetToolTip(btnNgaySau, "Ngày sau");
            btnNgaySau.UseVisualStyleBackColor = false;
            // 
            // btnNgayTruoc
            // 
            btnNgayTruoc.BackColor = Color.White;
            btnNgayTruoc.Cursor = Cursors.Hand;
            btnNgayTruoc.Dock = DockStyle.Left;
            btnNgayTruoc.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnNgayTruoc.FlatStyle = FlatStyle.Flat;
            btnNgayTruoc.IconChar = FontAwesome.Sharp.IconChar.ChevronLeft;
            btnNgayTruoc.IconColor = Color.FromArgb(71, 85, 105);
            btnNgayTruoc.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnNgayTruoc.IconSize = 14;
            btnNgayTruoc.Location = new Point(0, 0);
            btnNgayTruoc.Name = "btnNgayTruoc";
            btnNgayTruoc.Size = new Size(34, 36);
            btnNgayTruoc.TabIndex = 0;
            toolTipMain.SetToolTip(btnNgayTruoc, "Ngày trước");
            btnNgayTruoc.UseVisualStyleBackColor = false;
            // 
            // btnTimChuyen
            // 
            btnTimChuyen.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnTimChuyen.BackColor = Color.White;
            btnTimChuyen.Cursor = Cursors.Hand;
            btnTimChuyen.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnTimChuyen.FlatStyle = FlatStyle.Flat;
            btnTimChuyen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTimChuyen.ForeColor = Color.FromArgb(37, 99, 235);
            btnTimChuyen.IconChar = FontAwesome.Sharp.IconChar.TableList;
            btnTimChuyen.IconColor = Color.FromArgb(37, 99, 235);
            btnTimChuyen.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnTimChuyen.IconSize = 16;
            btnTimChuyen.Location = new Point(909, 23);
            btnTimChuyen.Margin = new Padding(3, 1, 6, 1);
            btnTimChuyen.Name = "btnTimChuyen";
            btnTimChuyen.Padding = new Padding(6, 0, 6, 0);
            btnTimChuyen.Size = new Size(166, 38);
            btnTimChuyen.TabIndex = 7;
            btnTimChuyen.Text = "Bảng chuyến";
            btnTimChuyen.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTimChuyen.UseVisualStyleBackColor = false;
            // 
            // lblStep1Badge
            // 
            lblStep1Badge.AutoEllipsis = true;
            lblStep1Badge.Dock = DockStyle.Fill;
            lblStep1Badge.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblStep1Badge.ForeColor = Color.FromArgb(6, 95, 70);
            lblStep1Badge.Location = new Point(1084, 22);
            lblStep1Badge.Name = "lblStep1Badge";
            lblStep1Badge.Size = new Size(185, 40);
            lblStep1Badge.TabIndex = 8;
            lblStep1Badge.Text = "Chọn tuyến để xem chuyến";
            lblStep1Badge.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.White;
            pnlBottom.Controls.Add(lblTomTat);
            pnlBottom.Controls.Add(flpActions);
            pnlBottom.Controls.Add(flpActionsLeft);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 790);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(12, 8, 12, 8);
            pnlBottom.Size = new Size(1300, 60);
            pnlBottom.TabIndex = 2;
            // 
            // lblTomTat
            // 
            lblTomTat.AutoEllipsis = true;
            lblTomTat.Dock = DockStyle.Fill;
            lblTomTat.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTomTat.ForeColor = Color.FromArgb(30, 41, 59);
            lblTomTat.Location = new Point(353, 8);
            lblTomTat.Name = "lblTomTat";
            lblTomTat.Padding = new Padding(12, 0, 12, 0);
            lblTomTat.Size = new Size(511, 44);
            lblTomTat.TabIndex = 1;
            lblTomTat.Text = "Chọn chuyến xe và vị trí ghế để đặt vé.";
            lblTomTat.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flpActions
            // 
            flpActions.AutoSize = true;
            flpActions.Controls.Add(btnDatVe);
            flpActions.Controls.Add(btnHuyChon);
            flpActions.Dock = DockStyle.Right;
            flpActions.FlowDirection = FlowDirection.RightToLeft;
            flpActions.Location = new Point(864, 8);
            flpActions.Name = "flpActions";
            flpActions.Padding = new Padding(0, 3, 0, 0);
            flpActions.Size = new Size(424, 44);
            flpActions.TabIndex = 2;
            flpActions.WrapContents = false;
            // 
            // btnDatVe
            // 
            btnDatVe.BackColor = Color.FromArgb(16, 185, 129);
            btnDatVe.Cursor = Cursors.Hand;
            btnDatVe.FlatAppearance.BorderSize = 0;
            btnDatVe.FlatStyle = FlatStyle.Flat;
            btnDatVe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDatVe.ForeColor = Color.White;
            btnDatVe.IconChar = FontAwesome.Sharp.IconChar.CheckCircle;
            btnDatVe.IconColor = Color.White;
            btnDatVe.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnDatVe.IconSize = 18;
            btnDatVe.Location = new Point(199, 5);
            btnDatVe.Margin = new Padding(6, 2, 0, 2);
            btnDatVe.Name = "btnDatVe";
            btnDatVe.Padding = new Padding(10, 0, 12, 0);
            btnDatVe.Size = new Size(225, 38);
            btnDatVe.TabIndex = 0;
            btnDatVe.Text = "Xác nhận & Thanh toán";
            btnDatVe.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDatVe.UseVisualStyleBackColor = false;
            // 
            // btnHuyChon
            // 
            btnHuyChon.BackColor = Color.White;
            btnHuyChon.Cursor = Cursors.Hand;
            btnHuyChon.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnHuyChon.FlatStyle = FlatStyle.Flat;
            btnHuyChon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHuyChon.ForeColor = Color.FromArgb(71, 85, 105);
            btnHuyChon.IconChar = FontAwesome.Sharp.IconChar.RotateBack;
            btnHuyChon.IconColor = Color.FromArgb(71, 85, 105);
            btnHuyChon.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnHuyChon.IconSize = 18;
            btnHuyChon.Location = new Point(6, 5);
            btnHuyChon.Margin = new Padding(6, 2, 0, 2);
            btnHuyChon.Name = "btnHuyChon";
            btnHuyChon.Padding = new Padding(8, 0, 10, 0);
            btnHuyChon.Size = new Size(187, 38);
            btnHuyChon.TabIndex = 1;
            btnHuyChon.Text = "Bỏ chọn ghế";
            btnHuyChon.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHuyChon.UseVisualStyleBackColor = false;
            // 
            // flpActionsLeft
            // 
            flpActionsLeft.AutoSize = true;
            flpActionsLeft.Controls.Add(btnXemLichSu);
            flpActionsLeft.Controls.Add(btnXemBanDo);
            flpActionsLeft.Dock = DockStyle.Left;
            flpActionsLeft.Location = new Point(12, 8);
            flpActionsLeft.Name = "flpActionsLeft";
            flpActionsLeft.Padding = new Padding(0, 3, 0, 0);
            flpActionsLeft.Size = new Size(341, 44);
            flpActionsLeft.TabIndex = 0;
            flpActionsLeft.WrapContents = false;
            // 
            // btnXemLichSu
            // 
            btnXemLichSu.BackColor = Color.White;
            btnXemLichSu.Cursor = Cursors.Hand;
            btnXemLichSu.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnXemLichSu.FlatStyle = FlatStyle.Flat;
            btnXemLichSu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXemLichSu.ForeColor = Color.FromArgb(37, 99, 235);
            btnXemLichSu.IconChar = FontAwesome.Sharp.IconChar.ClockRotateLeft;
            btnXemLichSu.IconColor = Color.FromArgb(37, 99, 235);
            btnXemLichSu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnXemLichSu.IconSize = 18;
            btnXemLichSu.Location = new Point(0, 5);
            btnXemLichSu.Margin = new Padding(0, 2, 6, 2);
            btnXemLichSu.Name = "btnXemLichSu";
            btnXemLichSu.Padding = new Padding(8, 0, 10, 0);
            btnXemLichSu.Size = new Size(177, 38);
            btnXemLichSu.TabIndex = 0;
            btnXemLichSu.Text = "Lịch sử vé của tôi";
            btnXemLichSu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXemLichSu.UseVisualStyleBackColor = false;
            // 
            // btnXemBanDo
            // 
            btnXemBanDo.BackColor = Color.White;
            btnXemBanDo.Cursor = Cursors.Hand;
            btnXemBanDo.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnXemBanDo.FlatStyle = FlatStyle.Flat;
            btnXemBanDo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXemBanDo.ForeColor = Color.FromArgb(37, 99, 235);
            btnXemBanDo.IconChar = FontAwesome.Sharp.IconChar.MapLocationDot;
            btnXemBanDo.IconColor = Color.FromArgb(37, 99, 235);
            btnXemBanDo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnXemBanDo.IconSize = 18;
            btnXemBanDo.Location = new Point(183, 5);
            btnXemBanDo.Margin = new Padding(0, 2, 6, 2);
            btnXemBanDo.Name = "btnXemBanDo";
            btnXemBanDo.Padding = new Padding(8, 0, 10, 0);
            btnXemBanDo.Size = new Size(152, 38);
            btnXemBanDo.TabIndex = 1;
            btnXemBanDo.Text = "Xem bản đồ";
            btnXemBanDo.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXemBanDo.UseVisualStyleBackColor = false;
            // 
            // splitMain
            // 
            splitMain.BackColor = Color.FromArgb(226, 232, 240);
            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel2;
            splitMain.Location = new Point(0, 82);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.BackColor = Color.FromArgb(248, 250, 252);
            splitMain.Panel1.Controls.Add(splitLeft);
            splitMain.Panel1.Padding = new Padding(10, 10, 4, 10);
            splitMain.Panel1MinSize = 620;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.BackColor = Color.FromArgb(248, 250, 252);
            splitMain.Panel2.Controls.Add(pnlRightScroll);
            splitMain.Panel2.Padding = new Padding(4, 10, 10, 10);
            splitMain.Panel2MinSize = 380;
            splitMain.Size = new Size(1300, 708);
            splitMain.SplitterDistance = 876;
            splitMain.SplitterWidth = 6;
            splitMain.TabIndex = 1;
            // 
            // splitLeft
            // 
            splitLeft.BackColor = Color.FromArgb(226, 232, 240);
            splitLeft.Dock = DockStyle.Fill;
            splitLeft.Location = new Point(10, 10);
            splitLeft.Name = "splitLeft";
            // 
            // splitLeft.Panel1
            // 
            splitLeft.Panel1.BackColor = Color.FromArgb(248, 250, 252);
            splitLeft.Panel1.Controls.Add(grpChonChuyen);
            splitLeft.Panel1MinSize = 320;
            // 
            // splitLeft.Panel2
            // 
            splitLeft.Panel2.BackColor = Color.FromArgb(248, 250, 252);
            splitLeft.Panel2.Controls.Add(grpChonCho);
            splitLeft.Panel2MinSize = 290;
            splitLeft.Size = new Size(862, 688);
            splitLeft.SplitterDistance = 436;
            splitLeft.SplitterWidth = 6;
            splitLeft.TabIndex = 0;
            // 
            // grpChonChuyen
            // 
            grpChonChuyen.BackColor = Color.White;
            grpChonChuyen.Controls.Add(dgvChuyenXe);
            grpChonChuyen.Controls.Add(lblSoChuyen);
            grpChonChuyen.Dock = DockStyle.Fill;
            grpChonChuyen.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            grpChonChuyen.ForeColor = Color.FromArgb(15, 23, 42);
            grpChonChuyen.Location = new Point(0, 0);
            grpChonChuyen.Name = "grpChonChuyen";
            grpChonChuyen.Padding = new Padding(10, 6, 10, 8);
            grpChonChuyen.Size = new Size(436, 688);
            grpChonChuyen.TabIndex = 0;
            grpChonChuyen.TabStop = false;
            grpChonChuyen.Text = " ② Chọn Chuyến Xe ";
            // 
            // dgvChuyenXe
            // 
            dgvChuyenXe.AllowUserToAddRows = false;
            dgvChuyenXe.AllowUserToDeleteRows = false;
            dgvChuyenXe.AllowUserToResizeRows = false;
            dgvChuyenXe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChuyenXe.BackgroundColor = Color.White;
            dgvChuyenXe.BorderStyle = BorderStyle.None;
            dgvChuyenXe.ColumnHeadersHeight = 29;
            dgvChuyenXe.Dock = DockStyle.Fill;
            dgvChuyenXe.Location = new Point(10, 52);
            dgvChuyenXe.MultiSelect = false;
            dgvChuyenXe.Name = "dgvChuyenXe";
            dgvChuyenXe.ReadOnly = true;
            dgvChuyenXe.RowHeadersVisible = false;
            dgvChuyenXe.RowHeadersWidth = 51;
            dgvChuyenXe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChuyenXe.Size = new Size(416, 628);
            dgvChuyenXe.TabIndex = 1;
            // 
            // lblSoChuyen
            // 
            lblSoChuyen.Dock = DockStyle.Top;
            lblSoChuyen.Font = new Font("Segoe UI", 8.5F);
            lblSoChuyen.ForeColor = Color.FromArgb(100, 116, 139);
            lblSoChuyen.Location = new Point(10, 28);
            lblSoChuyen.Name = "lblSoChuyen";
            lblSoChuyen.Size = new Size(416, 24);
            lblSoChuyen.TabIndex = 0;
            lblSoChuyen.Text = "Nhấp chọn một chuyến bên dưới để mở sơ đồ chỗ ngồi.";
            lblSoChuyen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grpChonCho
            // 
            grpChonCho.BackColor = Color.White;
            grpChonCho.Controls.Add(seatMapControl);
            grpChonCho.Controls.Add(pnlLegend);
            grpChonCho.Dock = DockStyle.Fill;
            grpChonCho.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            grpChonCho.ForeColor = Color.FromArgb(15, 23, 42);
            grpChonCho.Location = new Point(0, 0);
            grpChonCho.Name = "grpChonCho";
            grpChonCho.Padding = new Padding(10, 6, 10, 8);
            grpChonCho.Size = new Size(420, 688);
            grpChonCho.TabIndex = 0;
            grpChonCho.TabStop = false;
            grpChonCho.Text = " ③ Chọn Chỗ Ngồi ";
            // 
            // seatMapControl
            // 
            seatMapControl.AutoScroll = true;
            seatMapControl.BackColor = Color.FromArgb(248, 250, 252);
            seatMapControl.Dock = DockStyle.Fill;
            seatMapControl.Location = new Point(10, 62);
            seatMapControl.Name = "seatMapControl";
            seatMapControl.Size = new Size(400, 618);
            seatMapControl.TabIndex = 1;
            // 
            // pnlLegend
            // 
            pnlLegend.BackColor = Color.White;
            pnlLegend.Controls.Add(flpLegend);
            pnlLegend.Dock = DockStyle.Top;
            pnlLegend.Location = new Point(10, 28);
            pnlLegend.Name = "pnlLegend";
            pnlLegend.Padding = new Padding(4, 2, 4, 4);
            pnlLegend.Size = new Size(400, 34);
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
            flpLegend.Font = new Font("Segoe UI", 8.5F);
            flpLegend.Location = new Point(4, 2);
            flpLegend.Name = "flpLegend";
            flpLegend.Size = new Size(392, 28);
            flpLegend.TabIndex = 0;
            // 
            // pnlLegendAvailColor
            // 
            pnlLegendAvailColor.BackColor = Color.FromArgb(224, 242, 254);
            pnlLegendAvailColor.BorderStyle = BorderStyle.FixedSingle;
            pnlLegendAvailColor.Location = new Point(3, 4);
            pnlLegendAvailColor.Margin = new Padding(3, 4, 3, 2);
            pnlLegendAvailColor.Name = "pnlLegendAvailColor";
            pnlLegendAvailColor.Size = new Size(18, 18);
            pnlLegendAvailColor.TabIndex = 0;
            // 
            // lblLegendAvail
            // 
            lblLegendAvail.AutoSize = true;
            lblLegendAvail.ForeColor = Color.FromArgb(51, 65, 85);
            lblLegendAvail.Location = new Point(26, 4);
            lblLegendAvail.Margin = new Padding(2, 4, 16, 0);
            lblLegendAvail.Name = "lblLegendAvail";
            lblLegendAvail.Size = new Size(75, 20);
            lblLegendAvail.TabIndex = 1;
            lblLegendAvail.Text = "Ghế trống";
            // 
            // pnlLegendSelColor
            // 
            pnlLegendSelColor.BackColor = Color.FromArgb(249, 115, 22);
            pnlLegendSelColor.BorderStyle = BorderStyle.FixedSingle;
            pnlLegendSelColor.Location = new Point(120, 4);
            pnlLegendSelColor.Margin = new Padding(3, 4, 3, 2);
            pnlLegendSelColor.Name = "pnlLegendSelColor";
            pnlLegendSelColor.Size = new Size(18, 18);
            pnlLegendSelColor.TabIndex = 2;
            // 
            // lblLegendSel
            // 
            lblLegendSel.AutoSize = true;
            lblLegendSel.ForeColor = Color.FromArgb(51, 65, 85);
            lblLegendSel.Location = new Point(143, 4);
            lblLegendSel.Margin = new Padding(2, 4, 16, 0);
            lblLegendSel.Name = "lblLegendSel";
            lblLegendSel.Size = new Size(81, 20);
            lblLegendSel.TabIndex = 3;
            lblLegendSel.Text = "Đang chọn";
            // 
            // pnlLegendBookedColor
            // 
            pnlLegendBookedColor.BackColor = Color.FromArgb(148, 163, 184);
            pnlLegendBookedColor.BorderStyle = BorderStyle.FixedSingle;
            pnlLegendBookedColor.Location = new Point(243, 4);
            pnlLegendBookedColor.Margin = new Padding(3, 4, 3, 2);
            pnlLegendBookedColor.Name = "pnlLegendBookedColor";
            pnlLegendBookedColor.Size = new Size(18, 18);
            pnlLegendBookedColor.TabIndex = 4;
            // 
            // lblLegendBooked
            // 
            lblLegendBooked.AutoSize = true;
            lblLegendBooked.ForeColor = Color.FromArgb(51, 65, 85);
            lblLegendBooked.Location = new Point(266, 4);
            lblLegendBooked.Margin = new Padding(2, 4, 16, 0);
            lblLegendBooked.Name = "lblLegendBooked";
            lblLegendBooked.Size = new Size(57, 20);
            lblLegendBooked.TabIndex = 5;
            lblLegendBooked.Text = "Đã bán";
            // 
            // lblLegendSteering
            // 
            lblLegendSteering.AutoSize = true;
            lblLegendSteering.ForeColor = Color.FromArgb(100, 116, 139);
            lblLegendSteering.Location = new Point(2, 28);
            lblLegendSteering.Margin = new Padding(2, 4, 3, 0);
            lblLegendSteering.Name = "lblLegendSteering";
            lblLegendSteering.Size = new Size(80, 20);
            lblLegendSteering.TabIndex = 6;
            lblLegendSteering.Text = "\U0001f6de Đầu xe";
            // 
            // pnlRightScroll
            // 
            pnlRightScroll.AutoScroll = true;
            pnlRightScroll.Controls.Add(grpThanhToan);
            pnlRightScroll.Controls.Add(grpThongTinKhach);
            pnlRightScroll.Dock = DockStyle.Fill;
            pnlRightScroll.Location = new Point(4, 10);
            pnlRightScroll.Name = "pnlRightScroll";
            pnlRightScroll.Size = new Size(404, 688);
            pnlRightScroll.TabIndex = 0;
            // 
            // grpThanhToan
            // 
            grpThanhToan.BackColor = Color.White;
            grpThanhToan.Controls.Add(tlpThanhToan);
            grpThanhToan.Dock = DockStyle.Top;
            grpThanhToan.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            grpThanhToan.ForeColor = Color.FromArgb(15, 23, 42);
            grpThanhToan.Location = new Point(0, 260);
            grpThanhToan.Name = "grpThanhToan";
            grpThanhToan.Padding = new Padding(12, 8, 12, 10);
            grpThanhToan.Size = new Size(404, 356);
            grpThanhToan.TabIndex = 1;
            grpThanhToan.TabStop = false;
            grpThanhToan.Text = " Thanh Toán ";
            // 
            // tlpThanhToan
            // 
            tlpThanhToan.ColumnCount = 2;
            tlpThanhToan.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpThanhToan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpThanhToan.Controls.Add(lblTTChuyenTitle, 0, 0);
            tlpThanhToan.Controls.Add(lblTTChuyen, 1, 0);
            tlpThanhToan.Controls.Add(lblTTGheTitle, 0, 1);
            tlpThanhToan.Controls.Add(lblTTGhe, 1, 1);
            tlpThanhToan.Controls.Add(lblDonGiaTitle, 0, 2);
            tlpThanhToan.Controls.Add(lblDonGia, 1, 2);
            tlpThanhToan.Controls.Add(lblMaKhuyenMai, 0, 3);
            tlpThanhToan.Controls.Add(pnlKhuyenMaiBox, 1, 3);
            tlpThanhToan.Controls.Add(lblTienGiamTitle, 0, 4);
            tlpThanhToan.Controls.Add(lblTienGiam, 1, 4);
            tlpThanhToan.Controls.Add(lblTongTienTitle, 0, 5);
            tlpThanhToan.Controls.Add(lblTongTien, 1, 5);
            tlpThanhToan.Controls.Add(lblPhuongThucTitle, 0, 6);
            tlpThanhToan.Controls.Add(cboPhuongThucThanhToan, 1, 6);
            tlpThanhToan.Dock = DockStyle.Fill;
            tlpThanhToan.Location = new Point(12, 30);
            tlpThanhToan.Name = "tlpThanhToan";
            tlpThanhToan.RowCount = 7;
            tlpThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpThanhToan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThanhToan.Size = new Size(380, 316);
            tlpThanhToan.TabIndex = 0;
            // 
            // lblTTChuyenTitle
            // 
            lblTTChuyenTitle.Anchor = AnchorStyles.Left;
            lblTTChuyenTitle.AutoSize = true;
            lblTTChuyenTitle.Font = new Font("Segoe UI", 9F);
            lblTTChuyenTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblTTChuyenTitle.Location = new Point(3, 14);
            lblTTChuyenTitle.Name = "lblTTChuyenTitle";
            lblTTChuyenTitle.Size = new Size(79, 20);
            lblTTChuyenTitle.TabIndex = 0;
            lblTTChuyenTitle.Text = "Chuyến xe:";
            // 
            // lblTTChuyen
            // 
            lblTTChuyen.AutoEllipsis = true;
            lblTTChuyen.Dock = DockStyle.Fill;
            lblTTChuyen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTTChuyen.ForeColor = Color.FromArgb(15, 23, 42);
            lblTTChuyen.Location = new Point(133, 0);
            lblTTChuyen.Name = "lblTTChuyen";
            lblTTChuyen.Size = new Size(244, 48);
            lblTTChuyen.TabIndex = 1;
            lblTTChuyen.Text = "Chưa chọn chuyến";
            lblTTChuyen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTTGheTitle
            // 
            lblTTGheTitle.Anchor = AnchorStyles.Left;
            lblTTGheTitle.AutoSize = true;
            lblTTGheTitle.Font = new Font("Segoe UI", 9F);
            lblTTGheTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblTTGheTitle.Location = new Point(3, 56);
            lblTTGheTitle.Name = "lblTTGheTitle";
            lblTTGheTitle.Size = new Size(74, 20);
            lblTTGheTitle.TabIndex = 2;
            lblTTGheTitle.Text = "Ghế chọn:";
            // 
            // lblTTGhe
            // 
            lblTTGhe.AutoEllipsis = true;
            lblTTGhe.Dock = DockStyle.Fill;
            lblTTGhe.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTTGhe.ForeColor = Color.FromArgb(71, 85, 105);
            lblTTGhe.Location = new Point(133, 48);
            lblTTGhe.Name = "lblTTGhe";
            lblTTGhe.Size = new Size(244, 36);
            lblTTGhe.TabIndex = 3;
            lblTTGhe.Text = "Chưa chọn ghế";
            lblTTGhe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDonGiaTitle
            // 
            lblDonGiaTitle.Anchor = AnchorStyles.Left;
            lblDonGiaTitle.AutoSize = true;
            lblDonGiaTitle.Font = new Font("Segoe UI", 9F);
            lblDonGiaTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblDonGiaTitle.Location = new Point(3, 91);
            lblDonGiaTitle.Name = "lblDonGiaTitle";
            lblDonGiaTitle.Size = new Size(65, 20);
            lblDonGiaTitle.TabIndex = 4;
            lblDonGiaTitle.Text = "Đơn giá:";
            // 
            // lblDonGia
            // 
            lblDonGia.Dock = DockStyle.Fill;
            lblDonGia.Font = new Font("Segoe UI", 9.5F);
            lblDonGia.ForeColor = Color.FromArgb(30, 41, 59);
            lblDonGia.Location = new Point(133, 84);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(244, 34);
            lblDonGia.TabIndex = 5;
            lblDonGia.Text = "0 VNĐ";
            lblDonGia.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblMaKhuyenMai
            // 
            lblMaKhuyenMai.Anchor = AnchorStyles.Left;
            lblMaKhuyenMai.AutoSize = true;
            lblMaKhuyenMai.Font = new Font("Segoe UI", 9F);
            lblMaKhuyenMai.ForeColor = Color.FromArgb(71, 85, 105);
            lblMaKhuyenMai.Location = new Point(3, 130);
            lblMaKhuyenMai.Name = "lblMaKhuyenMai";
            lblMaKhuyenMai.Size = new Size(89, 20);
            lblMaKhuyenMai.TabIndex = 6;
            lblMaKhuyenMai.Text = "Khuyến mãi:";
            // 
            // pnlKhuyenMaiBox
            // 
            pnlKhuyenMaiBox.Controls.Add(txtMaKhuyenMai);
            pnlKhuyenMaiBox.Controls.Add(btnApDungKhuyenMai);
            pnlKhuyenMaiBox.Dock = DockStyle.Fill;
            pnlKhuyenMaiBox.Location = new Point(133, 121);
            pnlKhuyenMaiBox.Name = "pnlKhuyenMaiBox";
            pnlKhuyenMaiBox.Padding = new Padding(0, 3, 0, 3);
            pnlKhuyenMaiBox.Size = new Size(244, 38);
            pnlKhuyenMaiBox.TabIndex = 7;
            // 
            // txtMaKhuyenMai
            // 
            txtMaKhuyenMai.CharacterCasing = CharacterCasing.Upper;
            txtMaKhuyenMai.Dock = DockStyle.Fill;
            txtMaKhuyenMai.Font = new Font("Segoe UI", 9.5F);
            txtMaKhuyenMai.Location = new Point(0, 3);
            txtMaKhuyenMai.Name = "txtMaKhuyenMai";
            txtMaKhuyenMai.PlaceholderText = "Nhập mã KM...";
            txtMaKhuyenMai.Size = new Size(119, 29);
            txtMaKhuyenMai.TabIndex = 0;
            // 
            // btnApDungKhuyenMai
            // 
            btnApDungKhuyenMai.BackColor = Color.FromArgb(37, 99, 235);
            btnApDungKhuyenMai.Cursor = Cursors.Hand;
            btnApDungKhuyenMai.Dock = DockStyle.Right;
            btnApDungKhuyenMai.FlatAppearance.BorderSize = 0;
            btnApDungKhuyenMai.FlatStyle = FlatStyle.Flat;
            btnApDungKhuyenMai.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnApDungKhuyenMai.ForeColor = Color.White;
            btnApDungKhuyenMai.IconChar = FontAwesome.Sharp.IconChar.Tag;
            btnApDungKhuyenMai.IconColor = Color.White;
            btnApDungKhuyenMai.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnApDungKhuyenMai.IconSize = 15;
            btnApDungKhuyenMai.Location = new Point(119, 3);
            btnApDungKhuyenMai.Name = "btnApDungKhuyenMai";
            btnApDungKhuyenMai.Size = new Size(125, 32);
            btnApDungKhuyenMai.TabIndex = 1;
            btnApDungKhuyenMai.Text = "Áp dụng";
            btnApDungKhuyenMai.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnApDungKhuyenMai.UseVisualStyleBackColor = false;
            // 
            // lblTienGiamTitle
            // 
            lblTienGiamTitle.Anchor = AnchorStyles.Left;
            lblTienGiamTitle.AutoSize = true;
            lblTienGiamTitle.Font = new Font("Segoe UI", 9F);
            lblTienGiamTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblTienGiamTitle.Location = new Point(3, 169);
            lblTienGiamTitle.Name = "lblTienGiamTitle";
            lblTienGiamTitle.Size = new Size(72, 20);
            lblTienGiamTitle.TabIndex = 8;
            lblTienGiamTitle.Text = "Giảm giá:";
            // 
            // lblTienGiam
            // 
            lblTienGiam.Dock = DockStyle.Fill;
            lblTienGiam.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTienGiam.ForeColor = Color.FromArgb(220, 38, 38);
            lblTienGiam.Location = new Point(133, 162);
            lblTienGiam.Name = "lblTienGiam";
            lblTienGiam.Size = new Size(244, 34);
            lblTienGiam.TabIndex = 9;
            lblTienGiam.Text = "-0 VNĐ";
            lblTienGiam.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTongTienTitle
            // 
            lblTongTienTitle.Anchor = AnchorStyles.Left;
            lblTongTienTitle.AutoSize = true;
            lblTongTienTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblTongTienTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTongTienTitle.Location = new Point(3, 207);
            lblTongTienTitle.Name = "lblTongTienTitle";
            lblTongTienTitle.Size = new Size(87, 23);
            lblTongTienTitle.TabIndex = 10;
            lblTongTienTitle.Text = "Tổng tiền:";
            // 
            // lblTongTien
            // 
            lblTongTien.Dock = DockStyle.Fill;
            lblTongTien.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.FromArgb(16, 185, 129);
            lblTongTien.Location = new Point(133, 196);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(244, 46);
            lblTongTien.TabIndex = 11;
            lblTongTien.Text = "0 VNĐ";
            lblTongTien.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPhuongThucTitle
            // 
            lblPhuongThucTitle.Anchor = AnchorStyles.Left;
            lblPhuongThucTitle.AutoSize = true;
            lblPhuongThucTitle.Font = new Font("Segoe UI", 9F);
            lblPhuongThucTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblPhuongThucTitle.Location = new Point(3, 269);
            lblPhuongThucTitle.Name = "lblPhuongThucTitle";
            lblPhuongThucTitle.Size = new Size(96, 20);
            lblPhuongThucTitle.TabIndex = 12;
            lblPhuongThucTitle.Text = "Phương thức:";
            // 
            // cboPhuongThucThanhToan
            // 
            cboPhuongThucThanhToan.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboPhuongThucThanhToan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhuongThucThanhToan.Font = new Font("Segoe UI", 9.5F);
            cboPhuongThucThanhToan.FormattingEnabled = true;
            cboPhuongThucThanhToan.Location = new Point(133, 266);
            cboPhuongThucThanhToan.Margin = new Padding(3, 6, 3, 3);
            cboPhuongThucThanhToan.Name = "cboPhuongThucThanhToan";
            cboPhuongThucThanhToan.Size = new Size(244, 29);
            cboPhuongThucThanhToan.TabIndex = 13;
            // 
            // grpThongTinKhach
            // 
            grpThongTinKhach.BackColor = Color.White;
            grpThongTinKhach.Controls.Add(tlpKhachHang);
            grpThongTinKhach.Dock = DockStyle.Top;
            grpThongTinKhach.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            grpThongTinKhach.ForeColor = Color.FromArgb(15, 23, 42);
            grpThongTinKhach.Location = new Point(0, 0);
            grpThongTinKhach.Name = "grpThongTinKhach";
            grpThongTinKhach.Padding = new Padding(12, 8, 12, 10);
            grpThongTinKhach.Size = new Size(404, 260);
            grpThongTinKhach.TabIndex = 0;
            grpThongTinKhach.TabStop = false;
            grpThongTinKhach.Text = " ④ Thông Tin Hành Khách ";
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
            tlpKhachHang.Location = new Point(12, 30);
            tlpKhachHang.Name = "tlpKhachHang";
            tlpKhachHang.RowCount = 4;
            tlpKhachHang.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpKhachHang.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpKhachHang.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpKhachHang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKhachHang.Size = new Size(380, 220);
            tlpKhachHang.TabIndex = 0;
            // 
            // lblTenKhachHang
            // 
            lblTenKhachHang.Anchor = AnchorStyles.Left;
            lblTenKhachHang.AutoSize = true;
            lblTenKhachHang.Font = new Font("Segoe UI", 9F);
            lblTenKhachHang.ForeColor = Color.FromArgb(71, 85, 105);
            lblTenKhachHang.Location = new Point(3, 11);
            lblTenKhachHang.Name = "lblTenKhachHang";
            lblTenKhachHang.Size = new Size(86, 20);
            lblTenKhachHang.TabIndex = 0;
            lblTenKhachHang.Text = "Họ và tên: *";
            // 
            // txtTenKhachHang
            // 
            txtTenKhachHang.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTenKhachHang.Font = new Font("Segoe UI", 9.5F);
            txtTenKhachHang.Location = new Point(133, 6);
            txtTenKhachHang.Margin = new Padding(3, 4, 22, 4);
            txtTenKhachHang.Name = "txtTenKhachHang";
            txtTenKhachHang.PlaceholderText = "Nhập họ tên hành khách...";
            txtTenKhachHang.Size = new Size(225, 29);
            txtTenKhachHang.TabIndex = 1;
            // 
            // lblSoDienThoai
            // 
            lblSoDienThoai.Anchor = AnchorStyles.Left;
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Font = new Font("Segoe UI", 9F);
            lblSoDienThoai.ForeColor = Color.FromArgb(71, 85, 105);
            lblSoDienThoai.Location = new Point(3, 53);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Size = new Size(110, 20);
            lblSoDienThoai.TabIndex = 2;
            lblSoDienThoai.Text = "Số điện thoại: *";
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSoDienThoai.Font = new Font("Segoe UI", 9.5F);
            txtSoDienThoai.Location = new Point(133, 48);
            txtSoDienThoai.Margin = new Padding(3, 4, 22, 4);
            txtSoDienThoai.MaxLength = 10;
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.PlaceholderText = "09xxxxxxxx (10 chữ số)";
            txtSoDienThoai.Size = new Size(225, 29);
            txtSoDienThoai.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.Anchor = AnchorStyles.Left;
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F);
            lblEmail.ForeColor = Color.FromArgb(71, 85, 105);
            lblEmail.Location = new Point(3, 95);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(104, 20);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email nhận vé:";
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.Font = new Font("Segoe UI", 9.5F);
            txtEmail.Location = new Point(133, 90);
            txtEmail.Margin = new Padding(3, 4, 22, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "khachhang@gmail.com...";
            txtEmail.Size = new Size(225, 29);
            txtEmail.TabIndex = 5;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Font = new Font("Segoe UI", 9F);
            lblGhiChu.ForeColor = Color.FromArgb(71, 85, 105);
            lblGhiChu.Location = new Point(3, 134);
            lblGhiChu.Margin = new Padding(3, 8, 3, 0);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(61, 20);
            lblGhiChu.TabIndex = 6;
            lblGhiChu.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Dock = DockStyle.Fill;
            txtGhiChu.Font = new Font("Segoe UI", 9.5F);
            txtGhiChu.Location = new Point(133, 131);
            txtGhiChu.Margin = new Padding(3, 5, 22, 4);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.PlaceholderText = "Điểm đón, yêu cầu đặc biệt...";
            txtGhiChu.Size = new Size(225, 85);
            txtGhiChu.TabIndex = 7;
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
            Controls.Add(pnlBottom);
            Controls.Add(pnlTopSearch);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1000, 620);
            Name = "UcCustomerBooking";
            Size = new Size(1300, 850);
            pnlTopSearch.ResumeLayout(false);
            tlpSearch.ResumeLayout(false);
            tlpSearch.PerformLayout();
            pnlDatePick.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            flpActions.ResumeLayout(false);
            flpActionsLeft.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            splitLeft.Panel1.ResumeLayout(false);
            splitLeft.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitLeft).EndInit();
            splitLeft.ResumeLayout(false);
            grpChonChuyen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChuyenXe).EndInit();
            grpChonCho.ResumeLayout(false);
            pnlLegend.ResumeLayout(false);
            flpLegend.ResumeLayout(false);
            flpLegend.PerformLayout();
            pnlRightScroll.ResumeLayout(false);
            grpThanhToan.ResumeLayout(false);
            tlpThanhToan.ResumeLayout(false);
            tlpThanhToan.PerformLayout();
            pnlKhuyenMaiBox.ResumeLayout(false);
            pnlKhuyenMaiBox.PerformLayout();
            grpThongTinKhach.ResumeLayout(false);
            tlpKhachHang.ResumeLayout(false);
            tlpKhachHang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).EndInit();
            ResumeLayout(false);
        }

        #endregion

        // ① Thanh tìm kiếm nơi đi - nơi đến - ngày đi trên cùng
        private Panel pnlTopSearch;
        private TableLayoutPanel tlpSearch;
        private Label lblStep1Badge;
        private Label lblNoiDi;
        private ComboBox cboNoiDi;
        private FontAwesome.Sharp.IconButton btnDoiChieu;
        private Label lblNoiDen;
        private ComboBox cboNoiDen;
        private Label lblNgayDi;
        private Panel pnlDatePick;
        private DateTimePicker dtpNgayDi;
        private FontAwesome.Sharp.IconButton btnNgaySau;
        private FontAwesome.Sharp.IconButton btnNgayTruoc;
        private FontAwesome.Sharp.IconButton btnTimChuyen;

        // Thanh tác vụ cố định dưới cùng
        private Panel pnlBottom;
        private Label lblTomTat;
        private FlowLayoutPanel flpActions;
        private FontAwesome.Sharp.IconButton btnDatVe;
        private FontAwesome.Sharp.IconButton btnHuyChon;
        private FlowLayoutPanel flpActionsLeft;
        private FontAwesome.Sharp.IconButton btnXemLichSu;
        private FontAwesome.Sharp.IconButton btnXemBanDo;

        // Khung chính: Trái (Chuyến + Sơ đồ ghế) | Phải (Thông tin & Thanh toán)
        private SplitContainer splitMain;
        private SplitContainer splitLeft;

        // ② Chọn chuyến xe
        private GroupBox grpChonChuyen;
        private DataGridView dgvChuyenXe;
        private DataGridViewTextBoxColumn colGioDi;
        private DataGridViewTextBoxColumn colGioDen;
        private DataGridViewTextBoxColumn colBienSo;
        private DataGridViewTextBoxColumn colLoaiXe;
        private DataGridViewTextBoxColumn colChoTrong;
        private DataGridViewTextBoxColumn colGiaVe;
        private Label lblSoChuyen;

        // ③ Chọn chỗ ngồi
        private GroupBox grpChonCho;
        private Components.SeatMapControl seatMapControl;
        private Panel pnlLegend;
        private FlowLayoutPanel flpLegend;
        private Panel pnlLegendAvailColor;
        private Label lblLegendAvail;
        private Panel pnlLegendSelColor;
        private Label lblLegendSel;
        private Panel pnlLegendBookedColor;
        private Label lblLegendBooked;
        private Label lblLegendSteering;

        // ④ Thông tin hành khách & Thanh toán
        private Panel pnlRightScroll;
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
        private Label lblTTChuyenTitle;
        private Label lblTTChuyen;
        private Label lblTTGheTitle;
        private Label lblTTGhe;
        private Label lblDonGiaTitle;
        private Label lblDonGia;
        private Label lblMaKhuyenMai;
        private Panel pnlKhuyenMaiBox;
        private TextBox txtMaKhuyenMai;
        private FontAwesome.Sharp.IconButton btnApDungKhuyenMai;
        private Label lblTienGiamTitle;
        private Label lblTienGiam;
        private Label lblTongTienTitle;
        private Label lblTongTien;
        private Label lblPhuongThucTitle;
        private ComboBox cboPhuongThucThanhToan;

        private ErrorProvider errorProviderMain;
        private ToolTip toolTipMain;
    }
}
