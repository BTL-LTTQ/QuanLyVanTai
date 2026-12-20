namespace QuanLyVanTai.UI.UserControls
{
    partial class UcDashboard
    {
        private System.ComponentModel.IContainer components = null;

        // Root & Structure Containers
        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblDashboardTitle;
        private System.Windows.Forms.Label lblDashboardDate;

        // Filter Bar
        private System.Windows.Forms.FlowLayoutPanel pnlFilterBar;
        private System.Windows.Forms.Label lblFilterRange;
        private System.Windows.Forms.ComboBox cboDateFilter;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private FontAwesome.Sharp.IconButton btnApplyFilter;
        private FontAwesome.Sharp.IconButton btnRefresh;
        private FontAwesome.Sharp.IconButton btnPrintPreview;
        private FontAwesome.Sharp.IconButton btnExportPdf;
        private FontAwesome.Sharp.IconButton btnToggleMode;
        private System.Windows.Forms.FlowLayoutPanel flpFilterActions;
        private FontAwesome.Sharp.IconButton btnExportTimeChart;
        private FontAwesome.Sharp.IconButton btnExportRouteChart;

        // Stat Cards Flow
        private System.Windows.Forms.FlowLayoutPanel flpStatCards;
        private System.Windows.Forms.Panel pnlCardRevenue;
        private System.Windows.Forms.Panel pnlCardRevenueBar;
        private FontAwesome.Sharp.IconPictureBox picCardRevenue;
        private System.Windows.Forms.Label lblCardRevenueTitle;
        private System.Windows.Forms.Label lblStatRevenue;
        private System.Windows.Forms.Label lblCardRevenueSub;

        private System.Windows.Forms.Panel pnlCardTickets;
        private System.Windows.Forms.Panel pnlCardTicketsBar;
        private FontAwesome.Sharp.IconPictureBox picCardTickets;
        private System.Windows.Forms.Label lblCardTicketsTitle;
        private System.Windows.Forms.Label lblStatTickets;
        private System.Windows.Forms.Label lblCardTicketsSub;

        private System.Windows.Forms.Panel pnlCardRoutes;
        private System.Windows.Forms.Panel pnlCardRoutesBar;
        private FontAwesome.Sharp.IconPictureBox picCardRoutes;
        private System.Windows.Forms.Label lblCardRoutesTitle;
        private System.Windows.Forms.Label lblStatRoutes;
        private System.Windows.Forms.Label lblCardRoutesSub;

        private System.Windows.Forms.Panel pnlCardVehicles;
        private System.Windows.Forms.Panel pnlCardVehiclesBar;
        private FontAwesome.Sharp.IconPictureBox picCardVehicles;
        private System.Windows.Forms.Label lblCardVehiclesTitle;
        private System.Windows.Forms.Label lblStatVehicles;
        private System.Windows.Forms.Label lblCardVehiclesSub;

        // Main Content Area (Charts + Table)
        private System.Windows.Forms.TableLayoutPanel tblContent;
        private System.Windows.Forms.TableLayoutPanel tblCharts;

        // Time Chart (Left)
        private System.Windows.Forms.Panel pnlTimeChartWrap;
        private System.Windows.Forms.Label lblTimeChartTitle;
        private System.Windows.Forms.Label lblTimeChartSub;
        private System.Windows.Forms.Panel pnlTimeChartContainer;
        private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart cartesianChartTime;
        private System.Windows.Forms.Panel pnlTimeChartGdi;

        // Route Chart (Right)
        private System.Windows.Forms.Panel pnlRouteChartWrap;
        private System.Windows.Forms.Label lblRouteChartTitle;
        private System.Windows.Forms.Label lblRouteChartSub;
        private System.Windows.Forms.Panel pnlRouteChartContainer;
        private LiveChartsCore.SkiaSharpView.WinForms.PieChart pieChartRoutes;
        private System.Windows.Forms.Panel pnlRouteChartGdi;
        private System.Windows.Forms.Panel pnlRouteLegend;

        // Recent Transactions Table (Bottom)
        private System.Windows.Forms.Panel pnlTableWrap;
        private System.Windows.Forms.Panel pnlTableHeader;
        private System.Windows.Forms.Label lblTableTitle;
        private System.Windows.Forms.Label lblTableSub;
        private System.Windows.Forms.DataGridView dgvRecentTransactions;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTicketCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRouteName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehiclePlate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSeatNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDepartureTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentStatus;

        // Footer
        private System.Windows.Forms.TableLayoutPanel tlpFooter;
        private System.Windows.Forms.Label lblFooterStatus;
        private System.Windows.Forms.Label lblFooterRecords;
        private System.Windows.Forms.Label lblFooterTime;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            tlpRoot = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblDashboardTitle = new Label();
            lblDashboardDate = new Label();
            pnlFilterBar = new FlowLayoutPanel();
            lblFilterRange = new Label();
            cboDateFilter = new ComboBox();
            lblFromDate = new Label();
            dtpFromDate = new DateTimePicker();
            lblToDate = new Label();
            dtpToDate = new DateTimePicker();
            btnApplyFilter = new FontAwesome.Sharp.IconButton();
            btnRefresh = new FontAwesome.Sharp.IconButton();
            btnPrintPreview = new FontAwesome.Sharp.IconButton();
            btnExportPdf = new FontAwesome.Sharp.IconButton();
            btnToggleMode = new FontAwesome.Sharp.IconButton();
            flpFilterActions = new FlowLayoutPanel();
            btnExportTimeChart = new FontAwesome.Sharp.IconButton();
            btnExportRouteChart = new FontAwesome.Sharp.IconButton();
            flpStatCards = new FlowLayoutPanel();
            pnlCardRevenue = new Panel();
            pnlCardRevenueBar = new Panel();
            picCardRevenue = new FontAwesome.Sharp.IconPictureBox();
            lblCardRevenueTitle = new Label();
            lblStatRevenue = new Label();
            lblCardRevenueSub = new Label();
            pnlCardTickets = new Panel();
            pnlCardTicketsBar = new Panel();
            picCardTickets = new FontAwesome.Sharp.IconPictureBox();
            lblCardTicketsTitle = new Label();
            lblStatTickets = new Label();
            lblCardTicketsSub = new Label();
            pnlCardRoutes = new Panel();
            pnlCardRoutesBar = new Panel();
            picCardRoutes = new FontAwesome.Sharp.IconPictureBox();
            lblCardRoutesTitle = new Label();
            lblStatRoutes = new Label();
            lblCardRoutesSub = new Label();
            pnlCardVehicles = new Panel();
            pnlCardVehiclesBar = new Panel();
            picCardVehicles = new FontAwesome.Sharp.IconPictureBox();
            lblCardVehiclesTitle = new Label();
            lblStatVehicles = new Label();
            lblCardVehiclesSub = new Label();
            tblContent = new TableLayoutPanel();
            tblCharts = new TableLayoutPanel();
            pnlTimeChartWrap = new Panel();
            lblTimeChartTitle = new Label();
            lblTimeChartSub = new Label();
            pnlTimeChartContainer = new Panel();
            cartesianChartTime = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            pnlTimeChartGdi = new Panel();
            pnlRouteChartWrap = new Panel();
            lblRouteChartTitle = new Label();
            lblRouteChartSub = new Label();
            pnlRouteChartContainer = new Panel();
            pieChartRoutes = new LiveChartsCore.SkiaSharpView.WinForms.PieChart();
            pnlRouteChartGdi = new Panel();
            pnlRouteLegend = new Panel();
            pnlTableWrap = new Panel();
            dgvRecentTransactions = new DataGridView();
            colTicketCode = new DataGridViewTextBoxColumn();
            colCustomerName = new DataGridViewTextBoxColumn();
            colCustomerPhone = new DataGridViewTextBoxColumn();
            colRouteName = new DataGridViewTextBoxColumn();
            colVehiclePlate = new DataGridViewTextBoxColumn();
            colSeatNumber = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colDepartureTime = new DataGridViewTextBoxColumn();
            colPaymentStatus = new DataGridViewTextBoxColumn();
            pnlTableHeader = new Panel();
            lblTableTitle = new Label();
            lblTableSub = new Label();
            tlpFooter = new TableLayoutPanel();
            lblFooterStatus = new Label();
            lblFooterRecords = new Label();
            lblFooterTime = new Label();
            tlpRoot.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlFilterBar.SuspendLayout();
            flpFilterActions.SuspendLayout();
            flpStatCards.SuspendLayout();
            pnlCardRevenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCardRevenue).BeginInit();
            pnlCardTickets.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCardTickets).BeginInit();
            pnlCardRoutes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCardRoutes).BeginInit();
            pnlCardVehicles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCardVehicles).BeginInit();
            tblContent.SuspendLayout();
            tblCharts.SuspendLayout();
            pnlTimeChartWrap.SuspendLayout();
            pnlTimeChartContainer.SuspendLayout();
            pnlRouteChartWrap.SuspendLayout();
            pnlRouteChartContainer.SuspendLayout();
            pnlTableWrap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentTransactions).BeginInit();
            pnlTableHeader.SuspendLayout();
            tlpFooter.SuspendLayout();
            SuspendLayout();
            // 
            // tlpRoot
            // 
            tlpRoot.BackColor = Color.FromArgb(248, 250, 252);
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlHeader, 0, 0);
            tlpRoot.Controls.Add(pnlFilterBar, 0, 1);
            tlpRoot.Controls.Add(flpStatCards, 0, 2);
            tlpRoot.Controls.Add(tblContent, 0, 3);
            tlpRoot.Controls.Add(tlpFooter, 0, 4);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 5;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 106F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpRoot.Size = new Size(1260, 840);
            tlpRoot.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblDashboardTitle);
            pnlHeader.Controls.Add(lblDashboardDate);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20, 0, 20, 0);
            pnlHeader.Size = new Size(1260, 68);
            pnlHeader.TabIndex = 0;
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.AutoSize = true;
            lblDashboardTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblDashboardTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblDashboardTitle.Location = new Point(18, 11);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(739, 35);
            lblDashboardTitle.TabIndex = 0;
            lblDashboardTitle.Text = "TỔNG QUAN ĐIỀU HÀNH & PHÂN TÍCH DOANH THU (QUẢN LÝ)";
            // 
            // lblDashboardDate
            // 
            lblDashboardDate.AutoSize = true;
            lblDashboardDate.Font = new Font("Segoe UI", 8.8F);
            lblDashboardDate.ForeColor = Color.FromArgb(100, 116, 139);
            lblDashboardDate.Location = new Point(20, 42);
            lblDashboardDate.Name = "lblDashboardDate";
            lblDashboardDate.Size = new Size(466, 20);
            lblDashboardDate.TabIndex = 1;
            lblDashboardDate.Text = "Thống kê biểu đồ thời gian thực dựa trên dữ liệu giao dịch vé thực tế";
            // 
            // flpFilterActions
            // 
            flpFilterActions.AutoSize = true;
            flpFilterActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpFilterActions.Controls.Add(btnPrintPreview);
            flpFilterActions.Controls.Add(btnExportPdf);
            flpFilterActions.Controls.Add(btnToggleMode);
            flpFilterActions.FlowDirection = FlowDirection.LeftToRight;
            flpFilterActions.Location = new Point(828, 8);
            flpFilterActions.Margin = new Padding(4, 0, 0, 4);
            flpFilterActions.Name = "flpFilterActions";
            flpFilterActions.Size = new Size(512, 38);
            flpFilterActions.TabIndex = 8;
            flpFilterActions.WrapContents = false;
            // 
            // pnlFilterBar
            // 
            pnlFilterBar.AutoSize = true;
            pnlFilterBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlFilterBar.BackColor = Color.White;
            pnlFilterBar.Controls.Add(lblFilterRange);
            pnlFilterBar.Controls.Add(cboDateFilter);
            pnlFilterBar.Controls.Add(lblFromDate);
            pnlFilterBar.Controls.Add(dtpFromDate);
            pnlFilterBar.Controls.Add(lblToDate);
            pnlFilterBar.Controls.Add(dtpToDate);
            pnlFilterBar.Controls.Add(btnApplyFilter);
            pnlFilterBar.Controls.Add(btnRefresh);
            pnlFilterBar.Controls.Add(flpFilterActions);
            pnlFilterBar.Dock = DockStyle.Fill;
            pnlFilterBar.Location = new Point(0, 68);
            pnlFilterBar.Margin = new Padding(0);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Padding = new Padding(18, 8, 18, 6);
            pnlFilterBar.Size = new Size(1260, 96);
            pnlFilterBar.TabIndex = 1;
            pnlFilterBar.WrapContents = true;
            // 
            // lblFilterRange
            // 
            lblFilterRange.AutoSize = true;
            lblFilterRange.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFilterRange.ForeColor = Color.FromArgb(51, 65, 85);
            lblFilterRange.Location = new Point(0, 9);
            lblFilterRange.Margin = new Padding(0, 9, 6, 4);
            lblFilterRange.Name = "lblFilterRange";
            lblFilterRange.Size = new Size(133, 20);
            lblFilterRange.TabIndex = 0;
            lblFilterRange.Text = "Mốc thời gian lọc:";
            // 
            // cboDateFilter
            // 
            cboDateFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDateFilter.Font = new Font("Segoe UI", 9F);
            cboDateFilter.FormattingEnabled = true;
            cboDateFilter.Items.AddRange(new object[] { "7 ngày gần nhất", "30 ngày gần nhất", "Tháng này", "Tùy chọn ngày" });
            cboDateFilter.Location = new Point(139, 5);
            cboDateFilter.Margin = new Padding(0, 5, 8, 4);
            cboDateFilter.Name = "cboDateFilter";
            cboDateFilter.Size = new Size(140, 28);
            cboDateFilter.TabIndex = 1;
            // 
            // lblFromDate
            // 
            lblFromDate.AutoSize = true;
            lblFromDate.Font = new Font("Segoe UI", 9F);
            lblFromDate.ForeColor = Color.FromArgb(100, 116, 139);
            lblFromDate.Location = new Point(287, 9);
            lblFromDate.Margin = new Padding(0, 9, 4, 4);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Size = new Size(29, 20);
            lblFromDate.TabIndex = 2;
            lblFromDate.Text = "Từ:";
            // 
            // dtpFromDate
            // 
            dtpFromDate.CustomFormat = "dd/MM/yyyy";
            dtpFromDate.Font = new Font("Segoe UI", 9F);
            dtpFromDate.Format = DateTimePickerFormat.Custom;
            dtpFromDate.Location = new Point(320, 5);
            dtpFromDate.Margin = new Padding(0, 5, 8, 4);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(112, 27);
            dtpFromDate.TabIndex = 3;
            // 
            // lblToDate
            // 
            lblToDate.AutoSize = true;
            lblToDate.Font = new Font("Segoe UI", 9F);
            lblToDate.ForeColor = Color.FromArgb(100, 116, 139);
            lblToDate.Location = new Point(440, 9);
            lblToDate.Margin = new Padding(0, 9, 4, 4);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(39, 20);
            lblToDate.TabIndex = 4;
            lblToDate.Text = "Đến:";
            // 
            // dtpToDate
            // 
            dtpToDate.CustomFormat = "dd/MM/yyyy";
            dtpToDate.Font = new Font("Segoe UI", 9F);
            dtpToDate.Format = DateTimePickerFormat.Custom;
            dtpToDate.Location = new Point(483, 5);
            dtpToDate.Margin = new Padding(0, 5, 8, 4);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(112, 27);
            dtpToDate.TabIndex = 5;
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.BackColor = Color.FromArgb(234, 88, 12);
            btnApplyFilter.Cursor = Cursors.Hand;
            btnApplyFilter.FlatAppearance.BorderSize = 0;
            btnApplyFilter.FlatStyle = FlatStyle.Flat;
            btnApplyFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnApplyFilter.ForeColor = Color.White;
            btnApplyFilter.IconChar = FontAwesome.Sharp.IconChar.Filter;
            btnApplyFilter.IconColor = Color.White;
            btnApplyFilter.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnApplyFilter.IconSize = 18;
            btnApplyFilter.Location = new Point(603, 0);
            btnApplyFilter.Margin = new Padding(0, 0, 6, 4);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Padding = new Padding(8, 0, 10, 0);
            btnApplyFilter.Size = new Size(88, 38);
            btnApplyFilter.TabIndex = 6;
            btnApplyFilter.Text = " Lọc";
            btnApplyFilter.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnApplyFilter.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(71, 85, 105);
            btnRefresh.IconChar = FontAwesome.Sharp.IconChar.SyncAlt;
            btnRefresh.IconColor = Color.FromArgb(71, 85, 105);
            btnRefresh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnRefresh.IconSize = 18;
            btnRefresh.Location = new Point(697, 0);
            btnRefresh.Margin = new Padding(0, 0, 6, 4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new Padding(8, 0, 10, 0);
            btnRefresh.Size = new Size(112, 38);
            btnRefresh.TabIndex = 7;
            btnRefresh.Text = " Làm mới";
            btnRefresh.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnPrintPreview
            // 
            btnPrintPreview.BackColor = Color.White;
            btnPrintPreview.Cursor = Cursors.Hand;
            btnPrintPreview.FlatAppearance.BorderColor = Color.FromArgb(253, 186, 116);
            btnPrintPreview.FlatStyle = FlatStyle.Flat;
            btnPrintPreview.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrintPreview.ForeColor = Color.FromArgb(234, 88, 12);
            btnPrintPreview.IconChar = FontAwesome.Sharp.IconChar.Print;
            btnPrintPreview.IconColor = Color.FromArgb(234, 88, 12);
            btnPrintPreview.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnPrintPreview.IconSize = 18;
            btnPrintPreview.Location = new Point(0, 0);
            btnPrintPreview.Margin = new Padding(0, 0, 6, 0);
            btnPrintPreview.Name = "btnPrintPreview";
            btnPrintPreview.Padding = new Padding(8, 0, 10, 0);
            btnPrintPreview.Size = new Size(162, 38);
            btnPrintPreview.TabIndex = 8;
            btnPrintPreview.Text = " Xem trước khi in";
            btnPrintPreview.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPrintPreview.UseVisualStyleBackColor = false;
            // 
            // btnExportPdf
            // 
            btnExportPdf.BackColor = Color.White;
            btnExportPdf.Cursor = Cursors.Hand;
            btnExportPdf.FlatAppearance.BorderColor = Color.FromArgb(253, 186, 116);
            btnExportPdf.FlatStyle = FlatStyle.Flat;
            btnExportPdf.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportPdf.ForeColor = Color.FromArgb(234, 88, 12);
            btnExportPdf.IconChar = FontAwesome.Sharp.IconChar.FilePdf;
            btnExportPdf.IconColor = Color.FromArgb(234, 88, 12);
            btnExportPdf.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnExportPdf.IconSize = 18;
            btnExportPdf.Location = new Point(168, 0);
            btnExportPdf.Margin = new Padding(0, 0, 6, 0);
            btnExportPdf.Name = "btnExportPdf";
            btnExportPdf.Padding = new Padding(8, 0, 10, 0);
            btnExportPdf.Size = new Size(88, 38);
            btnExportPdf.TabIndex = 9;
            btnExportPdf.Text = " PDF";
            btnExportPdf.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnExportPdf.UseVisualStyleBackColor = false;
            // 
            // btnToggleMode
            // 
            btnToggleMode.BackColor = Color.White;
            btnToggleMode.Cursor = Cursors.Hand;
            btnToggleMode.FlatAppearance.BorderColor = Color.FromArgb(253, 186, 116);
            btnToggleMode.FlatStyle = FlatStyle.Flat;
            btnToggleMode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnToggleMode.ForeColor = Color.FromArgb(234, 88, 12);
            btnToggleMode.IconChar = FontAwesome.Sharp.IconChar.ChartLine;
            btnToggleMode.IconColor = Color.FromArgb(234, 88, 12);
            btnToggleMode.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToggleMode.IconSize = 18;
            btnToggleMode.Location = new Point(262, 0);
            btnToggleMode.Margin = new Padding(0);
            btnToggleMode.Name = "btnToggleMode";
            btnToggleMode.Padding = new Padding(8, 0, 10, 0);
            btnToggleMode.Size = new Size(250, 38);
            btnToggleMode.TabIndex = 10;
            btnToggleMode.Text = " Chế độ: LiveCharts2 (Hiện đại)";
            btnToggleMode.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnToggleMode.UseVisualStyleBackColor = false;
            // 
            // flpStatCards
            // 
            flpStatCards.AutoScroll = true;
            flpStatCards.BackColor = Color.FromArgb(248, 250, 252);
            flpStatCards.Controls.Add(pnlCardRevenue);
            flpStatCards.Controls.Add(pnlCardTickets);
            flpStatCards.Controls.Add(pnlCardRoutes);
            flpStatCards.Controls.Add(pnlCardVehicles);
            flpStatCards.Dock = DockStyle.Fill;
            flpStatCards.Location = new Point(0, 124);
            flpStatCards.Margin = new Padding(0);
            flpStatCards.Name = "flpStatCards";
            flpStatCards.Padding = new Padding(18, 8, 18, 6);
            flpStatCards.Size = new Size(1260, 106);
            flpStatCards.TabIndex = 2;
            flpStatCards.WrapContents = false;
            // 
            // pnlCardRevenue
            // 
            pnlCardRevenue.BackColor = Color.White;
            pnlCardRevenue.Controls.Add(pnlCardRevenueBar);
            pnlCardRevenue.Controls.Add(picCardRevenue);
            pnlCardRevenue.Controls.Add(lblCardRevenueTitle);
            pnlCardRevenue.Controls.Add(lblStatRevenue);
            pnlCardRevenue.Controls.Add(lblCardRevenueSub);
            pnlCardRevenue.Location = new Point(21, 11);
            pnlCardRevenue.Margin = new Padding(3, 3, 17, 3);
            pnlCardRevenue.Name = "pnlCardRevenue";
            pnlCardRevenue.Size = new Size(288, 84);
            pnlCardRevenue.TabIndex = 0;
            // 
            // pnlCardRevenueBar
            // 
            pnlCardRevenueBar.BackColor = Color.FromArgb(16, 185, 129);
            pnlCardRevenueBar.Dock = DockStyle.Left;
            pnlCardRevenueBar.Location = new Point(0, 0);
            pnlCardRevenueBar.Name = "pnlCardRevenueBar";
            pnlCardRevenueBar.Size = new Size(5, 84);
            pnlCardRevenueBar.TabIndex = 0;
            // 
            // picCardRevenue
            // 
            picCardRevenue.BackColor = Color.FromArgb(236, 253, 245);
            picCardRevenue.ForeColor = Color.FromArgb(16, 185, 129);
            picCardRevenue.IconChar = FontAwesome.Sharp.IconChar.MoneyBillWave;
            picCardRevenue.IconColor = Color.FromArgb(16, 185, 129);
            picCardRevenue.IconFont = FontAwesome.Sharp.IconFont.Auto;
            picCardRevenue.IconSize = 38;
            picCardRevenue.Location = new Point(14, 24);
            picCardRevenue.Name = "picCardRevenue";
            picCardRevenue.Padding = new Padding(4);
            picCardRevenue.Size = new Size(38, 38);
            picCardRevenue.TabIndex = 1;
            picCardRevenue.TabStop = false;
            // 
            // lblCardRevenueTitle
            // 
            lblCardRevenueTitle.AutoSize = true;
            lblCardRevenueTitle.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
            lblCardRevenueTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardRevenueTitle.Location = new Point(58, 12);
            lblCardRevenueTitle.Name = "lblCardRevenueTitle";
            lblCardRevenueTitle.Size = new Size(157, 19);
            lblCardRevenueTitle.TabIndex = 2;
            lblCardRevenueTitle.Text = "DOANH THU THỰC TẾ";
            // 
            // lblStatRevenue
            // 
            lblStatRevenue.AutoSize = true;
            lblStatRevenue.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblStatRevenue.ForeColor = Color.FromArgb(16, 185, 129);
            lblStatRevenue.Location = new Point(56, 31);
            lblStatRevenue.Name = "lblStatRevenue";
            lblStatRevenue.Size = new Size(83, 31);
            lblStatRevenue.TabIndex = 3;
            lblStatRevenue.Text = "0 VNĐ";
            // 
            // lblCardRevenueSub
            // 
            lblCardRevenueSub.AutoSize = true;
            lblCardRevenueSub.Font = new Font("Segoe UI", 7.8F);
            lblCardRevenueSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblCardRevenueSub.Location = new Point(58, 62);
            lblCardRevenueSub.Name = "lblCardRevenueSub";
            lblCardRevenueSub.Size = new Size(162, 17);
            lblCardRevenueSub.TabIndex = 4;
            lblCardRevenueSub.Text = "Từ vé đã thanh toán";
            // 
            // pnlCardTickets
            // 
            pnlCardTickets.BackColor = Color.White;
            pnlCardTickets.Controls.Add(pnlCardTicketsBar);
            pnlCardTickets.Controls.Add(picCardTickets);
            pnlCardTickets.Controls.Add(lblCardTicketsTitle);
            pnlCardTickets.Controls.Add(lblStatTickets);
            pnlCardTickets.Controls.Add(lblCardTicketsSub);
            pnlCardTickets.Location = new Point(329, 11);
            pnlCardTickets.Margin = new Padding(3, 3, 17, 3);
            pnlCardTickets.Name = "pnlCardTickets";
            pnlCardTickets.Size = new Size(288, 84);
            pnlCardTickets.TabIndex = 1;
            // 
            // pnlCardTicketsBar
            // 
            pnlCardTicketsBar.BackColor = Color.FromArgb(234, 88, 12);
            pnlCardTicketsBar.Dock = DockStyle.Left;
            pnlCardTicketsBar.Location = new Point(0, 0);
            pnlCardTicketsBar.Name = "pnlCardTicketsBar";
            pnlCardTicketsBar.Size = new Size(5, 84);
            pnlCardTicketsBar.TabIndex = 0;
            // 
            // picCardTickets
            // 
            picCardTickets.BackColor = Color.FromArgb(255, 247, 237);
            picCardTickets.ForeColor = Color.FromArgb(234, 88, 12);
            picCardTickets.IconChar = FontAwesome.Sharp.IconChar.Ticket;
            picCardTickets.IconColor = Color.FromArgb(234, 88, 12);
            picCardTickets.IconFont = FontAwesome.Sharp.IconFont.Auto;
            picCardTickets.IconSize = 38;
            picCardTickets.Location = new Point(14, 24);
            picCardTickets.Name = "picCardTickets";
            picCardTickets.Padding = new Padding(4);
            picCardTickets.Size = new Size(38, 38);
            picCardTickets.TabIndex = 1;
            picCardTickets.TabStop = false;
            // 
            // lblCardTicketsTitle
            // 
            lblCardTicketsTitle.AutoSize = true;
            lblCardTicketsTitle.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
            lblCardTicketsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardTicketsTitle.Location = new Point(58, 12);
            lblCardTicketsTitle.Name = "lblCardTicketsTitle";
            lblCardTicketsTitle.Size = new Size(127, 19);
            lblCardTicketsTitle.TabIndex = 2;
            lblCardTicketsTitle.Text = "TỔNG VÉ ĐÃ BÁN";
            // 
            // lblStatTickets
            // 
            lblStatTickets.AutoSize = true;
            lblStatTickets.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblStatTickets.ForeColor = Color.FromArgb(234, 88, 12);
            lblStatTickets.Location = new Point(56, 31);
            lblStatTickets.Name = "lblStatTickets";
            lblStatTickets.Size = new Size(57, 31);
            lblStatTickets.TabIndex = 3;
            lblStatTickets.Text = "0 vé";
            // 
            // lblCardTicketsSub
            // 
            lblCardTicketsSub.AutoSize = true;
            lblCardTicketsSub.Font = new Font("Segoe UI", 7.8F);
            lblCardTicketsSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblCardTicketsSub.Location = new Point(58, 62);
            lblCardTicketsSub.Name = "lblCardTicketsSub";
            lblCardTicketsSub.Size = new Size(158, 17);
            lblCardTicketsSub.TabIndex = 4;
            lblCardTicketsSub.Text = "Giao dịch bán thành công";
            // 
            // pnlCardRoutes
            // 
            pnlCardRoutes.BackColor = Color.White;
            pnlCardRoutes.Controls.Add(pnlCardRoutesBar);
            pnlCardRoutes.Controls.Add(picCardRoutes);
            pnlCardRoutes.Controls.Add(lblCardRoutesTitle);
            pnlCardRoutes.Controls.Add(lblStatRoutes);
            pnlCardRoutes.Controls.Add(lblCardRoutesSub);
            pnlCardRoutes.Location = new Point(637, 11);
            pnlCardRoutes.Margin = new Padding(3, 3, 17, 3);
            pnlCardRoutes.Name = "pnlCardRoutes";
            pnlCardRoutes.Size = new Size(288, 84);
            pnlCardRoutes.TabIndex = 2;
            // 
            // pnlCardRoutesBar
            // 
            pnlCardRoutesBar.BackColor = Color.FromArgb(139, 92, 246);
            pnlCardRoutesBar.Dock = DockStyle.Left;
            pnlCardRoutesBar.Location = new Point(0, 0);
            pnlCardRoutesBar.Name = "pnlCardRoutesBar";
            pnlCardRoutesBar.Size = new Size(5, 84);
            pnlCardRoutesBar.TabIndex = 0;
            // 
            // picCardRoutes
            // 
            picCardRoutes.BackColor = Color.FromArgb(245, 243, 255);
            picCardRoutes.ForeColor = Color.FromArgb(139, 92, 246);
            picCardRoutes.IconChar = FontAwesome.Sharp.IconChar.Route;
            picCardRoutes.IconColor = Color.FromArgb(139, 92, 246);
            picCardRoutes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            picCardRoutes.IconSize = 38;
            picCardRoutes.Location = new Point(14, 24);
            picCardRoutes.Name = "picCardRoutes";
            picCardRoutes.Padding = new Padding(4);
            picCardRoutes.Size = new Size(38, 38);
            picCardRoutes.TabIndex = 1;
            picCardRoutes.TabStop = false;
            // 
            // lblCardRoutesTitle
            // 
            lblCardRoutesTitle.AutoSize = true;
            lblCardRoutesTitle.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
            lblCardRoutesTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardRoutesTitle.Location = new Point(58, 12);
            lblCardRoutesTitle.Name = "lblCardRoutesTitle";
            lblCardRoutesTitle.Size = new Size(134, 19);
            lblCardRoutesTitle.TabIndex = 2;
            lblCardRoutesTitle.Text = "TUYẾN KHAI THÁC";
            // 
            // lblStatRoutes
            // 
            lblStatRoutes.AutoSize = true;
            lblStatRoutes.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblStatRoutes.ForeColor = Color.FromArgb(139, 92, 246);
            lblStatRoutes.Location = new Point(56, 31);
            lblStatRoutes.Name = "lblStatRoutes";
            lblStatRoutes.Size = new Size(94, 31);
            lblStatRoutes.TabIndex = 3;
            lblStatRoutes.Text = "0 tuyến";
            // 
            // lblCardRoutesSub
            // 
            lblCardRoutesSub.AutoSize = true;
            lblCardRoutesSub.Font = new Font("Segoe UI", 7.8F);
            lblCardRoutesSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblCardRoutesSub.Location = new Point(58, 62);
            lblCardRoutesSub.Name = "lblCardRoutesSub";
            lblCardRoutesSub.Size = new Size(151, 17);
            lblCardRoutesSub.TabIndex = 4;
            lblCardRoutesSub.Text = "Lộ trình đang hoạt động";
            // 
            // pnlCardVehicles
            // 
            pnlCardVehicles.BackColor = Color.White;
            pnlCardVehicles.Controls.Add(pnlCardVehiclesBar);
            pnlCardVehicles.Controls.Add(picCardVehicles);
            pnlCardVehicles.Controls.Add(lblCardVehiclesTitle);
            pnlCardVehicles.Controls.Add(lblStatVehicles);
            pnlCardVehicles.Controls.Add(lblCardVehiclesSub);
            pnlCardVehicles.Location = new Point(945, 11);
            pnlCardVehicles.Margin = new Padding(3, 3, 17, 3);
            pnlCardVehicles.Name = "pnlCardVehicles";
            pnlCardVehicles.Size = new Size(288, 84);
            pnlCardVehicles.TabIndex = 3;
            // 
            // pnlCardVehiclesBar
            // 
            pnlCardVehiclesBar.BackColor = Color.FromArgb(245, 158, 11);
            pnlCardVehiclesBar.Dock = DockStyle.Left;
            pnlCardVehiclesBar.Location = new Point(0, 0);
            pnlCardVehiclesBar.Name = "pnlCardVehiclesBar";
            pnlCardVehiclesBar.Size = new Size(5, 84);
            pnlCardVehiclesBar.TabIndex = 0;
            // 
            // picCardVehicles
            // 
            picCardVehicles.BackColor = Color.FromArgb(254, 243, 199);
            picCardVehicles.ForeColor = Color.FromArgb(245, 158, 11);
            picCardVehicles.IconChar = FontAwesome.Sharp.IconChar.Bus;
            picCardVehicles.IconColor = Color.FromArgb(245, 158, 11);
            picCardVehicles.IconFont = FontAwesome.Sharp.IconFont.Auto;
            picCardVehicles.IconSize = 38;
            picCardVehicles.Location = new Point(14, 24);
            picCardVehicles.Name = "picCardVehicles";
            picCardVehicles.Padding = new Padding(4);
            picCardVehicles.Size = new Size(38, 38);
            picCardVehicles.TabIndex = 1;
            picCardVehicles.TabStop = false;
            // 
            // lblCardVehiclesTitle
            // 
            lblCardVehiclesTitle.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
            lblCardVehiclesTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardVehiclesTitle.Location = new Point(58, 12);
            lblCardVehiclesTitle.Name = "lblCardVehiclesTitle";
            lblCardVehiclesTitle.Size = new Size(215, 19);
            lblCardVehiclesTitle.TabIndex = 2;
            lblCardVehiclesTitle.Text = "PHƯƠNG TIỆN SẴN SÀNG";
            // 
            // lblStatVehicles
            // 
            lblStatVehicles.AutoSize = true;
            lblStatVehicles.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblStatVehicles.ForeColor = Color.FromArgb(245, 158, 11);
            lblStatVehicles.Location = new Point(56, 31);
            lblStatVehicles.Name = "lblStatVehicles";
            lblStatVehicles.Size = new Size(58, 31);
            lblStatVehicles.TabIndex = 3;
            lblStatVehicles.Text = "0 xe";
            // 
            // lblCardVehiclesSub
            // 
            lblCardVehiclesSub.AutoSize = true;
            lblCardVehiclesSub.Font = new Font("Segoe UI", 7.8F);
            lblCardVehiclesSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblCardVehiclesSub.Location = new Point(58, 62);
            lblCardVehiclesSub.Name = "lblCardVehiclesSub";
            lblCardVehiclesSub.Size = new Size(155, 17);
            lblCardVehiclesSub.TabIndex = 4;
            lblCardVehiclesSub.Text = "Đang vận hành & sẵn sàng";
            // 
            // tblContent
            // 
            tblContent.BackColor = Color.Transparent;
            tblContent.ColumnCount = 1;
            tblContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblContent.Controls.Add(tblCharts, 0, 0);
            tblContent.Controls.Add(pnlTableWrap, 0, 1);
            tblContent.Dock = DockStyle.Fill;
            tblContent.Location = new Point(0, 230);
            tblContent.Margin = new Padding(0);
            tblContent.Name = "tblContent";
            tblContent.Padding = new Padding(20, 6, 20, 6);
            tblContent.RowCount = 2;
            tblContent.RowStyles.Add(new RowStyle(SizeType.Percent, 64F));
            tblContent.RowStyles.Add(new RowStyle(SizeType.Percent, 36F));
            tblContent.Size = new Size(1260, 576);
            tblContent.TabIndex = 3;
            // 
            // tblCharts
            // 
            tblCharts.BackColor = Color.Transparent;
            tblCharts.ColumnCount = 2;
            tblCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblCharts.Controls.Add(pnlTimeChartWrap, 0, 0);
            tblCharts.Controls.Add(pnlRouteChartWrap, 1, 0);
            tblCharts.Dock = DockStyle.Fill;
            tblCharts.Location = new Point(20, 6);
            tblCharts.Margin = new Padding(0, 0, 0, 8);
            tblCharts.Name = "tblCharts";
            tblCharts.RowCount = 1;
            tblCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblCharts.Size = new Size(1220, 352);
            tblCharts.TabIndex = 0;
            // 
            // pnlTimeChartWrap
            // 
            pnlTimeChartWrap.BackColor = Color.White;
            pnlTimeChartWrap.Controls.Add(btnExportTimeChart);
            pnlTimeChartWrap.Controls.Add(lblTimeChartTitle);
            pnlTimeChartWrap.Controls.Add(lblTimeChartSub);
            pnlTimeChartWrap.Controls.Add(pnlTimeChartContainer);
            pnlTimeChartWrap.Dock = DockStyle.Fill;
            pnlTimeChartWrap.Location = new Point(0, 0);
            pnlTimeChartWrap.Margin = new Padding(0, 0, 8, 0);
            pnlTimeChartWrap.Name = "pnlTimeChartWrap";
            pnlTimeChartWrap.Padding = new Padding(16, 58, 16, 12);
            pnlTimeChartWrap.Size = new Size(724, 352);
            pnlTimeChartWrap.TabIndex = 0;
            // 
            // lblTimeChartTitle
            // 
            lblTimeChartTitle.AutoSize = true;
            lblTimeChartTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTimeChartTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTimeChartTitle.Location = new Point(14, 10);
            lblTimeChartTitle.Name = "lblTimeChartTitle";
            lblTimeChartTitle.Size = new Size(421, 25);
            lblTimeChartTitle.TabIndex = 0;
            lblTimeChartTitle.Text = "DOANH THU & SẢN LƯỢNG VÉ THEO THỜI GIAN";
            // 
            // lblTimeChartSub
            // 
            lblTimeChartSub.AutoSize = true;
            lblTimeChartSub.Font = new Font("Segoe UI", 8.2F);
            lblTimeChartSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblTimeChartSub.Location = new Point(15, 34);
            lblTimeChartSub.Name = "lblTimeChartSub";
            lblTimeChartSub.Size = new Size(404, 19);
            lblTimeChartSub.TabIndex = 1;
            lblTimeChartSub.Text = "Biểu đồ cột doanh số (VNĐ) kết hợp đường số vé bán theo ngày";
            // 
            // btnExportTimeChart
            // 
            btnExportTimeChart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportTimeChart.BackColor = Color.White;
            btnExportTimeChart.Cursor = Cursors.Hand;
            btnExportTimeChart.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnExportTimeChart.FlatStyle = FlatStyle.Flat;
            btnExportTimeChart.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnExportTimeChart.ForeColor = Color.FromArgb(71, 85, 105);
            btnExportTimeChart.IconChar = FontAwesome.Sharp.IconChar.FileImage;
            btnExportTimeChart.IconColor = Color.FromArgb(71, 85, 105);
            btnExportTimeChart.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnExportTimeChart.IconSize = 15;
            btnExportTimeChart.Location = new Point(566, 8);
            btnExportTimeChart.Name = "btnExportTimeChart";
            btnExportTimeChart.Size = new Size(142, 28);
            btnExportTimeChart.TabIndex = 3;
            btnExportTimeChart.Text = " Xuất ảnh PNG";
            btnExportTimeChart.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnExportTimeChart.UseVisualStyleBackColor = false;
            // 
            // pnlTimeChartContainer
            // 
            pnlTimeChartContainer.BackColor = Color.White;
            pnlTimeChartContainer.Controls.Add(cartesianChartTime);
            pnlTimeChartContainer.Controls.Add(pnlTimeChartGdi);
            pnlTimeChartContainer.Dock = DockStyle.Fill;
            pnlTimeChartContainer.Location = new Point(16, 58);
            pnlTimeChartContainer.Name = "pnlTimeChartContainer";
            pnlTimeChartContainer.Size = new Size(692, 282);
            pnlTimeChartContainer.TabIndex = 2;
            // 
            // cartesianChartTime
            // 
            cartesianChartTime.Dock = DockStyle.Fill;
            cartesianChartTime.Location = new Point(0, 0);
            cartesianChartTime.Name = "cartesianChartTime";
            cartesianChartTime.Size = new Size(692, 282);
            cartesianChartTime.TabIndex = 0;
            // 
            // pnlTimeChartGdi
            // 
            pnlTimeChartGdi.BackColor = Color.White;
            pnlTimeChartGdi.Dock = DockStyle.Fill;
            pnlTimeChartGdi.Location = new Point(0, 0);
            pnlTimeChartGdi.Name = "pnlTimeChartGdi";
            pnlTimeChartGdi.Size = new Size(692, 282);
            pnlTimeChartGdi.TabIndex = 1;
            pnlTimeChartGdi.Visible = false;
            // 
            // pnlRouteChartWrap
            // 
            pnlRouteChartWrap.BackColor = Color.White;
            pnlRouteChartWrap.Controls.Add(btnExportRouteChart);
            pnlRouteChartWrap.Controls.Add(lblRouteChartTitle);
            pnlRouteChartWrap.Controls.Add(lblRouteChartSub);
            pnlRouteChartWrap.Controls.Add(pnlRouteChartContainer);
            pnlRouteChartWrap.Dock = DockStyle.Fill;
            pnlRouteChartWrap.Location = new Point(732, 0);
            pnlRouteChartWrap.Margin = new Padding(0);
            pnlRouteChartWrap.Name = "pnlRouteChartWrap";
            pnlRouteChartWrap.Padding = new Padding(16, 58, 16, 12);
            pnlRouteChartWrap.Size = new Size(488, 352);
            pnlRouteChartWrap.TabIndex = 1;
            // 
            // lblRouteChartTitle
            // 
            lblRouteChartTitle.AutoSize = true;
            lblRouteChartTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblRouteChartTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblRouteChartTitle.Location = new Point(14, 10);
            lblRouteChartTitle.Name = "lblRouteChartTitle";
            lblRouteChartTitle.Size = new Size(340, 25);
            lblRouteChartTitle.TabIndex = 0;
            lblRouteChartTitle.Text = "CƠ CẤU DOANH THU THEO TUYẾN XE";
            // 
            // lblRouteChartSub
            // 
            lblRouteChartSub.AutoSize = true;
            lblRouteChartSub.Font = new Font("Segoe UI", 8.2F);
            lblRouteChartSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblRouteChartSub.Location = new Point(15, 34);
            lblRouteChartSub.Name = "lblRouteChartSub";
            lblRouteChartSub.Size = new Size(305, 19);
            lblRouteChartSub.TabIndex = 1;
            lblRouteChartSub.Text = "Tỷ trọng doanh số (%) giữa các lộ trình khai thác";
            // 
            // btnExportRouteChart
            // 
            btnExportRouteChart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportRouteChart.BackColor = Color.White;
            btnExportRouteChart.Cursor = Cursors.Hand;
            btnExportRouteChart.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnExportRouteChart.FlatStyle = FlatStyle.Flat;
            btnExportRouteChart.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnExportRouteChart.ForeColor = Color.FromArgb(71, 85, 105);
            btnExportRouteChart.IconChar = FontAwesome.Sharp.IconChar.FileImage;
            btnExportRouteChart.IconColor = Color.FromArgb(71, 85, 105);
            btnExportRouteChart.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnExportRouteChart.IconSize = 15;
            btnExportRouteChart.Location = new Point(330, 8);
            btnExportRouteChart.Name = "btnExportRouteChart";
            btnExportRouteChart.Size = new Size(142, 28);
            btnExportRouteChart.TabIndex = 3;
            btnExportRouteChart.Text = " Xuất ảnh PNG";
            btnExportRouteChart.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnExportRouteChart.UseVisualStyleBackColor = false;
            // 
            // pnlRouteChartContainer
            // 
            pnlRouteChartContainer.BackColor = Color.White;
            pnlRouteChartContainer.Controls.Add(pieChartRoutes);
            pnlRouteChartContainer.Controls.Add(pnlRouteChartGdi);
            pnlRouteChartContainer.Controls.Add(pnlRouteLegend);
            pnlRouteChartContainer.Dock = DockStyle.Fill;
            pnlRouteChartContainer.Location = new Point(16, 58);
            pnlRouteChartContainer.Name = "pnlRouteChartContainer";
            pnlRouteChartContainer.Size = new Size(456, 282);
            pnlRouteChartContainer.TabIndex = 2;
            // 
            // pieChartRoutes
            // 
            pieChartRoutes.Dock = DockStyle.Fill;
            pieChartRoutes.InitialRotation = 0D;
            pieChartRoutes.IsClockwise = true;
            pieChartRoutes.Location = new Point(0, 0);
            pieChartRoutes.MaxAngle = 360D;
            pieChartRoutes.MaxValue = null;
            pieChartRoutes.MinValue = 0D;
            pieChartRoutes.Name = "pieChartRoutes";
            pieChartRoutes.Size = new Size(456, 282);
            pieChartRoutes.TabIndex = 0;
            // 
            // pnlRouteChartGdi
            // 
            pnlRouteChartGdi.BackColor = Color.White;
            pnlRouteChartGdi.Dock = DockStyle.Fill;
            pnlRouteChartGdi.Location = new Point(0, 0);
            pnlRouteChartGdi.Name = "pnlRouteChartGdi";
            pnlRouteChartGdi.Size = new Size(456, 282);
            pnlRouteChartGdi.TabIndex = 1;
            pnlRouteChartGdi.Visible = false;
            // 
            // pnlRouteLegend
            // 
            pnlRouteLegend.BackColor = Color.White;
            pnlRouteLegend.Dock = DockStyle.Right;
            pnlRouteLegend.Location = new Point(256, 0);
            pnlRouteLegend.Name = "pnlRouteLegend";
            pnlRouteLegend.Size = new Size(200, 282);
            pnlRouteLegend.TabIndex = 2;
            // 
            // pnlTableWrap
            // 
            pnlTableWrap.BackColor = Color.White;
            pnlTableWrap.Controls.Add(dgvRecentTransactions);
            pnlTableWrap.Controls.Add(pnlTableHeader);
            pnlTableWrap.Dock = DockStyle.Fill;
            pnlTableWrap.Location = new Point(20, 366);
            pnlTableWrap.Margin = new Padding(0);
            pnlTableWrap.Name = "pnlTableWrap";
            pnlTableWrap.Padding = new Padding(14, 8, 14, 8);
            pnlTableWrap.Size = new Size(1220, 204);
            pnlTableWrap.TabIndex = 1;
            // 
            // dgvRecentTransactions
            // 
            dgvRecentTransactions.AllowUserToAddRows = false;
            dgvRecentTransactions.AllowUserToDeleteRows = false;
            dgvRecentTransactions.AllowUserToResizeRows = false;
            dgvRecentTransactions.AutoGenerateColumns = false;
            dgvRecentTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentTransactions.BackgroundColor = Color.White;
            dgvRecentTransactions.BorderStyle = BorderStyle.None;
            dgvRecentTransactions.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecentTransactions.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle1.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRecentTransactions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRecentTransactions.ColumnHeadersHeight = 32;
            dgvRecentTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRecentTransactions.Columns.AddRange(new DataGridViewColumn[] { colTicketCode, colCustomerName, colCustomerPhone, colRouteName, colVehiclePlate, colSeatNumber, colPrice, colDepartureTime, colPaymentStatus });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 8.8F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle4.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(255, 237, 213);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvRecentTransactions.DefaultCellStyle = dataGridViewCellStyle4;
            dgvRecentTransactions.Dock = DockStyle.Fill;
            dgvRecentTransactions.EnableHeadersVisualStyles = false;
            dgvRecentTransactions.GridColor = Color.FromArgb(241, 245, 249);
            dgvRecentTransactions.Location = new Point(14, 42);
            dgvRecentTransactions.MultiSelect = false;
            dgvRecentTransactions.Name = "dgvRecentTransactions";
            dgvRecentTransactions.ReadOnly = true;
            dgvRecentTransactions.RowHeadersVisible = false;
            dgvRecentTransactions.RowHeadersWidth = 51;
            dgvRecentTransactions.RowTemplate.Height = 28;
            dgvRecentTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentTransactions.Size = new Size(1192, 154);
            dgvRecentTransactions.TabIndex = 1;
            // 
            // colTicketCode
            // 
            colTicketCode.DataPropertyName = "TicketCode";
            colTicketCode.FillWeight = 11F;
            colTicketCode.HeaderText = "Mã vé";
            colTicketCode.MinimumWidth = 90;
            colTicketCode.Name = "colTicketCode";
            colTicketCode.ReadOnly = true;
            // 
            // colCustomerName
            // 
            colCustomerName.DataPropertyName = "CustomerName";
            colCustomerName.FillWeight = 15F;
            colCustomerName.HeaderText = "Hành khách";
            colCustomerName.MinimumWidth = 110;
            colCustomerName.Name = "colCustomerName";
            colCustomerName.ReadOnly = true;
            // 
            // colCustomerPhone
            // 
            colCustomerPhone.DataPropertyName = "CustomerPhone";
            colCustomerPhone.FillWeight = 11F;
            colCustomerPhone.HeaderText = "Số ĐT";
            colCustomerPhone.MinimumWidth = 85;
            colCustomerPhone.Name = "colCustomerPhone";
            colCustomerPhone.ReadOnly = true;
            // 
            // colRouteName
            // 
            colRouteName.DataPropertyName = "RouteName";
            colRouteName.FillWeight = 23F;
            colRouteName.HeaderText = "Lộ trình tuyến xe";
            colRouteName.MinimumWidth = 140;
            colRouteName.Name = "colRouteName";
            colRouteName.ReadOnly = true;
            // 
            // colVehiclePlate
            // 
            colVehiclePlate.DataPropertyName = "VehiclePlate";
            colVehiclePlate.FillWeight = 11F;
            colVehiclePlate.HeaderText = "Biển số xe";
            colVehiclePlate.MinimumWidth = 85;
            colVehiclePlate.Name = "colVehiclePlate";
            colVehiclePlate.ReadOnly = true;
            // 
            // colSeatNumber
            // 
            colSeatNumber.DataPropertyName = "SeatNumber";
            colSeatNumber.FillWeight = 7F;
            colSeatNumber.HeaderText = "Số ghế";
            colSeatNumber.MinimumWidth = 55;
            colSeatNumber.Name = "colSeatNumber";
            colSeatNumber.ReadOnly = true;
            // 
            // colPrice
            // 
            colPrice.DataPropertyName = "Price";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "#,##0 VNĐ";
            colPrice.DefaultCellStyle = dataGridViewCellStyle2;
            colPrice.FillWeight = 11F;
            colPrice.HeaderText = "Giá vé";
            colPrice.MinimumWidth = 90;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            // 
            // colDepartureTime
            // 
            colDepartureTime.DataPropertyName = "DepartureTime";
            dataGridViewCellStyle3.Format = "dd/MM/yyyy HH:mm";
            colDepartureTime.DefaultCellStyle = dataGridViewCellStyle3;
            colDepartureTime.FillWeight = 14F;
            colDepartureTime.HeaderText = "Giờ xuất bến";
            colDepartureTime.MinimumWidth = 105;
            colDepartureTime.Name = "colDepartureTime";
            colDepartureTime.ReadOnly = true;
            // 
            // colPaymentStatus
            // 
            colPaymentStatus.DataPropertyName = "PaymentStatus";
            colPaymentStatus.FillWeight = 10F;
            colPaymentStatus.HeaderText = "Thanh toán";
            colPaymentStatus.MinimumWidth = 75;
            colPaymentStatus.Name = "colPaymentStatus";
            colPaymentStatus.ReadOnly = true;
            // 
            // pnlTableHeader
            // 
            pnlTableHeader.Controls.Add(lblTableTitle);
            pnlTableHeader.Controls.Add(lblTableSub);
            pnlTableHeader.Dock = DockStyle.Top;
            pnlTableHeader.Location = new Point(14, 8);
            pnlTableHeader.Name = "pnlTableHeader";
            pnlTableHeader.Size = new Size(1192, 34);
            pnlTableHeader.TabIndex = 0;
            // 
            // lblTableTitle
            // 
            lblTableTitle.AutoSize = true;
            lblTableTitle.Font = new Font("Segoe UI", 9.8F, FontStyle.Bold);
            lblTableTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTableTitle.Location = new Point(0, 4);
            lblTableTitle.Name = "lblTableTitle";
            lblTableTitle.Size = new Size(525, 23);
            lblTableTitle.TabIndex = 0;
            lblTableTitle.Text = "GIAO DỊCH VÉ GẦN ĐÂY (DỮ LIỆU THỰC TẾ ĐỒNG BỘ TỪ CSDL)";
            // 
            // lblTableSub
            // 
            lblTableSub.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTableSub.AutoSize = true;
            lblTableSub.Font = new Font("Segoe UI", 8.2F);
            lblTableSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblTableSub.Location = new Point(750, 8);
            lblTableSub.Name = "lblTableSub";
            lblTableSub.Size = new Size(454, 19);
            lblTableSub.TabIndex = 1;
            lblTableSub.Text = "Minh chứng số liệu biểu đồ được truy vấn trực tiếp từ bảng Tickets CSDL";
            // 
            // tlpFooter
            // 
            tlpFooter.BackColor = Color.White;
            tlpFooter.ColumnCount = 3;
            tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            tlpFooter.Controls.Add(lblFooterStatus, 0, 0);
            tlpFooter.Controls.Add(lblFooterRecords, 1, 0);
            tlpFooter.Controls.Add(lblFooterTime, 2, 0);
            tlpFooter.Dock = DockStyle.Fill;
            tlpFooter.Location = new Point(0, 806);
            tlpFooter.Margin = new Padding(0);
            tlpFooter.Name = "tlpFooter";
            tlpFooter.Padding = new Padding(20, 0, 20, 0);
            tlpFooter.RowCount = 1;
            tlpFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpFooter.Size = new Size(1260, 34);
            tlpFooter.TabIndex = 4;
            // 
            // lblFooterStatus
            // 
            lblFooterStatus.AutoEllipsis = true;
            lblFooterStatus.Dock = DockStyle.Fill;
            lblFooterStatus.Font = new Font("Segoe UI", 8.5F);
            lblFooterStatus.ForeColor = Color.FromArgb(16, 185, 129);
            lblFooterStatus.Name = "lblFooterStatus";
            lblFooterStatus.TabIndex = 0;
            lblFooterStatus.Text = "● Hệ thống sẵn sàng · Đã kết nối CSDL";
            lblFooterStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblFooterRecords
            // 
            lblFooterRecords.AutoEllipsis = true;
            lblFooterRecords.Dock = DockStyle.Fill;
            lblFooterRecords.Font = new Font("Segoe UI", 8.5F);
            lblFooterRecords.ForeColor = Color.FromArgb(100, 116, 139);
            lblFooterRecords.Name = "lblFooterRecords";
            lblFooterRecords.TabIndex = 1;
            lblFooterRecords.Text = "Đang hiển thị 10 giao dịch gần nhất";
            lblFooterRecords.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFooterTime
            // 
            lblFooterTime.AutoEllipsis = true;
            lblFooterTime.Dock = DockStyle.Fill;
            lblFooterTime.Font = new Font("Segoe UI", 8.5F);
            lblFooterTime.ForeColor = Color.FromArgb(100, 116, 139);
            lblFooterTime.Name = "lblFooterTime";
            lblFooterTime.TabIndex = 2;
            lblFooterTime.Text = "17/10/2026 10:30:00";
            lblFooterTime.TextAlign = ContentAlignment.MiddleRight;
            // 
            // UcDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9F);
            Name = "UcDashboard";
            Size = new Size(1260, 840);
            tlpRoot.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            flpFilterActions.ResumeLayout(false);
            flpFilterActions.PerformLayout();
            pnlFilterBar.ResumeLayout(false);
            pnlFilterBar.PerformLayout();
            flpStatCards.ResumeLayout(false);
            pnlCardRevenue.ResumeLayout(false);
            pnlCardRevenue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCardRevenue).EndInit();
            pnlCardTickets.ResumeLayout(false);
            pnlCardTickets.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCardTickets).EndInit();
            pnlCardRoutes.ResumeLayout(false);
            pnlCardRoutes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCardRoutes).EndInit();
            pnlCardVehicles.ResumeLayout(false);
            pnlCardVehicles.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCardVehicles).EndInit();
            tblContent.ResumeLayout(false);
            tblCharts.ResumeLayout(false);
            pnlTimeChartWrap.ResumeLayout(false);
            pnlTimeChartWrap.PerformLayout();
            pnlTimeChartContainer.ResumeLayout(false);
            pnlRouteChartWrap.ResumeLayout(false);
            pnlRouteChartWrap.PerformLayout();
            pnlRouteChartContainer.ResumeLayout(false);
            pnlTableWrap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecentTransactions).EndInit();
            pnlTableHeader.ResumeLayout(false);
            pnlTableHeader.PerformLayout();
            tlpFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}
