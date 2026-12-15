namespace QuanLyVanTai.UI.Forms
{
    partial class FormMain_NhanVien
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
            mnuHoSoCaNhan = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            toolStripSeparatorHeThong = new ToolStripSeparator();
            mnuDangXuat = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuThoat = new ToolStripMenuItem();
            mnuTroGiup = new ToolStripMenuItem();
            mnuHuongDan = new ToolStripMenuItem();
            mnuThongTin = new ToolStripMenuItem();
            tsMain = new ToolStrip();
            tsBtnBooking = new ToolStripButton();
            tsBtnRouteMap = new ToolStripButton();
            tsBtnHistory = new ToolStripButton();
            tsBtnManageTickets = new ToolStripButton();
            tsBtnCheckInQr = new ToolStripButton();
            toolStripSeparator3 = new ToolStripSeparator();
            tsBtnRefresh = new ToolStripButton();
            toolStripSeparator4 = new ToolStripSeparator();
            tsBtnGuide = new ToolStripButton();
            tsBtnLogout = new ToolStripButton();
            toolStripSeparatorLanguage = new ToolStripSeparator();
            tsLblLanguage = new ToolStripLabel();
            tsCboLanguage = new ToolStripComboBox();
            pnlContentHost = new Panel();
            ssStatus = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblCurrentUser = new ToolStripStatusLabel();
            prgAction = new ToolStripProgressBar();
            lblClock = new ToolStripStatusLabel();
            timerClock = new System.Windows.Forms.Timer(components);
            msMain.SuspendLayout();
            tsMain.SuspendLayout();
            ssStatus.SuspendLayout();
            SuspendLayout();
            // 
            // msMain
            // 
            msMain.BackColor = Color.White;
            msMain.Font = new Font("Segoe UI", 9.5F);
            msMain.ImageScalingSize = new Size(20, 20);
            msMain.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuTroGiup });
            msMain.Location = new Point(0, 0);
            msMain.Name = "msMain";
            msMain.Padding = new Padding(7, 5, 0, 5);
            msMain.Size = new Size(1382, 35);
            msMain.TabIndex = 0;
            msMain.Text = "msMain";
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuHoSoCaNhan, mnuDoiMatKhau, toolStripSeparatorHeThong, mnuDangXuat, toolStripSeparator1, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(88, 25);
            mnuHeThong.Text = "&Hệ thống";
            // 
            // mnuHoSoCaNhan
            // 
            mnuHoSoCaNhan.Name = "mnuHoSoCaNhan";
            mnuHoSoCaNhan.Size = new Size(218, 26);
            mnuHoSoCaNhan.Text = "Hồ sơ cá nhân";
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(218, 26);
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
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
            mnuDangXuat.Text = "Đăng &xuất";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(215, 6);
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.ShortcutKeys = Keys.Alt | Keys.F4;
            mnuThoat.Size = new Size(218, 26);
            mnuThoat.Text = "&Thoát";
            // 
            // mnuTroGiup
            // 
            mnuTroGiup.DropDownItems.AddRange(new ToolStripItem[] { mnuHuongDan, mnuThongTin });
            mnuTroGiup.Name = "mnuTroGiup";
            mnuTroGiup.Size = new Size(82, 25);
            mnuTroGiup.Text = "&Trợ giúp";
            // 
            // mnuHuongDan
            // 
            mnuHuongDan.Name = "mnuHuongDan";
            mnuHuongDan.ShortcutKeys = Keys.F1;
            mnuHuongDan.Size = new Size(245, 26);
            mnuHuongDan.Text = "&Hướng dẫn đặt vé";
            // 
            // mnuThongTin
            // 
            mnuThongTin.Name = "mnuThongTin";
            mnuThongTin.Size = new Size(245, 26);
            mnuThongTin.Text = "Thông &tin phần mềm";
            // 
            // tsMain
            // 
            tsMain.BackColor = Color.White;
            tsMain.Font = new Font("Segoe UI", 9.5F);
            tsMain.GripStyle = ToolStripGripStyle.Hidden;
            tsMain.ImageScalingSize = new Size(20, 20);
            tsMain.Items.AddRange(new ToolStripItem[] { tsBtnBooking, tsBtnRouteMap, tsBtnHistory, tsBtnManageTickets, tsBtnCheckInQr, toolStripSeparator3, tsBtnRefresh, toolStripSeparator4, tsBtnGuide, tsBtnLogout, toolStripSeparatorLanguage, tsCboLanguage, tsLblLanguage });
            tsMain.Location = new Point(0, 35);
            tsMain.Name = "tsMain";
            tsMain.Padding = new Padding(12, 4, 12, 4);
            tsMain.Size = new Size(1382, 36);
            tsMain.TabIndex = 1;
            tsMain.Text = "tsMain";
            // 
            // tsBtnBooking
            // 
            tsBtnBooking.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            tsBtnBooking.ForeColor = Color.FromArgb(16, 185, 129);
            tsBtnBooking.ImageTransparentColor = Color.Magenta;
            tsBtnBooking.Margin = new Padding(0, 1, 8, 2);
            tsBtnBooking.Name = "tsBtnBooking";
            tsBtnBooking.Size = new Size(84, 25);
            tsBtnBooking.Text = "Bán / Đặt Vé Quầy";
            tsBtnBooking.ToolTipText = "Bán vé / giữ chỗ tại quầy qua sơ đồ ghế (Ctrl+B)";
            // 
            // tsBtnRouteMap
            // 
            tsBtnRouteMap.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            tsBtnRouteMap.ForeColor = Color.FromArgb(14, 165, 233);
            tsBtnRouteMap.ImageTransparentColor = Color.Magenta;
            tsBtnRouteMap.Margin = new Padding(0, 1, 8, 2);
            tsBtnRouteMap.Name = "tsBtnRouteMap";
            tsBtnRouteMap.Size = new Size(128, 25);
            tsBtnRouteMap.Text = "Bản Đồ Lộ Trình";
            tsBtnRouteMap.ToolTipText = "Hiển thị trực quan bản đồ lộ trình chuyến xe và vị trí trạm dừng (Ctrl+M)";
            // 
            // tsBtnHistory
            // 
            tsBtnHistory.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            tsBtnHistory.ForeColor = Color.FromArgb(37, 99, 235);
            tsBtnHistory.ImageTransparentColor = Color.Magenta;
            tsBtnHistory.Margin = new Padding(0, 1, 8, 2);
            tsBtnHistory.Name = "tsBtnHistory";
            tsBtnHistory.Size = new Size(88, 25);
            tsBtnHistory.Text = "Tra Cứu Vé";
            tsBtnHistory.ToolTipText = "Tra cứu toàn bộ vé trong hệ thống và in vé (Ctrl+H)";
            // 
            // tsBtnManageTickets
            // 
            tsBtnManageTickets.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            tsBtnManageTickets.ForeColor = Color.FromArgb(124, 58, 237);
            tsBtnManageTickets.ImageTransparentColor = Color.Magenta;
            tsBtnManageTickets.Margin = new Padding(0, 1, 8, 2);
            tsBtnManageTickets.Name = "tsBtnManageTickets";
            tsBtnManageTickets.Size = new Size(93, 25);
            tsBtnManageTickets.Text = "Quản Lý Vé";
            tsBtnManageTickets.ToolTipText = "Quản lý vé, sửa thông tin, thu tiền và hủy vé tại quầy (Ctrl+T)";
            // 
            // tsBtnCheckInQr
            // 
            tsBtnCheckInQr.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            tsBtnCheckInQr.ForeColor = Color.FromArgb(14, 165, 233);
            tsBtnCheckInQr.ImageTransparentColor = Color.Magenta;
            tsBtnCheckInQr.Margin = new Padding(0, 1, 8, 2);
            tsBtnCheckInQr.Name = "tsBtnCheckInQr";
            tsBtnCheckInQr.Size = new Size(142, 25);
            tsBtnCheckInQr.Text = "Quét QR Check-in";
            tsBtnCheckInQr.ToolTipText = "Quét mã QR Check-in hành khách lên xe (Ctrl+Q)";
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 28);
            // 
            // tsBtnRefresh
            // 
            tsBtnRefresh.ForeColor = Color.FromArgb(51, 65, 85);
            tsBtnRefresh.ImageTransparentColor = Color.Magenta;
            tsBtnRefresh.Margin = new Padding(8, 1, 8, 2);
            tsBtnRefresh.Name = "tsBtnRefresh";
            tsBtnRefresh.Size = new Size(107, 25);
            tsBtnRefresh.Text = "Làm Mới (F5)";
            tsBtnRefresh.ToolTipText = "Tải lại dữ liệu (F5)";
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(6, 28);
            // 
            // tsBtnGuide
            // 
            tsBtnGuide.ForeColor = Color.FromArgb(51, 65, 85);
            tsBtnGuide.ImageTransparentColor = Color.Magenta;
            tsBtnGuide.Margin = new Padding(8, 1, 8, 2);
            tsBtnGuide.Name = "tsBtnGuide";
            tsBtnGuide.Size = new Size(125, 25);
            tsBtnGuide.Text = "Hướng Dẫn (F1)";
            tsBtnGuide.ToolTipText = "Xem hướng dẫn đặt vé (F1)";
            // 
            // tsBtnLogout
            // 
            tsBtnLogout.Alignment = ToolStripItemAlignment.Right;
            tsBtnLogout.ForeColor = Color.FromArgb(220, 38, 38);
            tsBtnLogout.ImageTransparentColor = Color.Magenta;
            tsBtnLogout.Margin = new Padding(8, 1, 0, 2);
            tsBtnLogout.Name = "tsBtnLogout";
            tsBtnLogout.Size = new Size(86, 25);
            tsBtnLogout.Text = "Đăng Xuất";
            tsBtnLogout.ToolTipText = "Đăng xuất khỏi hệ thống (Ctrl+L)";
            // 
            // toolStripSeparatorLanguage
            // 
            toolStripSeparatorLanguage.Alignment = ToolStripItemAlignment.Right;
            toolStripSeparatorLanguage.Name = "toolStripSeparatorLanguage";
            toolStripSeparatorLanguage.Size = new Size(6, 28);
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
            // pnlContentHost
            // 
            pnlContentHost.BackColor = Color.FromArgb(248, 250, 252);
            pnlContentHost.Dock = DockStyle.Fill;
            pnlContentHost.Location = new Point(0, 71);
            pnlContentHost.Name = "pnlContentHost";
            pnlContentHost.Size = new Size(1382, 759);
            pnlContentHost.TabIndex = 2;
            // 
            // ssStatus
            // 
            ssStatus.BackColor = Color.White;
            ssStatus.Font = new Font("Segoe UI", 9F);
            ssStatus.ImageScalingSize = new Size(20, 20);
            ssStatus.Items.AddRange(new ToolStripItem[] { lblStatus, lblCurrentUser, prgAction, lblClock });
            ssStatus.Location = new Point(0, 830);
            ssStatus.Name = "ssStatus";
            ssStatus.Padding = new Padding(1, 0, 16, 0);
            ssStatus.Size = new Size(1382, 30);
            ssStatus.TabIndex = 3;
            ssStatus.Text = "ssStatus";
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI Semibold", 9F);
            lblStatus.ForeColor = Color.FromArgb(37, 99, 235);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(70, 24);
            lblStatus.Text = "Sẵn sàng";
            // 
            // lblCurrentUser
            // 
            lblCurrentUser.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblCurrentUser.BorderStyle = Border3DStyle.Etched;
            lblCurrentUser.ForeColor = Color.FromArgb(71, 85, 105);
            lblCurrentUser.Name = "lblCurrentUser";
            lblCurrentUser.Size = new Size(163, 24);
            lblCurrentUser.Text = "Khách hàng: Đang tải...";
            // 
            // prgAction
            // 
            prgAction.Name = "prgAction";
            prgAction.Size = new Size(130, 23);
            prgAction.Style = ProgressBarStyle.Marquee;
            prgAction.Visible = false;
            // 
            // lblClock
            // 
            lblClock.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblClock.BorderStyle = Border3DStyle.Etched;
            lblClock.ForeColor = Color.FromArgb(71, 85, 105);
            lblClock.Name = "lblClock";
            lblClock.Size = new Size(1132, 24);
            lblClock.Spring = true;
            lblClock.Text = "10/10/2026 20:30:00";
            lblClock.TextAlign = ContentAlignment.MiddleRight;
            // 
            // FormMain_NhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1382, 860);
            Controls.Add(pnlContentHost);
            Controls.Add(ssStatus);
            Controls.Add(tsMain);
            Controls.Add(msMain);
            Font = new Font("Segoe UI", 9F);
            MainMenuStrip = msMain;
            MinimumSize = new Size(1000, 700);
            Name = "FormMain_NhanVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Bán Vé, Quản Lý Vé & Quét QR Check-in (Nhân Viên Bán Vé)";
            WindowState = FormWindowState.Maximized;
            msMain.ResumeLayout(false);
            msMain.PerformLayout();
            tsMain.ResumeLayout(false);
            tsMain.PerformLayout();
            ssStatus.ResumeLayout(false);
            ssStatus.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip msMain;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuHoSoCaNhan;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripSeparator toolStripSeparatorHeThong;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuTroGiup;
        private ToolStripMenuItem mnuHuongDan;
        private ToolStripMenuItem mnuThongTin;
        private ToolStrip tsMain;
        private ToolStripButton tsBtnBooking;
        private ToolStripButton tsBtnRouteMap;
        private ToolStripButton tsBtnHistory;
        private ToolStripButton tsBtnManageTickets;
        private ToolStripButton tsBtnCheckInQr;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripButton tsBtnRefresh;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripButton tsBtnGuide;
        private ToolStripButton tsBtnLogout;
        private ToolStripSeparator toolStripSeparatorLanguage;
        private ToolStripLabel tsLblLanguage;
        private ToolStripComboBox tsCboLanguage;
        private Panel pnlContentHost;
        private StatusStrip ssStatus;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblCurrentUser;
        private ToolStripProgressBar prgAction;
        private ToolStripStatusLabel lblClock;
        private System.Windows.Forms.Timer timerClock;
    }
}
