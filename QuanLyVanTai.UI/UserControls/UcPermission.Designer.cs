namespace QuanLyVanTai.UI.UserControls
{
    partial class UcPermission
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlHeader = new System.Windows.Forms.Panel();
            label1 = new System.Windows.Forms.Label();
            pnlToolbar = new System.Windows.Forms.Panel();
            label2 = new System.Windows.Forms.Label();
            cboVaiTro = new System.Windows.Forms.ComboBox();
            pnlContent = new System.Windows.Forms.Panel();
            dgvPhanQuyen = new System.Windows.Forms.DataGridView();
            colMenu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colXem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colThem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colSua = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colXoa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            pnlActions = new System.Windows.Forms.FlowLayoutPanel();
            btnLuu = new FontAwesome.Sharp.IconButton();
            pnlHeader.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhanQuyen).BeginInit();
            pnlActions.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = System.Drawing.Color.White;
            pnlHeader.Controls.Add(label1);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new System.Windows.Forms.Padding(20, 12, 20, 12);
            pnlHeader.Size = new System.Drawing.Size(1000, 50);
            pnlHeader.TabIndex = 0;
            // 
            // label1
            // 
            label1.Dock = System.Windows.Forms.DockStyle.Fill;
            label1.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            label1.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            label1.Location = new System.Drawing.Point(20, 12);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(960, 26);
            label1.TabIndex = 0;
            label1.Text = "🔐 PHÂN QUYỀN THEO VAI TRÒ";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = System.Drawing.Color.White;
            pnlToolbar.Controls.Add(cboVaiTro);
            pnlToolbar.Controls.Add(label2);
            pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            pnlToolbar.Location = new System.Drawing.Point(0, 50);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new System.Windows.Forms.Padding(20, 12, 20, 12);
            pnlToolbar.Size = new System.Drawing.Size(1000, 60);
            pnlToolbar.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            label2.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            label2.Location = new System.Drawing.Point(20, 19);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(62, 21);
            label2.TabIndex = 0;
            label2.Text = "Vai trò:";
            // 
            // cboVaiTro
            // 
            cboVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboVaiTro.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cboVaiTro.FormattingEnabled = true;
            cboVaiTro.Items.AddRange(new object[] { "Quản trị viên", "Quản lý", "Nhân viên bán vé" });
            cboVaiTro.Location = new System.Drawing.Point(92, 15);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.Size = new System.Drawing.Size(340, 29);
            cboVaiTro.TabIndex = 1;
            cboVaiTro.SelectedIndexChanged += cboVaiTro_SelectedIndexChanged;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            pnlContent.Controls.Add(dgvPhanQuyen);
            pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlContent.Location = new System.Drawing.Point(0, 110);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new System.Windows.Forms.Padding(20, 12, 20, 12);
            pnlContent.Size = new System.Drawing.Size(1000, 513);
            pnlContent.TabIndex = 2;
            // 
            // dgvPhanQuyen
            // 
            dgvPhanQuyen.AllowUserToAddRows = false;
            dgvPhanQuyen.AllowUserToDeleteRows = false;
            dgvPhanQuyen.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhanQuyen.BackgroundColor = System.Drawing.Color.White;
            dgvPhanQuyen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvPhanQuyen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhanQuyen.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colMenu, colXem, colThem, colSua, colXoa });
            dgvPhanQuyen.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvPhanQuyen.Location = new System.Drawing.Point(20, 12);
            dgvPhanQuyen.Name = "dgvPhanQuyen";
            dgvPhanQuyen.RowHeadersVisible = false;
            dgvPhanQuyen.RowHeadersWidth = 51;
            dgvPhanQuyen.Size = new System.Drawing.Size(960, 489);
            dgvPhanQuyen.TabIndex = 0;
            // 
            // colMenu
            // 
            colMenu.HeaderText = "Menu/ Chức Năng";
            colMenu.MinimumWidth = 6;
            colMenu.Name = "colMenu";
            colMenu.Width = 125;
            // 
            // colXem
            // 
            colXem.HeaderText = "Xem";
            colXem.MinimumWidth = 6;
            colXem.Name = "colXem";
            colXem.Width = 125;
            // 
            // colThem
            // 
            colThem.HeaderText = "Thêm";
            colThem.MinimumWidth = 6;
            colThem.Name = "colThem";
            colThem.Width = 125;
            // 
            // colSua
            // 
            colSua.HeaderText = "Sửa";
            colSua.MinimumWidth = 6;
            colSua.Name = "colSua";
            colSua.Width = 125;
            // 
            // colXoa
            // 
            colXoa.HeaderText = "Xóa";
            colXoa.MinimumWidth = 6;
            colXoa.Name = "colXoa";
            colXoa.Width = 125;
            // 
            // pnlActions
            // 
            pnlActions.BackColor = System.Drawing.Color.White;
            pnlActions.Controls.Add(btnLuu);
            pnlActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            pnlActions.Location = new System.Drawing.Point(0, 623);
            pnlActions.Name = "pnlActions";
            pnlActions.Padding = new System.Windows.Forms.Padding(12, 10, 12, 8);
            pnlActions.Size = new System.Drawing.Size(1000, 58);
            pnlActions.TabIndex = 3;
            pnlActions.WrapContents = true;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLuu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnLuu.ForeColor = System.Drawing.Color.White;
            btnLuu.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            btnLuu.IconColor = System.Drawing.Color.White;
            btnLuu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnLuu.IconSize = 18;
            btnLuu.ImageAlign = ContentAlignment.MiddleCenter;
            btnLuu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            btnLuu.Name = "btnLuu";
            btnLuu.Padding = new System.Windows.Forms.Padding(8, 0, 10, 0);
            btnLuu.Size = new System.Drawing.Size(145, 38);
            btnLuu.TabIndex = 0;
            btnLuu.Text = " Lưu Quyền";
            btnLuu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            btnLuu.UseVisualStyleBackColor = false;
            // 
            // UcPermission
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            Controls.Add(pnlContent);
            Controls.Add(pnlActions);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            Name = "UcPermission";
            Size = new System.Drawing.Size(1000, 681);
            pnlHeader.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPhanQuyen).EndInit();
            pnlActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboVaiTro;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.DataGridView dgvPhanQuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMenu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colXem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSua;
        private System.Windows.Forms.DataGridViewTextBoxColumn colXoa;
        private System.Windows.Forms.FlowLayoutPanel pnlActions;
        private FontAwesome.Sharp.IconButton btnLuu;
    }
}
