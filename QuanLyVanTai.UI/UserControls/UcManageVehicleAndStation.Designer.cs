namespace QuanLyVanTai.UI.UserControls
{
    partial class UcManageVehicleAndStation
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
            tabMain = new TabControl();
            tabVehicles = new TabPage();
            splitVehicles = new SplitContainer();
            dgvVehicles = new DataGridView();
            colVehId = new DataGridViewTextBoxColumn();
            colVehPlate = new DataGridViewTextBoxColumn();
            colVehType = new DataGridViewTextBoxColumn();
            colVehSeats = new DataGridViewTextBoxColumn();
            colVehMfr = new DataGridViewTextBoxColumn();
            colVehRoute = new DataGridViewTextBoxColumn();
            colVehStatus = new DataGridViewTextBoxColumn();
            pnlVehDetail = new Panel();
            cboVehRoute = new ComboBox();
            lblVehRoute = new Label();
            txtVehManufacturer = new TextBox();
            lblVehManufacturer = new Label();
            cboVehEditStatus = new ComboBox();
            lblVehStatus = new Label();
            numVehSeats = new NumericUpDown();
            lblVehSeats = new Label();
            cboVehEditType = new ComboBox();
            lblVehType = new Label();
            txtVehLicense = new TextBox();
            lblVehLicense = new Label();
            lblVehTitle = new Label();
            pnlVehActions = new FlowLayoutPanel();
            btnVehSave = new FontAwesome.Sharp.IconButton();
            btnVehAdd = new FontAwesome.Sharp.IconButton();
            btnVehEdit = new FontAwesome.Sharp.IconButton();
            btnVehDelete = new FontAwesome.Sharp.IconButton();
            btnVehCancel = new FontAwesome.Sharp.IconButton();
            pnlVehiclesFilter = new Panel();
            btnVehExport = new FontAwesome.Sharp.IconButton();
            btnVehReset = new FontAwesome.Sharp.IconButton();
            lblVehFilterManufacturer = new Label();
            lblVehFilterStatus = new Label();
            lblVehFilterType = new Label();
            cboVehManufacturer = new ComboBox();
            cboVehStatus = new ComboBox();
            cboVehType = new ComboBox();
            txtVehKeyword = new TextBox();
            tabStations = new TabPage();
            splitStations = new SplitContainer();
            dgvStations = new DataGridView();
            colStId = new DataGridViewTextBoxColumn();
            colStCode = new DataGridViewTextBoxColumn();
            colStName = new DataGridViewTextBoxColumn();
            colStAddress = new DataGridViewTextBoxColumn();
            colStCity = new DataGridViewTextBoxColumn();
            colStRoutes = new DataGridViewTextBoxColumn();
            colStStatus = new DataGridViewTextBoxColumn();
            pnlStDetail = new Panel();
            txtStLongitude = new TextBox();
            lblStLongitude = new Label();
            txtStLatitude = new TextBox();
            lblStLatitude = new Label();
            cboStEditStatus = new ComboBox();
            lblStStatus = new Label();
            cboStEditCity = new ComboBox();
            lblStCity = new Label();
            txtStAddress = new TextBox();
            lblStAddress = new Label();
            txtStName = new TextBox();
            lblStName = new Label();
            txtStCode = new TextBox();
            lblStCode = new Label();
            lblStTitle = new Label();
            pnlStActions = new FlowLayoutPanel();
            btnStSave = new FontAwesome.Sharp.IconButton();
            btnStAdd = new FontAwesome.Sharp.IconButton();
            btnStEdit = new FontAwesome.Sharp.IconButton();
            btnStDelete = new FontAwesome.Sharp.IconButton();
            btnStCancel = new FontAwesome.Sharp.IconButton();
            pnlStationsFilter = new Panel();
            btnStExport = new FontAwesome.Sharp.IconButton();
            btnStReset = new FontAwesome.Sharp.IconButton();
            lblStFilterStatus = new Label();
            lblStFilterCity = new Label();
            cboStStatus = new ComboBox();
            cboStCity = new ComboBox();
            txtStKeyword = new TextBox();
            pnlVehPagination = new FlowLayoutPanel();
            lblVehPageInfo = new Label();
            btnVehPrevPage = new FontAwesome.Sharp.IconButton();
            btnVehNextPage = new FontAwesome.Sharp.IconButton();
            pnlStPagination = new FlowLayoutPanel();
            lblStPageInfo = new Label();
            btnStPrevPage = new FontAwesome.Sharp.IconButton();
            btnStNextPage = new FontAwesome.Sharp.IconButton();
            errorProviderMain = new ErrorProvider(components);
            tabMain.SuspendLayout();
            tabVehicles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitVehicles).BeginInit();
            splitVehicles.Panel1.SuspendLayout();
            splitVehicles.Panel2.SuspendLayout();
            splitVehicles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVehicles).BeginInit();
            pnlVehDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numVehSeats).BeginInit();
            pnlVehActions.SuspendLayout();
            pnlVehiclesFilter.SuspendLayout();
            pnlVehPagination.SuspendLayout();
            tabStations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitStations).BeginInit();
            splitStations.Panel1.SuspendLayout();
            splitStations.Panel2.SuspendLayout();
            splitStations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStations).BeginInit();
            pnlStDetail.SuspendLayout();
            pnlStActions.SuspendLayout();
            pnlStationsFilter.SuspendLayout();
            pnlStPagination.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).BeginInit();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabVehicles);
            tabMain.Controls.Add(tabStations);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.Padding = new Point(20, 10);
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1250, 760);
            tabMain.TabIndex = 0;
            // 
            // tabVehicles
            // 
            tabVehicles.BackColor = Color.FromArgb(248, 250, 252);
            tabVehicles.Controls.Add(splitVehicles);
            tabVehicles.Controls.Add(pnlVehActions);
            tabVehicles.Controls.Add(pnlVehiclesFilter);
            tabVehicles.Location = new Point(4, 46);
            tabVehicles.Name = "tabVehicles";
            tabVehicles.Size = new Size(1242, 710);
            tabVehicles.TabIndex = 0;
            tabVehicles.Text = "🚌 Quản Lý Phương Tiện";
            // 
            // splitVehicles
            // 
            splitVehicles.BackColor = Color.FromArgb(226, 232, 240);
            splitVehicles.Dock = DockStyle.Fill;
            splitVehicles.Location = new Point(0, 92);
            splitVehicles.Name = "splitVehicles";
            // 
            // splitVehicles.Panel1
            // 
            splitVehicles.Panel1.Controls.Add(dgvVehicles);
            splitVehicles.Panel1.Controls.Add(pnlVehPagination);
            splitVehicles.Panel1MinSize = 400;
            // 
            // splitVehicles.Panel2
            // 
            splitVehicles.Panel2.Controls.Add(pnlVehDetail);
            splitVehicles.Panel2MinSize = 350;
            splitVehicles.Size = new Size(1242, 560);
            splitVehicles.SplitterDistance = 750;
            splitVehicles.TabIndex = 1;
            // 
            // dgvVehicles
            // 
            dgvVehicles.AllowUserToAddRows = false;
            dgvVehicles.AllowUserToDeleteRows = false;
            dgvVehicles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehicles.BackgroundColor = Color.White;
            dgvVehicles.BorderStyle = BorderStyle.None;
            dgvVehicles.ColumnHeadersHeight = 42;
            dgvVehicles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvVehicles.Columns.AddRange(new DataGridViewColumn[] { colVehId, colVehPlate, colVehType, colVehSeats, colVehMfr, colVehRoute, colVehStatus });
            dgvVehicles.Dock = DockStyle.Fill;
            dgvVehicles.EnableHeadersVisualStyles = false;
            dgvVehicles.Location = new Point(0, 0);
            dgvVehicles.MultiSelect = false;
            dgvVehicles.Name = "dgvVehicles";
            dgvVehicles.ReadOnly = true;
            dgvVehicles.RowHeadersVisible = false;
            dgvVehicles.RowHeadersWidth = 51;
            dgvVehicles.RowTemplate.Height = 42;
            dgvVehicles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehicles.Size = new Size(750, 560);
            dgvVehicles.TabIndex = 0;
            // 
            // colVehId
            // 
            colVehId.HeaderText = "ID";
            colVehId.MinimumWidth = 6;
            colVehId.Name = "colVehId";
            colVehId.ReadOnly = true;
            colVehId.Visible = false;
            // 
            // colVehPlate
            // 
            colVehPlate.FillWeight = 120F;
            colVehPlate.HeaderText = "Biển Số Xe";
            colVehPlate.MinimumWidth = 80;
            colVehPlate.Name = "colVehPlate";
            colVehPlate.ReadOnly = true;
            // 
            // colVehType
            // 
            colVehType.FillWeight = 170F;
            colVehType.HeaderText = "Loại Phương Tiện";
            colVehType.MinimumWidth = 110;
            colVehType.Name = "colVehType";
            colVehType.ReadOnly = true;
            // 
            // colVehSeats
            // 
            colVehSeats.FillWeight = 85F;
            colVehSeats.HeaderText = "Số Ghế";
            colVehSeats.MinimumWidth = 60;
            colVehSeats.Name = "colVehSeats";
            colVehSeats.ReadOnly = true;
            // 
            // colVehMfr
            // 
            colVehMfr.FillWeight = 150F;
            colVehMfr.HeaderText = "Hãng Sản Xuất";
            colVehMfr.MinimumWidth = 100;
            colVehMfr.Name = "colVehMfr";
            colVehMfr.ReadOnly = true;
            // 
            // colVehRoute
            // 
            colVehRoute.FillWeight = 180F;
            colVehRoute.HeaderText = "Tuyến Phụ Trách";
            colVehRoute.MinimumWidth = 120;
            colVehRoute.Name = "colVehRoute";
            colVehRoute.ReadOnly = true;
            // 
            // colVehStatus
            // 
            colVehStatus.FillWeight = 120F;
            colVehStatus.HeaderText = "Trạng Thái";
            colVehStatus.MinimumWidth = 90;
            colVehStatus.Name = "colVehStatus";
            colVehStatus.ReadOnly = true;
            // 
            // pnlVehDetail
            // 
            pnlVehDetail.AutoScroll = true;
            pnlVehDetail.BackColor = Color.White;
            pnlVehDetail.Controls.Add(cboVehRoute);
            pnlVehDetail.Controls.Add(lblVehRoute);
            pnlVehDetail.Controls.Add(txtVehManufacturer);
            pnlVehDetail.Controls.Add(lblVehManufacturer);
            pnlVehDetail.Controls.Add(cboVehEditStatus);
            pnlVehDetail.Controls.Add(lblVehStatus);
            pnlVehDetail.Controls.Add(numVehSeats);
            pnlVehDetail.Controls.Add(lblVehSeats);
            pnlVehDetail.Controls.Add(cboVehEditType);
            pnlVehDetail.Controls.Add(lblVehType);
            pnlVehDetail.Controls.Add(txtVehLicense);
            pnlVehDetail.Controls.Add(lblVehLicense);
            pnlVehDetail.Controls.Add(lblVehTitle);
            pnlVehDetail.Dock = DockStyle.Fill;
            pnlVehDetail.Location = new Point(0, 0);
            pnlVehDetail.Name = "pnlVehDetail";
            pnlVehDetail.Padding = new Padding(18);
            pnlVehDetail.Size = new Size(488, 560);
            pnlVehDetail.TabIndex = 0;
            // 
            // cboVehRoute
            // 
            cboVehRoute.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVehRoute.Font = new Font("Segoe UI", 9.5F);
            cboVehRoute.FormattingEnabled = true;
            cboVehRoute.Location = new Point(18, 332);
            cboVehRoute.Name = "cboVehRoute";
            cboVehRoute.Size = new Size(330, 29);
            cboVehRoute.TabIndex = 12;
            // 
            // lblVehRoute
            // 
            lblVehRoute.AutoSize = true;
            lblVehRoute.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVehRoute.ForeColor = Color.FromArgb(71, 85, 105);
            lblVehRoute.Location = new Point(18, 310);
            lblVehRoute.Name = "lblVehRoute";
            lblVehRoute.Size = new Size(156, 20);
            lblVehRoute.TabIndex = 11;
            lblVehRoute.Text = "Phân Công Tuyến Xe:";
            // 
            // txtVehManufacturer
            // 
            txtVehManufacturer.Font = new Font("Segoe UI", 9.5F);
            txtVehManufacturer.Location = new Point(18, 272);
            txtVehManufacturer.Name = "txtVehManufacturer";
            txtVehManufacturer.Size = new Size(330, 29);
            txtVehManufacturer.TabIndex = 10;
            // 
            // lblVehManufacturer
            // 
            lblVehManufacturer.AutoSize = true;
            lblVehManufacturer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVehManufacturer.ForeColor = Color.FromArgb(71, 85, 105);
            lblVehManufacturer.Location = new Point(18, 250);
            lblVehManufacturer.Name = "lblVehManufacturer";
            lblVehManufacturer.Size = new Size(116, 20);
            lblVehManufacturer.TabIndex = 9;
            lblVehManufacturer.Text = "Hãng Sản Xuất:";
            // 
            // cboVehEditStatus
            // 
            cboVehEditStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVehEditStatus.Font = new Font("Segoe UI", 9.5F);
            cboVehEditStatus.FormattingEnabled = true;
            cboVehEditStatus.Items.AddRange(new object[] { "Ready", "InTransit", "Maintenance" });
            cboVehEditStatus.Location = new Point(192, 212);
            cboVehEditStatus.Name = "cboVehEditStatus";
            cboVehEditStatus.Size = new Size(156, 29);
            cboVehEditStatus.TabIndex = 8;
            // 
            // lblVehStatus
            // 
            lblVehStatus.AutoSize = true;
            lblVehStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVehStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblVehStatus.Location = new Point(192, 190);
            lblVehStatus.Name = "lblVehStatus";
            lblVehStatus.Size = new Size(87, 20);
            lblVehStatus.TabIndex = 7;
            lblVehStatus.Text = "Trạng Thái:";
            // 
            // numVehSeats
            // 
            numVehSeats.Font = new Font("Segoe UI", 9.5F);
            numVehSeats.Location = new Point(18, 212);
            numVehSeats.Name = "numVehSeats";
            numVehSeats.Size = new Size(145, 29);
            numVehSeats.TabIndex = 6;
            numVehSeats.Value = new decimal(new int[] { 28, 0, 0, 0 });
            // 
            // lblVehSeats
            // 
            lblVehSeats.AutoSize = true;
            lblVehSeats.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVehSeats.ForeColor = Color.FromArgb(71, 85, 105);
            lblVehSeats.Location = new Point(18, 190);
            lblVehSeats.Name = "lblVehSeats";
            lblVehSeats.Size = new Size(140, 20);
            lblVehSeats.TabIndex = 5;
            lblVehSeats.Text = "Số Ghế / Giường *:";
            // 
            // cboVehEditType
            // 
            cboVehEditType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVehEditType.Font = new Font("Segoe UI", 9.5F);
            cboVehEditType.FormattingEnabled = true;
            cboVehEditType.Items.AddRange(new object[] { "Giường nằm 22 chỗ + WC", "Giường nằm 24 chỗ", "Giường nằm 32 chỗ + WC", "Giường nằm 34 chỗ" });
            cboVehEditType.Location = new Point(18, 152);
            cboVehEditType.Name = "cboVehEditType";
            cboVehEditType.Size = new Size(330, 29);
            cboVehEditType.TabIndex = 4;
            // 
            // lblVehType
            // 
            lblVehType.AutoSize = true;
            lblVehType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVehType.ForeColor = Color.FromArgb(71, 85, 105);
            lblVehType.Location = new Point(18, 130);
            lblVehType.Name = "lblVehType";
            lblVehType.Size = new Size(64, 20);
            lblVehType.TabIndex = 3;
            lblVehType.Text = "Loại Xe:";
            // 
            // txtVehLicense
            // 
            txtVehLicense.Font = new Font("Segoe UI", 9.5F);
            txtVehLicense.Location = new Point(18, 92);
            txtVehLicense.Name = "txtVehLicense";
            txtVehLicense.Size = new Size(330, 29);
            txtVehLicense.TabIndex = 2;
            // 
            // lblVehLicense
            // 
            lblVehLicense.AutoSize = true;
            lblVehLicense.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVehLicense.ForeColor = Color.FromArgb(71, 85, 105);
            lblVehLicense.Location = new Point(18, 70);
            lblVehLicense.Name = "lblVehLicense";
            lblVehLicense.Size = new Size(130, 20);
            lblVehLicense.TabIndex = 1;
            lblVehLicense.Text = "Biển Kiểm Soát *:";
            // 
            // lblVehTitle
            // 
            lblVehTitle.AutoSize = true;
            lblVehTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblVehTitle.ForeColor = Color.FromArgb(234, 88, 12);
            lblVehTitle.Location = new Point(18, 15);
            lblVehTitle.Name = "lblVehTitle";
            lblVehTitle.Size = new Size(226, 25);
            lblVehTitle.TabIndex = 0;
            lblVehTitle.Text = "CHI TIẾT PHƯƠNG TIỆN";
            // 
            // pnlVehActions
            // 
            pnlVehActions.BackColor = Color.White;
            pnlVehActions.Controls.Add(btnVehSave);
            pnlVehActions.Controls.Add(btnVehAdd);
            pnlVehActions.Controls.Add(btnVehEdit);
            pnlVehActions.Controls.Add(btnVehDelete);
            pnlVehActions.Controls.Add(btnVehCancel);
            pnlVehActions.Dock = DockStyle.Bottom;
            pnlVehActions.FlowDirection = FlowDirection.RightToLeft;
            pnlVehActions.Location = new Point(0, 652);
            pnlVehActions.Name = "pnlVehActions";
            pnlVehActions.Padding = new Padding(12, 10, 12, 8);
            pnlVehActions.Size = new Size(1242, 58);
            pnlVehActions.TabIndex = 2;
            // 
            // btnVehSave
            // 
            btnVehSave.BackColor = Color.FromArgb(234, 88, 12);
            btnVehSave.Cursor = Cursors.Hand;
            btnVehSave.Enabled = false;
            btnVehSave.FlatAppearance.BorderSize = 0;
            btnVehSave.FlatStyle = FlatStyle.Flat;
            btnVehSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVehSave.ForeColor = Color.White;
            btnVehSave.IconChar = FontAwesome.Sharp.IconChar.Save;
            btnVehSave.IconColor = Color.White;
            btnVehSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnVehSave.IconSize = 18;
            btnVehSave.Location = new Point(1118, 10);
            btnVehSave.Margin = new Padding(4, 0, 4, 0);
            btnVehSave.Name = "btnVehSave";
            btnVehSave.Padding = new Padding(8, 0, 10, 0);
            btnVehSave.Size = new Size(96, 38);
            btnVehSave.TabIndex = 0;
            btnVehSave.Text = " Lưu";
            btnVehSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnVehSave.UseVisualStyleBackColor = false;
            // 
            // btnVehAdd
            // 
            btnVehAdd.BackColor = Color.FromArgb(16, 185, 129);
            btnVehAdd.Cursor = Cursors.Hand;
            btnVehAdd.FlatAppearance.BorderSize = 0;
            btnVehAdd.FlatStyle = FlatStyle.Flat;
            btnVehAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVehAdd.ForeColor = Color.White;
            btnVehAdd.IconChar = FontAwesome.Sharp.IconChar.Add;
            btnVehAdd.IconColor = Color.White;
            btnVehAdd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnVehAdd.IconSize = 18;
            btnVehAdd.Location = new Point(1010, 10);
            btnVehAdd.Margin = new Padding(4, 0, 4, 0);
            btnVehAdd.Name = "btnVehAdd";
            btnVehAdd.Padding = new Padding(8, 0, 10, 0);
            btnVehAdd.Size = new Size(100, 38);
            btnVehAdd.TabIndex = 1;
            btnVehAdd.Text = " Thêm";
            btnVehAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnVehAdd.UseVisualStyleBackColor = false;
            // 
            // btnVehEdit
            // 
            btnVehEdit.BackColor = Color.FromArgb(245, 158, 11);
            btnVehEdit.Cursor = Cursors.Hand;
            btnVehEdit.FlatAppearance.BorderSize = 0;
            btnVehEdit.FlatStyle = FlatStyle.Flat;
            btnVehEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVehEdit.ForeColor = Color.White;
            btnVehEdit.IconChar = FontAwesome.Sharp.IconChar.Pen;
            btnVehEdit.IconColor = Color.White;
            btnVehEdit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnVehEdit.IconSize = 18;
            btnVehEdit.Location = new Point(906, 10);
            btnVehEdit.Margin = new Padding(4, 0, 4, 0);
            btnVehEdit.Name = "btnVehEdit";
            btnVehEdit.Padding = new Padding(8, 0, 10, 0);
            btnVehEdit.Size = new Size(96, 38);
            btnVehEdit.TabIndex = 2;
            btnVehEdit.Text = " Sửa";
            btnVehEdit.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnVehEdit.UseVisualStyleBackColor = false;
            // 
            // btnVehDelete
            // 
            btnVehDelete.BackColor = Color.FromArgb(239, 68, 68);
            btnVehDelete.Cursor = Cursors.Hand;
            btnVehDelete.FlatAppearance.BorderSize = 0;
            btnVehDelete.FlatStyle = FlatStyle.Flat;
            btnVehDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVehDelete.ForeColor = Color.White;
            btnVehDelete.IconChar = FontAwesome.Sharp.IconChar.Trash;
            btnVehDelete.IconColor = Color.White;
            btnVehDelete.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnVehDelete.IconSize = 18;
            btnVehDelete.Location = new Point(802, 10);
            btnVehDelete.Margin = new Padding(4, 0, 4, 0);
            btnVehDelete.Name = "btnVehDelete";
            btnVehDelete.Padding = new Padding(8, 0, 10, 0);
            btnVehDelete.Size = new Size(96, 38);
            btnVehDelete.TabIndex = 3;
            btnVehDelete.Text = " Xóa";
            btnVehDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnVehDelete.UseVisualStyleBackColor = false;
            // 
            // btnVehCancel
            // 
            btnVehCancel.BackColor = Color.White;
            btnVehCancel.CausesValidation = false;
            btnVehCancel.Cursor = Cursors.Hand;
            btnVehCancel.Enabled = false;
            btnVehCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnVehCancel.FlatStyle = FlatStyle.Flat;
            btnVehCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVehCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnVehCancel.IconChar = FontAwesome.Sharp.IconChar.Close;
            btnVehCancel.IconColor = Color.FromArgb(71, 85, 105);
            btnVehCancel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnVehCancel.IconSize = 18;
            btnVehCancel.Location = new Point(698, 10);
            btnVehCancel.Margin = new Padding(4, 0, 4, 0);
            btnVehCancel.Name = "btnVehCancel";
            btnVehCancel.Padding = new Padding(8, 0, 10, 0);
            btnVehCancel.Size = new Size(96, 38);
            btnVehCancel.TabIndex = 4;
            btnVehCancel.Text = " Hủy";
            btnVehCancel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnVehCancel.UseVisualStyleBackColor = false;
            // 
            // pnlVehiclesFilter
            // 
            pnlVehiclesFilter.BackColor = Color.White;
            pnlVehiclesFilter.Controls.Add(btnVehExport);
            pnlVehiclesFilter.Controls.Add(btnVehReset);
            pnlVehiclesFilter.Controls.Add(lblVehFilterManufacturer);
            pnlVehiclesFilter.Controls.Add(lblVehFilterStatus);
            pnlVehiclesFilter.Controls.Add(lblVehFilterType);
            pnlVehiclesFilter.Controls.Add(cboVehManufacturer);
            pnlVehiclesFilter.Controls.Add(cboVehStatus);
            pnlVehiclesFilter.Controls.Add(cboVehType);
            pnlVehiclesFilter.Controls.Add(txtVehKeyword);
            pnlVehiclesFilter.Dock = DockStyle.Top;
            pnlVehiclesFilter.Location = new Point(0, 0);
            pnlVehiclesFilter.Name = "pnlVehiclesFilter";
            pnlVehiclesFilter.Padding = new Padding(15, 10, 15, 10);
            pnlVehiclesFilter.Size = new Size(1242, 92);
            pnlVehiclesFilter.TabIndex = 0;
            // 
            // btnVehExport
            // 
            btnVehExport.BackColor = Color.White;
            btnVehExport.Cursor = Cursors.Hand;
            btnVehExport.FlatAppearance.BorderColor = Color.FromArgb(253, 186, 116);
            btnVehExport.FlatStyle = FlatStyle.Flat;
            btnVehExport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVehExport.ForeColor = Color.FromArgb(234, 88, 12);
            btnVehExport.IconChar = FontAwesome.Sharp.IconChar.FileExcel;
            btnVehExport.IconColor = Color.FromArgb(234, 88, 12);
            btnVehExport.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnVehExport.IconSize = 18;
            btnVehExport.Location = new Point(130, 45);
            btnVehExport.Name = "btnVehExport";
            btnVehExport.Padding = new Padding(8, 0, 10, 0);
            btnVehExport.Size = new Size(140, 38);
            btnVehExport.TabIndex = 7;
            btnVehExport.Text = " Xuất file";
            btnVehExport.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnVehExport.UseVisualStyleBackColor = false;
            // 
            // btnVehReset
            // 
            btnVehReset.BackColor = Color.White;
            btnVehReset.Cursor = Cursors.Hand;
            btnVehReset.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnVehReset.FlatStyle = FlatStyle.Flat;
            btnVehReset.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVehReset.ForeColor = Color.FromArgb(71, 85, 105);
            btnVehReset.IconChar = FontAwesome.Sharp.IconChar.RotateBack;
            btnVehReset.IconColor = Color.FromArgb(71, 85, 105);
            btnVehReset.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnVehReset.IconSize = 18;
            btnVehReset.Location = new Point(15, 45);
            btnVehReset.Name = "btnVehReset";
            btnVehReset.Padding = new Padding(8, 0, 10, 0);
            btnVehReset.Size = new Size(105, 38);
            btnVehReset.TabIndex = 6;
            btnVehReset.Text = " Đặt lại";
            btnVehReset.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnVehReset.UseVisualStyleBackColor = false;
            // 
            // lblVehFilterManufacturer
            // 
            lblVehFilterManufacturer.AutoSize = true;
            lblVehFilterManufacturer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVehFilterManufacturer.ForeColor = Color.FromArgb(71, 85, 105);
            lblVehFilterManufacturer.Location = new Point(672, 16);
            lblVehFilterManufacturer.Name = "lblVehFilterManufacturer";
            lblVehFilterManufacturer.Size = new Size(70, 20);
            lblVehFilterManufacturer.TabIndex = 10;
            lblVehFilterManufacturer.Text = "Hãng xe:";
            // 
            // lblVehFilterStatus
            // 
            lblVehFilterStatus.AutoSize = true;
            lblVehFilterStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVehFilterStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblVehFilterStatus.Location = new Point(436, 16);
            lblVehFilterStatus.Name = "lblVehFilterStatus";
            lblVehFilterStatus.Size = new Size(84, 20);
            lblVehFilterStatus.TabIndex = 9;
            lblVehFilterStatus.Text = "Trạng thái:";
            // 
            // lblVehFilterType
            // 
            lblVehFilterType.AutoSize = true;
            lblVehFilterType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVehFilterType.ForeColor = Color.FromArgb(71, 85, 105);
            lblVehFilterType.Location = new Point(205, 16);
            lblVehFilterType.Name = "lblVehFilterType";
            lblVehFilterType.Size = new Size(62, 20);
            lblVehFilterType.TabIndex = 8;
            lblVehFilterType.Text = "Loại xe:";
            // 
            // cboVehManufacturer
            // 
            cboVehManufacturer.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVehManufacturer.Font = new Font("Segoe UI", 9.5F);
            cboVehManufacturer.FormattingEnabled = true;
            cboVehManufacturer.Items.AddRange(new object[] { "Tất cả", "Hyundai Universe", "Ford Transit DCar", "Thaco Mobihome", "Tracomeco", "Samco" });
            cboVehManufacturer.Location = new Point(760, 12);
            cboVehManufacturer.Name = "cboVehManufacturer";
            cboVehManufacturer.Size = new Size(140, 29);
            cboVehManufacturer.TabIndex = 3;
            // 
            // cboVehStatus
            // 
            cboVehStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVehStatus.Font = new Font("Segoe UI", 9.5F);
            cboVehStatus.FormattingEnabled = true;
            cboVehStatus.Items.AddRange(new object[] { "Tất cả", "Ready", "InTransit", "Maintenance" });
            cboVehStatus.Location = new Point(526, 12);
            cboVehStatus.Name = "cboVehStatus";
            cboVehStatus.Size = new Size(130, 29);
            cboVehStatus.TabIndex = 2;
            // 
            // cboVehType
            // 
            cboVehType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVehType.Font = new Font("Segoe UI", 9.5F);
            cboVehType.FormattingEnabled = true;
            cboVehType.Items.AddRange(new object[] { "Tất cả", "Giường nằm 22 chỗ + WC", "Giường nằm 24 chỗ", "Giường nằm 32 chỗ + WC", "Giường nằm 34 chỗ" });
            cboVehType.Location = new Point(280, 12);
            cboVehType.Name = "cboVehType";
            cboVehType.Size = new Size(140, 29);
            cboVehType.TabIndex = 1;
            // 
            // txtVehKeyword
            // 
            txtVehKeyword.Font = new Font("Segoe UI", 9.5F);
            txtVehKeyword.Location = new Point(15, 12);
            txtVehKeyword.Name = "txtVehKeyword";
            txtVehKeyword.PlaceholderText = "🔍 Tìm biển số, loại xe...";
            txtVehKeyword.Size = new Size(180, 29);
            txtVehKeyword.TabIndex = 0;
            // 
            // tabStations
            // 
            tabStations.BackColor = Color.FromArgb(248, 250, 252);
            tabStations.Controls.Add(splitStations);
            tabStations.Controls.Add(pnlStActions);
            tabStations.Controls.Add(pnlStationsFilter);
            tabStations.Location = new Point(4, 46);
            tabStations.Name = "tabStations";
            tabStations.Size = new Size(1242, 710);
            tabStations.TabIndex = 1;
            tabStations.Text = "📍 Quản Lý Trạm Dừng";
            // 
            // splitStations
            // 
            splitStations.BackColor = Color.FromArgb(226, 232, 240);
            splitStations.Dock = DockStyle.Fill;
            splitStations.Location = new Point(0, 92);
            splitStations.Name = "splitStations";
            // 
            // splitStations.Panel1
            // 
            splitStations.Panel1.Controls.Add(dgvStations);
            splitStations.Panel1.Controls.Add(pnlStPagination);
            splitStations.Panel1MinSize = 400;
            // 
            // splitStations.Panel2
            // 
            splitStations.Panel2.Controls.Add(pnlStDetail);
            splitStations.Panel2MinSize = 350;
            splitStations.Size = new Size(1242, 560);
            splitStations.SplitterDistance = 750;
            splitStations.TabIndex = 1;
            // 
            // dgvStations
            // 
            dgvStations.AllowUserToAddRows = false;
            dgvStations.AllowUserToDeleteRows = false;
            dgvStations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStations.BackgroundColor = Color.White;
            dgvStations.BorderStyle = BorderStyle.None;
            dgvStations.ColumnHeadersHeight = 42;
            dgvStations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvStations.Columns.AddRange(new DataGridViewColumn[] { colStId, colStCode, colStName, colStAddress, colStCity, colStRoutes, colStStatus });
            dgvStations.Dock = DockStyle.Fill;
            dgvStations.EnableHeadersVisualStyles = false;
            dgvStations.Location = new Point(0, 0);
            dgvStations.MultiSelect = false;
            dgvStations.Name = "dgvStations";
            dgvStations.ReadOnly = true;
            dgvStations.RowHeadersVisible = false;
            dgvStations.RowHeadersWidth = 51;
            dgvStations.RowTemplate.Height = 42;
            dgvStations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStations.Size = new Size(750, 560);
            dgvStations.TabIndex = 0;
            // 
            // colStId
            // 
            colStId.HeaderText = "ID";
            colStId.MinimumWidth = 6;
            colStId.Name = "colStId";
            colStId.ReadOnly = true;
            colStId.Visible = false;
            // 
            // colStCode
            // 
            colStCode.FillWeight = 130F;
            colStCode.HeaderText = "Mã Trạm";
            colStCode.MinimumWidth = 90;
            colStCode.Name = "colStCode";
            colStCode.ReadOnly = true;
            // 
            // colStName
            // 
            colStName.FillWeight = 200F;
            colStName.HeaderText = "Tên Bến Xe / Trạm";
            colStName.MinimumWidth = 120;
            colStName.Name = "colStName";
            colStName.ReadOnly = true;
            // 
            // colStAddress
            // 
            colStAddress.FillWeight = 230F;
            colStAddress.HeaderText = "Địa Chỉ";
            colStAddress.MinimumWidth = 140;
            colStAddress.Name = "colStAddress";
            colStAddress.ReadOnly = true;
            // 
            // colStCity
            // 
            colStCity.FillWeight = 130F;
            colStCity.HeaderText = "Tỉnh / TP";
            colStCity.MinimumWidth = 90;
            colStCity.Name = "colStCity";
            colStCity.ReadOnly = true;
            // 
            // colStRoutes
            // 
            colStRoutes.FillWeight = 85F;
            colStRoutes.HeaderText = "Số Tuyến";
            colStRoutes.MinimumWidth = 70;
            colStRoutes.Name = "colStRoutes";
            colStRoutes.ReadOnly = true;
            // 
            // colStStatus
            // 
            colStStatus.FillWeight = 110F;
            colStStatus.HeaderText = "Trạng Thái";
            colStStatus.MinimumWidth = 80;
            colStStatus.Name = "colStStatus";
            colStStatus.ReadOnly = true;
            // 
            // pnlStDetail
            // 
            pnlStDetail.AutoScroll = true;
            pnlStDetail.BackColor = Color.White;
            pnlStDetail.Controls.Add(txtStLongitude);
            pnlStDetail.Controls.Add(lblStLongitude);
            pnlStDetail.Controls.Add(txtStLatitude);
            pnlStDetail.Controls.Add(lblStLatitude);
            pnlStDetail.Controls.Add(cboStEditStatus);
            pnlStDetail.Controls.Add(lblStStatus);
            pnlStDetail.Controls.Add(cboStEditCity);
            pnlStDetail.Controls.Add(lblStCity);
            pnlStDetail.Controls.Add(txtStAddress);
            pnlStDetail.Controls.Add(lblStAddress);
            pnlStDetail.Controls.Add(txtStName);
            pnlStDetail.Controls.Add(lblStName);
            pnlStDetail.Controls.Add(txtStCode);
            pnlStDetail.Controls.Add(lblStCode);
            pnlStDetail.Controls.Add(lblStTitle);
            pnlStDetail.Dock = DockStyle.Fill;
            pnlStDetail.Location = new Point(0, 0);
            pnlStDetail.Name = "pnlStDetail";
            pnlStDetail.Padding = new Padding(18);
            pnlStDetail.Size = new Size(488, 560);
            pnlStDetail.TabIndex = 0;
            // 
            // txtStLongitude
            // 
            txtStLongitude.Font = new Font("Segoe UI", 9.5F);
            txtStLongitude.Location = new Point(195, 312);
            txtStLongitude.Name = "txtStLongitude";
            txtStLongitude.PlaceholderText = "VD: 105.8542";
            txtStLongitude.Size = new Size(153, 29);
            txtStLongitude.TabIndex = 14;
            // 
            // lblStLongitude
            // 
            lblStLongitude.AutoSize = true;
            lblStLongitude.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStLongitude.ForeColor = Color.FromArgb(71, 85, 105);
            lblStLongitude.Location = new Point(195, 290);
            lblStLongitude.Name = "lblStLongitude";
            lblStLongitude.Size = new Size(153, 20);
            lblStLongitude.TabIndex = 13;
            lblStLongitude.Text = "Kinh Độ (-180..180):";
            // 
            // txtStLatitude
            // 
            txtStLatitude.Font = new Font("Segoe UI", 9.5F);
            txtStLatitude.Location = new Point(18, 312);
            txtStLatitude.Name = "txtStLatitude";
            txtStLatitude.PlaceholderText = "VD: 21.0285";
            txtStLatitude.Size = new Size(150, 29);
            txtStLatitude.TabIndex = 12;
            // 
            // lblStLatitude
            // 
            lblStLatitude.AutoSize = true;
            lblStLatitude.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStLatitude.ForeColor = Color.FromArgb(71, 85, 105);
            lblStLatitude.Location = new Point(18, 290);
            lblStLatitude.Name = "lblStLatitude";
            lblStLatitude.Size = new Size(118, 20);
            lblStLatitude.TabIndex = 11;
            lblStLatitude.Text = "Vĩ Độ (-90..90):";
            // 
            // cboStEditStatus
            // 
            cboStEditStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStEditStatus.Font = new Font("Segoe UI", 9.5F);
            cboStEditStatus.FormattingEnabled = true;
            cboStEditStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            cboStEditStatus.Location = new Point(195, 252);
            cboStEditStatus.Name = "cboStEditStatus";
            cboStEditStatus.Size = new Size(153, 29);
            cboStEditStatus.TabIndex = 10;
            // 
            // lblStStatus
            // 
            lblStStatus.AutoSize = true;
            lblStStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblStStatus.Location = new Point(195, 230);
            lblStStatus.Name = "lblStStatus";
            lblStStatus.Size = new Size(87, 20);
            lblStStatus.TabIndex = 9;
            lblStStatus.Text = "Trạng Thái:";
            // 
            // cboStEditCity
            // 
            cboStEditCity.Font = new Font("Segoe UI", 9.5F);
            cboStEditCity.FormattingEnabled = true;
            cboStEditCity.Items.AddRange(new object[] { "Hà Nội", "Hải Phòng", "Đà Nẵng", "TP. Hồ Chí Minh", "Nghệ An", "Huế", "Quảng Ninh", "Cần Thơ" });
            cboStEditCity.Location = new Point(18, 252);
            cboStEditCity.Name = "cboStEditCity";
            cboStEditCity.Size = new Size(150, 29);
            cboStEditCity.TabIndex = 8;
            // 
            // lblStCity
            // 
            lblStCity.AutoSize = true;
            lblStCity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStCity.ForeColor = Color.FromArgb(71, 85, 105);
            lblStCity.Location = new Point(18, 230);
            lblStCity.Name = "lblStCity";
            lblStCity.Size = new Size(134, 20);
            lblStCity.TabIndex = 7;
            lblStCity.Text = "Tỉnh / Thành Phố:";
            // 
            // txtStAddress
            // 
            txtStAddress.Font = new Font("Segoe UI", 9.5F);
            txtStAddress.Location = new Point(18, 192);
            txtStAddress.Name = "txtStAddress";
            txtStAddress.Size = new Size(330, 29);
            txtStAddress.TabIndex = 6;
            // 
            // lblStAddress
            // 
            lblStAddress.AutoSize = true;
            lblStAddress.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStAddress.ForeColor = Color.FromArgb(71, 85, 105);
            lblStAddress.Location = new Point(18, 170);
            lblStAddress.Name = "lblStAddress";
            lblStAddress.Size = new Size(119, 20);
            lblStAddress.TabIndex = 5;
            lblStAddress.Text = "Địa Chỉ Chi Tiết:";
            // 
            // txtStName
            // 
            txtStName.Font = new Font("Segoe UI", 9.5F);
            txtStName.Location = new Point(18, 132);
            txtStName.Name = "txtStName";
            txtStName.Size = new Size(330, 29);
            txtStName.TabIndex = 4;
            // 
            // lblStName
            // 
            lblStName.AutoSize = true;
            lblStName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStName.ForeColor = Color.FromArgb(71, 85, 105);
            lblStName.Location = new Point(18, 110);
            lblStName.Name = "lblStName";
            lblStName.Size = new Size(153, 20);
            lblStName.TabIndex = 3;
            lblStName.Text = "Tên Bến Xe / Trạm *:";
            // 
            // txtStCode
            // 
            txtStCode.Font = new Font("Segoe UI", 9.5F);
            txtStCode.Location = new Point(18, 72);
            txtStCode.Name = "txtStCode";
            txtStCode.Size = new Size(330, 29);
            txtStCode.TabIndex = 2;
            // 
            // lblStCode
            // 
            lblStCode.AutoSize = true;
            lblStCode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStCode.ForeColor = Color.FromArgb(71, 85, 105);
            lblStCode.Location = new Point(18, 50);
            lblStCode.Name = "lblStCode";
            lblStCode.Size = new Size(129, 20);
            lblStCode.TabIndex = 1;
            lblStCode.Text = "Mã Trạm Dừng *:";
            // 
            // lblStTitle
            // 
            lblStTitle.AutoSize = true;
            lblStTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblStTitle.ForeColor = Color.FromArgb(234, 88, 12);
            lblStTitle.Location = new Point(18, 15);
            lblStTitle.Name = "lblStTitle";
            lblStTitle.Size = new Size(210, 25);
            lblStTitle.TabIndex = 0;
            lblStTitle.Text = "CHI TIẾT TRẠM DỪNG";
            // 
            // pnlStActions
            // 
            pnlStActions.BackColor = Color.White;
            pnlStActions.Controls.Add(btnStSave);
            pnlStActions.Controls.Add(btnStAdd);
            pnlStActions.Controls.Add(btnStEdit);
            pnlStActions.Controls.Add(btnStDelete);
            pnlStActions.Controls.Add(btnStCancel);
            pnlStActions.Dock = DockStyle.Bottom;
            pnlStActions.FlowDirection = FlowDirection.RightToLeft;
            pnlStActions.Location = new Point(0, 652);
            pnlStActions.Name = "pnlStActions";
            pnlStActions.Padding = new Padding(12, 10, 12, 8);
            pnlStActions.Size = new Size(1242, 58);
            pnlStActions.TabIndex = 2;
            // 
            // btnStSave
            // 
            btnStSave.BackColor = Color.FromArgb(234, 88, 12);
            btnStSave.Cursor = Cursors.Hand;
            btnStSave.Enabled = false;
            btnStSave.FlatAppearance.BorderSize = 0;
            btnStSave.FlatStyle = FlatStyle.Flat;
            btnStSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStSave.ForeColor = Color.White;
            btnStSave.IconChar = FontAwesome.Sharp.IconChar.Save;
            btnStSave.IconColor = Color.White;
            btnStSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnStSave.IconSize = 18;
            btnStSave.Location = new Point(1118, 10);
            btnStSave.Margin = new Padding(4, 0, 4, 0);
            btnStSave.Name = "btnStSave";
            btnStSave.Padding = new Padding(8, 0, 10, 0);
            btnStSave.Size = new Size(96, 38);
            btnStSave.TabIndex = 0;
            btnStSave.Text = " Lưu";
            btnStSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnStSave.UseVisualStyleBackColor = false;
            // 
            // btnStAdd
            // 
            btnStAdd.BackColor = Color.FromArgb(16, 185, 129);
            btnStAdd.Cursor = Cursors.Hand;
            btnStAdd.FlatAppearance.BorderSize = 0;
            btnStAdd.FlatStyle = FlatStyle.Flat;
            btnStAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStAdd.ForeColor = Color.White;
            btnStAdd.IconChar = FontAwesome.Sharp.IconChar.Add;
            btnStAdd.IconColor = Color.White;
            btnStAdd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnStAdd.IconSize = 18;
            btnStAdd.Location = new Point(1010, 10);
            btnStAdd.Margin = new Padding(4, 0, 4, 0);
            btnStAdd.Name = "btnStAdd";
            btnStAdd.Padding = new Padding(8, 0, 10, 0);
            btnStAdd.Size = new Size(100, 38);
            btnStAdd.TabIndex = 1;
            btnStAdd.Text = " Thêm";
            btnStAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnStAdd.UseVisualStyleBackColor = false;
            // 
            // btnStEdit
            // 
            btnStEdit.BackColor = Color.FromArgb(245, 158, 11);
            btnStEdit.Cursor = Cursors.Hand;
            btnStEdit.FlatAppearance.BorderSize = 0;
            btnStEdit.FlatStyle = FlatStyle.Flat;
            btnStEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStEdit.ForeColor = Color.White;
            btnStEdit.IconChar = FontAwesome.Sharp.IconChar.Pen;
            btnStEdit.IconColor = Color.White;
            btnStEdit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnStEdit.IconSize = 18;
            btnStEdit.Location = new Point(906, 10);
            btnStEdit.Margin = new Padding(4, 0, 4, 0);
            btnStEdit.Name = "btnStEdit";
            btnStEdit.Padding = new Padding(8, 0, 10, 0);
            btnStEdit.Size = new Size(96, 38);
            btnStEdit.TabIndex = 2;
            btnStEdit.Text = " Sửa";
            btnStEdit.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnStEdit.UseVisualStyleBackColor = false;
            // 
            // btnStDelete
            // 
            btnStDelete.BackColor = Color.FromArgb(239, 68, 68);
            btnStDelete.Cursor = Cursors.Hand;
            btnStDelete.FlatAppearance.BorderSize = 0;
            btnStDelete.FlatStyle = FlatStyle.Flat;
            btnStDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStDelete.ForeColor = Color.White;
            btnStDelete.IconChar = FontAwesome.Sharp.IconChar.Trash;
            btnStDelete.IconColor = Color.White;
            btnStDelete.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnStDelete.IconSize = 18;
            btnStDelete.Location = new Point(802, 10);
            btnStDelete.Margin = new Padding(4, 0, 4, 0);
            btnStDelete.Name = "btnStDelete";
            btnStDelete.Padding = new Padding(8, 0, 10, 0);
            btnStDelete.Size = new Size(96, 38);
            btnStDelete.TabIndex = 3;
            btnStDelete.Text = " Xóa";
            btnStDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnStDelete.UseVisualStyleBackColor = false;
            // 
            // btnStCancel
            // 
            btnStCancel.BackColor = Color.White;
            btnStCancel.CausesValidation = false;
            btnStCancel.Cursor = Cursors.Hand;
            btnStCancel.Enabled = false;
            btnStCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnStCancel.FlatStyle = FlatStyle.Flat;
            btnStCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnStCancel.IconChar = FontAwesome.Sharp.IconChar.Close;
            btnStCancel.IconColor = Color.FromArgb(71, 85, 105);
            btnStCancel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnStCancel.IconSize = 18;
            btnStCancel.Location = new Point(698, 10);
            btnStCancel.Margin = new Padding(4, 0, 4, 0);
            btnStCancel.Name = "btnStCancel";
            btnStCancel.Padding = new Padding(8, 0, 10, 0);
            btnStCancel.Size = new Size(96, 38);
            btnStCancel.TabIndex = 4;
            btnStCancel.Text = " Hủy";
            btnStCancel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnStCancel.UseVisualStyleBackColor = false;
            // 
            // pnlStationsFilter
            // 
            pnlStationsFilter.BackColor = Color.White;
            pnlStationsFilter.Controls.Add(btnStExport);
            pnlStationsFilter.Controls.Add(btnStReset);
            pnlStationsFilter.Controls.Add(lblStFilterStatus);
            pnlStationsFilter.Controls.Add(lblStFilterCity);
            pnlStationsFilter.Controls.Add(cboStStatus);
            pnlStationsFilter.Controls.Add(cboStCity);
            pnlStationsFilter.Controls.Add(txtStKeyword);
            pnlStationsFilter.Dock = DockStyle.Top;
            pnlStationsFilter.Location = new Point(0, 0);
            pnlStationsFilter.Name = "pnlStationsFilter";
            pnlStationsFilter.Padding = new Padding(15, 10, 15, 10);
            pnlStationsFilter.Size = new Size(1242, 92);
            pnlStationsFilter.TabIndex = 0;
            // 
            // btnStExport
            // 
            btnStExport.BackColor = Color.White;
            btnStExport.Cursor = Cursors.Hand;
            btnStExport.FlatAppearance.BorderColor = Color.FromArgb(253, 186, 116);
            btnStExport.FlatStyle = FlatStyle.Flat;
            btnStExport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStExport.ForeColor = Color.FromArgb(234, 88, 12);
            btnStExport.IconChar = FontAwesome.Sharp.IconChar.FileExcel;
            btnStExport.IconColor = Color.FromArgb(234, 88, 12);
            btnStExport.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnStExport.IconSize = 18;
            btnStExport.Location = new Point(130, 45);
            btnStExport.Name = "btnStExport";
            btnStExport.Padding = new Padding(8, 0, 10, 0);
            btnStExport.Size = new Size(115, 38);
            btnStExport.TabIndex = 6;
            btnStExport.Text = " Xuất file";
            btnStExport.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnStExport.UseVisualStyleBackColor = false;
            // 
            // btnStReset
            // 
            btnStReset.BackColor = Color.White;
            btnStReset.Cursor = Cursors.Hand;
            btnStReset.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnStReset.FlatStyle = FlatStyle.Flat;
            btnStReset.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStReset.ForeColor = Color.FromArgb(71, 85, 105);
            btnStReset.IconChar = FontAwesome.Sharp.IconChar.RotateBack;
            btnStReset.IconColor = Color.FromArgb(71, 85, 105);
            btnStReset.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnStReset.IconSize = 18;
            btnStReset.Location = new Point(15, 45);
            btnStReset.Name = "btnStReset";
            btnStReset.Padding = new Padding(8, 0, 10, 0);
            btnStReset.Size = new Size(105, 38);
            btnStReset.TabIndex = 5;
            btnStReset.Text = " Đặt lại";
            btnStReset.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnStReset.UseVisualStyleBackColor = false;
            // 
            // lblStFilterStatus
            // 
            lblStFilterStatus.AutoSize = true;
            lblStFilterStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStFilterStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblStFilterStatus.Location = new Point(506, 16);
            lblStFilterStatus.Name = "lblStFilterStatus";
            lblStFilterStatus.Size = new Size(84, 20);
            lblStFilterStatus.TabIndex = 8;
            lblStFilterStatus.Text = "Trạng thái:";
            // 
            // lblStFilterCity
            // 
            lblStFilterCity.AutoSize = true;
            lblStFilterCity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStFilterCity.ForeColor = Color.FromArgb(71, 85, 105);
            lblStFilterCity.Location = new Point(247, 16);
            lblStFilterCity.Name = "lblStFilterCity";
            lblStFilterCity.Size = new Size(77, 20);
            lblStFilterCity.TabIndex = 7;
            lblStFilterCity.Text = "Tỉnh / TP:";
            // 
            // cboStStatus
            // 
            cboStStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStStatus.Font = new Font("Segoe UI", 9.5F);
            cboStStatus.FormattingEnabled = true;
            cboStStatus.Items.AddRange(new object[] { "Tất cả", "Active", "Inactive" });
            cboStStatus.Location = new Point(596, 12);
            cboStStatus.Name = "cboStStatus";
            cboStStatus.Size = new Size(130, 29);
            cboStStatus.TabIndex = 2;
            // 
            // cboStCity
            // 
            cboStCity.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStCity.Font = new Font("Segoe UI", 9.5F);
            cboStCity.FormattingEnabled = true;
            cboStCity.Items.AddRange(new object[] { "Tất cả", "Hà Nội", "Hải Phòng", "Đà Nẵng", "TP. Hồ Chí Minh", "Nghệ An" });
            cboStCity.Location = new Point(330, 12);
            cboStCity.Name = "cboStCity";
            cboStCity.Size = new Size(160, 29);
            cboStCity.TabIndex = 1;
            // 
            // txtStKeyword
            // 
            txtStKeyword.Font = new Font("Segoe UI", 9.5F);
            txtStKeyword.Location = new Point(15, 12);
            txtStKeyword.Name = "txtStKeyword";
            txtStKeyword.PlaceholderText = "🔍 Tìm mã trạm, tên bến xe...";
            txtStKeyword.Size = new Size(220, 29);
            txtStKeyword.TabIndex = 0;
            // 
            // pnlVehPagination
            // 
            pnlVehPagination.BackColor = Color.White;
            pnlVehPagination.Controls.Add(btnVehNextPage);
            pnlVehPagination.Controls.Add(lblVehPageInfo);
            pnlVehPagination.Controls.Add(btnVehPrevPage);
            pnlVehPagination.Dock = DockStyle.Bottom;
            pnlVehPagination.FlowDirection = FlowDirection.RightToLeft;
            pnlVehPagination.Location = new Point(0, 514);
            pnlVehPagination.Name = "pnlVehPagination";
            pnlVehPagination.Padding = new Padding(12, 7, 12, 7);
            pnlVehPagination.Size = new Size(750, 46);
            pnlVehPagination.TabIndex = 1;
            pnlVehPagination.WrapContents = false;
            // 
            // lblVehPageInfo
            // 
            lblVehPageInfo.AutoSize = true;
            lblVehPageInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVehPageInfo.ForeColor = Color.FromArgb(71, 85, 105);
            lblVehPageInfo.Margin = new Padding(8, 6, 8, 0);
            lblVehPageInfo.Name = "lblVehPageInfo";
            lblVehPageInfo.TabIndex = 1;
            lblVehPageInfo.Text = "Trang 1/1 • 0 bản ghi";
            // 
            // btnVehPrevPage
            // 
            btnVehPrevPage.BackColor = Color.White;
            btnVehPrevPage.Cursor = Cursors.Hand;
            btnVehPrevPage.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnVehPrevPage.FlatStyle = FlatStyle.Flat;
            btnVehPrevPage.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnVehPrevPage.ForeColor = Color.FromArgb(71, 85, 105);
            btnVehPrevPage.IconChar = FontAwesome.Sharp.IconChar.ChevronLeft;
            btnVehPrevPage.IconColor = Color.FromArgb(71, 85, 105);
            btnVehPrevPage.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnVehPrevPage.IconSize = 16;
            btnVehPrevPage.Name = "btnVehPrevPage";
            btnVehPrevPage.Padding = new Padding(6, 0, 8, 0);
            btnVehPrevPage.Size = new Size(118, 32);
            btnVehPrevPage.TabIndex = 2;
            btnVehPrevPage.Text = " Trang trước";
            btnVehPrevPage.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnVehPrevPage.UseVisualStyleBackColor = false;
            // 
            // btnVehNextPage
            // 
            btnVehNextPage.BackColor = Color.White;
            btnVehNextPage.Cursor = Cursors.Hand;
            btnVehNextPage.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnVehNextPage.FlatStyle = FlatStyle.Flat;
            btnVehNextPage.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnVehNextPage.ForeColor = Color.FromArgb(71, 85, 105);
            btnVehNextPage.IconChar = FontAwesome.Sharp.IconChar.ChevronRight;
            btnVehNextPage.IconColor = Color.FromArgb(71, 85, 105);
            btnVehNextPage.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnVehNextPage.IconSize = 16;
            btnVehNextPage.Margin = new Padding(6, 0, 0, 0);
            btnVehNextPage.Name = "btnVehNextPage";
            btnVehNextPage.Padding = new Padding(6, 0, 8, 0);
            btnVehNextPage.Size = new Size(112, 32);
            btnVehNextPage.TabIndex = 0;
            btnVehNextPage.Text = " Trang sau";
            btnVehNextPage.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnVehNextPage.UseVisualStyleBackColor = false;
            // 
            // pnlStPagination
            // 
            pnlStPagination.BackColor = Color.White;
            pnlStPagination.Controls.Add(btnStNextPage);
            pnlStPagination.Controls.Add(lblStPageInfo);
            pnlStPagination.Controls.Add(btnStPrevPage);
            pnlStPagination.Dock = DockStyle.Bottom;
            pnlStPagination.FlowDirection = FlowDirection.RightToLeft;
            pnlStPagination.Location = new Point(0, 514);
            pnlStPagination.Name = "pnlStPagination";
            pnlStPagination.Padding = new Padding(12, 7, 12, 7);
            pnlStPagination.Size = new Size(750, 46);
            pnlStPagination.TabIndex = 1;
            pnlStPagination.WrapContents = false;
            // 
            // lblStPageInfo
            // 
            lblStPageInfo.AutoSize = true;
            lblStPageInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStPageInfo.ForeColor = Color.FromArgb(71, 85, 105);
            lblStPageInfo.Margin = new Padding(8, 6, 8, 0);
            lblStPageInfo.Name = "lblStPageInfo";
            lblStPageInfo.TabIndex = 1;
            lblStPageInfo.Text = "Trang 1/1 • 0 bản ghi";
            // 
            // btnStPrevPage
            // 
            btnStPrevPage.BackColor = Color.White;
            btnStPrevPage.Cursor = Cursors.Hand;
            btnStPrevPage.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnStPrevPage.FlatStyle = FlatStyle.Flat;
            btnStPrevPage.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnStPrevPage.ForeColor = Color.FromArgb(71, 85, 105);
            btnStPrevPage.IconChar = FontAwesome.Sharp.IconChar.ChevronLeft;
            btnStPrevPage.IconColor = Color.FromArgb(71, 85, 105);
            btnStPrevPage.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnStPrevPage.IconSize = 16;
            btnStPrevPage.Name = "btnStPrevPage";
            btnStPrevPage.Padding = new Padding(6, 0, 8, 0);
            btnStPrevPage.Size = new Size(118, 32);
            btnStPrevPage.TabIndex = 2;
            btnStPrevPage.Text = " Trang trước";
            btnStPrevPage.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnStPrevPage.UseVisualStyleBackColor = false;
            // 
            // btnStNextPage
            // 
            btnStNextPage.BackColor = Color.White;
            btnStNextPage.Cursor = Cursors.Hand;
            btnStNextPage.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnStNextPage.FlatStyle = FlatStyle.Flat;
            btnStNextPage.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnStNextPage.ForeColor = Color.FromArgb(71, 85, 105);
            btnStNextPage.IconChar = FontAwesome.Sharp.IconChar.ChevronRight;
            btnStNextPage.IconColor = Color.FromArgb(71, 85, 105);
            btnStNextPage.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnStNextPage.IconSize = 16;
            btnStNextPage.Margin = new Padding(6, 0, 0, 0);
            btnStNextPage.Name = "btnStNextPage";
            btnStNextPage.Padding = new Padding(6, 0, 8, 0);
            btnStNextPage.Size = new Size(112, 32);
            btnStNextPage.TabIndex = 0;
            btnStNextPage.Text = " Trang sau";
            btnStNextPage.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnStNextPage.UseVisualStyleBackColor = false;
            // 
            // errorProviderMain
            // 
            errorProviderMain.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProviderMain.ContainerControl = this;
            // 
            // UcManageVehicleAndStation
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(tabMain);
            Name = "UcManageVehicleAndStation";
            Size = new Size(1250, 760);
            tabMain.ResumeLayout(false);
            tabVehicles.ResumeLayout(false);
            pnlVehPagination.ResumeLayout(false);
            pnlVehPagination.PerformLayout();
            splitVehicles.Panel1.ResumeLayout(false);
            splitVehicles.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitVehicles).EndInit();
            splitVehicles.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVehicles).EndInit();
            pnlVehDetail.ResumeLayout(false);
            pnlVehDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numVehSeats).EndInit();
            pnlVehActions.ResumeLayout(false);
            pnlVehiclesFilter.ResumeLayout(false);
            pnlVehiclesFilter.PerformLayout();
            tabStations.ResumeLayout(false);
            pnlStPagination.ResumeLayout(false);
            pnlStPagination.PerformLayout();
            splitStations.Panel1.ResumeLayout(false);
            splitStations.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitStations).EndInit();
            splitStations.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStations).EndInit();
            pnlStDetail.ResumeLayout(false);
            pnlStDetail.PerformLayout();
            pnlStActions.ResumeLayout(false);
            pnlStationsFilter.ResumeLayout(false);
            pnlStationsFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabVehicles;
        private System.Windows.Forms.SplitContainer splitVehicles;
        private System.Windows.Forms.DataGridView dgvVehicles;
        private System.Windows.Forms.FlowLayoutPanel pnlVehPagination;
        private System.Windows.Forms.Label lblVehPageInfo;
        private FontAwesome.Sharp.IconButton btnVehPrevPage;
        private FontAwesome.Sharp.IconButton btnVehNextPage;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehPlate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehSeats;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehMfr;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehRoute;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehStatus;
        private System.Windows.Forms.Panel pnlVehDetail;
        private System.Windows.Forms.FlowLayoutPanel pnlVehActions;
        private FontAwesome.Sharp.IconButton btnVehCancel;
        private FontAwesome.Sharp.IconButton btnVehSave;
        private FontAwesome.Sharp.IconButton btnVehDelete;
        private FontAwesome.Sharp.IconButton btnVehEdit;
        private FontAwesome.Sharp.IconButton btnVehAdd;
        private System.Windows.Forms.ComboBox cboVehRoute;
        private System.Windows.Forms.Label lblVehRoute;
        private System.Windows.Forms.TextBox txtVehManufacturer;
        private System.Windows.Forms.Label lblVehManufacturer;
        private System.Windows.Forms.ComboBox cboVehEditStatus;
        private System.Windows.Forms.Label lblVehStatus;
        private System.Windows.Forms.NumericUpDown numVehSeats;
        private System.Windows.Forms.Label lblVehSeats;
        private System.Windows.Forms.ComboBox cboVehEditType;
        private System.Windows.Forms.Label lblVehType;
        private System.Windows.Forms.TextBox txtVehLicense;
        private System.Windows.Forms.Label lblVehLicense;
        private System.Windows.Forms.Label lblVehTitle;
        private System.Windows.Forms.Panel pnlVehiclesFilter;
        private FontAwesome.Sharp.IconButton btnVehExport;
        private FontAwesome.Sharp.IconButton btnVehReset;
        private System.Windows.Forms.Label lblVehFilterType;
        private System.Windows.Forms.Label lblVehFilterStatus;
        private System.Windows.Forms.Label lblVehFilterManufacturer;
        private System.Windows.Forms.ComboBox cboVehManufacturer;
        private System.Windows.Forms.ComboBox cboVehStatus;
        private System.Windows.Forms.ComboBox cboVehType;
        private System.Windows.Forms.TextBox txtVehKeyword;
        private System.Windows.Forms.TabPage tabStations;
        private System.Windows.Forms.SplitContainer splitStations;
        private System.Windows.Forms.DataGridView dgvStations;
        private System.Windows.Forms.FlowLayoutPanel pnlStPagination;
        private System.Windows.Forms.Label lblStPageInfo;
        private FontAwesome.Sharp.IconButton btnStPrevPage;
        private FontAwesome.Sharp.IconButton btnStNextPage;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStCity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStRoutes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStStatus;
        private System.Windows.Forms.Panel pnlStDetail;
        private System.Windows.Forms.FlowLayoutPanel pnlStActions;
        private FontAwesome.Sharp.IconButton btnStCancel;
        private FontAwesome.Sharp.IconButton btnStSave;
        private FontAwesome.Sharp.IconButton btnStDelete;
        private FontAwesome.Sharp.IconButton btnStEdit;
        private FontAwesome.Sharp.IconButton btnStAdd;
        private System.Windows.Forms.TextBox txtStLongitude;
        private System.Windows.Forms.Label lblStLongitude;
        private System.Windows.Forms.TextBox txtStLatitude;
        private System.Windows.Forms.Label lblStLatitude;
        private System.Windows.Forms.ComboBox cboStEditStatus;
        private System.Windows.Forms.Label lblStStatus;
        private System.Windows.Forms.ComboBox cboStEditCity;
        private System.Windows.Forms.Label lblStCity;
        private System.Windows.Forms.TextBox txtStAddress;
        private System.Windows.Forms.Label lblStAddress;
        private System.Windows.Forms.TextBox txtStName;
        private System.Windows.Forms.Label lblStName;
        private System.Windows.Forms.TextBox txtStCode;
        private System.Windows.Forms.Label lblStCode;
        private System.Windows.Forms.Label lblStTitle;
        private System.Windows.Forms.Panel pnlStationsFilter;
        private FontAwesome.Sharp.IconButton btnStExport;
        private FontAwesome.Sharp.IconButton btnStReset;
        private System.Windows.Forms.Label lblStFilterCity;
        private System.Windows.Forms.Label lblStFilterStatus;
        private System.Windows.Forms.ComboBox cboStStatus;
        private System.Windows.Forms.ComboBox cboStCity;
        private System.Windows.Forms.TextBox txtStKeyword;
        private System.Windows.Forms.ErrorProvider errorProviderMain;
    }
}
