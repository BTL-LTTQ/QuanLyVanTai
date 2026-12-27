namespace QuanLyVanTai.UI.UserControls
{
    partial class UcManageStaff
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Label lblStatTotal;
        private System.Windows.Forms.Label lblStatActive;
        private System.Windows.Forms.Label lblStatLocked;
        private System.Windows.Forms.Label lblStatAdmin;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.ComboBox cboStatus;
        private FontAwesome.Sharp.IconButton btnRefresh;
        private FontAwesome.Sharp.IconButton btnAdd;
        private FontAwesome.Sharp.IconButton btnEdit;
        private FontAwesome.Sharp.IconButton btnExport;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataGridView dgvStaff;
        private System.Windows.Forms.FlowLayoutPanel pnlPagination;
        private System.Windows.Forms.Label lblPageInfo;
        private FontAwesome.Sharp.IconButton btnPrevPage;
        private FontAwesome.Sharp.IconButton btnNextPage;
        private System.Windows.Forms.Panel pnlDetail;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cboRole2;
        private System.Windows.Forms.Label lblDetailStatus;
        private System.Windows.Forms.ComboBox cboDetailStatus;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Label lblPasswordHint;
        private FontAwesome.Sharp.IconButton btnSave;
        private FontAwesome.Sharp.IconButton btnCancel;
        private FontAwesome.Sharp.IconButton btnDelete;
        private FontAwesome.Sharp.IconButton btnResetPwd;
        private System.Windows.Forms.FlowLayoutPanel pnlActions;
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
            btnExport = new FontAwesome.Sharp.IconButton();
            btnRefresh = new FontAwesome.Sharp.IconButton();
            cboStatus = new ComboBox();
            cboRole = new ComboBox();
            txtKeyword = new TextBox();
            btnAdd = new FontAwesome.Sharp.IconButton();
            btnEdit = new FontAwesome.Sharp.IconButton();
            splitMain = new SplitContainer();
            dgvStaff = new DataGridView();
            pnlDetail = new Panel();
            lblPasswordHint = new Label();
            txtNewPassword = new TextBox();
            lblNewPassword = new Label();
            cboDetailStatus = new ComboBox();
            lblDetailStatus = new Label();
            cboRole2 = new ComboBox();
            lblRole = new Label();
            txtPhone = new TextBox();
            lblPhone = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtFullName = new TextBox();
            lblFullName = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblDetailTitle = new Label();
            btnSave = new FontAwesome.Sharp.IconButton();
            btnCancel = new FontAwesome.Sharp.IconButton();
            btnDelete = new FontAwesome.Sharp.IconButton();
            btnResetPwd = new FontAwesome.Sharp.IconButton();
            pnlActions = new FlowLayoutPanel();
            pnlPagination = new FlowLayoutPanel();
            lblPageInfo = new Label();
            btnPrevPage = new FontAwesome.Sharp.IconButton();
            btnNextPage = new FontAwesome.Sharp.IconButton();
            errorProviderMain = new ErrorProvider(components);
            pnlHeader.SuspendLayout();
            pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStaff).BeginInit();
            pnlDetail.SuspendLayout();
            pnlActions.SuspendLayout();
            pnlPagination.SuspendLayout();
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
            lblHeaderTitle.Text = "👥 QUẢN LÝ TÀI KHOẢN NHÂN VIÊN";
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
            pnlToolbar.Controls.Add(btnExport);
            pnlToolbar.Controls.Add(btnRefresh);
            pnlToolbar.Controls.Add(cboStatus);
            pnlToolbar.Controls.Add(cboRole);
            pnlToolbar.Controls.Add(txtKeyword);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 130);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(15, 10, 15, 10);
            pnlToolbar.Size = new Size(1200, 58);
            pnlToolbar.TabIndex = 2;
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
            btnExport.Location = new Point(658, 10);
            btnExport.Name = "btnExport";
            btnExport.Padding = new Padding(8, 0, 10, 0);
            btnExport.Size = new Size(129, 38);
            btnExport.TabIndex = 4;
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
            btnRefresh.Location = new Point(535, 10);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new Padding(8, 0, 10, 0);
            btnRefresh.Size = new Size(132, 38);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = " Làm mới";
            btnRefresh.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(415, 15);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(110, 28);
            cboStatus.TabIndex = 2;
            // 
            // cboRole
            // 
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.FormattingEnabled = true;
            cboRole.Location = new Point(245, 15);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(160, 28);
            cboRole.TabIndex = 1;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(15, 15);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "🔍 Tên đăng nhập, họ tên, email...";
            txtKeyword.Size = new Size(220, 27);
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
            btnAdd.IconChar = FontAwesome.Sharp.IconChar.UserPlus;
            btnAdd.IconColor = Color.White;
            btnAdd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAdd.IconSize = 18;
            btnAdd.Location = new Point(959, 10);
            btnAdd.Margin = new Padding(4, 0, 4, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(8, 0, 10, 0);
            btnAdd.Size = new Size(105, 38);
            btnAdd.TabIndex = 1;
            btnAdd.Text = " Thêm";
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.UseVisualStyleBackColor = false;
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
            btnEdit.Location = new Point(851, 10);
            btnEdit.Margin = new Padding(4, 0, 4, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Padding = new Padding(8, 0, 10, 0);
            btnEdit.Size = new Size(100, 38);
            btnEdit.TabIndex = 2;
            btnEdit.Text = " Sửa";
            btnEdit.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEdit.UseVisualStyleBackColor = false;
            // 
            // splitMain
            // 
            splitMain.BackColor = Color.FromArgb(226, 232, 240);
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 188);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(dgvStaff);
            splitMain.Panel1.Controls.Add(pnlPagination);
            splitMain.Panel1MinSize = 450;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(pnlDetail);
            splitMain.Panel2MinSize = 350;
            splitMain.Size = new Size(1200, 504);
            splitMain.SplitterDistance = 750;
            splitMain.SplitterWidth = 6;
            splitMain.TabIndex = 3;
            // 
            // dgvStaff
            // 
            dgvStaff.AllowUserToAddRows = false;
            dgvStaff.AllowUserToDeleteRows = false;
            dgvStaff.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStaff.BackgroundColor = Color.White;
            dgvStaff.BorderStyle = BorderStyle.None;
            dgvStaff.ColumnHeadersHeight = 42;
            dgvStaff.Dock = DockStyle.Fill;
            dgvStaff.EnableHeadersVisualStyles = false;
            dgvStaff.Location = new Point(0, 0);
            dgvStaff.MultiSelect = false;
            dgvStaff.Name = "dgvStaff";
            dgvStaff.ReadOnly = true;
            dgvStaff.RowHeadersVisible = false;
            dgvStaff.RowHeadersWidth = 51;
            dgvStaff.RowTemplate.Height = 42;
            dgvStaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStaff.Size = new Size(750, 504);
            dgvStaff.TabIndex = 0;
            // 
            // pnlDetail
            // 
            pnlDetail.AutoScroll = true;
            pnlDetail.BackColor = Color.White;
            pnlDetail.Controls.Add(lblPasswordHint);
            pnlDetail.Controls.Add(txtNewPassword);
            pnlDetail.Controls.Add(lblNewPassword);
            pnlDetail.Controls.Add(cboDetailStatus);
            pnlDetail.Controls.Add(lblDetailStatus);
            pnlDetail.Controls.Add(cboRole2);
            pnlDetail.Controls.Add(lblRole);
            pnlDetail.Controls.Add(txtPhone);
            pnlDetail.Controls.Add(lblPhone);
            pnlDetail.Controls.Add(txtEmail);
            pnlDetail.Controls.Add(lblEmail);
            pnlDetail.Controls.Add(txtFullName);
            pnlDetail.Controls.Add(lblFullName);
            pnlDetail.Controls.Add(txtUsername);
            pnlDetail.Controls.Add(lblUsername);
            pnlDetail.Controls.Add(lblDetailTitle);
            pnlDetail.Dock = DockStyle.Fill;
            pnlDetail.Location = new Point(0, 0);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Padding = new Padding(18);
            pnlDetail.Size = new Size(444, 504);
            pnlDetail.TabIndex = 0;
            // 
            // lblPasswordHint
            // 
            lblPasswordHint.AutoSize = true;
            lblPasswordHint.Font = new Font("Segoe UI", 8F);
            lblPasswordHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblPasswordHint.Location = new Point(18, 462);
            lblPasswordHint.Name = "lblPasswordHint";
            lblPasswordHint.Size = new Size(259, 19);
            lblPasswordHint.TabIndex = 15;
            lblPasswordHint.Text = "Để trống nếu không muốn đổi mật khẩu";
            // 
            // txtNewPassword
            // 
            txtNewPassword.Location = new Point(18, 432);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(330, 27);
            txtNewPassword.TabIndex = 14;
            txtNewPassword.UseSystemPasswordChar = true;
            // 
            // lblNewPassword
            // 
            lblNewPassword.AutoSize = true;
            lblNewPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNewPassword.ForeColor = Color.FromArgb(71, 85, 105);
            lblNewPassword.Location = new Point(18, 410);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Size = new Size(81, 20);
            lblNewPassword.TabIndex = 13;
            lblNewPassword.Text = "Mật Khẩu:";
            // 
            // cboDetailStatus
            // 
            cboDetailStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDetailStatus.FormattingEnabled = true;
            cboDetailStatus.Location = new Point(18, 372);
            cboDetailStatus.Name = "cboDetailStatus";
            cboDetailStatus.Size = new Size(330, 28);
            cboDetailStatus.TabIndex = 12;
            // 
            // lblDetailStatus
            // 
            lblDetailStatus.AutoSize = true;
            lblDetailStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblDetailStatus.Location = new Point(18, 350);
            lblDetailStatus.Name = "lblDetailStatus";
            lblDetailStatus.Size = new Size(87, 20);
            lblDetailStatus.TabIndex = 11;
            lblDetailStatus.Text = "Trạng Thái:";
            // 
            // cboRole2
            // 
            cboRole2.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole2.FormattingEnabled = true;
            cboRole2.Location = new Point(18, 312);
            cboRole2.Name = "cboRole2";
            cboRole2.Size = new Size(330, 28);
            cboRole2.TabIndex = 10;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRole.ForeColor = Color.FromArgb(71, 85, 105);
            lblRole.Location = new Point(18, 290);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(61, 20);
            lblRole.TabIndex = 9;
            lblRole.Text = "Vai Trò:";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(18, 252);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(330, 27);
            txtPhone.TabIndex = 8;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPhone.ForeColor = Color.FromArgb(71, 85, 105);
            lblPhone.Location = new Point(18, 230);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(109, 20);
            lblPhone.TabIndex = 7;
            lblPhone.Text = "Số Điện Thoại:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(18, 192);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(330, 27);
            txtEmail.TabIndex = 6;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(71, 85, 105);
            lblEmail.Location = new Point(18, 170);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(51, 20);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "Email:";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(18, 132);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(330, 27);
            txtFullName.TabIndex = 4;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFullName.ForeColor = Color.FromArgb(71, 85, 105);
            lblFullName.Location = new Point(18, 110);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(94, 20);
            lblFullName.TabIndex = 3;
            lblFullName.Text = "Họ Và Tên *:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(18, 72);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(330, 27);
            txtUsername.TabIndex = 2;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(71, 85, 105);
            lblUsername.Location = new Point(18, 50);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(132, 20);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Tên Đăng Nhập *:";
            // 
            // lblDetailTitle
            // 
            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailTitle.ForeColor = Color.FromArgb(234, 88, 12);
            lblDetailTitle.Location = new Point(18, 15);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new Size(196, 25);
            lblDetailTitle.TabIndex = 0;
            lblDetailTitle.Text = "CHI TIẾT TÀI KHOẢN";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(234, 88, 12);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.IconChar = FontAwesome.Sharp.IconChar.Save;
            btnSave.IconColor = Color.White;
            btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSave.IconSize = 18;
            btnSave.Location = new Point(1072, 10);
            btnSave.Margin = new Padding(4, 0, 4, 0);
            btnSave.Name = "btnSave";
            btnSave.Padding = new Padding(8, 0, 10, 0);
            btnSave.Size = new Size(100, 38);
            btnSave.TabIndex = 0;
            btnSave.Text = " Lưu";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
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
            btnCancel.Location = new Point(485, 10);
            btnCancel.Margin = new Padding(4, 0, 4, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Padding = new Padding(8, 0, 10, 0);
            btnCancel.Size = new Size(100, 38);
            btnCancel.TabIndex = 5;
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
            btnDelete.IconChar = FontAwesome.Sharp.IconChar.Trash;
            btnDelete.IconColor = Color.White;
            btnDelete.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnDelete.IconSize = 18;
            btnDelete.Location = new Point(593, 10);
            btnDelete.Margin = new Padding(4, 0, 4, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Padding = new Padding(8, 0, 10, 0);
            btnDelete.Size = new Size(100, 38);
            btnDelete.TabIndex = 4;
            btnDelete.Text = " Xóa";
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnResetPwd
            // 
            btnResetPwd.BackColor = Color.White;
            btnResetPwd.Cursor = Cursors.Hand;
            btnResetPwd.FlatAppearance.BorderColor = Color.FromArgb(253, 186, 116);
            btnResetPwd.FlatStyle = FlatStyle.Flat;
            btnResetPwd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnResetPwd.ForeColor = Color.FromArgb(234, 88, 12);
            btnResetPwd.IconChar = FontAwesome.Sharp.IconChar.Key;
            btnResetPwd.IconColor = Color.FromArgb(234, 88, 12);
            btnResetPwd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnResetPwd.IconSize = 18;
            btnResetPwd.Location = new Point(701, 10);
            btnResetPwd.Margin = new Padding(4, 0, 4, 0);
            btnResetPwd.Name = "btnResetPwd";
            btnResetPwd.Padding = new Padding(8, 0, 10, 0);
            btnResetPwd.Size = new Size(142, 38);
            btnResetPwd.TabIndex = 3;
            btnResetPwd.Text = " Đặt lại MK";
            btnResetPwd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnResetPwd.UseVisualStyleBackColor = false;
            // 
            // pnlActions
            // 
            pnlActions.BackColor = Color.White;
            pnlActions.Controls.Add(btnSave);
            pnlActions.Controls.Add(btnAdd);
            pnlActions.Controls.Add(btnEdit);
            pnlActions.Controls.Add(btnResetPwd);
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
            // pnlPagination
            // 
            pnlPagination.BackColor = Color.White;
            pnlPagination.Controls.Add(btnNextPage);
            pnlPagination.Controls.Add(lblPageInfo);
            pnlPagination.Controls.Add(btnPrevPage);
            pnlPagination.Dock = DockStyle.Bottom;
            pnlPagination.FlowDirection = FlowDirection.RightToLeft;
            pnlPagination.Location = new Point(0, 398);
            pnlPagination.Name = "pnlPagination";
            pnlPagination.Padding = new Padding(12, 7, 12, 7);
            pnlPagination.Size = new Size(500, 46);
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
            // UcManageStaff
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
            Name = "UcManageStaff";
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
            ((System.ComponentModel.ISupportInitialize)dgvStaff).EndInit();
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            pnlActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errorProviderMain).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
