namespace QuanLyVanTai.UI.UserControls
{
    partial class UcManageTicket
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Label lblStatTotal;
        private System.Windows.Forms.Label lblStatBooked;
        private System.Windows.Forms.Label lblStatPaid;
        private System.Windows.Forms.Label lblStatCancelled;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.ComboBox cboRoute;
        private System.Windows.Forms.ComboBox cboPayStatus;
        private System.Windows.Forms.ComboBox cboTicketStatus;
        private System.Windows.Forms.ComboBox cboPriceRange;
        private System.Windows.Forms.CheckBox chkUseDateFilter;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private FontAwesome.Sharp.IconButton btnRefresh;
        private FontAwesome.Sharp.IconButton btnAdd;
        private FontAwesome.Sharp.IconButton btnExport;
        private FontAwesome.Sharp.IconButton btnCheckInQr;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataGridView dgvTickets;
        private System.Windows.Forms.FlowLayoutPanel pnlPagination;
        private System.Windows.Forms.Label lblPageInfo;
        private FontAwesome.Sharp.IconButton btnPrevPage;
        private FontAwesome.Sharp.IconButton btnNextPage;
        private System.Windows.Forms.Panel pnlDetail;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.Label lblTicketCode;
        private System.Windows.Forms.TextBox txtTicketCode;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblCustomerPhone;
        private System.Windows.Forms.TextBox txtCustomerPhone;
        private System.Windows.Forms.Label lblCustomerEmail;
        private System.Windows.Forms.TextBox txtCustomerEmail;
        private System.Windows.Forms.Label lblSeatNumber;
        private System.Windows.Forms.TextBox txtSeatNumber;
        private System.Windows.Forms.Label lblDetailRoute;
        private System.Windows.Forms.ComboBox cboDetailRoute;
        private System.Windows.Forms.Label lblDetailVehicle;
        private System.Windows.Forms.ComboBox cboDetailVehicle;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.Label lblDeparture;
        private System.Windows.Forms.DateTimePicker dtpDeparture;
        private System.Windows.Forms.Label lblDetailPayStatus;
        private System.Windows.Forms.ComboBox cboDetailPayStatus;
        private System.Windows.Forms.Label lblDetailTicketStatus;
        private System.Windows.Forms.ComboBox cboDetailTicketStatus;
        private System.Windows.Forms.FlowLayoutPanel pnlActions;
        private FontAwesome.Sharp.IconButton btnEdit;
        private FontAwesome.Sharp.IconButton btnSave;
        private FontAwesome.Sharp.IconButton btnCancel;
        private FontAwesome.Sharp.IconButton btnConfirmPay;
        private FontAwesome.Sharp.IconButton btnPrintTicket;
        private FontAwesome.Sharp.IconButton btnDelete;
        private FontAwesome.Sharp.IconButton btnCancelTicket;
        private System.Windows.Forms.ErrorProvider errorProviderMain;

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
            pnlHeader = new Panel();
            lblHeaderTitle = new Label();
            pnlStats = new Panel();
            pnlToolbar = new Panel();
            btnCheckInQr = new FontAwesome.Sharp.IconButton();
            btnExport = new FontAwesome.Sharp.IconButton();
            btnRefresh = new FontAwesome.Sharp.IconButton();
            dtpTo = new DateTimePicker();
            lblTo = new Label();
            dtpFrom = new DateTimePicker();
            chkUseDateFilter = new CheckBox();
            cboPriceRange = new ComboBox();
            cboTicketStatus = new ComboBox();
            cboPayStatus = new ComboBox();
            cboRoute = new ComboBox();
            txtKeyword = new TextBox();
            btnAdd = new FontAwesome.Sharp.IconButton();
            splitMain = new SplitContainer();
            dgvTickets = new DataGridView();
            pnlPagination = new FlowLayoutPanel();
            lblPageInfo = new Label();
            btnPrevPage = new FontAwesome.Sharp.IconButton();
            btnNextPage = new FontAwesome.Sharp.IconButton();
            pnlDetail = new Panel();
            cboDetailTicketStatus = new ComboBox();
            lblDetailTicketStatus = new Label();
            cboDetailPayStatus = new ComboBox();
            lblDetailPayStatus = new Label();
            dtpDeparture = new DateTimePicker();
            lblDeparture = new Label();
            numPrice = new NumericUpDown();
            lblPrice = new Label();
            cboDetailVehicle = new ComboBox();
            lblDetailVehicle = new Label();
            cboDetailRoute = new ComboBox();
            lblDetailRoute = new Label();
            txtCustomerEmail = new TextBox();
            lblCustomerEmail = new Label();
            txtSeatNumber = new TextBox();
            lblSeatNumber = new Label();
            txtCustomerPhone = new TextBox();
            lblCustomerPhone = new Label();
            txtCustomerName = new TextBox();
            lblCustomerName = new Label();
            txtTicketCode = new TextBox();
            lblTicketCode = new Label();
            lblDetailTitle = new Label();
            pnlActions = new FlowLayoutPanel();
            btnSave = new FontAwesome.Sharp.IconButton();
            btnConfirmPay = new FontAwesome.Sharp.IconButton();
            btnEdit = new FontAwesome.Sharp.IconButton();
            btnPrintTicket = new FontAwesome.Sharp.IconButton();
            btnCancelTicket = new FontAwesome.Sharp.IconButton();
            btnDelete = new FontAwesome.Sharp.IconButton();
            btnCancel = new FontAwesome.Sharp.IconButton();
            errorProviderMain = new ErrorProvider(components);
            pnlHeader.SuspendLayout();
            pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            pnlPagination.SuspendLayout();
            pnlDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            pnlActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20, 12, 20, 12);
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
            lblHeaderTitle.Size = new Size(1160, 26);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "🎫 QUẢN LÝ VÉ XE";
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
            pnlToolbar.Controls.Add(btnCheckInQr);
            pnlToolbar.Controls.Add(btnExport);
            pnlToolbar.Controls.Add(btnRefresh);
            pnlToolbar.Controls.Add(dtpTo);
            pnlToolbar.Controls.Add(lblTo);
            pnlToolbar.Controls.Add(dtpFrom);
            pnlToolbar.Controls.Add(chkUseDateFilter);
            pnlToolbar.Controls.Add(cboPriceRange);
            pnlToolbar.Controls.Add(cboTicketStatus);
            pnlToolbar.Controls.Add(cboPayStatus);
            pnlToolbar.Controls.Add(cboRoute);
            pnlToolbar.Controls.Add(txtKeyword);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 130);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(15, 8, 15, 8);
            pnlToolbar.Size = new Size(1200, 92);
            pnlToolbar.TabIndex = 2;
            // 
            // btnCheckInQr
            // 
            btnCheckInQr.BackColor = Color.White;
            btnCheckInQr.Cursor = Cursors.Hand;
            btnCheckInQr.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnCheckInQr.FlatStyle = FlatStyle.Flat;
            btnCheckInQr.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCheckInQr.ForeColor = Color.FromArgb(37, 99, 235);
            btnCheckInQr.IconChar = FontAwesome.Sharp.IconChar.Qrcode;
            btnCheckInQr.IconColor = Color.FromArgb(37, 99, 235);
            btnCheckInQr.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCheckInQr.IconSize = 18;
            btnCheckInQr.Location = new Point(828, 40);
            btnCheckInQr.Name = "btnCheckInQr";
            btnCheckInQr.Padding = new Padding(8, 0, 10, 0);
            btnCheckInQr.Size = new Size(192, 38);
            btnCheckInQr.TabIndex = 10;
            btnCheckInQr.Text = " Quét QR Check-in";
            btnCheckInQr.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCheckInQr.UseVisualStyleBackColor = false;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.White;
            btnExport.Cursor = Cursors.Hand;
            btnExport.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExport.ForeColor = Color.FromArgb(37, 99, 235);
            btnExport.IconChar = FontAwesome.Sharp.IconChar.FileExcel;
            btnExport.IconColor = Color.FromArgb(37, 99, 235);
            btnExport.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnExport.IconSize = 18;
            btnExport.Location = new Point(670, 40);
            btnExport.Name = "btnExport";
            btnExport.Padding = new Padding(8, 0, 10, 0);
            btnExport.Size = new Size(152, 38);
            btnExport.TabIndex = 9;
            btnExport.Text = " Xuất file";
            btnExport.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnExport.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(71, 85, 105);
            btnRefresh.IconChar = FontAwesome.Sharp.IconChar.RotateBack;
            btnRefresh.IconColor = Color.FromArgb(71, 85, 105);
            btnRefresh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnRefresh.IconSize = 18;
            btnRefresh.Location = new Point(500, 39);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new Padding(8, 0, 10, 0);
            btnRefresh.Size = new Size(164, 38);
            btnRefresh.TabIndex = 8;
            btnRefresh.Text = " Làm mới";
            btnRefresh.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // dtpTo
            // 
            dtpTo.Enabled = false;
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(330, 44);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(140, 27);
            dtpTo.TabIndex = 7;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(306, 48);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(22, 20);
            lblTo.TabIndex = 6;
            lblTo.Text = "→";
            // 
            // dtpFrom
            // 
            dtpFrom.Enabled = false;
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(160, 44);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(140, 27);
            dtpFrom.TabIndex = 5;
            // 
            // chkUseDateFilter
            // 
            chkUseDateFilter.Location = new Point(15, 46);
            chkUseDateFilter.Name = "chkUseDateFilter";
            chkUseDateFilter.Size = new Size(140, 26);
            chkUseDateFilter.TabIndex = 4;
            chkUseDateFilter.Text = "Ngày khởi hành:";
            chkUseDateFilter.UseVisualStyleBackColor = true;
            // 
            // cboPriceRange
            // 
            cboPriceRange.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPriceRange.FormattingEnabled = true;
            cboPriceRange.Location = new Point(852, 8);
            cboPriceRange.Name = "cboPriceRange";
            cboPriceRange.Size = new Size(170, 28);
            cboPriceRange.TabIndex = 4;
            // 
            // cboTicketStatus
            // 
            cboTicketStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTicketStatus.FormattingEnabled = true;
            cboTicketStatus.Location = new Point(717, 7);
            cboTicketStatus.Name = "cboTicketStatus";
            cboTicketStatus.Size = new Size(120, 28);
            cboTicketStatus.TabIndex = 3;
            // 
            // cboPayStatus
            // 
            cboPayStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPayStatus.FormattingEnabled = true;
            cboPayStatus.Location = new Point(589, 8);
            cboPayStatus.Name = "cboPayStatus";
            cboPayStatus.Size = new Size(120, 28);
            cboPayStatus.TabIndex = 2;
            // 
            // cboRoute
            // 
            cboRoute.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoute.FormattingEnabled = true;
            cboRoute.Location = new Point(225, 8);
            cboRoute.Name = "cboRoute";
            cboRoute.Size = new Size(358, 28);
            cboRoute.TabIndex = 1;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(15, 8);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "🔍 Mã vé, tên KH, SĐT...";
            txtKeyword.Size = new Size(200, 27);
            txtKeyword.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(16, 185, 129);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.IconChar = FontAwesome.Sharp.IconChar.Add;
            btnAdd.IconColor = Color.White;
            btnAdd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAdd.IconSize = 18;
            btnAdd.Location = new Point(804, 10);
            btnAdd.Margin = new Padding(4, 0, 4, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(8, 0, 10, 0);
            btnAdd.Size = new Size(138, 38);
            btnAdd.TabIndex = 2;
            btnAdd.Text = " Thêm vé";
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // splitMain
            // 
            splitMain.BackColor = Color.FromArgb(226, 232, 240);
            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel2;
            splitMain.Location = new Point(0, 222);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(dgvTickets);
            splitMain.Panel1.Controls.Add(pnlPagination);
            splitMain.Panel1MinSize = 450;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(pnlDetail);
            splitMain.Panel2MinSize = 350;
            splitMain.Size = new Size(1200, 470);
            splitMain.SplitterDistance = 748;
            splitMain.SplitterWidth = 6;
            splitMain.TabIndex = 3;
            // 
            // dgvTickets
            // 
            dgvTickets.AllowUserToAddRows = false;
            dgvTickets.AllowUserToDeleteRows = false;
            dgvTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTickets.BackgroundColor = Color.White;
            dgvTickets.BorderStyle = BorderStyle.None;
            dgvTickets.ColumnHeadersHeight = 42;
            dgvTickets.Dock = DockStyle.Fill;
            dgvTickets.EnableHeadersVisualStyles = false;
            dgvTickets.Location = new Point(0, 0);
            dgvTickets.MultiSelect = false;
            dgvTickets.Name = "dgvTickets";
            dgvTickets.ReadOnly = true;
            dgvTickets.RowHeadersVisible = false;
            dgvTickets.RowHeadersWidth = 51;
            dgvTickets.RowTemplate.Height = 42;
            dgvTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTickets.Size = new Size(748, 470);
            dgvTickets.TabIndex = 0;
            // 
            // pnlPagination
            // 
            pnlPagination.BackColor = Color.White;
            pnlPagination.Controls.Add(btnNextPage);
            pnlPagination.Controls.Add(lblPageInfo);
            pnlPagination.Controls.Add(btnPrevPage);
            pnlPagination.Dock = DockStyle.Bottom;
            pnlPagination.FlowDirection = FlowDirection.RightToLeft;
            pnlPagination.Location = new Point(0, 424);
            pnlPagination.Name = "pnlPagination";
            pnlPagination.Padding = new Padding(12, 7, 12, 7);
            pnlPagination.Size = new Size(748, 46);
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
            // pnlDetail
            // 
            pnlDetail.AutoScroll = true;
            pnlDetail.BackColor = Color.White;
            pnlDetail.Controls.Add(cboDetailTicketStatus);
            pnlDetail.Controls.Add(lblDetailTicketStatus);
            pnlDetail.Controls.Add(cboDetailPayStatus);
            pnlDetail.Controls.Add(lblDetailPayStatus);
            pnlDetail.Controls.Add(dtpDeparture);
            pnlDetail.Controls.Add(lblDeparture);
            pnlDetail.Controls.Add(numPrice);
            pnlDetail.Controls.Add(lblPrice);
            pnlDetail.Controls.Add(cboDetailVehicle);
            pnlDetail.Controls.Add(lblDetailVehicle);
            pnlDetail.Controls.Add(cboDetailRoute);
            pnlDetail.Controls.Add(lblDetailRoute);
            pnlDetail.Controls.Add(txtCustomerEmail);
            pnlDetail.Controls.Add(lblCustomerEmail);
            pnlDetail.Controls.Add(txtSeatNumber);
            pnlDetail.Controls.Add(lblSeatNumber);
            pnlDetail.Controls.Add(txtCustomerPhone);
            pnlDetail.Controls.Add(lblCustomerPhone);
            pnlDetail.Controls.Add(txtCustomerName);
            pnlDetail.Controls.Add(lblCustomerName);
            pnlDetail.Controls.Add(txtTicketCode);
            pnlDetail.Controls.Add(lblTicketCode);
            pnlDetail.Controls.Add(lblDetailTitle);
            pnlDetail.Dock = DockStyle.Fill;
            pnlDetail.Location = new Point(0, 0);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Padding = new Padding(18);
            pnlDetail.Size = new Size(446, 470);
            pnlDetail.TabIndex = 0;
            // 
            // cboDetailTicketStatus
            // 
            cboDetailTicketStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDetailTicketStatus.FormattingEnabled = true;
            cboDetailTicketStatus.Location = new Point(185, 552);
            cboDetailTicketStatus.Name = "cboDetailTicketStatus";
            cboDetailTicketStatus.Size = new Size(163, 28);
            cboDetailTicketStatus.TabIndex = 22;
            // 
            // lblDetailTicketStatus
            // 
            lblDetailTicketStatus.AutoSize = true;
            lblDetailTicketStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailTicketStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblDetailTicketStatus.Location = new Point(185, 530);
            lblDetailTicketStatus.Name = "lblDetailTicketStatus";
            lblDetailTicketStatus.Size = new Size(108, 20);
            lblDetailTicketStatus.TabIndex = 21;
            lblDetailTicketStatus.Text = "Trạng Thái Vé:";
            // 
            // cboDetailPayStatus
            // 
            cboDetailPayStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDetailPayStatus.FormattingEnabled = true;
            cboDetailPayStatus.Location = new Point(18, 552);
            cboDetailPayStatus.Name = "cboDetailPayStatus";
            cboDetailPayStatus.Size = new Size(155, 28);
            cboDetailPayStatus.TabIndex = 20;
            // 
            // lblDetailPayStatus
            // 
            lblDetailPayStatus.AutoSize = true;
            lblDetailPayStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailPayStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblDetailPayStatus.Location = new Point(18, 530);
            lblDetailPayStatus.Name = "lblDetailPayStatus";
            lblDetailPayStatus.Size = new Size(95, 20);
            lblDetailPayStatus.TabIndex = 19;
            lblDetailPayStatus.Text = "Thanh Toán:";
            // 
            // dtpDeparture
            // 
            dtpDeparture.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpDeparture.Format = DateTimePickerFormat.Custom;
            dtpDeparture.Location = new Point(18, 492);
            dtpDeparture.Name = "dtpDeparture";
            dtpDeparture.Size = new Size(240, 27);
            dtpDeparture.TabIndex = 18;
            // 
            // lblDeparture
            // 
            lblDeparture.AutoSize = true;
            lblDeparture.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDeparture.ForeColor = Color.FromArgb(71, 85, 105);
            lblDeparture.Location = new Point(18, 470);
            lblDeparture.Name = "lblDeparture";
            lblDeparture.Size = new Size(157, 20);
            lblDeparture.TabIndex = 17;
            lblDeparture.Text = "Thời Gian Khởi Hành:";
            // 
            // numPrice
            // 
            numPrice.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            numPrice.Location = new Point(18, 432);
            numPrice.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(160, 27);
            numPrice.TabIndex = 16;
            numPrice.ThousandsSeparator = true;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(71, 85, 105);
            lblPrice.Location = new Point(18, 410);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(117, 20);
            lblPrice.TabIndex = 15;
            lblPrice.Text = "Giá Vé (VNĐ) *:";
            // 
            // cboDetailVehicle
            // 
            cboDetailVehicle.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDetailVehicle.FormattingEnabled = true;
            cboDetailVehicle.Location = new Point(18, 372);
            cboDetailVehicle.Name = "cboDetailVehicle";
            cboDetailVehicle.Size = new Size(330, 28);
            cboDetailVehicle.TabIndex = 14;
            // 
            // lblDetailVehicle
            // 
            lblDetailVehicle.AutoSize = true;
            lblDetailVehicle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailVehicle.ForeColor = Color.FromArgb(71, 85, 105);
            lblDetailVehicle.Location = new Point(18, 350);
            lblDetailVehicle.Name = "lblDetailVehicle";
            lblDetailVehicle.Size = new Size(113, 20);
            lblDetailVehicle.TabIndex = 13;
            lblDetailVehicle.Text = "Phương Tiện *:";
            // 
            // cboDetailRoute
            // 
            cboDetailRoute.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDetailRoute.FormattingEnabled = true;
            cboDetailRoute.Location = new Point(18, 312);
            cboDetailRoute.Name = "cboDetailRoute";
            cboDetailRoute.Size = new Size(330, 28);
            cboDetailRoute.TabIndex = 12;
            // 
            // lblDetailRoute
            // 
            lblDetailRoute.AutoSize = true;
            lblDetailRoute.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailRoute.ForeColor = Color.FromArgb(71, 85, 105);
            lblDetailRoute.Location = new Point(18, 290);
            lblDetailRoute.Name = "lblDetailRoute";
            lblDetailRoute.Size = new Size(88, 20);
            lblDetailRoute.TabIndex = 11;
            lblDetailRoute.Text = "Tuyến Xe *:";
            // 
            // txtCustomerEmail
            // 
            txtCustomerEmail.Location = new Point(18, 252);
            txtCustomerEmail.Name = "txtCustomerEmail";
            txtCustomerEmail.PlaceholderText = "VD: khachhang@gmail.com";
            txtCustomerEmail.Size = new Size(330, 27);
            txtCustomerEmail.TabIndex = 10;
            // 
            // lblCustomerEmail
            // 
            lblCustomerEmail.AutoSize = true;
            lblCustomerEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCustomerEmail.ForeColor = Color.FromArgb(71, 85, 105);
            lblCustomerEmail.Location = new Point(18, 230);
            lblCustomerEmail.Name = "lblCustomerEmail";
            lblCustomerEmail.Size = new Size(110, 20);
            lblCustomerEmail.TabIndex = 9;
            lblCustomerEmail.Text = "Email nhận vé:";
            // 
            // txtSeatNumber
            // 
            txtSeatNumber.Location = new Point(195, 192);
            txtSeatNumber.Name = "txtSeatNumber";
            txtSeatNumber.PlaceholderText = "VD: A01";
            txtSeatNumber.Size = new Size(153, 27);
            txtSeatNumber.TabIndex = 8;
            // 
            // lblSeatNumber
            // 
            lblSeatNumber.AutoSize = true;
            lblSeatNumber.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSeatNumber.ForeColor = Color.FromArgb(71, 85, 105);
            lblSeatNumber.Location = new Point(195, 170);
            lblSeatNumber.Name = "lblSeatNumber";
            lblSeatNumber.Size = new Size(73, 20);
            lblSeatNumber.TabIndex = 7;
            lblSeatNumber.Text = "Số Ghế *:";
            // 
            // txtCustomerPhone
            // 
            txtCustomerPhone.Location = new Point(18, 192);
            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.Size = new Size(160, 27);
            txtCustomerPhone.TabIndex = 6;
            // 
            // lblCustomerPhone
            // 
            lblCustomerPhone.AutoSize = true;
            lblCustomerPhone.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCustomerPhone.ForeColor = Color.FromArgb(71, 85, 105);
            lblCustomerPhone.Location = new Point(18, 170);
            lblCustomerPhone.Name = "lblCustomerPhone";
            lblCustomerPhone.Size = new Size(120, 20);
            lblCustomerPhone.TabIndex = 5;
            lblCustomerPhone.Text = "Số Điện Thoại *:";
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(18, 132);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(330, 27);
            txtCustomerName.TabIndex = 4;
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCustomerName.ForeColor = Color.FromArgb(71, 85, 105);
            lblCustomerName.Location = new Point(18, 110);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(137, 20);
            lblCustomerName.TabIndex = 3;
            lblCustomerName.Text = "Tên Hành Khách *:";
            // 
            // txtTicketCode
            // 
            txtTicketCode.BackColor = Color.FromArgb(241, 245, 249);
            txtTicketCode.Location = new Point(18, 72);
            txtTicketCode.Name = "txtTicketCode";
            txtTicketCode.ReadOnly = true;
            txtTicketCode.Size = new Size(330, 27);
            txtTicketCode.TabIndex = 2;
            // 
            // lblTicketCode
            // 
            lblTicketCode.AutoSize = true;
            lblTicketCode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTicketCode.ForeColor = Color.FromArgb(71, 85, 105);
            lblTicketCode.Location = new Point(18, 50);
            lblTicketCode.Name = "lblTicketCode";
            lblTicketCode.Size = new Size(56, 20);
            lblTicketCode.TabIndex = 1;
            lblTicketCode.Text = "Mã Vé:";
            // 
            // lblDetailTitle
            // 
            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailTitle.ForeColor = Color.FromArgb(37, 99, 235);
            lblDetailTitle.Location = new Point(18, 15);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new Size(143, 25);
            lblDetailTitle.TabIndex = 0;
            lblDetailTitle.Text = "CHI TIẾT VÉ XE";
            // 
            // pnlActions
            // 
            pnlActions.BackColor = Color.White;
            pnlActions.Controls.Add(btnSave);
            pnlActions.Controls.Add(btnConfirmPay);
            pnlActions.Controls.Add(btnAdd);
            pnlActions.Controls.Add(btnEdit);
            pnlActions.Controls.Add(btnPrintTicket);
            pnlActions.Controls.Add(btnCancelTicket);
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Controls.Add(btnCancel);
            pnlActions.Dock = DockStyle.Bottom;
            pnlActions.FlowDirection = FlowDirection.RightToLeft;
            pnlActions.Location = new Point(0, 692);
            pnlActions.Name = "pnlActions";
            pnlActions.Padding = new Padding(12, 10, 12, 8);
            pnlActions.Size = new Size(1200, 58);
            pnlActions.TabIndex = 4;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.IconChar = FontAwesome.Sharp.IconChar.Save;
            btnSave.IconColor = Color.White;
            btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSave.IconSize = 18;
            btnSave.Location = new Point(1076, 10);
            btnSave.Margin = new Padding(4, 0, 4, 0);
            btnSave.Name = "btnSave";
            btnSave.Padding = new Padding(8, 0, 10, 0);
            btnSave.Size = new Size(96, 38);
            btnSave.TabIndex = 0;
            btnSave.Text = " Lưu";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnConfirmPay
            // 
            btnConfirmPay.BackColor = Color.FromArgb(16, 185, 129);
            btnConfirmPay.Cursor = Cursors.Hand;
            btnConfirmPay.FlatAppearance.BorderSize = 0;
            btnConfirmPay.FlatStyle = FlatStyle.Flat;
            btnConfirmPay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfirmPay.ForeColor = Color.White;
            btnConfirmPay.IconChar = FontAwesome.Sharp.IconChar.MoneyBillWave;
            btnConfirmPay.IconColor = Color.White;
            btnConfirmPay.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnConfirmPay.IconSize = 18;
            btnConfirmPay.Location = new Point(950, 10);
            btnConfirmPay.Margin = new Padding(4, 0, 4, 0);
            btnConfirmPay.Name = "btnConfirmPay";
            btnConfirmPay.Padding = new Padding(8, 0, 10, 0);
            btnConfirmPay.Size = new Size(118, 38);
            btnConfirmPay.TabIndex = 1;
            btnConfirmPay.Text = " Thu tiền";
            btnConfirmPay.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnConfirmPay.UseVisualStyleBackColor = false;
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
            btnEdit.Location = new Point(670, 10);
            btnEdit.Margin = new Padding(4, 0, 4, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Padding = new Padding(8, 0, 10, 0);
            btnEdit.Size = new Size(126, 38);
            btnEdit.TabIndex = 3;
            btnEdit.Text = " Sửa vé";
            btnEdit.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnPrintTicket
            // 
            btnPrintTicket.BackColor = Color.White;
            btnPrintTicket.Cursor = Cursors.Hand;
            btnPrintTicket.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnPrintTicket.FlatStyle = FlatStyle.Flat;
            btnPrintTicket.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrintTicket.ForeColor = Color.FromArgb(37, 99, 235);
            btnPrintTicket.IconChar = FontAwesome.Sharp.IconChar.Print;
            btnPrintTicket.IconColor = Color.FromArgb(37, 99, 235);
            btnPrintTicket.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnPrintTicket.IconSize = 18;
            btnPrintTicket.Location = new Point(566, 10);
            btnPrintTicket.Margin = new Padding(4, 0, 4, 0);
            btnPrintTicket.Name = "btnPrintTicket";
            btnPrintTicket.Padding = new Padding(8, 0, 10, 0);
            btnPrintTicket.Size = new Size(96, 38);
            btnPrintTicket.TabIndex = 4;
            btnPrintTicket.Text = " In vé";
            btnPrintTicket.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPrintTicket.UseVisualStyleBackColor = false;
            // 
            // btnCancelTicket
            // 
            btnCancelTicket.BackColor = Color.FromArgb(239, 68, 68);
            btnCancelTicket.Cursor = Cursors.Hand;
            btnCancelTicket.FlatAppearance.BorderSize = 0;
            btnCancelTicket.FlatStyle = FlatStyle.Flat;
            btnCancelTicket.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelTicket.ForeColor = Color.White;
            btnCancelTicket.IconChar = FontAwesome.Sharp.IconChar.Cancel;
            btnCancelTicket.IconColor = Color.White;
            btnCancelTicket.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCancelTicket.IconSize = 18;
            btnCancelTicket.Location = new Point(453, 10);
            btnCancelTicket.Margin = new Padding(4, 0, 4, 0);
            btnCancelTicket.Name = "btnCancelTicket";
            btnCancelTicket.Padding = new Padding(8, 0, 10, 0);
            btnCancelTicket.Size = new Size(105, 38);
            btnCancelTicket.TabIndex = 5;
            btnCancelTicket.Text = " Hủy vé";
            btnCancelTicket.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancelTicket.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(239, 68, 68);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.IconChar = FontAwesome.Sharp.IconChar.Trash;
            btnDelete.IconColor = Color.White;
            btnDelete.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnDelete.IconSize = 18;
            btnDelete.Location = new Point(353, 10);
            btnDelete.Margin = new Padding(4, 0, 4, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Padding = new Padding(8, 0, 10, 0);
            btnDelete.Size = new Size(92, 38);
            btnDelete.TabIndex = 6;
            btnDelete.Text = " Xóa";
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.CausesValidation = false;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancel.IconChar = FontAwesome.Sharp.IconChar.Close;
            btnCancel.IconColor = Color.FromArgb(71, 85, 105);
            btnCancel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCancel.IconSize = 18;
            btnCancel.Location = new Point(249, 10);
            btnCancel.Margin = new Padding(4, 0, 4, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Padding = new Padding(8, 0, 10, 0);
            btnCancel.Size = new Size(96, 38);
            btnCancel.TabIndex = 7;
            btnCancel.Text = " Hủy";
            btnCancel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // errorProviderMain
            // 
            errorProviderMain.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProviderMain.ContainerControl = this;
            // 
            // UcManageTicket
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(splitMain);
            Controls.Add(pnlActions);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlStats);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            Name = "UcManageTicket";
            Size = new Size(1200, 750);
            pnlHeader.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlPagination.ResumeLayout(false);
            pnlPagination.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            pnlActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
