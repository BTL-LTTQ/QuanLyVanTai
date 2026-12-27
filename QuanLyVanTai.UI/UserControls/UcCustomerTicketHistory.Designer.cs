namespace QuanLyVanTai.UI.UserControls
{
    partial class UcCustomerTicketHistory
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            pnlMainContainer = new Panel();
            grpDanhSachVe = new GroupBox();
            dgvTickets = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colTicketCode = new DataGridViewTextBoxColumn();
            colRoute = new DataGridViewTextBoxColumn();
            colSeatNumber = new DataGridViewTextBoxColumn();
            colDepartureTime = new DataGridViewTextBoxColumn();
            colTicketStatus = new DataGridViewTextBoxColumn();
            pnlBottomActions = new Panel();
            flpButtons = new FlowLayoutPanel();
            btnChiTiet = new FontAwesome.Sharp.IconButton();
            btnInVe = new FontAwesome.Sharp.IconButton();
            btnGuiEmail = new FontAwesome.Sharp.IconButton();
            btnHuyVe = new FontAwesome.Sharp.IconButton();
            btnQuayLai = new FontAwesome.Sharp.IconButton();
            lblLuuYQuyDinh = new Label();
            grpTimKiem = new GroupBox();
            tlpTimKiem = new TableLayoutPanel();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblLocTrangThai = new Label();
            cboTrangThai = new ComboBox();
            btnTimKiem = new FontAwesome.Sharp.IconButton();
            btnLamMoi = new FontAwesome.Sharp.IconButton();
            pnlPagination = new FlowLayoutPanel();
            lblPageInfo = new Label();
            btnPrevPage = new FontAwesome.Sharp.IconButton();
            btnNextPage = new FontAwesome.Sharp.IconButton();
            pnlMainContainer.SuspendLayout();
            grpDanhSachVe.SuspendLayout();
            pnlPagination.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            pnlBottomActions.SuspendLayout();
            flpButtons.SuspendLayout();
            grpTimKiem.SuspendLayout();
            tlpTimKiem.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMainContainer
            // 
            pnlMainContainer.BackColor = Color.FromArgb(248, 250, 252);
            pnlMainContainer.Controls.Add(grpDanhSachVe);
            pnlMainContainer.Controls.Add(pnlBottomActions);
            pnlMainContainer.Controls.Add(grpTimKiem);
            pnlMainContainer.Dock = DockStyle.Fill;
            pnlMainContainer.Location = new Point(0, 0);
            pnlMainContainer.Name = "pnlMainContainer";
            pnlMainContainer.Padding = new Padding(15);
            pnlMainContainer.Size = new Size(1200, 750);
            pnlMainContainer.TabIndex = 0;
            // 
            // grpDanhSachVe
            // 
            grpDanhSachVe.BackColor = Color.White;
            grpDanhSachVe.Controls.Add(dgvTickets);
            grpDanhSachVe.Controls.Add(pnlPagination);
            grpDanhSachVe.Dock = DockStyle.Fill;
            grpDanhSachVe.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpDanhSachVe.ForeColor = Color.FromArgb(15, 23, 42);
            grpDanhSachVe.Location = new Point(15, 113);
            grpDanhSachVe.Name = "grpDanhSachVe";
            grpDanhSachVe.Padding = new Padding(12);
            grpDanhSachVe.Size = new Size(1170, 564);
            grpDanhSachVe.TabIndex = 1;
            grpDanhSachVe.TabStop = false;
            grpDanhSachVe.Text = " Danh Sách Vé Của Bạn ";
            // 
            // dgvTickets
            // 
            dgvTickets.AllowUserToAddRows = false;
            dgvTickets.AllowUserToDeleteRows = false;
            dgvTickets.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvTickets.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTickets.BackgroundColor = Color.White;
            dgvTickets.BorderStyle = BorderStyle.None;
            dgvTickets.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTickets.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.Padding = new Padding(6, 8, 6, 8);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvTickets.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTickets.Columns.AddRange(new DataGridViewColumn[] { colId, colTicketCode, colRoute, colSeatNumber, colDepartureTime, colTicketStatus });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle5.Padding = new Padding(6, 4, 6, 4);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(255, 237, 213);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(234, 88, 12);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvTickets.DefaultCellStyle = dataGridViewCellStyle5;
            dgvTickets.Dock = DockStyle.Fill;
            dgvTickets.EnableHeadersVisualStyles = false;
            dgvTickets.GridColor = Color.FromArgb(226, 232, 240);
            dgvTickets.Location = new Point(12, 35);
            dgvTickets.MultiSelect = false;
            dgvTickets.Name = "dgvTickets";
            dgvTickets.ReadOnly = true;
            dgvTickets.RowHeadersVisible = false;
            dgvTickets.RowHeadersWidth = 51;
            dgvTickets.RowTemplate.Height = 38;
            dgvTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTickets.Size = new Size(1146, 517);
            dgvTickets.TabIndex = 0;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.HeaderText = "ID";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Visible = false;
            // 
            // colTicketCode
            // 
            colTicketCode.DataPropertyName = "TicketCode";
            colTicketCode.FillWeight = 110F;
            colTicketCode.HeaderText = "Mã Vé";
            colTicketCode.MinimumWidth = 110;
            colTicketCode.Name = "colTicketCode";
            colTicketCode.ReadOnly = true;
            // 
            // colRoute
            // 
            colRoute.DataPropertyName = "RouteName";
            colRoute.FillWeight = 220F;
            colRoute.HeaderText = "Tuyến Đường";
            colRoute.MinimumWidth = 180;
            colRoute.Name = "colRoute";
            colRoute.ReadOnly = true;
            // 
            // colSeatNumber
            // 
            colSeatNumber.DataPropertyName = "SeatNumber";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSeatNumber.DefaultCellStyle = dataGridViewCellStyle3;
            colSeatNumber.FillWeight = 70F;
            colSeatNumber.HeaderText = "Ghế";
            colSeatNumber.MinimumWidth = 65;
            colSeatNumber.Name = "colSeatNumber";
            colSeatNumber.ReadOnly = true;
            // 
            // colDepartureTime
            // 
            colDepartureTime.DataPropertyName = "DepartureTimeDisplay";
            colDepartureTime.FillWeight = 140F;
            colDepartureTime.HeaderText = "Giờ Khởi Hành";
            colDepartureTime.MinimumWidth = 135;
            colDepartureTime.Name = "colDepartureTime";
            colDepartureTime.ReadOnly = true;
            // 
            // colTicketStatus
            // 
            colTicketStatus.DataPropertyName = "TicketStatusDisplay";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTicketStatus.DefaultCellStyle = dataGridViewCellStyle4;
            colTicketStatus.FillWeight = 110F;
            colTicketStatus.HeaderText = "Trạng Thái";
            colTicketStatus.MinimumWidth = 100;
            colTicketStatus.Name = "colTicketStatus";
            colTicketStatus.ReadOnly = true;
            // 
            // pnlPagination
            // 
            pnlPagination.BackColor = Color.White;
            pnlPagination.Controls.Add(btnNextPage);
            pnlPagination.Controls.Add(lblPageInfo);
            pnlPagination.Controls.Add(btnPrevPage);
            pnlPagination.Dock = DockStyle.Bottom;
            pnlPagination.FlowDirection = FlowDirection.RightToLeft;
            pnlPagination.Location = new Point(12, 506);
            pnlPagination.Name = "pnlPagination";
            pnlPagination.Padding = new Padding(0, 7, 0, 7);
            pnlPagination.Size = new Size(1146, 46);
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
            // pnlBottomActions
            // 
            pnlBottomActions.BackColor = Color.White;
            pnlBottomActions.Controls.Add(flpButtons);
            pnlBottomActions.Controls.Add(lblLuuYQuyDinh);
            pnlBottomActions.Dock = DockStyle.Bottom;
            pnlBottomActions.Location = new Point(15, 677);
            pnlBottomActions.Name = "pnlBottomActions";
            pnlBottomActions.Padding = new Padding(12, 0, 12, 0);
            pnlBottomActions.Size = new Size(1170, 58);
            pnlBottomActions.TabIndex = 2;
            // 
            // flpButtons
            // 
            flpButtons.AutoSize = true;
            flpButtons.BackColor = Color.White;
            flpButtons.Controls.Add(btnChiTiet);
            flpButtons.Controls.Add(btnInVe);
            flpButtons.Controls.Add(btnGuiEmail);
            flpButtons.Controls.Add(btnHuyVe);
            flpButtons.Controls.Add(btnQuayLai);
            flpButtons.Dock = DockStyle.Right;
            flpButtons.FlowDirection = FlowDirection.RightToLeft;
            flpButtons.Location = new Point(953, 0);
            flpButtons.Name = "flpButtons";
            flpButtons.Padding = new Padding(12, 10, 12, 8);
            flpButtons.Size = new Size(205, 58);
            flpButtons.TabIndex = 1;
            // 
            // btnChiTiet
            // 
            btnChiTiet.BackColor = Color.FromArgb(234, 88, 12);
            btnChiTiet.Cursor = Cursors.Hand;
            btnChiTiet.FlatAppearance.BorderSize = 0;
            btnChiTiet.FlatStyle = FlatStyle.Flat;
            btnChiTiet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnChiTiet.ForeColor = Color.White;
            btnChiTiet.IconChar = FontAwesome.Sharp.IconChar.CircleInfo;
            btnChiTiet.IconColor = Color.White;
            btnChiTiet.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnChiTiet.IconSize = 18;
            btnChiTiet.Location = new Point(27, 10);
            btnChiTiet.Margin = new Padding(4, 0, 4, 0);
            btnChiTiet.Name = "btnChiTiet";
            btnChiTiet.Padding = new Padding(8, 0, 10, 0);
            btnChiTiet.Size = new Size(150, 38);
            btnChiTiet.TabIndex = 0;
            btnChiTiet.Text = " Xem Chi Tiết";
            btnChiTiet.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnChiTiet.UseVisualStyleBackColor = false;
            // 
            // btnInVe
            // 
            btnInVe.BackColor = Color.White;
            btnInVe.Cursor = Cursors.Hand;
            btnInVe.FlatAppearance.BorderColor = Color.FromArgb(253, 186, 116);
            btnInVe.FlatStyle = FlatStyle.Flat;
            btnInVe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnInVe.ForeColor = Color.FromArgb(234, 88, 12);
            btnInVe.IconChar = FontAwesome.Sharp.IconChar.Print;
            btnInVe.IconColor = Color.FromArgb(234, 88, 12);
            btnInVe.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnInVe.IconSize = 18;
            btnInVe.Location = new Point(27, 48);
            btnInVe.Margin = new Padding(4, 0, 4, 0);
            btnInVe.Name = "btnInVe";
            btnInVe.Padding = new Padding(8, 0, 10, 0);
            btnInVe.Size = new Size(150, 38);
            btnInVe.TabIndex = 1;
            btnInVe.Text = " In Thẻ Lên Xe";
            btnInVe.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnInVe.UseVisualStyleBackColor = false;
            // 
            // btnGuiEmail
            // 
            btnGuiEmail.BackColor = Color.White;
            btnGuiEmail.Cursor = Cursors.Hand;
            btnGuiEmail.FlatAppearance.BorderColor = Color.FromArgb(253, 186, 116);
            btnGuiEmail.FlatStyle = FlatStyle.Flat;
            btnGuiEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuiEmail.ForeColor = Color.FromArgb(234, 88, 12);
            btnGuiEmail.IconChar = FontAwesome.Sharp.IconChar.Envelope;
            btnGuiEmail.IconColor = Color.FromArgb(234, 88, 12);
            btnGuiEmail.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnGuiEmail.IconSize = 18;
            btnGuiEmail.Location = new Point(12, 86);
            btnGuiEmail.Margin = new Padding(4, 0, 4, 0);
            btnGuiEmail.Name = "btnGuiEmail";
            btnGuiEmail.Padding = new Padding(8, 0, 10, 0);
            btnGuiEmail.Size = new Size(165, 38);
            btnGuiEmail.TabIndex = 2;
            btnGuiEmail.Text = " Gửi Vé Qua Email";
            btnGuiEmail.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnGuiEmail.UseVisualStyleBackColor = false;
            // 
            // btnHuyVe
            // 
            btnHuyVe.BackColor = Color.FromArgb(239, 68, 68);
            btnHuyVe.Cursor = Cursors.Hand;
            btnHuyVe.FlatAppearance.BorderSize = 0;
            btnHuyVe.FlatStyle = FlatStyle.Flat;
            btnHuyVe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHuyVe.ForeColor = Color.White;
            btnHuyVe.IconChar = FontAwesome.Sharp.IconChar.Trash;
            btnHuyVe.IconColor = Color.White;
            btnHuyVe.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnHuyVe.IconSize = 18;
            btnHuyVe.Location = new Point(47, 124);
            btnHuyVe.Margin = new Padding(4, 0, 4, 0);
            btnHuyVe.Name = "btnHuyVe";
            btnHuyVe.Padding = new Padding(8, 0, 10, 0);
            btnHuyVe.Size = new Size(130, 38);
            btnHuyVe.TabIndex = 3;
            btnHuyVe.Text = " Hủy Vé Xe";
            btnHuyVe.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHuyVe.UseVisualStyleBackColor = false;
            // 
            // btnQuayLai
            // 
            btnQuayLai.BackColor = Color.White;
            btnQuayLai.Cursor = Cursors.Hand;
            btnQuayLai.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnQuayLai.FlatStyle = FlatStyle.Flat;
            btnQuayLai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnQuayLai.ForeColor = Color.FromArgb(71, 85, 105);
            btnQuayLai.IconChar = FontAwesome.Sharp.IconChar.ArrowLeft;
            btnQuayLai.IconColor = Color.FromArgb(71, 85, 105);
            btnQuayLai.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnQuayLai.IconSize = 18;
            btnQuayLai.Location = new Point(4, 162);
            btnQuayLai.Margin = new Padding(4, 0, 4, 0);
            btnQuayLai.Name = "btnQuayLai";
            btnQuayLai.Padding = new Padding(8, 0, 10, 0);
            btnQuayLai.Size = new Size(173, 38);
            btnQuayLai.TabIndex = 4;
            btnQuayLai.Text = " Quay Lại Đặt Vé";
            btnQuayLai.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnQuayLai.UseVisualStyleBackColor = false;
            // 
            // lblLuuYQuyDinh
            // 
            lblLuuYQuyDinh.AutoSize = true;
            lblLuuYQuyDinh.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblLuuYQuyDinh.ForeColor = Color.FromArgb(220, 38, 38);
            lblLuuYQuyDinh.Location = new Point(12, 19);
            lblLuuYQuyDinh.Name = "lblLuuYQuyDinh";
            lblLuuYQuyDinh.Size = new Size(546, 20);
            lblLuuYQuyDinh.TabIndex = 0;
            lblLuuYQuyDinh.Text = "* Quy định vận tải: Quý khách chỉ được hủy vé trước giờ khởi hành tối thiểu 60 phút.";
            // 
            // grpTimKiem
            // 
            grpTimKiem.BackColor = Color.White;
            grpTimKiem.Controls.Add(tlpTimKiem);
            grpTimKiem.Dock = DockStyle.Top;
            grpTimKiem.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpTimKiem.ForeColor = Color.FromArgb(15, 23, 42);
            grpTimKiem.Location = new Point(15, 15);
            grpTimKiem.Name = "grpTimKiem";
            grpTimKiem.Padding = new Padding(12);
            grpTimKiem.Size = new Size(1170, 98);
            grpTimKiem.TabIndex = 0;
            grpTimKiem.TabStop = false;
            grpTimKiem.Text = " Tra Cứu - Lọc Vé ";
            // 
            // tlpTimKiem
            // 
            tlpTimKiem.ColumnCount = 6;
            tlpTimKiem.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95F));
            tlpTimKiem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpTimKiem.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tlpTimKiem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpTimKiem.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpTimKiem.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
            tlpTimKiem.Controls.Add(lblTimKiem, 0, 0);
            tlpTimKiem.Controls.Add(txtTimKiem, 1, 0);
            tlpTimKiem.Controls.Add(lblLocTrangThai, 2, 0);
            tlpTimKiem.Controls.Add(cboTrangThai, 3, 0);
            tlpTimKiem.Controls.Add(btnTimKiem, 4, 0);
            tlpTimKiem.Controls.Add(btnLamMoi, 5, 0);
            tlpTimKiem.Dock = DockStyle.Fill;
            tlpTimKiem.Location = new Point(12, 35);
            tlpTimKiem.Name = "tlpTimKiem";
            tlpTimKiem.RowCount = 1;
            tlpTimKiem.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTimKiem.Size = new Size(1146, 51);
            tlpTimKiem.TabIndex = 0;
            // 
            // lblTimKiem
            // 
            lblTimKiem.Anchor = AnchorStyles.Left;
            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 9F);
            lblTimKiem.ForeColor = Color.FromArgb(71, 85, 105);
            lblTimKiem.Location = new Point(3, 15);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(73, 20);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.Location = new Point(98, 11);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập mã vé, họ tên hoặc số điện thoại...";
            txtTimKiem.Size = new Size(376, 29);
            txtTimKiem.TabIndex = 1;
            // 
            // lblLocTrangThai
            // 
            lblLocTrangThai.Anchor = AnchorStyles.Left;
            lblLocTrangThai.AutoSize = true;
            lblLocTrangThai.Font = new Font("Segoe UI", 9F);
            lblLocTrangThai.ForeColor = Color.FromArgb(71, 85, 105);
            lblLocTrangThai.Location = new Point(480, 15);
            lblLocTrangThai.Name = "lblLocTrangThai";
            lblLocTrangThai.Size = new Size(78, 20);
            lblLocTrangThai.TabIndex = 2;
            lblLocTrangThai.Text = "Trạng thái:";
            // 
            // cboTrangThai
            // 
            cboTrangThai.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Font = new Font("Segoe UI", 9.5F);
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(580, 11);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(307, 29);
            cboTrangThai.TabIndex = 3;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Anchor = AnchorStyles.None;
            btnTimKiem.BackColor = Color.FromArgb(234, 88, 12);
            btnTimKiem.Cursor = Cursors.Hand;
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.IconChar = FontAwesome.Sharp.IconChar.Search;
            btnTimKiem.IconColor = Color.White;
            btnTimKiem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnTimKiem.IconSize = 18;
            btnTimKiem.Location = new Point(893, 6);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Padding = new Padding(8, 0, 10, 0);
            btnTimKiem.Size = new Size(124, 38);
            btnTimKiem.TabIndex = 4;
            btnTimKiem.Text = " Tìm Kiếm";
            btnTimKiem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.None;
            btnLamMoi.BackColor = Color.White;
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.FromArgb(71, 85, 105);
            btnLamMoi.IconChar = FontAwesome.Sharp.IconChar.RotateBack;
            btnLamMoi.IconColor = Color.FromArgb(71, 85, 105);
            btnLamMoi.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnLamMoi.IconSize = 18;
            btnLamMoi.Location = new Point(1023, 6);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Padding = new Padding(8, 0, 10, 0);
            btnLamMoi.Size = new Size(120, 38);
            btnLamMoi.TabIndex = 5;
            btnLamMoi.Text = " Làm Mới";
            btnLamMoi.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // UcCustomerTicketHistory
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(pnlMainContainer);
            Font = new Font("Segoe UI", 9F);
            Name = "UcCustomerTicketHistory";
            Size = new Size(1200, 750);
            pnlMainContainer.ResumeLayout(false);
            grpDanhSachVe.ResumeLayout(false);
            pnlPagination.ResumeLayout(false);
            pnlPagination.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
            pnlBottomActions.ResumeLayout(false);
            pnlBottomActions.PerformLayout();
            flpButtons.ResumeLayout(false);
            grpTimKiem.ResumeLayout(false);
            tlpTimKiem.ResumeLayout(false);
            tlpTimKiem.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMainContainer;
        private GroupBox grpDanhSachVe;
        private DataGridView dgvTickets;
        private FlowLayoutPanel pnlPagination;
        private Label lblPageInfo;
        private FontAwesome.Sharp.IconButton btnPrevPage;
        private FontAwesome.Sharp.IconButton btnNextPage;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colTicketCode;
        private DataGridViewTextBoxColumn colRoute;
        private DataGridViewTextBoxColumn colSeatNumber;
        private DataGridViewTextBoxColumn colDepartureTime;
        private DataGridViewTextBoxColumn colTicketStatus;
        private Panel pnlBottomActions;
        private FlowLayoutPanel flpButtons;
        private FontAwesome.Sharp.IconButton btnChiTiet;
        private FontAwesome.Sharp.IconButton btnInVe;
        private FontAwesome.Sharp.IconButton btnGuiEmail;
        private FontAwesome.Sharp.IconButton btnHuyVe;
        private FontAwesome.Sharp.IconButton btnQuayLai;
        private Label lblLuuYQuyDinh;
        private GroupBox grpTimKiem;
        private TableLayoutPanel tlpTimKiem;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Label lblLocTrangThai;
        private ComboBox cboTrangThai;
        private FontAwesome.Sharp.IconButton btnTimKiem;
        private FontAwesome.Sharp.IconButton btnLamMoi;
    }
}
