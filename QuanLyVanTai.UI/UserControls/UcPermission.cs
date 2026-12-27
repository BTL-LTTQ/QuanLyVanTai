using Core.Configs;
using Core.Security;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL.Models;

namespace QuanLyVanTai.UI.UserControls
{
    public partial class UcPermission : UserControl
    {
        private readonly PermissionService _permissionService = new();
        private readonly AuditLogService _auditLogService = new();

        public UcPermission()
        {
            InitializeComponent();

            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || this.DesignMode)
            {
                return;
            }

            if (!AuthorizationGuard.GuardFormAccess(this, SystemMenus.Permission))
                return;

            SetupGiaoDien();
            SetupDataGridView();
            LoadVaiTro();

            btnLuu.Click += async (s, e) => await LuuQuyenAsync();
        }

        private async void cboVaiTro_SelectedIndexChanged(object? sender, EventArgs e)
        {
            await LoadQuyenTheoVaiTroAsync();
        }

        private void SetupGiaoDien()
        {
            this.Font = ThemeConfig.MainFont;
            this.BackColor = ThemeConfig.BackgroundColor;

            ThemeConfig.StyleActionBar(pnlActions, alignRight: true);
            ThemeConfig.StyleButton(btnLuu, ButtonRole.Primary, IconChar.FloppyDisk);

            dgvPhanQuyen.AllowUserToAddRows = false;
            ThemeConfig.StyleDataGridView(dgvPhanQuyen, rowHeight: 40, headerHeight: 44, preserveHeaderAlignment: true, preserveCellAlignment: true);
            dgvPhanQuyen.AllowUserToAddRows = false;
            dgvPhanQuyen.AllowUserToDeleteRows = false;
            dgvPhanQuyen.AllowUserToResizeRows = false;
            dgvPhanQuyen.AllowUserToResizeColumns = false;
            dgvPhanQuyen.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhanQuyen.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPhanQuyen.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPhanQuyen.MultiSelect = false;
        }

        private void LoadVaiTro()
        {
            cboVaiTro.Items.Clear();
            foreach (var role in SystemRoles.AllRoles)
            {
                cboVaiTro.Items.Add(role);
            }

            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.SelectedIndex = 0;
        }

        private void SetupDataGridView()
        {
            dgvPhanQuyen.Columns.Clear();

            // Menu Code (Hidden)
            dgvPhanQuyen.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMenuCode",
                HeaderText = "Mã",
                Visible = false
            });

            // Chức năng
            dgvPhanQuyen.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colChucNang",
                HeaderText = "Menu / Chức Năng",
                FillWeight = 200,
                ReadOnly = true,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });

            // Quyền Xem
            dgvPhanQuyen.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "colXem",
                HeaderText = "Xem",
                FillWeight = 75,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // Quyền Thêm
            dgvPhanQuyen.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "colThem",
                HeaderText = "Thêm",
                FillWeight = 75,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // Quyền Sửa
            dgvPhanQuyen.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "colSua",
                HeaderText = "Sửa",
                FillWeight = 75,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // Quyền Xóa
            dgvPhanQuyen.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "colXoa",
                HeaderText = "Xóa",
                FillWeight = 75,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // Quyền Xuất File
            dgvPhanQuyen.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "colXuat",
                HeaderText = "Xuất File",
                FillWeight = 85,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
        }

        private bool _isLoading = false;

        private string GetSelectedRoleCode()
        {
            int idx = cboVaiTro.SelectedIndex;
            if (idx >= 0 && idx < SystemRoles.AllRoles.Length)
                return SystemRoles.AllRoles[idx];
            return SystemRoles.Manager;
        }

        private async Task LoadQuyenTheoVaiTroAsync()
        {
            if (_isLoading) return;
            _isLoading = true;
            try
            {
                string vaiTro = GetSelectedRoleCode();
                var perms = await _permissionService.GetPermissionsByRoleAsync(vaiTro);

                dgvPhanQuyen.Rows.Clear();

            foreach (var menu in SystemMenus.AllMenus)
            {
                var perm = perms.FirstOrDefault(p => p.MenuCode == menu.Code);
                bool canView = perm?.CanView ?? (vaiTro == SystemRoles.Manager);
                bool canAdd = perm?.CanAdd ?? (vaiTro == SystemRoles.Manager);
                bool canEdit = perm?.CanEdit ?? (vaiTro == SystemRoles.Manager);
                bool canDelete = perm?.CanDelete ?? (vaiTro == SystemRoles.Manager);
                bool canExport = perm?.CanExport ?? (vaiTro == SystemRoles.Manager);

                dgvPhanQuyen.Rows.Add(
                    menu.Code,
                    menu.Name,
                    canView,
                    canAdd,
                    canEdit,
                    canDelete,
                    canExport
                );
            }

            // Quản lý là vai trò cao nhất, luôn có toàn quyền và không cần sửa
            bool isReadOnly = vaiTro == SystemRoles.Manager;
            foreach (DataGridViewRow row in dgvPhanQuyen.Rows)
            {
                row.Cells["colXem"].ReadOnly = isReadOnly;
                row.Cells["colThem"].ReadOnly = isReadOnly;
                row.Cells["colSua"].ReadOnly = isReadOnly;
                row.Cells["colXoa"].ReadOnly = isReadOnly;
                row.Cells["colXuat"].ReadOnly = isReadOnly;
            }

            btnLuu.Enabled = !isReadOnly && AuthorizationGuard.CheckAccess(SystemMenus.Permission, PermissionAction.Edit, showWarning: false);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private async Task LuuQuyenAsync()
        {
            string vaiTro = GetSelectedRoleCode();
            if (string.IsNullOrWhiteSpace(vaiTro)) return;

            if (!AuthorizationGuard.CheckAccess(SystemMenus.Permission, PermissionAction.Edit))
                return;

            dgvPhanQuyen.EndEdit();

            var permissionsToSave = new List<RolePermission>();
            foreach (DataGridViewRow row in dgvPhanQuyen.Rows)
            {
                string menuCode = row.Cells["colMenuCode"].Value?.ToString() ?? "";
                string menuName = row.Cells["colChucNang"].Value?.ToString() ?? "";
                bool canView = Convert.ToBoolean(row.Cells["colXem"].Value);
                bool canAdd = Convert.ToBoolean(row.Cells["colThem"].Value);
                bool canEdit = Convert.ToBoolean(row.Cells["colSua"].Value);
                bool canDelete = Convert.ToBoolean(row.Cells["colXoa"].Value);
                bool canExport = Convert.ToBoolean(row.Cells["colXuat"].Value);

                permissionsToSave.Add(new RolePermission
                {
                    RoleName = vaiTro,
                    MenuCode = menuCode,
                    MenuName = menuName,
                    CanView = canView,
                    CanAdd = canAdd,
                    CanEdit = canEdit,
                    CanDelete = canDelete,
                    CanExport = canExport
                });
            }

            var (success, msg) = await _permissionService.SavePermissionsAsync(vaiTro, permissionsToSave);
            if (success)
            {
                await _auditLogService.LogActionAsync(
                    "Sửa",
                    "Phân quyền",
                    vaiTro,
                    $"Cập nhật phân quyền động cho vai trò [{vaiTro}]."
                );

                MessageBox.Show(
                    $"Đã lưu thành công phân quyền cho vai trò [{vaiTro}].\nCác thay đổi đã được áp dụng ngay lập tức trên hệ thống!",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(msg, "Lỗi Lưu Phân Quyền", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}