namespace QuanLyVanTai.UI.UserControls
{
    partial class UcManageRoute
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
            cardRevenue = new Panel();
            lblCard4Val = new Label();
            lblCard4Title = new Label();
            barCard4 = new Panel();
            cardTotalDistance = new Panel();
            lblCard3Val = new Label();
            lblCard3Title = new Label();
            barCard3 = new Panel();
            cardActiveRoutes = new Panel();
            lblCard2Val = new Label();
            lblCard2Title = new Label();
            barCard2 = new Panel();
            cardTotalRoutes = new Panel();
            lblCard1Val = new Label();
            lblCard1Title = new Label();
            barCard1 = new Panel();
            lblPageTitle = new Label();
            pnlToolbar = new Panel();
            flpToolbarRight = new FlowLayoutPanel();
            btnImport = new FontAwesome.Sharp.IconButton();
            btnExport = new FontAwesome.Sharp.IconButton();
            btnHistory = new FontAwesome.Sharp.IconButton();
            txtSearch = new TextBox();
            pnlActions = new FlowLayoutPanel();
            btnSave = new FontAwesome.Sharp.IconButton();
            btnCancel = new FontAwesome.Sharp.IconButton();
            btnDelete = new FontAwesome.Sharp.IconButton();
            btnEdit = new FontAwesome.Sharp.IconButton();
            btnAdd = new FontAwesome.Sharp.IconButton();
            pnlProgress = new Panel();
            pbExcelProgress = new ProgressBar();
            lblExcelProgress = new Label();
            btnCancelExcel = new FontAwesome.Sharp.IconButton();
            splitMain = new SplitContainer();
            dgvRoutes = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colCode = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colDistance = new DataGridViewTextBoxColumn();
            colHours = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colStations = new DataGridViewTextBoxColumn();
            colVehicles = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colUpdatedBy = new DataGridViewTextBoxColumn();
            cmsRoutes = new ContextMenuStrip(components);
            mnuXuatExcel = new ToolStripMenuItem();
            mnuXuatJson = new ToolStripMenuItem();
            mnuXuatTatCa = new ToolStripMenuItem();
            pnlDetail = new Panel();
            clbVehicles = new CheckedListBox();
            cboFkVehicle = new ComboBox();
            lblVehiclesTitle = new Label();
            clbStations = new CheckedListBox();
            cboFkStation = new ComboBox();
            lblStationsTitle = new Label();
            numBasePrice = new NumericUpDown();
            lblBasePrice = new Label();
            numEstimatedHours = new NumericUpDown();
            lblEstimatedHours = new Label();
            numDistance = new NumericUpDown();
            lblDistance = new Label();
            txtRouteName = new TextBox();
            lblRouteName = new Label();
            cboStatus = new ComboBox();
            lblRouteStatus = new Label();
            txtRouteCode = new TextBox();
            lblRouteCode = new Label();
            lblDetailTitle = new Label();
            pnlPagination = new FlowLayoutPanel();
            lblPageInfo = new Label();
            btnPrevPage = new FontAwesome.Sharp.IconButton();
            btnNextPage = new FontAwesome.Sharp.IconButton();
            errorProviderMain = new ErrorProvider(components);
            pnlDashboard.SuspendLayout();
            pnlStats.SuspendLayout();
            cardRevenue.SuspendLayout();
            cardTotalDistance.SuspendLayout();
            cardActiveRoutes.SuspendLayout();
            cardTotalRoutes.SuspendLayout();
            pnlToolbar.SuspendLayout();
            flpToolbarRight.SuspendLayout();
            pnlActions.SuspendLayout();
            pnlProgress.SuspendLayout();
            pnlPagination.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRoutes).BeginInit();
            cmsRoutes.SuspendLayout();
            pnlDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numBasePrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numEstimatedHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDistance).BeginInit();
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
            pnlStats.Controls.Add(cardRevenue);
            pnlStats.Controls.Add(cardTotalDistance);
            pnlStats.Controls.Add(cardActiveRoutes);
            pnlStats.Controls.Add(cardTotalRoutes);
            pnlStats.Location = new Point(20, 50);
            pnlStats.Name = "pnlStats";
            pnlStats.Size = new Size(1210, 95);
            pnlStats.TabIndex = 1;
            // 
            // cardRevenue
            // 
            cardRevenue.BackColor = Color.White;
            cardRevenue.Controls.Add(lblCard4Val);
            cardRevenue.Controls.Add(lblCard4Title);
            cardRevenue.Controls.Add(barCard4);
            cardRevenue.Location = new Point(915, 0);
            cardRevenue.Name = "cardRevenue";
            cardRevenue.Padding = new Padding(15, 12, 15, 12);
            cardRevenue.Size = new Size(290, 95);
            cardRevenue.TabIndex = 3;
            // 
            // lblCard4Val
            // 
            lblCard4Val.AutoSize = true;
            lblCard4Val.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblCard4Val.ForeColor = Color.FromArgb(239, 68, 68);
            lblCard4Val.Location = new Point(25, 38);
            lblCard4Val.Name = "lblCard4Val";
            lblCard4Val.Size = new Size(109, 41);
            lblCard4Val.TabIndex = 2;
            lblCard4Val.Text = "0 VNĐ";
            // 
            // lblCard4Title
            // 
            lblCard4Title.AutoSize = true;
            lblCard4Title.Font = new Font("Segoe UI", 9.5F);
            lblCard4Title.ForeColor = Color.FromArgb(100, 116, 139);
            lblCard4Title.Location = new Point(25, 12);
            lblCard4Title.Name = "lblCard4Title";
            lblCard4Title.Size = new Size(128, 21);
            lblCard4Title.TabIndex = 1;
            lblCard4Title.Text = "💰 Giá TB/Tuyến";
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
            // cardTotalDistance
            // 
            cardTotalDistance.BackColor = Color.White;
            cardTotalDistance.Controls.Add(lblCard3Val);
            cardTotalDistance.Controls.Add(lblCard3Title);
            cardTotalDistance.Controls.Add(barCard3);
            cardTotalDistance.Location = new Point(610, 0);
            cardTotalDistance.Name = "cardTotalDistance";
            cardTotalDistance.Padding = new Padding(15, 12, 15, 12);
            cardTotalDistance.Size = new Size(290, 95);
            cardTotalDistance.TabIndex = 2;
            // 
            // lblCard3Val
            // 
            lblCard3Val.AutoSize = true;
            lblCard3Val.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblCard3Val.ForeColor = Color.FromArgb(245, 158, 11);
            lblCard3Val.Location = new Point(25, 38);
            lblCard3Val.Name = "lblCard3Val";
            lblCard3Val.Size = new Size(87, 41);
            lblCard3Val.TabIndex = 2;
            lblCard3Val.Text = "0 km";
            // 
            // lblCard3Title
            // 
            lblCard3Title.AutoSize = true;
            lblCard3Title.Font = new Font("Segoe UI", 9.5F);
            lblCard3Title.ForeColor = Color.FromArgb(100, 116, 139);
            lblCard3Title.Location = new Point(25, 12);
            lblCard3Title.Name = "lblCard3Title";
            lblCard3Title.Size = new Size(174, 21);
            lblCard3Title.TabIndex = 1;
            lblCard3Title.Text = "📏 Tổng Quãng Đường";
            // 
            // barCard3
            // 
            barCard3.BackColor = Color.FromArgb(245, 158, 11);
            barCard3.Dock = DockStyle.Left;
            barCard3.Location = new Point(15, 12);
            barCard3.Name = "barCard3";
            barCard3.Size = new Size(4, 71);
            barCard3.TabIndex = 0;
            // 
            // cardActiveRoutes
            // 
            cardActiveRoutes.BackColor = Color.White;
            cardActiveRoutes.Controls.Add(lblCard2Val);
            cardActiveRoutes.Controls.Add(lblCard2Title);
            cardActiveRoutes.Controls.Add(barCard2);
            cardActiveRoutes.Location = new Point(305, 0);
            cardActiveRoutes.Name = "cardActiveRoutes";
            cardActiveRoutes.Padding = new Padding(15, 12, 15, 12);
            cardActiveRoutes.Size = new Size(290, 95);
            cardActiveRoutes.TabIndex = 1;
            // 
            // lblCard2Val
            // 
            lblCard2Val.AutoSize = true;
            lblCard2Val.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblCard2Val.ForeColor = Color.FromArgb(16, 185, 129);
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
            lblCard2Title.Size = new Size(152, 21);
            lblCard2Title.TabIndex = 1;
            lblCard2Title.Text = "✅ Đang Khai Thác";
            // 
            // barCard2
            // 
            barCard2.BackColor = Color.FromArgb(16, 185, 129);
            barCard2.Dock = DockStyle.Left;
            barCard2.Location = new Point(15, 12);
            barCard2.Name = "barCard2";
            barCard2.Size = new Size(4, 71);
            barCard2.TabIndex = 0;
            // 
            // cardTotalRoutes
            // 
            cardTotalRoutes.BackColor = Color.White;
            cardTotalRoutes.Controls.Add(lblCard1Val);
            cardTotalRoutes.Controls.Add(lblCard1Title);
            cardTotalRoutes.Controls.Add(barCard1);
            cardTotalRoutes.Location = new Point(0, 0);
            cardTotalRoutes.Name = "cardTotalRoutes";
            cardTotalRoutes.Padding = new Padding(15, 12, 15, 12);
            cardTotalRoutes.Size = new Size(290, 95);
            cardTotalRoutes.TabIndex = 0;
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
            lblCard1Title.Size = new Size(138, 21);
            lblCard1Title.TabIndex = 1;
            lblCard1Title.Text = "🚌 Tổng Tuyến Xe";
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
            lblPageTitle.Size = new Size(544, 30);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "🗺️ QUẢN LÝ TUYẾN XE - LỘ TRÌNH";
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(flpToolbarRight);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 160);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(16, 10, 16, 10);
            pnlToolbar.Size = new Size(1250, 58);
            pnlToolbar.TabIndex = 1;
            // 
            // flpToolbarRight
            // 
            flpToolbarRight.AutoSize = true;
            flpToolbarRight.Controls.Add(btnImport);
            flpToolbarRight.Controls.Add(btnExport);
            flpToolbarRight.Controls.Add(btnHistory);
            flpToolbarRight.Dock = DockStyle.Right;
            flpToolbarRight.FlowDirection = FlowDirection.RightToLeft;
            flpToolbarRight.Location = new Point(799, 10);
            flpToolbarRight.Name = "flpToolbarRight";
            flpToolbarRight.Size = new Size(435, 38);
            flpToolbarRight.TabIndex = 1;
            flpToolbarRight.WrapContents = false;
            // 
            // btnImport
            // 
            btnImport.BackColor = Color.White;
            btnImport.Cursor = Cursors.Hand;
            btnImport.FlatAppearance.BorderColor = Color.FromArgb(253, 186, 116);
            btnImport.FlatStyle = FlatStyle.Flat;
            btnImport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnImport.ForeColor = Color.FromArgb(234, 88, 12);
            btnImport.IconChar = FontAwesome.Sharp.IconChar.ArrowRightToFile;
            btnImport.IconColor = Color.FromArgb(234, 88, 12);
            btnImport.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnImport.IconSize = 18;
            btnImport.Location = new Point(284, 0);
            btnImport.Margin = new Padding(8, 0, 0, 0);
            btnImport.Name = "btnImport";
            btnImport.Padding = new Padding(8, 0, 10, 0);
            btnImport.Size = new Size(151, 38);
            btnImport.TabIndex = 2;
            btnImport.Text = " Nhập Excel";
            btnImport.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnImport.UseVisualStyleBackColor = false;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.White;
            btnExport.Cursor = Cursors.Hand;
            btnExport.FlatAppearance.BorderColor = Color.FromArgb(253, 186, 116);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExport.ForeColor = Color.FromArgb(234, 88, 12);
            btnExport.IconChar = FontAwesome.Sharp.IconChar.FileExcel;
            btnExport.IconColor = Color.FromArgb(234, 88, 12);
            btnExport.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnExport.IconSize = 18;
            btnExport.Location = new Point(136, 0);
            btnExport.Margin = new Padding(8, 0, 0, 0);
            btnExport.Name = "btnExport";
            btnExport.Padding = new Padding(8, 0, 10, 0);
            btnExport.Size = new Size(140, 38);
            btnExport.TabIndex = 1;
            btnExport.Text = " Xuất Excel";
            btnExport.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnExport.UseVisualStyleBackColor = false;
            // 
            // btnHistory
            // 
            btnHistory.BackColor = Color.White;
            btnHistory.Cursor = Cursors.Hand;
            btnHistory.FlatAppearance.BorderColor = Color.FromArgb(253, 186, 116);
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHistory.ForeColor = Color.FromArgb(234, 88, 12);
            btnHistory.IconChar = FontAwesome.Sharp.IconChar.ClockRotateLeft;
            btnHistory.IconColor = Color.FromArgb(234, 88, 12);
            btnHistory.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnHistory.IconSize = 18;
            btnHistory.Location = new Point(8, 0);
            btnHistory.Margin = new Padding(8, 0, 0, 0);
            btnHistory.Name = "btnHistory";
            btnHistory.Padding = new Padding(8, 0, 10, 0);
            btnHistory.Size = new Size(120, 38);
            btnHistory.TabIndex = 0;
            btnHistory.Text = " Lịch Sử";
            btnHistory.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHistory.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(16, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍 Tìm kiếm tuyến xe, lộ trình...";
            txtSearch.Size = new Size(320, 30);
            txtSearch.TabIndex = 0;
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
            btnDelete.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            btnDelete.IconColor = Color.White;
            btnDelete.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnDelete.IconSize = 18;
            btnDelete.Location = new Point(890, 10);
            btnDelete.Margin = new Padding(8, 0, 0, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Padding = new Padding(8, 0, 10, 0);
            btnDelete.Size = new Size(110, 38);
            btnDelete.TabIndex = 2;
            btnDelete.Text = " Xóa";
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
            btnEdit.Location = new Point(752, 10);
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
            btnAdd.Location = new Point(592, 10);
            btnAdd.Margin = new Padding(8, 0, 0, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(8, 0, 10, 0);
            btnAdd.Size = new Size(152, 38);
            btnAdd.TabIndex = 0;
            btnAdd.Text = " Thêm Tuyến";
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // pnlProgress
            // 
            pnlProgress.BackColor = Color.White;
            pnlProgress.Controls.Add(pbExcelProgress);
            pnlProgress.Controls.Add(lblExcelProgress);
            pnlProgress.Controls.Add(btnCancelExcel);
            pnlProgress.Dock = DockStyle.Bottom;
            pnlProgress.Location = new Point(0, 714);
            pnlProgress.Name = "pnlProgress";
            pnlProgress.Padding = new Padding(20, 8, 20, 8);
            pnlProgress.Size = new Size(1250, 46);
            pnlProgress.TabIndex = 2;
            // 
            // pbExcelProgress
            // 
            pbExcelProgress.Dock = DockStyle.Fill;
            pbExcelProgress.Location = new Point(20, 8);
            pbExcelProgress.Name = "pbExcelProgress";
            pbExcelProgress.Size = new Size(1020, 30);
            pbExcelProgress.TabIndex = 0;
            pbExcelProgress.Visible = false;
            // 
            // lblExcelProgress
            // 
            lblExcelProgress.Dock = DockStyle.Right;
            lblExcelProgress.Font = new Font("Segoe UI", 9F);
            lblExcelProgress.ForeColor = Color.FromArgb(71, 85, 105);
            lblExcelProgress.Location = new Point(1040, 8);
            lblExcelProgress.Name = "lblExcelProgress";
            lblExcelProgress.Size = new Size(330, 30);
            lblExcelProgress.TabIndex = 1;
            lblExcelProgress.Text = "Tiến độ: 0%";
            lblExcelProgress.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCancelExcel
            // 
            btnCancelExcel.BackColor = Color.FromArgb(220, 38, 38);
            btnCancelExcel.Cursor = Cursors.Hand;
            btnCancelExcel.Dock = DockStyle.Right;
            btnCancelExcel.FlatAppearance.BorderSize = 0;
            btnCancelExcel.FlatStyle = FlatStyle.Flat;
            btnCancelExcel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelExcel.ForeColor = Color.White;
            btnCancelExcel.IconChar = FontAwesome.Sharp.IconChar.Stop;
            btnCancelExcel.IconColor = Color.White;
            btnCancelExcel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCancelExcel.IconSize = 16;
            btnCancelExcel.Location = new Point(1130, 8);
            btnCancelExcel.Name = "btnCancelExcel";
            btnCancelExcel.Size = new Size(100, 30);
            btnCancelExcel.TabIndex = 2;
            btnCancelExcel.Text = " Hủy";
            btnCancelExcel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancelExcel.UseVisualStyleBackColor = false;
            btnCancelExcel.Visible = false;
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
            splitMain.Panel1.Controls.Add(dgvRoutes);
            splitMain.Panel1.Controls.Add(pnlPagination);
            splitMain.Panel1MinSize = 400;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(pnlDetail);
            splitMain.Panel2MinSize = 380;
            splitMain.Size = new Size(1250, 438);
            splitMain.SplitterDistance = 750;
            splitMain.SplitterWidth = 6;
            splitMain.TabIndex = 3;
            // 
            // dgvRoutes
            // 
            dgvRoutes.AllowUserToAddRows = false;
            dgvRoutes.AllowUserToDeleteRows = false;
            dgvRoutes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoutes.BackgroundColor = Color.White;
            dgvRoutes.BorderStyle = BorderStyle.None;
            dgvRoutes.ColumnHeadersHeight = 44;
            dgvRoutes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRoutes.Columns.AddRange(new DataGridViewColumn[] { colId, colCode, colName, colDistance, colHours, colPrice, colStations, colVehicles, colStatus, colUpdatedBy });
            dgvRoutes.ContextMenuStrip = cmsRoutes;
            dgvRoutes.Dock = DockStyle.Fill;
            dgvRoutes.EnableHeadersVisualStyles = false;
            dgvRoutes.Location = new Point(0, 0);
            dgvRoutes.MultiSelect = false;
            dgvRoutes.Name = "dgvRoutes";
            dgvRoutes.ReadOnly = true;
            dgvRoutes.RowHeadersVisible = false;
            dgvRoutes.RowHeadersWidth = 51;
            dgvRoutes.RowTemplate.Height = 44;
            dgvRoutes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoutes.Size = new Size(750, 438);
            dgvRoutes.TabIndex = 0;
            // 
            // colId
            // 
            colId.HeaderText = "ID";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Visible = false;
            // 
            // colCode
            // 
            colCode.HeaderText = "Mã Tuyến";
            colCode.MinimumWidth = 6;
            colCode.Name = "colCode";
            colCode.ReadOnly = true;
            // 
            // colName
            // 
            colName.HeaderText = "Tên Lộ Trình";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colDistance
            // 
            colDistance.HeaderText = "Cự Ly (km)";
            colDistance.MinimumWidth = 6;
            colDistance.Name = "colDistance";
            colDistance.ReadOnly = true;
            // 
            // colHours
            // 
            colHours.HeaderText = "Thời Gian (h)";
            colHours.MinimumWidth = 6;
            colHours.Name = "colHours";
            colHours.ReadOnly = true;
            // 
            // colPrice
            // 
            colPrice.HeaderText = "Giá Cước (VNĐ)";
            colPrice.MinimumWidth = 6;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            // 
            // colStations
            // 
            colStations.HeaderText = "Số Trạm";
            colStations.MinimumWidth = 6;
            colStations.Name = "colStations";
            colStations.ReadOnly = true;
            // 
            // colVehicles
            // 
            colVehicles.HeaderText = "Số Xe";
            colVehicles.MinimumWidth = 6;
            colVehicles.Name = "colVehicles";
            colVehicles.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Trạng Thái";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colUpdatedBy
            // 
            colUpdatedBy.HeaderText = "Người Cập Nhật";
            colUpdatedBy.MinimumWidth = 6;
            colUpdatedBy.Name = "colUpdatedBy";
            colUpdatedBy.ReadOnly = true;
            // 
            // cmsRoutes
            // 
            cmsRoutes.ImageScalingSize = new Size(20, 20);
            cmsRoutes.Items.AddRange(new ToolStripItem[] { mnuXuatExcel, mnuXuatJson, mnuXuatTatCa });
            cmsRoutes.Name = "cmsRoutes";
            cmsRoutes.Size = new Size(267, 52);
            // 
            // mnuXuatExcel
            // 
            mnuXuatExcel.Name = "mnuXuatExcel";
            mnuXuatExcel.Size = new Size(266, 24);
            mnuXuatExcel.Text = "Xuất Excel danh sách tuyến";
            // 
            // mnuXuatJson
            // 
            mnuXuatJson.Name = "mnuXuatJson";
            mnuXuatJson.Size = new Size(266, 24);
            mnuXuatJson.Text = "Xuất JSON nghiệp vụ (*.json)";
            // 
            // mnuXuatTatCa
            // 
            mnuXuatTatCa.Name = "mnuXuatTatCa";
            mnuXuatTatCa.Size = new Size(266, 24);
            mnuXuatTatCa.Text = "Xuất Excel + JSON vào thư mục...";
            // 
            // pnlDetail
            // 
            pnlDetail.AutoScroll = true;
            pnlDetail.BackColor = Color.White;
            pnlDetail.Controls.Add(clbVehicles);
            pnlDetail.Controls.Add(cboFkVehicle);
            pnlDetail.Controls.Add(lblVehiclesTitle);
            pnlDetail.Controls.Add(clbStations);
            pnlDetail.Controls.Add(cboFkStation);
            pnlDetail.Controls.Add(lblStationsTitle);
            pnlDetail.Controls.Add(numBasePrice);
            pnlDetail.Controls.Add(lblBasePrice);
            pnlDetail.Controls.Add(numEstimatedHours);
            pnlDetail.Controls.Add(lblEstimatedHours);
            pnlDetail.Controls.Add(numDistance);
            pnlDetail.Controls.Add(lblDistance);
            pnlDetail.Controls.Add(txtRouteName);
            pnlDetail.Controls.Add(lblRouteName);
            pnlDetail.Controls.Add(cboStatus);
            pnlDetail.Controls.Add(lblRouteStatus);
            pnlDetail.Controls.Add(txtRouteCode);
            pnlDetail.Controls.Add(lblRouteCode);
            pnlDetail.Controls.Add(lblDetailTitle);
            pnlDetail.Dock = DockStyle.Fill;
            pnlDetail.Location = new Point(0, 0);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Padding = new Padding(18);
            pnlDetail.Size = new Size(494, 438);
            pnlDetail.TabIndex = 0;
            // 
            // clbVehicles
            // 
            clbVehicles.CheckOnClick = true;
            clbVehicles.Font = new Font("Segoe UI", 9F);
            clbVehicles.FormattingEnabled = true;
            clbVehicles.Location = new Point(18, 458);
            clbVehicles.Name = "clbVehicles";
            clbVehicles.Size = new Size(382, 92);
            clbVehicles.TabIndex = 18;
            // 
            // cboFkVehicle
            // 
            cboFkVehicle.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFkVehicle.Font = new Font("Segoe UI", 9F);
            cboFkVehicle.FormattingEnabled = true;
            cboFkVehicle.Location = new Point(18, 424);
            cboFkVehicle.Name = "cboFkVehicle";
            cboFkVehicle.Size = new Size(382, 28);
            cboFkVehicle.TabIndex = 17;
            // 
            // lblVehiclesTitle
            // 
            lblVehiclesTitle.AutoSize = true;
            lblVehiclesTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblVehiclesTitle.ForeColor = Color.FromArgb(234, 88, 12);
            lblVehiclesTitle.Location = new Point(18, 400);
            lblVehiclesTitle.Name = "lblVehiclesTitle";
            lblVehiclesTitle.Size = new Size(334, 21);
            lblVehiclesTitle.TabIndex = 16;
            lblVehiclesTitle.Text = "🚌 Phương Tiện Phân Công (Liên kết 1-N):";
            // 
            // clbStations
            // 
            clbStations.CheckOnClick = true;
            clbStations.Font = new Font("Segoe UI", 9F);
            clbStations.FormattingEnabled = true;
            clbStations.Location = new Point(18, 303);
            clbStations.Name = "clbStations";
            clbStations.Size = new Size(382, 92);
            clbStations.TabIndex = 15;
            // 
            // cboFkStation
            // 
            cboFkStation.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFkStation.Font = new Font("Segoe UI", 9F);
            cboFkStation.FormattingEnabled = true;
            cboFkStation.Location = new Point(18, 269);
            cboFkStation.Name = "cboFkStation";
            cboFkStation.Size = new Size(382, 28);
            cboFkStation.TabIndex = 14;
            // 
            // lblStationsTitle
            // 
            lblStationsTitle.AutoSize = true;
            lblStationsTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStationsTitle.ForeColor = Color.FromArgb(234, 88, 12);
            lblStationsTitle.Location = new Point(18, 245);
            lblStationsTitle.Name = "lblStationsTitle";
            lblStationsTitle.Size = new Size(354, 21);
            lblStationsTitle.TabIndex = 13;
            lblStationsTitle.Text = "📍 Trạm Dừng Thuộc Lộ Trình (Liên kết N-N):";
            // 
            // numBasePrice
            // 
            numBasePrice.Font = new Font("Segoe UI", 9.5F);
            numBasePrice.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            numBasePrice.Location = new Point(274, 204);
            numBasePrice.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numBasePrice.Minimum = new decimal(new int[] { 10000000, 0, 0, int.MinValue });
            numBasePrice.Name = "numBasePrice";
            numBasePrice.Size = new Size(126, 29);
            numBasePrice.TabIndex = 12;
            numBasePrice.ThousandsSeparator = true;
            // 
            // lblBasePrice
            // 
            lblBasePrice.AutoSize = true;
            lblBasePrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBasePrice.ForeColor = Color.FromArgb(71, 85, 105);
            lblBasePrice.Location = new Point(274, 180);
            lblBasePrice.Name = "lblBasePrice";
            lblBasePrice.Size = new Size(106, 20);
            lblBasePrice.TabIndex = 11;
            lblBasePrice.Text = "Giá Vé (VNĐ):";
            // 
            // numEstimatedHours
            // 
            numEstimatedHours.DecimalPlaces = 1;
            numEstimatedHours.Font = new Font("Segoe UI", 9.5F);
            numEstimatedHours.Location = new Point(146, 204);
            numEstimatedHours.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            numEstimatedHours.Name = "numEstimatedHours";
            numEstimatedHours.Size = new Size(105, 29);
            numEstimatedHours.TabIndex = 10;
            // 
            // lblEstimatedHours
            // 
            lblEstimatedHours.AutoSize = true;
            lblEstimatedHours.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEstimatedHours.ForeColor = Color.FromArgb(71, 85, 105);
            lblEstimatedHours.Location = new Point(146, 180);
            lblEstimatedHours.Name = "lblEstimatedHours";
            lblEstimatedHours.Size = new Size(118, 20);
            lblEstimatedHours.TabIndex = 9;
            lblEstimatedHours.Text = "Thời Gian (giờ):";
            // 
            // numDistance
            // 
            numDistance.DecimalPlaces = 1;
            numDistance.Font = new Font("Segoe UI", 9.5F);
            numDistance.Location = new Point(18, 204);
            numDistance.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            numDistance.Minimum = new decimal(new int[] { 5000, 0, 0, int.MinValue });
            numDistance.Name = "numDistance";
            numDistance.Size = new Size(105, 29);
            numDistance.TabIndex = 8;
            // 
            // lblDistance
            // 
            lblDistance.AutoSize = true;
            lblDistance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDistance.ForeColor = Color.FromArgb(71, 85, 105);
            lblDistance.Location = new Point(18, 180);
            lblDistance.Name = "lblDistance";
            lblDistance.Size = new Size(89, 20);
            lblDistance.TabIndex = 7;
            lblDistance.Text = "Cự Ly (km):";
            // 
            // txtRouteName
            // 
            txtRouteName.Font = new Font("Segoe UI", 9.5F);
            txtRouteName.Location = new Point(18, 139);
            txtRouteName.Name = "txtRouteName";
            txtRouteName.Size = new Size(382, 29);
            txtRouteName.TabIndex = 6;
            // 
            // lblRouteName
            // 
            lblRouteName.AutoSize = true;
            lblRouteName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRouteName.ForeColor = Color.FromArgb(71, 85, 105);
            lblRouteName.Location = new Point(18, 115);
            lblRouteName.Name = "lblRouteName";
            lblRouteName.Size = new Size(167, 20);
            lblRouteName.TabIndex = 5;
            lblRouteName.Text = "Tên Tuyến / Lộ Trình *:";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 9.5F);
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(new object[] { "Active", "Suspended" });
            cboStatus.Location = new Point(214, 74);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(186, 29);
            cboStatus.TabIndex = 4;
            // 
            // lblRouteStatus
            // 
            lblRouteStatus.AutoSize = true;
            lblRouteStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRouteStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblRouteStatus.Location = new Point(214, 50);
            lblRouteStatus.Name = "lblRouteStatus";
            lblRouteStatus.Size = new Size(87, 20);
            lblRouteStatus.TabIndex = 3;
            lblRouteStatus.Text = "Trạng Thái:";
            // 
            // txtRouteCode
            // 
            txtRouteCode.Font = new Font("Segoe UI", 9.5F);
            txtRouteCode.Location = new Point(18, 74);
            txtRouteCode.Name = "txtRouteCode";
            txtRouteCode.Size = new Size(172, 29);
            txtRouteCode.TabIndex = 2;
            // 
            // lblRouteCode
            // 
            lblRouteCode.AutoSize = true;
            lblRouteCode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRouteCode.ForeColor = Color.FromArgb(71, 85, 105);
            lblRouteCode.Location = new Point(18, 50);
            lblRouteCode.Name = "lblRouteCode";
            lblRouteCode.Size = new Size(114, 20);
            lblRouteCode.TabIndex = 1;
            lblRouteCode.Text = "Mã Tuyến Xe *:";
            // 
            // lblDetailTitle
            // 
            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailTitle.ForeColor = Color.FromArgb(234, 88, 12);
            lblDetailTitle.Location = new Point(18, 15);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new Size(362, 25);
            lblDetailTitle.TabIndex = 0;
            lblDetailTitle.Text = "CHI TIẾT TUYẾN XE & LIÊN KẾT ĐA BẢNG";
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
            // UcManageRoute
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(splitMain);
            Controls.Add(pnlActions);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlDashboard);
            Controls.Add(pnlProgress);
            Name = "UcManageRoute";
            Size = new Size(1250, 760);
            pnlDashboard.ResumeLayout(false);
            pnlDashboard.PerformLayout();
            pnlStats.ResumeLayout(false);
            cardRevenue.ResumeLayout(false);
            cardRevenue.PerformLayout();
            cardTotalDistance.ResumeLayout(false);
            cardTotalDistance.PerformLayout();
            cardActiveRoutes.ResumeLayout(false);
            cardActiveRoutes.PerformLayout();
            cardTotalRoutes.ResumeLayout(false);
            cardTotalRoutes.PerformLayout();
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            flpToolbarRight.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
            pnlProgress.ResumeLayout(false);
            pnlPagination.ResumeLayout(false);
            pnlPagination.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRoutes).EndInit();
            cmsRoutes.ResumeLayout(false);
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numBasePrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numEstimatedHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDistance).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlDashboard;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Panel cardTotalRoutes;
        private System.Windows.Forms.Label lblCard1Title;
        private System.Windows.Forms.Label lblCard1Val;
        private System.Windows.Forms.Panel barCard1;
        private System.Windows.Forms.Panel cardActiveRoutes;
        private System.Windows.Forms.Label lblCard2Title;
        private System.Windows.Forms.Label lblCard2Val;
        private System.Windows.Forms.Panel barCard2;
        private System.Windows.Forms.Panel cardTotalDistance;
        private System.Windows.Forms.Label lblCard3Title;
        private System.Windows.Forms.Label lblCard3Val;
        private System.Windows.Forms.Panel barCard3;
        private System.Windows.Forms.Panel cardRevenue;
        private System.Windows.Forms.Label lblCard4Title;
        private System.Windows.Forms.Label lblCard4Val;
        private System.Windows.Forms.Panel barCard4;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpToolbarRight;
        private System.Windows.Forms.FlowLayoutPanel pnlActions;
        private FontAwesome.Sharp.IconButton btnAdd;
        private FontAwesome.Sharp.IconButton btnEdit;
        private FontAwesome.Sharp.IconButton btnDelete;
        private FontAwesome.Sharp.IconButton btnSave;
        private FontAwesome.Sharp.IconButton btnCancel;
        private FontAwesome.Sharp.IconButton btnHistory;
        private FontAwesome.Sharp.IconButton btnExport;
        private FontAwesome.Sharp.IconButton btnImport;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Panel pnlProgress;
        private System.Windows.Forms.ProgressBar pbExcelProgress;
        private System.Windows.Forms.Label lblExcelProgress;
        private FontAwesome.Sharp.IconButton btnCancelExcel;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataGridView dgvRoutes;
        private System.Windows.Forms.FlowLayoutPanel pnlPagination;
        private System.Windows.Forms.Label lblPageInfo;
        private FontAwesome.Sharp.IconButton btnPrevPage;
        private FontAwesome.Sharp.IconButton btnNextPage;
        private System.Windows.Forms.ContextMenuStrip cmsRoutes;
        private System.Windows.Forms.ToolStripMenuItem mnuXuatExcel;
        private System.Windows.Forms.ToolStripMenuItem mnuXuatJson;
        private System.Windows.Forms.ToolStripMenuItem mnuXuatTatCa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDistance;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHours;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStations;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicles;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdatedBy;
        private System.Windows.Forms.Panel pnlDetail;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.Label lblRouteCode;
        private System.Windows.Forms.TextBox txtRouteCode;
        private System.Windows.Forms.Label lblRouteStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblRouteName;
        private System.Windows.Forms.TextBox txtRouteName;
        private System.Windows.Forms.Label lblDistance;
        private System.Windows.Forms.NumericUpDown numDistance;
        private System.Windows.Forms.Label lblEstimatedHours;
        private System.Windows.Forms.NumericUpDown numEstimatedHours;
        private System.Windows.Forms.Label lblBasePrice;
        private System.Windows.Forms.NumericUpDown numBasePrice;
        private System.Windows.Forms.Label lblStationsTitle;
        private System.Windows.Forms.ComboBox cboFkStation;
        private System.Windows.Forms.CheckedListBox clbStations;
        private System.Windows.Forms.Label lblVehiclesTitle;
        private System.Windows.Forms.ComboBox cboFkVehicle;
        private System.Windows.Forms.CheckedListBox clbVehicles;
        private System.Windows.Forms.ErrorProvider errorProviderMain;
    }
}
