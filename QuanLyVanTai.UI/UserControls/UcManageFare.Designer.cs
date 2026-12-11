namespace QuanLyVanTai.UI.UserControls
{
    partial class UcManageFare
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblHeaderTitle = new Label();
            pnlStats = new Panel();
            pnlToolbar = new Panel();
            flpActionsRight = new FlowLayoutPanel();
            btnRefresh = new FontAwesome.Sharp.IconButton();
            btnExport = new FontAwesome.Sharp.IconButton();
            flpFilterLeft = new FlowLayoutPanel();
            lblSearch = new Label();
            txtKeyword = new TextBox();
            lblStatusFilter = new Label();
            cboStatusFilter = new ComboBox();
            splitMain = new SplitContainer();
            dgvFares = new DataGridView();
            pnlDetail = new Panel();
            lblFareNote = new Label();
            cboDetailStatus = new ComboBox();
            lblDetailStatus = new Label();
            txtPricePerKm = new TextBox();
            lblPricePerKm = new Label();
            numBasePrice = new NumericUpDown();
            lblBasePrice = new Label();
            txtDistanceHours = new TextBox();
            lblDistanceHours = new Label();
            txtRouteName = new TextBox();
            lblRouteName = new Label();
            txtRouteCode = new TextBox();
            lblRouteCode = new Label();
            lblDetailTitle = new Label();
            flpDetailButtons = new FlowLayoutPanel();
            btnSaveFare = new FontAwesome.Sharp.IconButton();
            btnCancelEdit = new FontAwesome.Sharp.IconButton();
            btnEditFare = new FontAwesome.Sharp.IconButton();
            errorProviderMain = new ErrorProvider(components);
            pnlHeader.SuspendLayout();
            pnlToolbar.SuspendLayout();
            flpActionsRight.SuspendLayout();
            flpFilterLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFares).BeginInit();
            pnlDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numBasePrice).BeginInit();
            flpDetailButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(23, 16, 23, 11);
            pnlHeader.Size = new Size(1371, 67);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Dock = DockStyle.Fill;
            lblHeaderTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblHeaderTitle.Location = new Point(23, 16);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(1325, 40);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "💰 BẢNG GIÁ VÉ NIÊM YẾT THEO TUYẾN";
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlStats
            // 
            pnlStats.BackColor = Color.FromArgb(241, 245, 249);
            pnlStats.Dock = DockStyle.Top;
            pnlStats.Location = new Point(0, 67);
            pnlStats.Margin = new Padding(3, 4, 3, 4);
            pnlStats.Name = "pnlStats";
            pnlStats.Padding = new Padding(23, 13, 23, 13);
            pnlStats.Size = new Size(1371, 123);
            pnlStats.TabIndex = 1;
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(flpActionsRight);
            pnlToolbar.Controls.Add(flpFilterLeft);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 190);
            pnlToolbar.Margin = new Padding(3, 4, 3, 4);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(23, 13, 23, 13);
            pnlToolbar.Size = new Size(1371, 77);
            pnlToolbar.TabIndex = 2;
            // 
            // flpActionsRight
            // 
            flpActionsRight.AutoSize = true;
            flpActionsRight.Controls.Add(btnRefresh);
            flpActionsRight.Controls.Add(btnExport);
            flpActionsRight.Dock = DockStyle.Right;
            flpActionsRight.FlowDirection = FlowDirection.RightToLeft;
            flpActionsRight.Location = new Point(984, 13);
            flpActionsRight.Margin = new Padding(3, 4, 3, 4);
            flpActionsRight.Name = "flpActionsRight";
            flpActionsRight.Size = new Size(364, 51);
            flpActionsRight.TabIndex = 1;
            flpActionsRight.WrapContents = false;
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
            btnRefresh.Location = new Point(200, 0);
            btnRefresh.Margin = new Padding(9, 0, 0, 0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new Padding(9, 0, 11, 0);
            btnRefresh.Size = new Size(164, 51);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = " Làm mới";
            btnRefresh.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRefresh.UseVisualStyleBackColor = false;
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
            btnExport.Location = new Point(9, 0);
            btnExport.Margin = new Padding(9, 0, 0, 0);
            btnExport.Name = "btnExport";
            btnExport.Padding = new Padding(9, 0, 11, 0);
            btnExport.Size = new Size(182, 51);
            btnExport.TabIndex = 0;
            btnExport.Text = " Xuất Excel";
            btnExport.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnExport.UseVisualStyleBackColor = false;
            // 
            // flpFilterLeft
            // 
            flpFilterLeft.AutoSize = true;
            flpFilterLeft.Controls.Add(lblSearch);
            flpFilterLeft.Controls.Add(txtKeyword);
            flpFilterLeft.Controls.Add(lblStatusFilter);
            flpFilterLeft.Controls.Add(cboStatusFilter);
            flpFilterLeft.Dock = DockStyle.Left;
            flpFilterLeft.Location = new Point(23, 13);
            flpFilterLeft.Margin = new Padding(3, 4, 3, 4);
            flpFilterLeft.Name = "flpFilterLeft";
            flpFilterLeft.Size = new Size(694, 51);
            flpFilterLeft.TabIndex = 0;
            flpFilterLeft.WrapContents = false;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(71, 85, 105);
            lblSearch.Location = new Point(0, 11);
            lblSearch.Margin = new Padding(0, 11, 9, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(91, 21);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Tìm tuyến:";
            // 
            // txtKeyword
            // 
            txtKeyword.Font = new Font("Segoe UI", 9.5F);
            txtKeyword.Location = new Point(100, 5);
            txtKeyword.Margin = new Padding(0, 5, 18, 0);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Mã tuyến hoặc tên tuyến...";
            txtKeyword.Size = new Size(285, 29);
            txtKeyword.TabIndex = 1;
            // 
            // lblStatusFilter
            // 
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatusFilter.ForeColor = Color.FromArgb(71, 85, 105);
            lblStatusFilter.Location = new Point(403, 11);
            lblStatusFilter.Margin = new Padding(0, 11, 9, 0);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Size = new Size(91, 21);
            lblStatusFilter.TabIndex = 2;
            lblStatusFilter.Text = "Trạng thái:";
            // 
            // cboStatusFilter
            // 
            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.Font = new Font("Segoe UI", 9.5F);
            cboStatusFilter.Location = new Point(503, 5);
            cboStatusFilter.Margin = new Padding(0, 5, 9, 0);
            cboStatusFilter.Name = "cboStatusFilter";
            cboStatusFilter.Size = new Size(182, 29);
            cboStatusFilter.TabIndex = 3;
            // 
            // splitMain
            // 
            splitMain.BackColor = Color.FromArgb(241, 245, 249);
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 267);
            splitMain.Margin = new Padding(3, 4, 3, 4);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.BackColor = Color.White;
            splitMain.Panel1.Controls.Add(dgvFares);
            splitMain.Panel1.Padding = new Padding(9, 11, 9, 11);
            splitMain.Panel1MinSize = 480;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.BackColor = Color.White;
            splitMain.Panel2.Controls.Add(pnlDetail);
            splitMain.Panel2MinSize = 360;
            splitMain.Size = new Size(1371, 616);
            splitMain.SplitterDistance = 879;
            splitMain.SplitterWidth = 11;
            splitMain.TabIndex = 3;
            // 
            // dgvFares
            // 
            dgvFares.AllowUserToAddRows = false;
            dgvFares.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvFares.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvFares.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFares.BackgroundColor = Color.White;
            dgvFares.BorderStyle = BorderStyle.None;
            dgvFares.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Padding = new Padding(6, 8, 6, 8);
            dgvFares.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvFares.ColumnHeadersHeight = 42;
            dgvFares.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.Padding = new Padding(6, 4, 6, 4);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvFares.DefaultCellStyle = dataGridViewCellStyle3;
            dgvFares.Dock = DockStyle.Fill;
            dgvFares.EnableHeadersVisualStyles = false;
            dgvFares.GridColor = Color.FromArgb(226, 232, 240);
            dgvFares.Location = new Point(9, 11);
            dgvFares.Margin = new Padding(3, 4, 3, 4);
            dgvFares.MultiSelect = false;
            dgvFares.Name = "dgvFares";
            dgvFares.ReadOnly = true;
            dgvFares.RowHeadersVisible = false;
            dgvFares.RowHeadersWidth = 51;
            dgvFares.RowTemplate.Height = 36;
            dgvFares.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFares.Size = new Size(861, 594);
            dgvFares.TabIndex = 0;
            // 
            // pnlDetail
            // 
            pnlDetail.AutoScroll = true;
            pnlDetail.BackColor = Color.White;
            pnlDetail.Controls.Add(lblFareNote);
            pnlDetail.Controls.Add(cboDetailStatus);
            pnlDetail.Controls.Add(lblDetailStatus);
            pnlDetail.Controls.Add(txtPricePerKm);
            pnlDetail.Controls.Add(lblPricePerKm);
            pnlDetail.Controls.Add(numBasePrice);
            pnlDetail.Controls.Add(lblBasePrice);
            pnlDetail.Controls.Add(txtDistanceHours);
            pnlDetail.Controls.Add(lblDistanceHours);
            pnlDetail.Controls.Add(txtRouteName);
            pnlDetail.Controls.Add(lblRouteName);
            pnlDetail.Controls.Add(txtRouteCode);
            pnlDetail.Controls.Add(lblRouteCode);
            pnlDetail.Controls.Add(lblDetailTitle);
            pnlDetail.Dock = DockStyle.Fill;
            pnlDetail.Location = new Point(0, 0);
            pnlDetail.Margin = new Padding(3, 4, 3, 4);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Padding = new Padding(21, 24, 21, 24);
            pnlDetail.Size = new Size(481, 616);
            pnlDetail.TabIndex = 0;
            // 
            // lblFareNote
            // 
            lblFareNote.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblFareNote.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblFareNote.ForeColor = Color.FromArgb(100, 116, 139);
            lblFareNote.Location = new Point(21, 539);
            lblFareNote.Name = "lblFareNote";
            lblFareNote.Size = new Size(440, 51);
            lblFareNote.TabIndex = 13;
            lblFareNote.Text = "Giá niêm yết áp dụng tự động khi đặt vé mới trên tuyến; không làm thay đổi giá các vé đã bán.";
            // 
            // cboDetailStatus
            // 
            cboDetailStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboDetailStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDetailStatus.Enabled = false;
            cboDetailStatus.Font = new Font("Segoe UI", 9.5F);
            cboDetailStatus.Location = new Point(21, 488);
            cboDetailStatus.Margin = new Padding(3, 4, 3, 4);
            cboDetailStatus.Name = "cboDetailStatus";
            cboDetailStatus.Size = new Size(439, 29);
            cboDetailStatus.TabIndex = 12;
            // 
            // lblDetailStatus
            // 
            lblDetailStatus.AutoSize = true;
            lblDetailStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblDetailStatus.Location = new Point(21, 459);
            lblDetailStatus.Name = "lblDetailStatus";
            lblDetailStatus.Size = new Size(133, 20);
            lblDetailStatus.TabIndex = 11;
            lblDetailStatus.Text = "Trạng Thái Tuyến:";
            // 
            // txtPricePerKm
            // 
            txtPricePerKm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPricePerKm.BackColor = Color.FromArgb(241, 245, 249);
            txtPricePerKm.Font = new Font("Segoe UI", 9.5F);
            txtPricePerKm.Location = new Point(21, 411);
            txtPricePerKm.Margin = new Padding(3, 4, 3, 4);
            txtPricePerKm.Name = "txtPricePerKm";
            txtPricePerKm.ReadOnly = true;
            txtPricePerKm.Size = new Size(439, 29);
            txtPricePerKm.TabIndex = 10;
            // 
            // lblPricePerKm
            // 
            lblPricePerKm.AutoSize = true;
            lblPricePerKm.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPricePerKm.ForeColor = Color.FromArgb(71, 85, 105);
            lblPricePerKm.Location = new Point(21, 381);
            lblPricePerKm.Name = "lblPricePerKm";
            lblPricePerKm.Size = new Size(175, 20);
            lblPricePerKm.TabIndex = 9;
            lblPricePerKm.Text = "Đơn Giá Bình Quân/km:";
            // 
            // numBasePrice
            // 
            numBasePrice.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            numBasePrice.Enabled = false;
            numBasePrice.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            numBasePrice.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            numBasePrice.Location = new Point(21, 331);
            numBasePrice.Margin = new Padding(3, 4, 3, 4);
            numBasePrice.Maximum = new decimal(new int[] { 50000000, 0, 0, 0 });
            numBasePrice.Name = "numBasePrice";
            numBasePrice.Size = new Size(440, 31);
            numBasePrice.TabIndex = 8;
            numBasePrice.ThousandsSeparator = true;
            // 
            // lblBasePrice
            // 
            lblBasePrice.AutoSize = true;
            lblBasePrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBasePrice.ForeColor = Color.FromArgb(71, 85, 105);
            lblBasePrice.Location = new Point(21, 301);
            lblBasePrice.Name = "lblBasePrice";
            lblBasePrice.Size = new Size(186, 20);
            lblBasePrice.TabIndex = 7;
            lblBasePrice.Text = "Giá Vé Niêm Yết (VNĐ) *:";
            // 
            // txtDistanceHours
            // 
            txtDistanceHours.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDistanceHours.BackColor = Color.FromArgb(241, 245, 249);
            txtDistanceHours.Font = new Font("Segoe UI", 9.5F);
            txtDistanceHours.Location = new Point(21, 253);
            txtDistanceHours.Margin = new Padding(3, 4, 3, 4);
            txtDistanceHours.Name = "txtDistanceHours";
            txtDistanceHours.ReadOnly = true;
            txtDistanceHours.Size = new Size(439, 29);
            txtDistanceHours.TabIndex = 6;
            // 
            // lblDistanceHours
            // 
            lblDistanceHours.AutoSize = true;
            lblDistanceHours.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDistanceHours.ForeColor = Color.FromArgb(71, 85, 105);
            lblDistanceHours.Location = new Point(21, 224);
            lblDistanceHours.Name = "lblDistanceHours";
            lblDistanceHours.Size = new Size(164, 20);
            lblDistanceHours.TabIndex = 5;
            lblDistanceHours.Text = "Cự Ly & Thời Gian Chạy:";
            // 
            // txtRouteName
            // 
            txtRouteName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRouteName.BackColor = Color.FromArgb(241, 245, 249);
            txtRouteName.Font = new Font("Segoe UI", 9.5F);
            txtRouteName.Location = new Point(21, 176);
            txtRouteName.Margin = new Padding(3, 4, 3, 4);
            txtRouteName.Name = "txtRouteName";
            txtRouteName.ReadOnly = true;
            txtRouteName.Size = new Size(439, 29);
            txtRouteName.TabIndex = 4;
            // 
            // lblRouteName
            // 
            lblRouteName.AutoSize = true;
            lblRouteName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRouteName.ForeColor = Color.FromArgb(71, 85, 105);
            lblRouteName.Location = new Point(21, 147);
            lblRouteName.Name = "lblRouteName";
            lblRouteName.Size = new Size(84, 20);
            lblRouteName.TabIndex = 3;
            lblRouteName.Text = "Tên Tuyến:";
            // 
            // txtRouteCode
            // 
            txtRouteCode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRouteCode.BackColor = Color.FromArgb(241, 245, 249);
            txtRouteCode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtRouteCode.Location = new Point(21, 99);
            txtRouteCode.Margin = new Padding(3, 4, 3, 4);
            txtRouteCode.Name = "txtRouteCode";
            txtRouteCode.ReadOnly = true;
            txtRouteCode.Size = new Size(439, 29);
            txtRouteCode.TabIndex = 2;
            // 
            // lblRouteCode
            // 
            lblRouteCode.AutoSize = true;
            lblRouteCode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRouteCode.ForeColor = Color.FromArgb(71, 85, 105);
            lblRouteCode.Location = new Point(21, 69);
            lblRouteCode.Name = "lblRouteCode";
            lblRouteCode.Size = new Size(81, 20);
            lblRouteCode.TabIndex = 1;
            lblRouteCode.Text = "Mã Tuyến:";
            // 
            // lblDetailTitle
            // 
            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailTitle.ForeColor = Color.FromArgb(37, 99, 235);
            lblDetailTitle.Location = new Point(21, 19);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new Size(240, 25);
            lblDetailTitle.TabIndex = 0;
            lblDetailTitle.Text = "CẤU HÌNH GIÁ VÉ TUYẾN";
            // 
            // flpDetailButtons
            // 
            flpDetailButtons.BackColor = Color.White;
            flpDetailButtons.Controls.Add(btnSaveFare);
            flpDetailButtons.Controls.Add(btnCancelEdit);
            flpDetailButtons.Controls.Add(btnEditFare);
            flpDetailButtons.Dock = DockStyle.Bottom;
            flpDetailButtons.FlowDirection = FlowDirection.RightToLeft;
            flpDetailButtons.Location = new Point(0, 883);
            flpDetailButtons.Margin = new Padding(3, 4, 3, 4);
            flpDetailButtons.Name = "flpDetailButtons";
            flpDetailButtons.Padding = new Padding(14, 13, 14, 11);
            flpDetailButtons.Size = new Size(1371, 77);
            flpDetailButtons.TabIndex = 4;
            // 
            // btnSaveFare
            // 
            btnSaveFare.BackColor = Color.FromArgb(37, 99, 235);
            btnSaveFare.Cursor = Cursors.Hand;
            btnSaveFare.Enabled = false;
            btnSaveFare.FlatAppearance.BorderSize = 0;
            btnSaveFare.FlatStyle = FlatStyle.Flat;
            btnSaveFare.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaveFare.ForeColor = Color.White;
            btnSaveFare.IconChar = FontAwesome.Sharp.IconChar.Save;
            btnSaveFare.IconColor = Color.White;
            btnSaveFare.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSaveFare.IconSize = 18;
            btnSaveFare.Location = new Point(1212, 13);
            btnSaveFare.Margin = new Padding(9, 0, 0, 0);
            btnSaveFare.Name = "btnSaveFare";
            btnSaveFare.Padding = new Padding(9, 0, 11, 0);
            btnSaveFare.Size = new Size(131, 51);
            btnSaveFare.TabIndex = 1;
            btnSaveFare.Text = " Lưu Giá";
            btnSaveFare.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSaveFare.UseVisualStyleBackColor = false;
            // 
            // btnCancelEdit
            // 
            btnCancelEdit.BackColor = Color.White;
            btnCancelEdit.CausesValidation = false;
            btnCancelEdit.Cursor = Cursors.Hand;
            btnCancelEdit.Enabled = false;
            btnCancelEdit.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancelEdit.FlatStyle = FlatStyle.Flat;
            btnCancelEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelEdit.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancelEdit.IconChar = FontAwesome.Sharp.IconChar.Close;
            btnCancelEdit.IconColor = Color.FromArgb(71, 85, 105);
            btnCancelEdit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCancelEdit.IconSize = 18;
            btnCancelEdit.Location = new Point(1089, 13);
            btnCancelEdit.Margin = new Padding(9, 0, 0, 0);
            btnCancelEdit.Name = "btnCancelEdit";
            btnCancelEdit.Padding = new Padding(9, 0, 11, 0);
            btnCancelEdit.Size = new Size(114, 51);
            btnCancelEdit.TabIndex = 2;
            btnCancelEdit.Text = " Hủy";
            btnCancelEdit.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancelEdit.UseVisualStyleBackColor = false;
            // 
            // btnEditFare
            // 
            btnEditFare.BackColor = Color.FromArgb(245, 158, 11);
            btnEditFare.Cursor = Cursors.Hand;
            btnEditFare.FlatAppearance.BorderSize = 0;
            btnEditFare.FlatStyle = FlatStyle.Flat;
            btnEditFare.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditFare.ForeColor = Color.White;
            btnEditFare.IconChar = FontAwesome.Sharp.IconChar.Edit;
            btnEditFare.IconColor = Color.White;
            btnEditFare.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnEditFare.IconSize = 18;
            btnEditFare.Location = new Point(914, 13);
            btnEditFare.Margin = new Padding(9, 0, 0, 0);
            btnEditFare.Name = "btnEditFare";
            btnEditFare.Padding = new Padding(9, 0, 11, 0);
            btnEditFare.Size = new Size(166, 51);
            btnEditFare.TabIndex = 0;
            btnEditFare.Text = " Chỉnh Sửa Giá";
            btnEditFare.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEditFare.UseVisualStyleBackColor = false;
            // 
            // errorProviderMain
            // 
            errorProviderMain.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProviderMain.ContainerControl = this;
            // 
            // UcManageFare
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(splitMain);
            Controls.Add(flpDetailButtons);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlStats);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1051, 827);
            Name = "UcManageFare";
            Size = new Size(1371, 960);
            pnlHeader.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            flpActionsRight.ResumeLayout(false);
            flpFilterLeft.ResumeLayout(false);
            flpFilterLeft.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvFares).EndInit();
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numBasePrice).EndInit();
            flpDetailButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Panel pnlStats;
        private Panel pnlToolbar;
        private FlowLayoutPanel flpFilterLeft;
        private Label lblSearch;
        private TextBox txtKeyword;
        private Label lblStatusFilter;
        private ComboBox cboStatusFilter;
        private FlowLayoutPanel flpActionsRight;
        private FontAwesome.Sharp.IconButton btnRefresh;
        private FontAwesome.Sharp.IconButton btnExport;
        private SplitContainer splitMain;
        private DataGridView dgvFares;
        private Panel pnlDetail;
        private Label lblDetailTitle;
        private Label lblRouteCode;
        private TextBox txtRouteCode;
        private Label lblRouteName;
        private TextBox txtRouteName;
        private Label lblDistanceHours;
        private TextBox txtDistanceHours;
        private Label lblBasePrice;
        private NumericUpDown numBasePrice;
        private Label lblPricePerKm;
        private TextBox txtPricePerKm;
        private Label lblDetailStatus;
        private ComboBox cboDetailStatus;
        private Label lblFareNote;
        private FlowLayoutPanel flpDetailButtons;
        private FontAwesome.Sharp.IconButton btnEditFare;
        private FontAwesome.Sharp.IconButton btnSaveFare;
        private FontAwesome.Sharp.IconButton btnCancelEdit;
        private ErrorProvider errorProviderMain;
    }
}
