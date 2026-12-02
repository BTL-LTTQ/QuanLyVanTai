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
            DataGridViewCellStyle gridHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle gridDefaultStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle gridAltStyle = new DataGridViewCellStyle();

            pnlHeader = new Panel();
            lblHeaderTitle = new Label();
            pnlStats = new Panel();
            pnlToolbar = new Panel();
            flpFilterLeft = new FlowLayoutPanel();
            lblSearch = new Label();
            txtKeyword = new TextBox();
            lblStatusFilter = new Label();
            cboStatusFilter = new ComboBox();
            flpActionsRight = new FlowLayoutPanel();
            btnRefresh = new FontAwesome.Sharp.IconButton();
            btnExport = new FontAwesome.Sharp.IconButton();
            splitMain = new SplitContainer();
            dgvFares = new DataGridView();
            pnlDetail = new Panel();
            lblDetailTitle = new Label();
            lblRouteCode = new Label();
            txtRouteCode = new TextBox();
            lblRouteName = new Label();
            txtRouteName = new TextBox();
            lblDistanceHours = new Label();
            txtDistanceHours = new TextBox();
            lblBasePrice = new Label();
            numBasePrice = new NumericUpDown();
            lblPricePerKm = new Label();
            txtPricePerKm = new TextBox();
            lblDetailStatus = new Label();
            cboDetailStatus = new ComboBox();
            lblFareNote = new Label();
            flpDetailButtons = new FlowLayoutPanel();
            btnEditFare = new FontAwesome.Sharp.IconButton();
            btnSaveFare = new FontAwesome.Sharp.IconButton();
            btnCancelEdit = new FontAwesome.Sharp.IconButton();
            errorProviderMain = new ErrorProvider(components);

            pnlHeader.SuspendLayout();
            pnlToolbar.SuspendLayout();
            flpFilterLeft.SuspendLayout();
            flpActionsRight.SuspendLayout();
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
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20, 12, 20, 8);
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
            lblHeaderTitle.Size = new Size(1160, 30);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "💰 BẢNG GIÁ VÉ NIÊM YẾT THEO TUYẾN";
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlStats
            // 
            pnlStats.BackColor = Color.FromArgb(241, 245, 249);
            pnlStats.Dock = DockStyle.Top;
            pnlStats.Location = new Point(0, 50);
            pnlStats.Name = "pnlStats";
            pnlStats.Padding = new Padding(20, 10, 20, 10);
            pnlStats.Size = new Size(1200, 92);
            pnlStats.TabIndex = 1;

            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(flpActionsRight);
            pnlToolbar.Controls.Add(flpFilterLeft);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 142);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(20, 10, 20, 10);
            pnlToolbar.Size = new Size(1200, 58);
            pnlToolbar.TabIndex = 2;

            // 
            // flpFilterLeft
            // 
            flpFilterLeft.AutoSize = true;
            flpFilterLeft.Controls.Add(lblSearch);
            flpFilterLeft.Controls.Add(txtKeyword);
            flpFilterLeft.Controls.Add(lblStatusFilter);
            flpFilterLeft.Controls.Add(cboStatusFilter);
            flpFilterLeft.Dock = DockStyle.Left;
            flpFilterLeft.Location = new Point(20, 10);
            flpFilterLeft.Name = "flpFilterLeft";
            flpFilterLeft.Size = new Size(650, 38);
            flpFilterLeft.TabIndex = 0;
            flpFilterLeft.WrapContents = false;

            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(71, 85, 105);
            lblSearch.Margin = new Padding(0, 8, 8, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(80, 21);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Tìm tuyến:";

            // 
            // txtKeyword
            // 
            txtKeyword.Font = new Font("Segoe UI", 9.5F);
            txtKeyword.Location = new Point(88, 5);
            txtKeyword.Margin = new Padding(0, 4, 16, 0);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Mã tuyến hoặc tên tuyến...";
            txtKeyword.Size = new Size(250, 29);
            txtKeyword.TabIndex = 1;

            // 
            // lblStatusFilter
            // 
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatusFilter.ForeColor = Color.FromArgb(71, 85, 105);
            lblStatusFilter.Margin = new Padding(0, 8, 8, 0);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Size = new Size(82, 21);
            lblStatusFilter.TabIndex = 2;
            lblStatusFilter.Text = "Trạng thái:";

            // 
            // cboStatusFilter
            // 
            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.Font = new Font("Segoe UI", 9.5F);
            cboStatusFilter.Location = new Point(444, 4);
            cboStatusFilter.Margin = new Padding(0, 4, 8, 0);
            cboStatusFilter.Name = "cboStatusFilter";
            cboStatusFilter.Size = new Size(160, 29);
            cboStatusFilter.TabIndex = 3;

            // 
            // flpActionsRight
            // 
            flpActionsRight.AutoSize = true;
            flpActionsRight.Controls.Add(btnRefresh);
            flpActionsRight.Controls.Add(btnExport);
            flpActionsRight.Dock = DockStyle.Right;
            flpActionsRight.FlowDirection = FlowDirection.RightToLeft;
            flpActionsRight.Location = new Point(920, 10);
            flpActionsRight.Name = "flpActionsRight";
            flpActionsRight.Size = new Size(260, 38);
            flpActionsRight.TabIndex = 1;
            flpActionsRight.WrapContents = false;

            // 
            // btnExport
            // 
            btnExport.BackColor = Color.FromArgb(100, 116, 139);
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExport.ForeColor = Color.White;
            btnExport.IconSize = 16;
            btnExport.Margin = new Padding(8, 2, 0, 2);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(130, 34);
            btnExport.TabIndex = 0;
            btnExport.Text = " Xuất Excel";
            btnExport.UseVisualStyleBackColor = false;

            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(71, 85, 105);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.IconSize = 16;
            btnRefresh.Margin = new Padding(8, 2, 0, 2);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 34);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = " Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;

            // 
            // splitMain
            // 
            splitMain.BackColor = Color.FromArgb(241, 245, 249);
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 200);
            splitMain.Name = "splitMain";
            splitMain.Padding = new Padding(12);
            splitMain.Panel1MinSize = 480;
            splitMain.Panel2MinSize = 360;
            splitMain.Size = new Size(1200, 520);
            splitMain.SplitterDistance = 770;
            splitMain.SplitterWidth = 10;
            splitMain.TabIndex = 3;

            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.BackColor = Color.White;
            splitMain.Panel1.Controls.Add(dgvFares);
            splitMain.Panel1.Padding = new Padding(8);

            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.BackColor = Color.White;
            splitMain.Panel2.Controls.Add(pnlDetail);

            // 
            // dgvFares
            // 
            dgvFares.AllowUserToAddRows = false;
            dgvFares.AllowUserToDeleteRows = false;
            dgvFares.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFares.BackgroundColor = Color.White;
            dgvFares.BorderStyle = BorderStyle.None;
            dgvFares.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            gridHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            gridHeaderStyle.BackColor = Color.FromArgb(248, 250, 252);
            gridHeaderStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gridHeaderStyle.ForeColor = Color.FromArgb(30, 41, 59);
            gridHeaderStyle.Padding = new Padding(6, 8, 6, 8);
            dgvFares.ColumnHeadersDefaultCellStyle = gridHeaderStyle;
            dgvFares.ColumnHeadersHeight = 42;
            dgvFares.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridDefaultStyle.BackColor = Color.White;
            gridDefaultStyle.Font = new Font("Segoe UI", 9.5F);
            gridDefaultStyle.ForeColor = Color.FromArgb(15, 23, 42);
            gridDefaultStyle.Padding = new Padding(6, 4, 6, 4);
            gridDefaultStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            gridDefaultStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvFares.DefaultCellStyle = gridDefaultStyle;
            gridAltStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvFares.AlternatingRowsDefaultCellStyle = gridAltStyle;
            dgvFares.Dock = DockStyle.Fill;
            dgvFares.EnableHeadersVisualStyles = false;
            dgvFares.GridColor = Color.FromArgb(226, 232, 240);
            dgvFares.Location = new Point(8, 8);
            dgvFares.MultiSelect = false;
            dgvFares.Name = "dgvFares";
            dgvFares.ReadOnly = true;
            dgvFares.RowHeadersVisible = false;
            dgvFares.RowTemplate.Height = 36;
            dgvFares.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFares.Size = new Size(774, 480);
            dgvFares.TabIndex = 0;

            // 
            // pnlDetail
            // 
            pnlDetail.AutoScroll = true;
            pnlDetail.BackColor = Color.White;
            pnlDetail.Controls.Add(flpDetailButtons);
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
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Padding = new Padding(18);
            pnlDetail.Size = new Size(376, 496);
            pnlDetail.TabIndex = 0;

            // 
            // lblDetailTitle
            // 
            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailTitle.ForeColor = Color.FromArgb(37, 99, 235);
            lblDetailTitle.Location = new Point(18, 14);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new Size(210, 25);
            lblDetailTitle.TabIndex = 0;
            lblDetailTitle.Text = "CẤU HÌNH GIÁ VÉ TUYẾN";

            // 
            // lblRouteCode
            // 
            lblRouteCode.AutoSize = true;
            lblRouteCode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRouteCode.ForeColor = Color.FromArgb(71, 85, 105);
            lblRouteCode.Location = new Point(18, 52);
            lblRouteCode.Name = "lblRouteCode";
            lblRouteCode.Size = new Size(76, 20);
            lblRouteCode.TabIndex = 1;
            lblRouteCode.Text = "Mã Tuyến:";

            // 
            // txtRouteCode
            // 
            txtRouteCode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRouteCode.BackColor = Color.FromArgb(241, 245, 249);
            txtRouteCode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtRouteCode.Location = new Point(18, 74);
            txtRouteCode.Name = "txtRouteCode";
            txtRouteCode.ReadOnly = true;
            txtRouteCode.Size = new Size(340, 29);
            txtRouteCode.TabIndex = 2;

            // 
            // lblRouteName
            // 
            lblRouteName.AutoSize = true;
            lblRouteName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRouteName.ForeColor = Color.FromArgb(71, 85, 105);
            lblRouteName.Location = new Point(18, 110);
            lblRouteName.Name = "lblRouteName";
            lblRouteName.Size = new Size(80, 20);
            lblRouteName.TabIndex = 3;
            lblRouteName.Text = "Tên Tuyến:";

            // 
            // txtRouteName
            // 
            txtRouteName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRouteName.BackColor = Color.FromArgb(241, 245, 249);
            txtRouteName.Font = new Font("Segoe UI", 9.5F);
            txtRouteName.Location = new Point(18, 132);
            txtRouteName.Name = "txtRouteName";
            txtRouteName.ReadOnly = true;
            txtRouteName.Size = new Size(340, 29);
            txtRouteName.TabIndex = 4;

            // 
            // lblDistanceHours
            // 
            lblDistanceHours.AutoSize = true;
            lblDistanceHours.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDistanceHours.ForeColor = Color.FromArgb(71, 85, 105);
            lblDistanceHours.Location = new Point(18, 168);
            lblDistanceHours.Name = "lblDistanceHours";
            lblDistanceHours.Size = new Size(155, 20);
            lblDistanceHours.TabIndex = 5;
            lblDistanceHours.Text = "Cự Ly & Thời Gian Chạy:";

            // 
            // txtDistanceHours
            // 
            txtDistanceHours.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDistanceHours.BackColor = Color.FromArgb(241, 245, 249);
            txtDistanceHours.Font = new Font("Segoe UI", 9.5F);
            txtDistanceHours.Location = new Point(18, 190);
            txtDistanceHours.Name = "txtDistanceHours";
            txtDistanceHours.ReadOnly = true;
            txtDistanceHours.Size = new Size(340, 29);
            txtDistanceHours.TabIndex = 6;

            // 
            // lblBasePrice
            // 
            lblBasePrice.AutoSize = true;
            lblBasePrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBasePrice.ForeColor = Color.FromArgb(71, 85, 105);
            lblBasePrice.Location = new Point(18, 226);
            lblBasePrice.Name = "lblBasePrice";
            lblBasePrice.Size = new Size(164, 20);
            lblBasePrice.TabIndex = 7;
            lblBasePrice.Text = "Giá Vé Niêm Yết (VNĐ) *:";

            // 
            // numBasePrice
            // 
            numBasePrice.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            numBasePrice.Enabled = false;
            numBasePrice.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            numBasePrice.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            numBasePrice.Location = new Point(18, 248);
            numBasePrice.Maximum = new decimal(new int[] { 50000000, 0, 0, 0 });
            numBasePrice.Name = "numBasePrice";
            numBasePrice.Size = new Size(340, 31);
            numBasePrice.TabIndex = 8;
            numBasePrice.ThousandsSeparator = true;

            // 
            // lblPricePerKm
            // 
            lblPricePerKm.AutoSize = true;
            lblPricePerKm.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPricePerKm.ForeColor = Color.FromArgb(71, 85, 105);
            lblPricePerKm.Location = new Point(18, 286);
            lblPricePerKm.Name = "lblPricePerKm";
            lblPricePerKm.Size = new Size(146, 20);
            lblPricePerKm.TabIndex = 9;
            lblPricePerKm.Text = "Đơn Giá Bình Quân/km:";

            // 
            // txtPricePerKm
            // 
            txtPricePerKm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPricePerKm.BackColor = Color.FromArgb(241, 245, 249);
            txtPricePerKm.Font = new Font("Segoe UI", 9.5F);
            txtPricePerKm.Location = new Point(18, 308);
            txtPricePerKm.Name = "txtPricePerKm";
            txtPricePerKm.ReadOnly = true;
            txtPricePerKm.Size = new Size(340, 29);
            txtPricePerKm.TabIndex = 10;

            // 
            // lblDetailStatus
            // 
            lblDetailStatus.AutoSize = true;
            lblDetailStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblDetailStatus.Location = new Point(18, 344);
            lblDetailStatus.Name = "lblDetailStatus";
            lblDetailStatus.Size = new Size(125, 20);
            lblDetailStatus.TabIndex = 11;
            lblDetailStatus.Text = "Trạng Thái Tuyến:";

            // 
            // cboDetailStatus
            // 
            cboDetailStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboDetailStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDetailStatus.Enabled = false;
            cboDetailStatus.Font = new Font("Segoe UI", 9.5F);
            cboDetailStatus.Location = new Point(18, 366);
            cboDetailStatus.Name = "cboDetailStatus";
            cboDetailStatus.Size = new Size(340, 29);
            cboDetailStatus.TabIndex = 12;

            // 
            // lblFareNote
            // 
            lblFareNote.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblFareNote.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblFareNote.ForeColor = Color.FromArgb(100, 116, 139);
            lblFareNote.Location = new Point(18, 404);
            lblFareNote.Name = "lblFareNote";
            lblFareNote.Size = new Size(340, 38);
            lblFareNote.TabIndex = 13;
            lblFareNote.Text = "Giá niêm yết áp dụng tự động khi đặt vé mới trên tuyến; không làm thay đổi giá các vé đã bán.";

            // 
            // flpDetailButtons
            // 
            flpDetailButtons.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpDetailButtons.Controls.Add(btnEditFare);
            flpDetailButtons.Controls.Add(btnSaveFare);
            flpDetailButtons.Controls.Add(btnCancelEdit);
            flpDetailButtons.Location = new Point(18, 448);
            flpDetailButtons.Name = "flpDetailButtons";
            flpDetailButtons.Size = new Size(360, 42);
            flpDetailButtons.TabIndex = 14;

            // 
            // btnEditFare
            // 
            btnEditFare.BackColor = Color.FromArgb(37, 99, 235);
            btnEditFare.FlatAppearance.BorderSize = 0;
            btnEditFare.FlatStyle = FlatStyle.Flat;
            btnEditFare.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditFare.ForeColor = Color.White;
            btnEditFare.IconSize = 16;
            btnEditFare.Margin = new Padding(0, 2, 8, 2);
            btnEditFare.Name = "btnEditFare";
            btnEditFare.Size = new Size(138, 36);
            btnEditFare.TabIndex = 0;
            btnEditFare.Text = " Chỉnh Sửa Giá";
            btnEditFare.UseVisualStyleBackColor = false;

            // 
            // btnSaveFare
            // 
            btnSaveFare.BackColor = Color.FromArgb(16, 185, 129);
            btnSaveFare.Enabled = false;
            btnSaveFare.FlatAppearance.BorderSize = 0;
            btnSaveFare.FlatStyle = FlatStyle.Flat;
            btnSaveFare.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaveFare.ForeColor = Color.White;
            btnSaveFare.IconSize = 16;
            btnSaveFare.Margin = new Padding(0, 2, 8, 2);
            btnSaveFare.Name = "btnSaveFare";
            btnSaveFare.Size = new Size(110, 36);
            btnSaveFare.TabIndex = 1;
            btnSaveFare.Text = " Lưu Giá";
            btnSaveFare.UseVisualStyleBackColor = false;

            // 
            // btnCancelEdit
            // 
            btnCancelEdit.BackColor = Color.FromArgb(100, 116, 139);
            btnCancelEdit.Enabled = false;
            btnCancelEdit.FlatAppearance.BorderSize = 0;
            btnCancelEdit.FlatStyle = FlatStyle.Flat;
            btnCancelEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelEdit.ForeColor = Color.White;
            btnCancelEdit.IconSize = 16;
            btnCancelEdit.Margin = new Padding(0, 2, 0, 2);
            btnCancelEdit.Name = "btnCancelEdit";
            btnCancelEdit.Size = new Size(92, 36);
            btnCancelEdit.TabIndex = 2;
            btnCancelEdit.Text = " Hủy";
            btnCancelEdit.UseVisualStyleBackColor = false;

            // 
            // errorProviderMain
            // 
            errorProviderMain.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProviderMain.ContainerControl = this;

            // 
            // UcManageFare
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(splitMain);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlStats);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(920, 620);
            Name = "UcManageFare";
            Size = new Size(1200, 720);

            pnlHeader.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            flpFilterLeft.ResumeLayout(false);
            flpFilterLeft.PerformLayout();
            flpActionsRight.ResumeLayout(false);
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
