namespace QuanLyVanTai.UI
{
    partial class FormMain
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            msMain = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuLamMoi = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuHoSoCaNhan = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            toolStripSeparatorHeThong = new ToolStripSeparator();
            mnuDangXuat = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuDanhMuc = new ToolStripMenuItem();
            mnuTuyenXe = new ToolStripMenuItem();
            mnuPhuongTien = new ToolStripMenuItem();
            mnuNghiepVu = new ToolStripMenuItem();
            mnuLichTrinh = new ToolStripMenuItem();
            mnuNhanSu = new ToolStripMenuItem();
            mnuBangGiaVe = new ToolStripMenuItem();
            mnuQuanLyVe = new ToolStripMenuItem();
            mnuKhuyenMai = new ToolStripMenuItem();
            mnuCheckInQr = new ToolStripMenuItem();
            mnuBaoCao = new ToolStripMenuItem();
            mnuDashboard = new ToolStripMenuItem();
            mnuNhatKy = new ToolStripMenuItem();
            mnuAdoReport = new ToolStripMenuItem();
            mnuQuanTri = new ToolStripMenuItem();
            mnuPhanQuyen = new ToolStripMenuItem();
            mnuTroGiup = new ToolStripMenuItem();
            mnuThongTin = new ToolStripMenuItem();
            tsMain = new ToolStrip();
            tsBtnDashboard = new ToolStripButton();
            tsBtnLamMoi = new ToolStripButton();
            tsBtnBangGiaVe = new ToolStripButton();
            tsBtnDatVe = new ToolStripButton();
            tsBtnCheckInQr = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            tsLblLanguage = new ToolStripLabel();
            tsCboLanguage = new ToolStripComboBox();
            toolStripSeparator3 = new ToolStripSeparator();
            tsBtnDangXuat = new ToolStripButton();
            ssStatus = new StatusStrip();
            lblStatusReady = new ToolStripStatusLabel();
            prgAction = new ToolStripProgressBar();
            lblStatusSpring = new ToolStripStatusLabel();
            lblStatusDb = new ToolStripStatusLabel();
            lblStatusUser = new ToolStripStatusLabel();
            lblStatusVersion = new ToolStripStatusLabel();
            lblClock = new ToolStripStatusLabel();
            pnlContentHost = new Panel();
            pnlCanhBao = new Panel();
            btnDong = new Button();
            lblTieuDe = new Label();
            lblNoiDung = new Label();
            picCanhBao = new PictureBox();
            timerClock = new System.Windows.Forms.Timer(components);
            msMain.SuspendLayout();
            tsMain.SuspendLayout();
            ssStatus.SuspendLayout();
            pnlContentHost.SuspendLayout();
            pnlCanhBao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCanhBao).BeginInit();
            SuspendLayout();
            // 
            // msMain
            // 
            msMain.BackColor = Color.White;
            msMain.Font = new Font("Segoe UI", 9.5F);
            msMain.ImageScalingSize = new Size(20, 20);
            msMain.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuDanhMuc, mnuNghiepVu, mnuBaoCao, mnuQuanTri, mnuTroGiup });
            msMain.Location = new Point(0, 0);
            msMain.Name = "msMain";
            msMain.Padding = new Padding(8, 4, 0, 4);
            msMain.Size = new Size(1280, 33);
            msMain.TabIndex = 0;
            msMain.Text = "msMain";
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuLamMoi, toolStripSeparator1, mnuHoSoCaNhan, mnuDoiMatKhau, toolStripSeparatorHeThong, mnuDangXuat, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(88, 25);
            mnuHeThong.Text = "&Hệ thống";
            // 
            // mnuLamMoi
            // 
            mnuLamMoi.Name = "mnuLamMoi";
            mnuLamMoi.ShortcutKeys = Keys.F5;
            mnuLamMoi.Size = new Size(218, 26);
            mnuLamMoi.Text = "&Làm mới";
            mnuLamMoi.Click += mnuLamMoi_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(215, 6);
            // 
            // mnuHoSoCaNhan
            // 
            mnuHoSoCaNhan.Name = "mnuHoSoCaNhan";
            mnuHoSoCaNhan.Size = new Size(218, 26);
            mnuHoSoCaNhan.Text = "Hồ sơ cá nhân";
            mnuHoSoCaNhan.Click += mnuHoSoCaNhan_Click;
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(218, 26);
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
            mnuDoiMatKhau.Click += mnuDoiMatKhau_Click;
            // 
            // toolStripSeparatorHeThong
            // 
            toolStripSeparatorHeThong.Name = "toolStripSeparatorHeThong";
            toolStripSeparatorHeThong.Size = new Size(215, 6);
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.ShortcutKeys = Keys.Control | Keys.L;
            mnuDangXuat.Size = new Size(218, 26);
            mnuDangXuat.Text = "&Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.ShortcutKeys = Keys.Alt | Keys.F4;
            mnuThoat.Size = new Size(218, 26);
            mnuThoat.Text = "&Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // mnuDanhMuc
            // 
            mnuDanhMuc.DropDownItems.AddRange(new ToolStripItem[] { mnuTuyenXe, mnuPhuongTien, mnuNhanSu });
            mnuDanhMuc.Name = "mnuDanhMuc";
            mnuDanhMuc.Size = new Size(95, 25);
            mnuDanhMuc.Text = "&Danh mục";
            // 
            // mnuTuyenXe
            // 
            mnuTuyenXe.Name = "mnuTuyenXe";
            mnuTuyenXe.ShortcutKeys = Keys.Control | Keys.D1;
            mnuTuyenXe.Size = new Size(290, 26);
            mnuTuyenXe.Text = "&Tuyến xe && Lộ trình";
            mnuTuyenXe.Click += mnuTuyenXe_Click;
            // 
            // mnuPhuongTien
            // 
            mnuPhuongTien.Name = "mnuPhuongTien";
            mnuPhuongTien.ShortcutKeys = Keys.Control | Keys.D2;
            mnuPhuongTien.Size = new Size(290, 26);
            mnuPhuongTien.Text = "&Phương tiện && Trạm";
            mnuPhuongTien.Click += mnuPhuongTien_Click;
            // 
            // mnuNghiepVu
            // 
            mnuNghiepVu.DropDownItems.AddRange(new ToolStripItem[] {
                mnuLichTrinh,
                mnuBangGiaVe,
                mnuQuanLyVe,
                mnuKhuyenMai,
                mnuCheckInQr
            });
            mnuNghiepVu.Name = "mnuNghiepVu";
            mnuNghiepVu.Size = new Size(96, 25);
            mnuNghiepVu.Text = "&Nghiệp vụ";
            // 
            // mnuBangGiaVe
            // 
            mnuBangGiaVe.Name = "mnuBangGiaVe";
            mnuBangGiaVe.ShortcutKeys = Keys.Control | Keys.D5;
            mnuBangGiaVe.Size = new Size(328, 26);
            mnuBangGiaVe.Text = "&Bảng giá vé";
            mnuBangGiaVe.Click += mnuBangGiaVe_Click;
            // 
            // mnuQuanLyVe
            // 
            mnuQuanLyVe.Name = "mnuQuanLyVe";
            mnuQuanLyVe.ShortcutKeys = Keys.Control | Keys.D7;
            mnuQuanLyVe.Size = new Size(328, 26);
            mnuQuanLyVe.Text = "&Quản lý Vé xe";
            mnuQuanLyVe.Click += mnuQuanLyVe_Click;
            // 
            // mnuLichTrinh
            // 
            mnuLichTrinh.Name = "mnuLichTrinh";
            mnuLichTrinh.ShortcutKeys = Keys.Control | Keys.D4;
            mnuLichTrinh.Size = new Size(328, 26);
            mnuLichTrinh.Text = "&Điều độ Lịch trình";
            mnuLichTrinh.Click += mnuLichTrinh_Click;
            // 
            // mnuNhanSu
            // 
            mnuNhanSu.Name = "mnuNhanSu";
            mnuNhanSu.ShortcutKeys = Keys.Control | Keys.D3;
            mnuNhanSu.Size = new Size(328, 26);
            mnuNhanSu.Text = "&Quản lý Nhân sự";
            mnuNhanSu.Click += mnuNhanSu_Click;
            // 
            // mnuKhuyenMai
            // 
            mnuKhuyenMai.Name = "mnuKhuyenMai";
            mnuKhuyenMai.ShortcutKeys = Keys.Control | Keys.D6;
            mnuKhuyenMai.Size = new Size(328, 26);
            mnuKhuyenMai.Text = "&Chương trình Khuyến mãi";
            mnuKhuyenMai.Click += mnuKhuyenMai_Click;
            // 
            // mnuCheckInQr
            // 
            mnuCheckInQr.Name = "mnuCheckInQr";
            mnuCheckInQr.ShortcutKeys = Keys.Control | Keys.Q;
            mnuCheckInQr.Size = new Size(280, 26);
            mnuCheckInQr.Text = "&Check-in Quét mã QR";
            mnuCheckInQr.Click += mnuCheckInQr_Click;

            // 
            // mnuBaoCao
            // 
            mnuBaoCao.DropDownItems.AddRange(new ToolStripItem[] { mnuDashboard, mnuAdoReport });
            mnuBaoCao.Name = "mnuBaoCao";
            mnuBaoCao.Size = new Size(163, 25);
            mnuBaoCao.Text = "&Báo cáo && Thống kê";
            // 
            // mnuDashboard
            // 
            mnuDashboard.Name = "mnuDashboard";
            mnuDashboard.ShortcutKeys = Keys.F2;
            mnuDashboard.Size = new Size(280, 26);
            mnuDashboard.Text = "&Dashboard Tổng quan";
            mnuDashboard.Click += mnuDashboard_Click;
            // 
            // mnuNhatKy
            // 
            mnuNhatKy.Name = "mnuNhatKy";
            mnuNhatKy.ShortcutKeys = Keys.Control | Keys.D9;
            mnuNhatKy.Size = new Size(280, 26);
            mnuNhatKy.Text = "&Nhật ký Hoạt động";
            mnuNhatKy.Click += mnuNhatKy_Click;
            // 
            // mnuAdoReport
            // 
            mnuAdoReport.Name = "mnuAdoReport";
            mnuAdoReport.ShortcutKeys = Keys.Control | Keys.D8;
            mnuAdoReport.Size = new Size(280, 26);
            mnuAdoReport.Text = "&Báo cáo Doanh thu (ADO.NET)";
            mnuAdoReport.Click += mnuAdoReport_Click;
            // 
            // mnuQuanTri
            // 
            mnuQuanTri.DropDownItems.AddRange(new ToolStripItem[] { mnuNhatKy, mnuPhanQuyen });
            mnuQuanTri.Name = "mnuQuanTri";
            mnuQuanTri.Size = new Size(81, 25);
            mnuQuanTri.Text = "&Quản trị";
            // 
            // mnuPhanQuyen
            // 
            mnuPhanQuyen.Name = "mnuPhanQuyen";
            mnuPhanQuyen.ShortcutKeys = Keys.Control | Keys.D0;
            mnuPhanQuyen.Size = new Size(299, 26);
            mnuPhanQuyen.Text = "&Phân quyền Hệ thống";
            mnuPhanQuyen.Click += mnuPhanQuyen_Click;
            // 
            // mnuTroGiup
            // 
            mnuTroGiup.DropDownItems.AddRange(new ToolStripItem[] { mnuThongTin });
            mnuTroGiup.Name = "mnuTroGiup";
            mnuTroGiup.Size = new Size(82, 25);
            mnuTroGiup.Text = "&Trợ giúp";
            // 
            // mnuThongTin
            // 
            mnuThongTin.Name = "mnuThongTin";
            mnuThongTin.ShortcutKeys = Keys.F1;
            mnuThongTin.Size = new Size(266, 26);
            mnuThongTin.Text = "&Thông tin Phần mềm";
            mnuThongTin.Click += mnuThongTin_Click;
            // 
            // tsMain
            // 
            tsMain.BackColor = Color.FromArgb(248, 250, 252);
            tsMain.Font = new Font("Segoe UI", 9F);
            tsMain.GripStyle = ToolStripGripStyle.Hidden;
            tsMain.ImageScalingSize = new Size(20, 20);
            tsMain.Items.AddRange(new ToolStripItem[] {
                tsBtnDashboard,
                tsBtnBangGiaVe,
                tsBtnDatVe,
                tsBtnCheckInQr,
                toolStripSeparator2,
                tsBtnLamMoi,
                tsBtnDangXuat,
                toolStripSeparator3,
                tsCboLanguage,
                tsLblLanguage
            });
            tsMain.Location = new Point(0, 33);
            tsMain.Name = "tsMain";
            tsMain.Padding = new Padding(12, 4, 12, 4);
            tsMain.Size = new Size(1280, 39);
            tsMain.TabIndex = 1;
            tsMain.Text = "tsMain";
            // 
            // tsBtnDashboard
            // 
            tsBtnDashboard.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            tsBtnDashboard.ForeColor = Color.FromArgb(15, 23, 42);
            tsBtnDashboard.Name = "tsBtnDashboard";
            tsBtnDashboard.Padding = new Padding(6, 2, 6, 2);
            tsBtnDashboard.Size = new Size(125, 28);
            tsBtnDashboard.Text = "Tổng quan";
            tsBtnDashboard.ToolTipText = "Mở màn hình Dashboard Tổng quan (F2)";
            tsBtnDashboard.Click += mnuDashboard_Click;
            // 
            // tsBtnLamMoi
            // 
            tsBtnLamMoi.ForeColor = Color.FromArgb(30, 41, 59);
            tsBtnLamMoi.Name = "tsBtnLamMoi";
            tsBtnLamMoi.Padding = new Padding(6, 2, 6, 2);
            tsBtnLamMoi.Size = new Size(108, 28);
            tsBtnLamMoi.Text = "Làm mới";
            tsBtnLamMoi.ToolTipText = "Làm mới dữ liệu toàn hệ thống (F5)";
            tsBtnLamMoi.Click += mnuLamMoi_Click;
            // 
            // tsBtnBangGiaVe
            // 
            tsBtnBangGiaVe.ForeColor = Color.FromArgb(30, 41, 59);
            tsBtnBangGiaVe.Name = "tsBtnBangGiaVe";
            tsBtnBangGiaVe.Padding = new Padding(6, 2, 6, 2);
            tsBtnBangGiaVe.Size = new Size(124, 28);
            tsBtnBangGiaVe.Text = "Bảng giá vé";
            tsBtnBangGiaVe.ToolTipText = "Mở nhanh Bảng giá vé niêm yết theo tuyến (Ctrl+5)";
            tsBtnBangGiaVe.Click += mnuBangGiaVe_Click;
            // 
            // tsBtnDatVe
            // 
            tsBtnDatVe.ForeColor = Color.FromArgb(30, 41, 59);
            tsBtnDatVe.Name = "tsBtnDatVe";
            tsBtnDatVe.Padding = new Padding(6, 2, 6, 2);
            tsBtnDatVe.Size = new Size(124, 28);
            tsBtnDatVe.Text = "Quản lý vé";
            tsBtnDatVe.ToolTipText = "Mở nhanh màn hình Quản lý vé xe (Ctrl+7)";
            tsBtnDatVe.Click += mnuQuanLyVe_Click;
            // 
            // tsBtnCheckInQr
            // 
            tsBtnCheckInQr.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            tsBtnCheckInQr.ForeColor = Color.FromArgb(14, 165, 233);
            tsBtnCheckInQr.Name = "tsBtnCheckInQr";
            tsBtnCheckInQr.Padding = new Padding(6, 2, 6, 2);
            tsBtnCheckInQr.Size = new Size(155, 29);
            tsBtnCheckInQr.Text = "Quét QR Check-in";
            tsBtnCheckInQr.ToolTipText = "Mở cửa sổ Quét mã QR Check-in hành khách lên xe (Ctrl+Q)";
            tsBtnCheckInQr.Click += mnuCheckInQr_Click;

            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 31);
            // 
            // tsLblLanguage
            // 
            tsLblLanguage.Alignment = ToolStripItemAlignment.Right;
            tsLblLanguage.ForeColor = Color.FromArgb(71, 85, 105);
            tsLblLanguage.Margin = new Padding(12, 1, 4, 2);
            tsLblLanguage.Name = "tsLblLanguage";
            tsLblLanguage.Size = new Size(104, 28);
            tsLblLanguage.Text = "Ngôn ngữ:";
            // 
            // tsCboLanguage
            // 
            tsCboLanguage.Alignment = ToolStripItemAlignment.Right;
            tsCboLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            tsCboLanguage.Margin = new Padding(0, 1, 4, 2);
            tsCboLanguage.Name = "tsCboLanguage";
            tsCboLanguage.Size = new Size(140, 31);
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Alignment = ToolStripItemAlignment.Right;
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 31);
            // 
            // tsBtnDangXuat
            // 
            tsBtnDangXuat.Alignment = ToolStripItemAlignment.Right;
            tsBtnDangXuat.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            tsBtnDangXuat.ForeColor = Color.FromArgb(220, 38, 38);
            tsBtnDangXuat.Name = "tsBtnDangXuat";
            tsBtnDangXuat.Padding = new Padding(6, 2, 6, 2);
            tsBtnDangXuat.Size = new Size(122, 28);
            tsBtnDangXuat.Text = "Đăng xuất";
            tsBtnDangXuat.ToolTipText = "Đăng xuất khỏi hệ thống (Ctrl+L)";
            tsBtnDangXuat.Click += mnuDangXuat_Click;
            // 
            // ssStatus
            // 
            ssStatus.BackColor = Color.FromArgb(248, 250, 252);
            ssStatus.Font = new Font("Segoe UI", 9F);
            ssStatus.ImageScalingSize = new Size(20, 20);
            ssStatus.Items.AddRange(new ToolStripItem[] { lblStatusReady, prgAction, lblStatusSpring, lblStatusDb, lblStatusUser, lblStatusVersion, lblClock });
            ssStatus.Location = new Point(0, 690);
            ssStatus.Name = "ssStatus";
            ssStatus.Size = new Size(1280, 30);
            ssStatus.TabIndex = 2;
            ssStatus.Text = "ssStatus";
            // 
            // lblStatusReady
            // 
            lblStatusReady.Font = new Font("Segoe UI", 9F);
            lblStatusReady.ForeColor = Color.FromArgb(16, 185, 129);
            lblStatusReady.Margin = new Padding(4, 3, 8, 3);
            lblStatusReady.Name = "lblStatusReady";
            lblStatusReady.Size = new Size(157, 24);
            lblStatusReady.Text = "Hệ thống sẵn sàng";
            lblStatusReady.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // prgAction
            // 
            prgAction.Name = "prgAction";
            prgAction.Size = new Size(120, 22);
            prgAction.Style = ProgressBarStyle.Continuous;
            prgAction.Visible = false;
            // 
            // lblStatusSpring
            // 
            lblStatusSpring.Name = "lblStatusSpring";
            lblStatusSpring.Size = new Size(378, 24);
            lblStatusSpring.Spring = true;
            // 
            // lblStatusDb
            // 
            lblStatusDb.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblStatusDb.BorderStyle = Border3DStyle.Etched;
            lblStatusDb.Font = new Font("Segoe UI", 8.5F);
            lblStatusDb.ForeColor = Color.FromArgb(5, 150, 105);
            lblStatusDb.Margin = new Padding(4, 3, 4, 3);
            lblStatusDb.Name = "lblStatusDb";
            lblStatusDb.Padding = new Padding(4, 0, 4, 0);
            lblStatusDb.Size = new Size(241, 24);
            lblStatusDb.Text = "CSDL: SQL Server (Đã kết nối)";
            // 
            // lblStatusUser
            // 
            lblStatusUser.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblStatusUser.BorderStyle = Border3DStyle.Etched;
            lblStatusUser.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblStatusUser.ForeColor = Color.FromArgb(15, 23, 42);
            lblStatusUser.Margin = new Padding(4, 3, 4, 3);
            lblStatusUser.Name = "lblStatusUser";
            lblStatusUser.Padding = new Padding(4, 0, 4, 0);
            lblStatusUser.Size = new Size(193, 24);
            lblStatusUser.Text = "admin (Quản trị viên)";
            // 
            // lblStatusVersion
            // 
            lblStatusVersion.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblStatusVersion.BorderStyle = Border3DStyle.Etched;
            lblStatusVersion.Font = new Font("Segoe UI", 8.5F);
            lblStatusVersion.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatusVersion.Margin = new Padding(4, 3, 4, 3);
            lblStatusVersion.Name = "lblStatusVersion";
            lblStatusVersion.Padding = new Padding(4, 0, 4, 0);
            lblStatusVersion.Size = new Size(72, 24);
            lblStatusVersion.Text = "v1.0";
            // 
            // lblClock
            // 
            lblClock.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblClock.BorderStyle = Border3DStyle.Etched;
            lblClock.Font = new Font("Segoe UI", 8.5F);
            lblClock.ForeColor = Color.FromArgb(71, 85, 105);
            lblClock.Margin = new Padding(4, 3, 4, 3);
            lblClock.Name = "lblClock";
            lblClock.Padding = new Padding(4, 0, 4, 0);
            lblClock.Size = new Size(180, 24);
            lblClock.Text = "14:00:00 15/10/2026";
            // 
            // pnlContentHost
            // 
            pnlContentHost.AutoScroll = true;
            pnlContentHost.BackColor = Color.FromArgb(248, 250, 252);
            pnlContentHost.Controls.Add(pnlCanhBao);
            pnlContentHost.Dock = DockStyle.Fill;
            pnlContentHost.Location = new Point(0, 72);
            pnlContentHost.Name = "pnlContentHost";
            pnlContentHost.Size = new Size(1280, 618);
            pnlContentHost.TabIndex = 3;
            // 
            // pnlCanhBao
            // 
            pnlCanhBao.Anchor = AnchorStyles.None;
            pnlCanhBao.BackColor = Color.White;
            pnlCanhBao.BorderStyle = BorderStyle.FixedSingle;
            pnlCanhBao.Controls.Add(btnDong);
            pnlCanhBao.Controls.Add(lblTieuDe);
            pnlCanhBao.Controls.Add(lblNoiDung);
            pnlCanhBao.Controls.Add(picCanhBao);
            pnlCanhBao.Location = new Point(390, 160);
            pnlCanhBao.Name = "pnlCanhBao";
            pnlCanhBao.Size = new Size(500, 300);
            pnlCanhBao.TabIndex = 0;
            pnlCanhBao.Visible = false;
            // 
            // btnDong
            // 
            btnDong.Location = new Point(175, 235);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(150, 40);
            btnDong.TabIndex = 3;
            btnDong.Text = " Đóng";
            btnDong.UseVisualStyleBackColor = true;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Location = new Point(20, 95);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(460, 32);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "TRUY CẬP BỊ TỪ CHỐI";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNoiDung
            // 
            lblNoiDung.Location = new Point(20, 135);
            lblNoiDung.Name = "lblNoiDung";
            lblNoiDung.Size = new Size(460, 85);
            lblNoiDung.TabIndex = 2;
            lblNoiDung.Text = "Bạn không có quyền truy cập chức năng này.";
            lblNoiDung.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picCanhBao
            // 
            picCanhBao.Location = new Point(215, 20);
            picCanhBao.Name = "picCanhBao";
            picCanhBao.Size = new Size(70, 70);
            picCanhBao.SizeMode = PictureBoxSizeMode.CenterImage;
            picCanhBao.TabIndex = 0;
            picCanhBao.TabStop = false;
            // 
            // timerClock
            // 
            timerClock.Enabled = true;
            timerClock.Interval = 1000;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            Controls.Add(pnlContentHost);
            Controls.Add(ssStatus);
            Controls.Add(tsMain);
            Controls.Add(msMain);
            MainMenuStrip = msMain;
            MinimumSize = new Size(1024, 650);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Quản Lý Vận Tải Hành Khách (BTL LTTQ)";
            msMain.ResumeLayout(false);
            msMain.PerformLayout();
            tsMain.ResumeLayout(false);
            tsMain.PerformLayout();
            ssStatus.ResumeLayout(false);
            ssStatus.PerformLayout();
            pnlContentHost.ResumeLayout(false);
            pnlCanhBao.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCanhBao).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip msMain;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuLamMoi;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuHoSoCaNhan;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripSeparator toolStripSeparatorHeThong;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuDanhMuc;
        private ToolStripMenuItem mnuTuyenXe;
        private ToolStripMenuItem mnuPhuongTien;
        private ToolStripMenuItem mnuNghiepVu;
        private ToolStripMenuItem mnuLichTrinh;
        private ToolStripMenuItem mnuNhanSu;
        private ToolStripMenuItem mnuBangGiaVe;
        private ToolStripMenuItem mnuQuanLyVe;
        private ToolStripMenuItem mnuKhuyenMai;
        private ToolStripMenuItem mnuCheckInQr;
        private ToolStripMenuItem mnuBaoCao;
        private ToolStripMenuItem mnuDashboard;
        private ToolStripMenuItem mnuNhatKy;
        private ToolStripMenuItem mnuAdoReport;
        private ToolStripMenuItem mnuQuanTri;
        private ToolStripMenuItem mnuPhanQuyen;
        private ToolStripMenuItem mnuTroGiup;
        private ToolStripMenuItem mnuThongTin;

        private ToolStrip tsMain;
        private ToolStripButton tsBtnDashboard;
        private ToolStripButton tsBtnLamMoi;
        private ToolStripButton tsBtnBangGiaVe;
        private ToolStripButton tsBtnDatVe;
        private ToolStripButton tsBtnCheckInQr;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripLabel tsLblLanguage;
        private ToolStripComboBox tsCboLanguage;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripButton tsBtnDangXuat;

        private StatusStrip ssStatus;
        private ToolStripStatusLabel lblStatusReady;
        private ToolStripProgressBar prgAction;
        private ToolStripStatusLabel lblStatusSpring;
        private ToolStripStatusLabel lblStatusDb;
        private ToolStripStatusLabel lblStatusUser;
        private ToolStripStatusLabel lblStatusVersion;
        private ToolStripStatusLabel lblClock;

        private Panel pnlContentHost;
        private Panel pnlCanhBao;
        private Label lblTieuDe;
        private Label lblNoiDung;
        private PictureBox picCanhBao;
        private Button btnDong;
        private System.Windows.Forms.Timer timerClock;
    }
}
