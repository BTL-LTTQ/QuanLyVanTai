namespace QuanLyVanTai.UI.UserControls
{
    partial class UcManageSchedule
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
            pnlDashboard = new Panel();
            pnlStats = new Panel();
            cardCancelled = new Panel();
            lblCard4Val = new Label();
            lblCard4Title = new Label();
            barCard4 = new Panel();
            cardCompleted = new Panel();
            lblCard3Val = new Label();
            lblCard3Title = new Label();
            barCard3 = new Panel();
            cardRunning = new Panel();
            lblCard2Val = new Label();
            lblCard2Title = new Label();
            barCard2 = new Panel();
            cardTotal = new Panel();
            lblCard1Val = new Label();
            lblCard1Title = new Label();
            barCard1 = new Panel();
            lblPageTitle = new Label();
            pnlToolbar = new Panel();
            flpFilterLeft = new FlowLayoutPanel();
            lblTuNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpDenNgay = new DateTimePicker();
            lblLocTrangThai = new Label();
            cboLocTrangThai = new ComboBox();
            txtSearch = new TextBox();
            flpToolbarRight = new FlowLayoutPanel();
            btnRefresh = new FontAwesome.Sharp.IconButton();
            pnlActions = new FlowLayoutPanel();
            btnSave = new FontAwesome.Sharp.IconButton();
            btnCancel = new FontAwesome.Sharp.IconButton();
            btnDelete = new FontAwesome.Sharp.IconButton();
            btnEdit = new FontAwesome.Sharp.IconButton();
            btnAdd = new FontAwesome.Sharp.IconButton();
            pnlProgress = new Panel();
            pbProgress = new ProgressBar();
            lblProgress = new Label();
            splitMain = new SplitContainer();
            dgvSchedules = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colMaChuyen = new DataGridViewTextBoxColumn();
            colTuyen = new DataGridViewTextBoxColumn();
            colBienSo = new DataGridViewTextBoxColumn();
            colKhoiHanh = new DataGridViewTextBoxColumn();
            colDuKienDen = new DataGridViewTextBoxColumn();
            colTaiXe = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            colChuoiLap = new DataGridViewTextBoxColumn();
            colGhiChu = new DataGridViewTextBoxColumn();
            pnlDetail = new Panel();
            txtGhiChu = new TextBox();
            lblGhiChu = new Label();
            chkDongBoChuoi = new CheckBox();
            lblChuoiLap = new Label();
            numSoNgayLap = new NumericUpDown();
            lblSoNgayLap = new Label();
            chkLapHangNgay = new CheckBox();
            cboTaiXePhu = new ComboBox();
            lblTaiXePhu = new Label();
            cboTaiXeChinh = new ComboBox();
            lblTaiXeChinh = new Label();
            dtpDuKienDen = new DateTimePicker();
            lblDuKienDen = new Label();
            dtpKhoiHanh = new DateTimePicker();
            lblKhoiHanh = new Label();
            cboXe = new ComboBox();
            lblXe = new Label();
            cboTuyen = new ComboBox();
            lblTuyen = new Label();
            cboTrangThaiChuyen = new ComboBox();
            lblTrangThaiChuyen = new Label();
            txtMaChuyen = new TextBox();
            lblMaChuyen = new Label();
            lblDetailTitle = new Label();
            pnlPagination = new FlowLayoutPanel();
            lblPageInfo = new Label();
            btnPrevPage = new FontAwesome.Sharp.IconButton();
            btnNextPage = new FontAwesome.Sharp.IconButton();
            errorProviderMain = new ErrorProvider(components);
            pnlDashboard.SuspendLayout();
            pnlStats.SuspendLayout();
            cardCancelled.SuspendLayout();
            cardCompleted.SuspendLayout();
            cardRunning.SuspendLayout();
            cardTotal.SuspendLayout();
            pnlToolbar.SuspendLayout();
            flpFilterLeft.SuspendLayout();
            flpToolbarRight.SuspendLayout();
            pnlActions.SuspendLayout();
            pnlProgress.SuspendLayout();
            pnlPagination.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedules).BeginInit();
            pnlDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoNgayLap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).BeginInit();
            SuspendLayout();
            // 
            // pnlDashboard
            // 
            pnlDashboard.BackColor = Color.FromArgb(248, 250, 252);
            pnlDashboard.Controls.Add(pnlStats);
            pnlDashboard.Controls.Add(lblPageTitle);
            pnlDashboard.Dock = DockStyle.Top;
            pnlDashboard.Location = new Point(0, 0);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Padding = new Padding(20, 15, 20, 15);
            pnlDashboard.Size = new Size(1250, 160);
            pnlDashboard.TabIndex = 0;
            // 
            // pnlStats
            // 
            pnlStats.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlStats.BackColor = Color.Transparent;
            pnlStats.Controls.Add(cardCancelled);
            pnlStats.Controls.Add(cardCompleted);
            pnlStats.Controls.Add(cardRunning);
            pnlStats.Controls.Add(cardTotal);
            pnlStats.Location = new Point(20, 50);
            pnlStats.Name = "pnlStats";
            pnlStats.Size = new Size(1210, 95);
            pnlStats.TabIndex = 1;
            // 
            // cardCancelled
            // 
            cardCancelled.BackColor = Color.White;
            cardCancelled.Controls.Add(lblCard4Val);
            cardCancelled.Controls.Add(lblCard4Title);
            cardCancelled.Controls.Add(barCard4);
            cardCancelled.Location = new Point(915, 0);
            cardCancelled.Name = "cardCancelled";
            cardCancelled.Padding = new Padding(15, 12, 15, 12);
            cardCancelled.Size = new Size(290, 95);
            cardCancelled.TabIndex = 3;
            // 
            // lblCard4Val
            // 
            lblCard4Val.AutoSize = true;
            lblCard4Val.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblCard4Val.ForeColor = Color.FromArgb(239, 68, 68);
            lblCard4Val.Location = new Point(25, 38);
            lblCard4Val.Name = "lblCard4Val";
            lblCard4Val.Size = new Size(35, 41);
            lblCard4Val.TabIndex = 2;
            lblCard4Val.Text = "0";
            // 
            // lblCard4Title
            // 
            lblCard4Title.AutoSize = true;
            lblCard4Title.Font = new Font("Segoe UI", 9.5F);
            lblCard4Title.ForeColor = Color.FromArgb(100, 116, 139);
            lblCard4Title.Location = new Point(25, 12);
            lblCard4Title.Name = "lblCard4Title";
            lblCard4Title.Size = new Size(139, 21);
            lblCard4Title.TabIndex = 1;
            lblCard4Title.Text = "⚠️ Bị Trễ / Đã Hủy";
            // 
            // barCard4
            // 
            barCard4.BackColor = Color.FromArgb(239, 68, 68);
            barCard4.Dock = DockStyle.Left;
            barCard4.Location = new Point(15, 12);
            barCard4.Name = "barCard4";
            barCard4.Size = new Size(4, 71);
            barCard4.TabIndex = 0;
            // 
            // cardCompleted
            // 
            cardCompleted.BackColor = Color.White;
            cardCompleted.Controls.Add(lblCard3Val);
            cardCompleted.Controls.Add(lblCard3Title);
            cardCompleted.Controls.Add(barCard3);
            cardCompleted.Location = new Point(610, 0);
            cardCompleted.Name = "cardCompleted";
            cardCompleted.Padding = new Padding(15, 12, 15, 12);
            cardCompleted.Size = new Size(290, 95);
            cardCompleted.TabIndex = 2;
            // 
            // lblCard3Val
            // 
            lblCard3Val.AutoSize = true;
            lblCard3Val.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblCard3Val.ForeColor = Color.FromArgb(16, 185, 129);
            lblCard3Val.Location = new Point(25, 38);
            lblCard3Val.Name = "lblCard3Val";
            lblCard3Val.Size = new Size(35, 41);
            lblCard3Val.TabIndex = 2;
            lblCard3Val.Text = "0";
            // 
            // lblCard3Title
            // 
            lblCard3Title.AutoSize = true;
            lblCard3Title.Font = new Font("Segoe UI", 9.5F);
            lblCard3Title.ForeColor = Color.FromArgb(100, 116, 139);
            lblCard3Title.Location = new Point(25, 12);
            lblCard3Title.Name = "lblCard3Title";
            lblCard3Title.Size = new Size(143, 21);
            lblCard3Title.TabIndex = 1;
            lblCard3Title.Text = "✅ Đã Hoàn Thành";
            // 
            // barCard3
            // 
            barCard3.BackColor = Color.FromArgb(16, 185, 129);
            barCard3.Dock = DockStyle.Left;
            barCard3.Location = new Point(15, 12);
            barCard3.Name = "barCard3";
            barCard3.Size = new Size(4, 71);
            barCard3.TabIndex = 0;
            // 
            // cardRunning
            // 
            cardRunning.BackColor = Color.White;
            cardRunning.Controls.Add(lblCard2Val);
            cardRunning.Controls.Add(lblCard2Title);
            cardRunning.Controls.Add(barCard2);
            cardRunning.Location = new Point(305, 0);
            cardRunning.Name = "cardRunning";
            cardRunning.Padding = new Padding(15, 12, 15, 12);
            cardRunning.Size = new Size(290, 95);
            cardRunning.TabIndex = 1;
            // 
            // lblCard2Val
            // 
            lblCard2Val.AutoSize = true;
            lblCard2Val.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblCard2Val.ForeColor = Color.FromArgb(245, 158, 11);
            lblCard2Val.Location = new Point(25, 38);
            lblCard2Val.Name = "lblCard2Val";
            lblCard2Val.Size = new Size(35, 41);
            lblCard2Val.TabIndex = 2;
            lblCard2Val.Text = "0";
            // 
            // lblCard2Title
            // 
            lblCard2Title.AutoSize = true;
            lblCard2Title.Font = new Font("Segoe UI", 9.5F);
            lblCard2Title.ForeColor = Color.FromArgb(100, 116, 139);
            lblCard2Title.Location = new Point(25, 12);
            lblCard2Title.Name = "lblCard2Title";
            lblCard2Title.Size = new Size(194, 21);
            lblCard2Title.TabIndex = 1;
            lblCard2Title.Text = "🚦 Chờ Chạy / Đang Chạy";
            // 
            // barCard2
            // 
            barCard2.BackColor = Color.FromArgb(245, 158, 11);
            barCard2.Dock = DockStyle.Left;
            barCard2.Location = new Point(15, 12);
            barCard2.Name = "barCard2";
            barCard2.Size = new Size(4, 71);
            barCard2.TabIndex = 0;
            // 
            // cardTotal
            // 
            cardTotal.BackColor = Color.White;
            cardTotal.Controls.Add(lblCard1Val);
            cardTotal.Controls.Add(lblCard1Title);
            cardTotal.Controls.Add(barCard1);
            cardTotal.Location = new Point(0, 0);
            cardTotal.Name = "cardTotal";
            cardTotal.Padding = new Padding(15, 12, 15, 12);
            cardTotal.Size = new Size(290, 95);
            cardTotal.TabIndex = 0;
            // 
            // lblCard1Val
            // 
            lblCard1Val.AutoSize = true;
            lblCard1Val.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblCard1Val.ForeColor = Color.FromArgb(234, 88, 12);
            lblCard1Val.Location = new Point(25, 38);
            lblCard1Val.Name = "lblCard1Val";
            lblCard1Val.Size = new Size(35, 41);
            lblCard1Val.TabIndex = 2;
            lblCard1Val.Text = "0";
            // 
            // lblCard1Title
            // 
            lblCard1Title.AutoSize = true;
            lblCard1Title.Font = new Font("Segoe UI", 9.5F);
            lblCard1Title.ForeColor = Color.FromArgb(100, 116, 139);
            lblCard1Title.Location = new Point(25, 12);
            lblCard1Title.Name = "lblCard1Title";
            lblCard1Title.Size = new Size(150, 21);
            lblCard1Title.TabIndex = 1;
            lblCard1Title.Text = "🚌 Tổng Số Chuyến";
            // 
            // barCard1
            // 
            barCard1.BackColor = Color.FromArgb(234, 88, 12);
            barCard1.Dock = DockStyle.Left;
            barCard1.Location = new Point(15, 12);
            barCard1.Name = "barCard1";
            barCard1.Size = new Size(4, 71);
            barCard1.TabIndex = 0;
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblPageTitle.Location = new Point(20, 15);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(486, 30);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "🚌 ĐIỀU ĐỘ LỊCH TRÌNH & PHÂN CÔNG TÀI XẾ";
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(flpFilterLeft);
            pnlToolbar.Controls.Add(flpToolbarRight);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 160);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(16, 10, 16, 10);
            pnlToolbar.Size = new Size(1250, 58);
            pnlToolbar.TabIndex = 1;
            // 
            // flpFilterLeft
            // 
            flpFilterLeft.Controls.Add(lblTuNgay);
            flpFilterLeft.Controls.Add(dtpTuNgay);
            flpFilterLeft.Controls.Add(lblDenNgay);
            flpFilterLeft.Controls.Add(dtpDenNgay);
            flpFilterLeft.Controls.Add(lblLocTrangThai);
            flpFilterLeft.Controls.Add(cboLocTrangThai);
            flpFilterLeft.Controls.Add(txtSearch);
            flpFilterLeft.Dock = DockStyle.Fill;
            flpFilterLeft.Location = new Point(16, 10);
            flpFilterLeft.Name = "flpFilterLeft";
            flpFilterLeft.Size = new Size(1090, 38);
            flpFilterLeft.TabIndex = 0;
            flpFilterLeft.WrapContents = false;
            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.Font = new Font("Segoe UI", 9.5F);
            lblTuNgay.ForeColor = Color.FromArgb(71, 85, 105);
            lblTuNgay.Location = new Point(0, 8);
            lblTuNgay.Margin = new Padding(0, 8, 6, 0);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(68, 21);
            lblTuNgay.TabIndex = 6;
            lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Font = new Font("Segoe UI", 9.5F);
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(74, 4);
            dtpTuNgay.Margin = new Padding(0, 4, 12, 0);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(128, 29);
            dtpTuNgay.TabIndex = 7;
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.Font = new Font("Segoe UI", 9.5F);
            lblDenNgay.ForeColor = Color.FromArgb(71, 85, 105);
            lblDenNgay.Location = new Point(214, 8);
            lblDenNgay.Margin = new Padding(0, 8, 6, 0);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(79, 21);
            lblDenNgay.TabIndex = 8;
            lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Font = new Font("Segoe UI", 9.5F);
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(299, 4);
            dtpDenNgay.Margin = new Padding(0, 4, 12, 0);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(128, 29);
            dtpDenNgay.TabIndex = 9;
            // 
            // lblLocTrangThai
            // 
            lblLocTrangThai.AutoSize = true;
            lblLocTrangThai.Font = new Font("Segoe UI", 9.5F);
            lblLocTrangThai.ForeColor = Color.FromArgb(71, 85, 105);
            lblLocTrangThai.Location = new Point(439, 8);
            lblLocTrangThai.Margin = new Padding(0, 8, 6, 0);
            lblLocTrangThai.Name = "lblLocTrangThai";
            lblLocTrangThai.Size = new Size(82, 21);
            lblLocTrangThai.TabIndex = 10;
            lblLocTrangThai.Text = "Trạng thái:";
            // 
            // cboLocTrangThai
            // 
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
            cboLocTrangThai.FormattingEnabled = true;
            cboLocTrangThai.Location = new Point(527, 4);
            cboLocTrangThai.Margin = new Padding(0, 4, 12, 0);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(160, 29);
            cboLocTrangThai.TabIndex = 11;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(699, 4);
            txtSearch.Margin = new Padding(0, 4, 0, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍 Tìm mã chuyến, tuyến, biển số, tài xế...";
            txtSearch.Size = new Size(260, 30);
            txtSearch.TabIndex = 12;
            // 
            // flpToolbarRight
            // 
            flpToolbarRight.AutoSize = true;
            flpToolbarRight.Controls.Add(btnRefresh);
            flpToolbarRight.Dock = DockStyle.Right;
            flpToolbarRight.FlowDirection = FlowDirection.RightToLeft;
            flpToolbarRight.Location = new Point(1106, 10);
            flpToolbarRight.Name = "flpToolbarRight";
            flpToolbarRight.Size = new Size(128, 38);
            flpToolbarRight.TabIndex = 1;
            flpToolbarRight.WrapContents = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(71, 85, 105);
            btnRefresh.IconChar = FontAwesome.Sharp.IconChar.RotateRight;
            btnRefresh.IconColor = Color.FromArgb(71, 85, 105);
            btnRefresh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnRefresh.IconSize = 18;
            btnRefresh.Location = new Point(8, 0);
            btnRefresh.Margin = new Padding(8, 0, 0, 0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new Padding(8, 0, 10, 0);
            btnRefresh.Size = new Size(120, 38);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = " Tải Lại";
            btnRefresh.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // pnlActions
            // 
            pnlActions.BackColor = Color.White;
            pnlActions.Controls.Add(btnSave);
            pnlActions.Controls.Add(btnCancel);
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Controls.Add(btnEdit);
            pnlActions.Controls.Add(btnAdd);
            pnlActions.Dock = DockStyle.Bottom;
            pnlActions.FlowDirection = FlowDirection.RightToLeft;
            pnlActions.Location = new Point(0, 656);
            pnlActions.Name = "pnlActions";
            pnlActions.Padding = new Padding(12, 10, 12, 8);
            pnlActions.Size = new Size(1250, 58);
            pnlActions.TabIndex = 4;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(234, 88, 12);
            btnSave.Cursor = Cursors.Hand;
            btnSave.Enabled = false;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.IconChar = FontAwesome.Sharp.IconChar.Save;
            btnSave.IconColor = Color.White;
            btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSave.IconSize = 18;
            btnSave.Location = new Point(1116, 10);
            btnSave.Margin = new Padding(8, 0, 0, 0);
            btnSave.Name = "btnSave";
            btnSave.Padding = new Padding(8, 0, 10, 0);
            btnSave.Size = new Size(110, 38);
            btnSave.TabIndex = 3;
            btnSave.Text = " Lưu";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.CausesValidation = false;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Enabled = false;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancel.IconChar = FontAwesome.Sharp.IconChar.Close;
            btnCancel.IconColor = Color.FromArgb(71, 85, 105);
            btnCancel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCancel.IconSize = 18;
            btnCancel.Location = new Point(1008, 10);
            btnCancel.Margin = new Padding(8, 0, 0, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Padding = new Padding(8, 0, 10, 0);
            btnCancel.Size = new Size(100, 38);
            btnCancel.TabIndex = 4;
            btnCancel.Text = " Hủy";
            btnCancel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(239, 68, 68);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.IconChar = FontAwesome.Sharp.IconChar.CalendarXmark;
            btnDelete.IconColor = Color.White;
            btnDelete.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnDelete.IconSize = 18;
            btnDelete.Location = new Point(860, 10);
            btnDelete.Margin = new Padding(8, 0, 0, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Padding = new Padding(8, 0, 10, 0);
            btnDelete.Size = new Size(140, 38);
            btnDelete.TabIndex = 2;
            btnDelete.Text = " Hủy Chuyến";
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(245, 158, 11);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.IconChar = FontAwesome.Sharp.IconChar.Edit;
            btnEdit.IconColor = Color.White;
            btnEdit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnEdit.IconSize = 18;
            btnEdit.Location = new Point(722, 10);
            btnEdit.Margin = new Padding(8, 0, 0, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Padding = new Padding(8, 0, 10, 0);
            btnEdit.Size = new Size(130, 38);
            btnEdit.TabIndex = 1;
            btnEdit.Text = " Chỉnh Sửa";
            btnEdit.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(16, 185, 129);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.IconChar = FontAwesome.Sharp.IconChar.CirclePlus;
            btnAdd.IconColor = Color.White;
            btnAdd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAdd.IconSize = 18;
            btnAdd.Location = new Point(543, 10);
            btnAdd.Margin = new Padding(8, 0, 0, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(8, 0, 10, 0);
            btnAdd.Size = new Size(171, 38);
            btnAdd.TabIndex = 0;
            btnAdd.Text = " Thêm Chuyến";
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // pnlProgress
            // 
            pnlProgress.BackColor = Color.White;
            pnlProgress.Controls.Add(pbProgress);
            pnlProgress.Controls.Add(lblProgress);
            pnlProgress.Dock = DockStyle.Bottom;
            pnlProgress.Location = new Point(0, 714);
            pnlProgress.Name = "pnlProgress";
            pnlProgress.Padding = new Padding(20, 8, 20, 8);
            pnlProgress.Size = new Size(1250, 46);
            pnlProgress.TabIndex = 2;
            // 
            // pbProgress
            // 
            pbProgress.Dock = DockStyle.Fill;
            pbProgress.Location = new Point(20, 8);
            pbProgress.Name = "pbProgress";
            pbProgress.Size = new Size(1020, 30);
            pbProgress.TabIndex = 0;
            pbProgress.Visible = false;
            // 
            // lblProgress
            // 
            lblProgress.Dock = DockStyle.Right;
            lblProgress.Font = new Font("Segoe UI", 9F);
            lblProgress.ForeColor = Color.FromArgb(71, 85, 105);
            lblProgress.Location = new Point(1040, 8);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(190, 30);
            lblProgress.TabIndex = 1;
            lblProgress.Text = "Sẵn sàng";
            lblProgress.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // splitMain
            // 
            splitMain.BackColor = Color.FromArgb(226, 232, 240);
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 218);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(dgvSchedules);
            splitMain.Panel1.Controls.Add(pnlPagination);
            splitMain.Panel1MinSize = 460;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(pnlDetail);
            splitMain.Panel2MinSize = 420;
            splitMain.Size = new Size(1250, 438);
            splitMain.SplitterDistance = 770;
            splitMain.SplitterWidth = 6;
            splitMain.TabIndex = 3;
            // 
            // dgvSchedules
            // 
            dgvSchedules.AllowUserToAddRows = false;
            dgvSchedules.AllowUserToDeleteRows = false;
            dgvSchedules.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedules.BackgroundColor = Color.White;
            dgvSchedules.BorderStyle = BorderStyle.None;
            dgvSchedules.ColumnHeadersHeight = 44;
            dgvSchedules.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSchedules.Columns.AddRange(new DataGridViewColumn[] { colId, colMaChuyen, colTuyen, colBienSo, colKhoiHanh, colDuKienDen, colTaiXe, colTrangThai, colChuoiLap, colGhiChu });
            dgvSchedules.Dock = DockStyle.Fill;
            dgvSchedules.EnableHeadersVisualStyles = false;
            dgvSchedules.Location = new Point(0, 0);
            dgvSchedules.MultiSelect = false;
            dgvSchedules.Name = "dgvSchedules";
            dgvSchedules.ReadOnly = true;
            dgvSchedules.RowHeadersVisible = false;
            dgvSchedules.RowHeadersWidth = 51;
            dgvSchedules.RowTemplate.Height = 44;
            dgvSchedules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedules.Size = new Size(770, 438);
            dgvSchedules.TabIndex = 0;
            // 
            // colId
            // 
            colId.HeaderText = "ID";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Visible = false;
            // 
            // colMaChuyen
            // 
            colMaChuyen.HeaderText = "Mã Chuyến";
            colMaChuyen.MinimumWidth = 6;
            colMaChuyen.Name = "colMaChuyen";
            colMaChuyen.ReadOnly = true;
            // 
            // colTuyen
            // 
            colTuyen.HeaderText = "Tuyến Xe";
            colTuyen.MinimumWidth = 6;
            colTuyen.Name = "colTuyen";
            colTuyen.ReadOnly = true;
            // 
            // colBienSo
            // 
            colBienSo.HeaderText = "Biển Số";
            colBienSo.MinimumWidth = 6;
            colBienSo.Name = "colBienSo";
            colBienSo.ReadOnly = true;
            // 
            // colKhoiHanh
            // 
            colKhoiHanh.HeaderText = "Khởi Hành";
            colKhoiHanh.MinimumWidth = 6;
            colKhoiHanh.Name = "colKhoiHanh";
            colKhoiHanh.ReadOnly = true;
            // 
            // colDuKienDen
            // 
            colDuKienDen.HeaderText = "Dự Kiến Đến";
            colDuKienDen.MinimumWidth = 6;
            colDuKienDen.Name = "colDuKienDen";
            colDuKienDen.ReadOnly = true;
            // 
            // colTaiXe
            // 
            colTaiXe.HeaderText = "Tài Xế Chính";
            colTaiXe.MinimumWidth = 6;
            colTaiXe.Name = "colTaiXe";
            colTaiXe.ReadOnly = true;
            // 
            // colTrangThai
            // 
            colTrangThai.FillWeight = 95F;
            colTrangThai.HeaderText = "Trạng Thái";
            colTrangThai.MinimumWidth = 90;
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // colChuoiLap
            // 
            colChuoiLap.FillWeight = 95F;
            colChuoiLap.HeaderText = "Lặp Hàng Ngày";
            colChuoiLap.MinimumWidth = 95;
            colChuoiLap.Name = "colChuoiLap";
            colChuoiLap.ReadOnly = true;
            // 
            // colGhiChu
            // 
            colGhiChu.FillWeight = 90F;
            colGhiChu.HeaderText = "Ghi Chú";
            colGhiChu.MinimumWidth = 80;
            colGhiChu.Name = "colGhiChu";
            colGhiChu.ReadOnly = true;
            // 
            // pnlDetail
            // 
            pnlDetail.AutoScroll = true;
            pnlDetail.BackColor = Color.White;
            pnlDetail.Controls.Add(txtGhiChu);
            pnlDetail.Controls.Add(lblGhiChu);
            pnlDetail.Controls.Add(chkDongBoChuoi);
            pnlDetail.Controls.Add(lblChuoiLap);
            pnlDetail.Controls.Add(numSoNgayLap);
            pnlDetail.Controls.Add(lblSoNgayLap);
            pnlDetail.Controls.Add(chkLapHangNgay);
            pnlDetail.Controls.Add(cboTaiXePhu);
            pnlDetail.Controls.Add(lblTaiXePhu);
            pnlDetail.Controls.Add(cboTaiXeChinh);
            pnlDetail.Controls.Add(lblTaiXeChinh);
            pnlDetail.Controls.Add(dtpDuKienDen);
            pnlDetail.Controls.Add(lblDuKienDen);
            pnlDetail.Controls.Add(dtpKhoiHanh);
            pnlDetail.Controls.Add(lblKhoiHanh);
            pnlDetail.Controls.Add(cboXe);
            pnlDetail.Controls.Add(lblXe);
            pnlDetail.Controls.Add(cboTuyen);
            pnlDetail.Controls.Add(lblTuyen);
            pnlDetail.Controls.Add(cboTrangThaiChuyen);
            pnlDetail.Controls.Add(lblTrangThaiChuyen);
            pnlDetail.Controls.Add(txtMaChuyen);
            pnlDetail.Controls.Add(lblMaChuyen);
            pnlDetail.Controls.Add(lblDetailTitle);
            pnlDetail.Dock = DockStyle.Fill;
            pnlDetail.Location = new Point(0, 0);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Padding = new Padding(18);
            pnlDetail.Size = new Size(474, 438);
            pnlDetail.TabIndex = 0;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Font = new Font("Segoe UI", 9.5F);
            txtGhiChu.Location = new Point(18, 552);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.ScrollBars = ScrollBars.Vertical;
            txtGhiChu.Size = new Size(406, 70);
            txtGhiChu.TabIndex = 23;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGhiChu.ForeColor = Color.FromArgb(71, 85, 105);
            lblGhiChu.Location = new Point(18, 528);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(139, 20);
            lblGhiChu.TabIndex = 22;
            lblGhiChu.Text = "Ghi Chú Điều Phối:";
            // 
            // chkDongBoChuoi
            // 
            chkDongBoChuoi.AutoSize = true;
            chkDongBoChuoi.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            chkDongBoChuoi.ForeColor = Color.FromArgb(16, 185, 129);
            chkDongBoChuoi.Location = new Point(18, 498);
            chkDongBoChuoi.Name = "chkDongBoChuoi";
            chkDongBoChuoi.Size = new Size(394, 24);
            chkDongBoChuoi.TabIndex = 21;
            chkDongBoChuoi.Text = "Đồng bộ sửa/hủy các chuyến sắp tới trong chuỗi lặp";
            chkDongBoChuoi.UseVisualStyleBackColor = true;
            // 
            // lblChuoiLap
            // 
            lblChuoiLap.AutoSize = true;
            lblChuoiLap.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblChuoiLap.ForeColor = Color.FromArgb(100, 116, 139);
            lblChuoiLap.Location = new Point(18, 476);
            lblChuoiLap.Name = "lblChuoiLap";
            lblChuoiLap.Size = new Size(120, 20);
            lblChuoiLap.TabIndex = 20;
            lblChuoiLap.Text = "Chuỗi lặp: Đơn lẻ";
            // 
            // numSoNgayLap
            // 
            numSoNgayLap.Font = new Font("Segoe UI", 9.5F);
            numSoNgayLap.Location = new Point(344, 444);
            numSoNgayLap.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
            numSoNgayLap.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoNgayLap.Name = "numSoNgayLap";
            numSoNgayLap.Size = new Size(80, 29);
            numSoNgayLap.TabIndex = 19;
            numSoNgayLap.Value = new decimal(new int[] { 7, 0, 0, 0 });
            // 
            // lblSoNgayLap
            // 
            lblSoNgayLap.AutoSize = true;
            lblSoNgayLap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSoNgayLap.ForeColor = Color.FromArgb(71, 85, 105);
            lblSoNgayLap.Location = new Point(210, 448);
            lblSoNgayLap.Name = "lblSoNgayLap";
            lblSoNgayLap.Size = new Size(113, 20);
            lblSoNgayLap.TabIndex = 18;
            lblSoNgayLap.Text = "Số ngày (≤15):";
            // 
            // chkLapHangNgay
            // 
            chkLapHangNgay.AutoSize = true;
            chkLapHangNgay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkLapHangNgay.ForeColor = Color.FromArgb(234, 88, 12);
            chkLapHangNgay.Location = new Point(18, 446);
            chkLapHangNgay.Name = "chkLapHangNgay";
            chkLapHangNgay.Size = new Size(153, 24);
            chkLapHangNgay.TabIndex = 17;
            chkLapHangNgay.Text = "Lặp lại hàng ngày";
            chkLapHangNgay.UseVisualStyleBackColor = true;
            // 
            // cboTaiXePhu
            // 
            cboTaiXePhu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTaiXePhu.Font = new Font("Segoe UI", 9.5F);
            cboTaiXePhu.FormattingEnabled = true;
            cboTaiXePhu.Location = new Point(18, 406);
            cboTaiXePhu.Name = "cboTaiXePhu";
            cboTaiXePhu.Size = new Size(406, 29);
            cboTaiXePhu.TabIndex = 16;
            // 
            // lblTaiXePhu
            // 
            lblTaiXePhu.AutoSize = true;
            lblTaiXePhu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTaiXePhu.ForeColor = Color.FromArgb(71, 85, 105);
            lblTaiXePhu.Location = new Point(18, 382);
            lblTaiXePhu.Name = "lblTaiXePhu";
            lblTaiXePhu.Size = new Size(250, 20);
            lblTaiXePhu.TabIndex = 15;
            lblTaiXePhu.Text = "Tài Xế Phụ (Secondary - tùy chọn):";
            // 
            // cboTaiXeChinh
            // 
            cboTaiXeChinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTaiXeChinh.Font = new Font("Segoe UI", 9.5F);
            cboTaiXeChinh.FormattingEnabled = true;
            cboTaiXeChinh.Location = new Point(18, 340);
            cboTaiXeChinh.Name = "cboTaiXeChinh";
            cboTaiXeChinh.Size = new Size(406, 29);
            cboTaiXeChinh.TabIndex = 14;
            // 
            // lblTaiXeChinh
            // 
            lblTaiXeChinh.AutoSize = true;
            lblTaiXeChinh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTaiXeChinh.ForeColor = Color.FromArgb(71, 85, 105);
            lblTaiXeChinh.Location = new Point(18, 316);
            lblTaiXeChinh.Name = "lblTaiXeChinh";
            lblTaiXeChinh.Size = new Size(182, 20);
            lblTaiXeChinh.TabIndex = 13;
            lblTaiXeChinh.Text = "Tài Xế Chính (Primary) *:";
            // 
            // dtpDuKienDen
            // 
            dtpDuKienDen.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpDuKienDen.Font = new Font("Segoe UI", 9.5F);
            dtpDuKienDen.Format = DateTimePickerFormat.Custom;
            dtpDuKienDen.Location = new Point(228, 274);
            dtpDuKienDen.Name = "dtpDuKienDen";
            dtpDuKienDen.ShowUpDown = true;
            dtpDuKienDen.Size = new Size(196, 29);
            dtpDuKienDen.TabIndex = 12;
            // 
            // lblDuKienDen
            // 
            lblDuKienDen.AutoSize = true;
            lblDuKienDen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDuKienDen.ForeColor = Color.FromArgb(71, 85, 105);
            lblDuKienDen.Location = new Point(228, 250);
            lblDuKienDen.Name = "lblDuKienDen";
            lblDuKienDen.Size = new Size(165, 20);
            lblDuKienDen.TabIndex = 11;
            lblDuKienDen.Text = "Dự Kiến Đến (tự tính):";
            // 
            // dtpKhoiHanh
            // 
            dtpKhoiHanh.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpKhoiHanh.Font = new Font("Segoe UI", 9.5F);
            dtpKhoiHanh.Format = DateTimePickerFormat.Custom;
            dtpKhoiHanh.Location = new Point(18, 274);
            dtpKhoiHanh.Name = "dtpKhoiHanh";
            dtpKhoiHanh.ShowUpDown = true;
            dtpKhoiHanh.Size = new Size(200, 29);
            dtpKhoiHanh.TabIndex = 10;
            // 
            // lblKhoiHanh
            // 
            lblKhoiHanh.AutoSize = true;
            lblKhoiHanh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKhoiHanh.ForeColor = Color.FromArgb(71, 85, 105);
            lblKhoiHanh.Location = new Point(18, 250);
            lblKhoiHanh.Name = "lblKhoiHanh";
            lblKhoiHanh.Size = new Size(154, 20);
            lblKhoiHanh.TabIndex = 9;
            lblKhoiHanh.Text = "Khởi Hành (dự kiến):";
            // 
            // cboXe
            // 
            cboXe.DropDownStyle = ComboBoxStyle.DropDownList;
            cboXe.Font = new Font("Segoe UI", 9.5F);
            cboXe.FormattingEnabled = true;
            cboXe.Location = new Point(18, 208);
            cboXe.Name = "cboXe";
            cboXe.Size = new Size(406, 29);
            cboXe.TabIndex = 8;
            // 
            // lblXe
            // 
            lblXe.AutoSize = true;
            lblXe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblXe.ForeColor = Color.FromArgb(71, 85, 105);
            lblXe.Location = new Point(18, 184);
            lblXe.Name = "lblXe";
            lblXe.Size = new Size(113, 20);
            lblXe.TabIndex = 7;
            lblXe.Text = "Phương Tiện *:";
            // 
            // cboTuyen
            // 
            cboTuyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTuyen.Font = new Font("Segoe UI", 9.5F);
            cboTuyen.FormattingEnabled = true;
            cboTuyen.Location = new Point(18, 142);
            cboTuyen.Name = "cboTuyen";
            cboTuyen.Size = new Size(406, 29);
            cboTuyen.TabIndex = 6;
            // 
            // lblTuyen
            // 
            lblTuyen.AutoSize = true;
            lblTuyen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTuyen.ForeColor = Color.FromArgb(71, 85, 105);
            lblTuyen.Location = new Point(18, 118);
            lblTuyen.Name = "lblTuyen";
            lblTuyen.Size = new Size(148, 20);
            lblTuyen.TabIndex = 5;
            lblTuyen.Text = "Tuyến Xe (Active) *:";
            // 
            // cboTrangThaiChuyen
            // 
            cboTrangThaiChuyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiChuyen.Font = new Font("Segoe UI", 9.5F);
            cboTrangThaiChuyen.FormattingEnabled = true;
            cboTrangThaiChuyen.Location = new Point(224, 76);
            cboTrangThaiChuyen.Name = "cboTrangThaiChuyen";
            cboTrangThaiChuyen.Size = new Size(200, 29);
            cboTrangThaiChuyen.TabIndex = 4;
            // 
            // lblTrangThaiChuyen
            // 
            lblTrangThaiChuyen.AutoSize = true;
            lblTrangThaiChuyen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTrangThaiChuyen.ForeColor = Color.FromArgb(71, 85, 105);
            lblTrangThaiChuyen.Location = new Point(224, 52);
            lblTrangThaiChuyen.Name = "lblTrangThaiChuyen";
            lblTrangThaiChuyen.Size = new Size(143, 20);
            lblTrangThaiChuyen.TabIndex = 3;
            lblTrangThaiChuyen.Text = "Trạng Thái Chuyến:";
            // 
            // txtMaChuyen
            // 
            txtMaChuyen.Font = new Font("Segoe UI", 9.5F);
            txtMaChuyen.Location = new Point(18, 76);
            txtMaChuyen.Name = "txtMaChuyen";
            txtMaChuyen.ReadOnly = true;
            txtMaChuyen.Size = new Size(190, 29);
            txtMaChuyen.TabIndex = 2;
            // 
            // lblMaChuyen
            // 
            lblMaChuyen.AutoSize = true;
            lblMaChuyen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMaChuyen.ForeColor = Color.FromArgb(71, 85, 105);
            lblMaChuyen.Location = new Point(18, 52);
            lblMaChuyen.Name = "lblMaChuyen";
            lblMaChuyen.Size = new Size(113, 20);
            lblMaChuyen.TabIndex = 1;
            lblMaChuyen.Text = "Mã Chuyến Xe:";
            // 
            // lblDetailTitle
            // 
            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailTitle.ForeColor = Color.FromArgb(234, 88, 12);
            lblDetailTitle.Location = new Point(18, 15);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new Size(384, 25);
            lblDetailTitle.TabIndex = 0;
            lblDetailTitle.Text = "CHI TIẾT CHUYẾN XE & PHÂN CÔNG TÀI XẾ";
            // 
            // pnlPagination
            // 
            pnlPagination.BackColor = Color.White;
            pnlPagination.Controls.Add(btnNextPage);
            pnlPagination.Controls.Add(lblPageInfo);
            pnlPagination.Controls.Add(btnPrevPage);
            pnlPagination.Dock = DockStyle.Bottom;
            pnlPagination.FlowDirection = FlowDirection.RightToLeft;
            pnlPagination.Location = new Point(0, 392);
            pnlPagination.Name = "pnlPagination";
            pnlPagination.Padding = new Padding(12, 7, 12, 7);
            pnlPagination.Size = new Size(750, 46);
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
            // errorProviderMain
            // 
            errorProviderMain.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProviderMain.ContainerControl = this;
            // 
            // UcManageSchedule
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(splitMain);
            Controls.Add(pnlActions);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlDashboard);
            Controls.Add(pnlProgress);
            Name = "UcManageSchedule";
            Size = new Size(1250, 760);
            pnlDashboard.ResumeLayout(false);
            pnlDashboard.PerformLayout();
            pnlStats.ResumeLayout(false);
            cardCancelled.ResumeLayout(false);
            cardCancelled.PerformLayout();
            cardCompleted.ResumeLayout(false);
            cardCompleted.PerformLayout();
            cardRunning.ResumeLayout(false);
            cardRunning.PerformLayout();
            cardTotal.ResumeLayout(false);
            cardTotal.PerformLayout();
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            flpFilterLeft.ResumeLayout(false);
            flpFilterLeft.PerformLayout();
            flpToolbarRight.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
            pnlProgress.ResumeLayout(false);
            pnlPagination.ResumeLayout(false);
            pnlPagination.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSchedules).EndInit();
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoNgayLap).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlDashboard;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Panel cardTotal;
        private System.Windows.Forms.Label lblCard1Title;
        private System.Windows.Forms.Label lblCard1Val;
        private System.Windows.Forms.Panel barCard1;
        private System.Windows.Forms.Panel cardRunning;
        private System.Windows.Forms.Label lblCard2Title;
        private System.Windows.Forms.Label lblCard2Val;
        private System.Windows.Forms.Panel barCard2;
        private System.Windows.Forms.Panel cardCompleted;
        private System.Windows.Forms.Label lblCard3Title;
        private System.Windows.Forms.Label lblCard3Val;
        private System.Windows.Forms.Panel barCard3;
        private System.Windows.Forms.Panel cardCancelled;
        private System.Windows.Forms.Label lblCard4Title;
        private System.Windows.Forms.Label lblCard4Val;
        private System.Windows.Forms.Panel barCard4;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpFilterLeft;
        private System.Windows.Forms.FlowLayoutPanel flpToolbarRight;
        private System.Windows.Forms.FlowLayoutPanel pnlActions;
        private FontAwesome.Sharp.IconButton btnAdd;
        private FontAwesome.Sharp.IconButton btnEdit;
        private FontAwesome.Sharp.IconButton btnDelete;
        private FontAwesome.Sharp.IconButton btnSave;
        private FontAwesome.Sharp.IconButton btnCancel;
        private FontAwesome.Sharp.IconButton btnRefresh;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblLocTrangThai;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Panel pnlProgress;
        private System.Windows.Forms.ProgressBar pbProgress;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataGridView dgvSchedules;
        private System.Windows.Forms.FlowLayoutPanel pnlPagination;
        private System.Windows.Forms.Label lblPageInfo;
        private FontAwesome.Sharp.IconButton btnPrevPage;
        private FontAwesome.Sharp.IconButton btnNextPage;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaChuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBienSo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhoiHanh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDuKienDen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaiXe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChuoiLap;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGhiChu;
        private System.Windows.Forms.Panel pnlDetail;
        private System.Windows.Forms.CheckBox chkLapHangNgay;
        private System.Windows.Forms.Label lblSoNgayLap;
        private System.Windows.Forms.NumericUpDown numSoNgayLap;
        private System.Windows.Forms.Label lblChuoiLap;
        private System.Windows.Forms.CheckBox chkDongBoChuoi;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.Label lblMaChuyen;
        private System.Windows.Forms.TextBox txtMaChuyen;
        private System.Windows.Forms.Label lblTrangThaiChuyen;
        private System.Windows.Forms.ComboBox cboTrangThaiChuyen;
        private System.Windows.Forms.Label lblTuyen;
        private System.Windows.Forms.ComboBox cboTuyen;
        private System.Windows.Forms.Label lblXe;
        private System.Windows.Forms.ComboBox cboXe;
        private System.Windows.Forms.Label lblKhoiHanh;
        private System.Windows.Forms.DateTimePicker dtpKhoiHanh;
        private System.Windows.Forms.Label lblDuKienDen;
        private System.Windows.Forms.DateTimePicker dtpDuKienDen;
        private System.Windows.Forms.Label lblTaiXeChinh;
        private System.Windows.Forms.ComboBox cboTaiXeChinh;
        private System.Windows.Forms.Label lblTaiXePhu;
        private System.Windows.Forms.ComboBox cboTaiXePhu;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.ErrorProvider errorProviderMain;
    }
}
