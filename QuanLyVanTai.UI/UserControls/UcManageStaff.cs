using System.Net.Mail;
using System.Text.RegularExpressions;
using Core.Configs;
using Core.Helpers;
using Core.Security;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL.Models;
using QuanLyVanTai.UI.Utils;
using UserSession = Core.Security.UserSession;

namespace QuanLyVanTai.UI.UserControls
{
    public partial class UcManageStaff : UserControl
    {
        // ==========================================
        // SERVICES
        // ==========================================
        private readonly AccountService _accountService = new();
        private readonly AuditLogService _auditLogService = new();

        // ==========================================
        // STATE
        // ==========================================
        private bool _isAdding = false;
        private int? _selectedAccountId = null;

        // Danh sách roles theo model Account (đủ 3 vai trò để không gán nhầm Khách hàng thành Quản lý khi sửa)
        private static readonly string[] Roles =
        [
            SystemRoles.Manager,
            SystemRoles.TicketStaff,
            SystemRoles.Customer
        ];

        // Nhãn tiếng Việt tương ứng Roles (UiTranslator dịch theo ngôn ngữ); logic đọc mã theo vị trí.
        private static readonly string[] RoleLabels = ["Quản lý", "Nhân viên bán vé", "Khách hàng"];
        private static readonly string[] StatusLabels = ["Đang hoạt động", "Bị khóa"];
        private string? _selectedOriginalRole;
        private string? _selectedOriginalStatus;

        private const int StaffPageSize = 20;
        private int _currentPage = 1;
        private int _totalPages = 1;
        private List<Account> _loadedAccounts = [];

        public UcManageStaff()
        {
            InitializeComponent();

            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || this.DesignMode)
            {
                return;
            }

            if (!AuthorizationGuard.GuardFormAccess(this, SystemMenus.Staff))
                return;

            SetupRuntimeUI();
            WireEvents();
            ApplySecurity();
            CultureHelper.CultureChanged += OnCultureChanged;
            this.Disposed += (_, _) => CultureHelper.CultureChanged -= OnCultureChanged;
            _ = LoadDataAsync();
        }

        private void OnCultureChanged()
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                Invoke(new Action(OnCultureChanged));
                return;
            }
            dgvStaff.Invalidate();
            UpdatePageInfo();
        }

        private static string LocalizeRole(string role) => role switch
        {
            SystemRoles.Manager => UiTranslator.Translate(SystemRoles.Manager),
            SystemRoles.TicketStaff => UiTranslator.Translate(SystemRoles.TicketStaff),
            SystemRoles.Customer => UiTranslator.Translate(SystemRoles.Customer),
            _ => role
        };

        private static string LocalizeStatus(string status) => status switch
        {
            "Active" => UiTranslator.Translate("Đang hoạt động"),
            "Locked" => UiTranslator.Translate("Bị khóa"),
            _ => status
        };

        private void DgvStaff_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value is not string value) return;
            string colName = dgvStaff.Columns[e.ColumnIndex].Name;
            string localized = colName switch
            {
                "colRole" => LocalizeRole(value),
                "colStatus" => LocalizeStatus(value),
                _ => value
            };
            if (localized != value)
            {
                e.Value = localized;
                e.FormattingApplied = true;
            }
        }

        // ==========================================
        // SETUP RUNTIME UI
        // ==========================================
        private void SetupRuntimeUI()
        {
            this.Font = ThemeConfig.MainFont;
            this.BackColor = ThemeConfig.BackgroundColor;

            // Stats Cards
            pnlStats.Controls.Clear();
            var cardTotal = CreateStatCard("👤 Tổng tài khoản", "0", Color.FromArgb(234, 88, 12), 0, out lblStatTotal);
            var cardActive = CreateStatCard("✅ Đang hoạt động", "0", Color.FromArgb(16, 185, 129), 230, out lblStatActive);
            var cardLocked = CreateStatCard("🔒 Bị khóa", "0", Color.FromArgb(239, 68, 68), 460, out lblStatLocked);
            var cardAdmin = CreateStatCard("⚙️ Quản lý", "0", Color.FromArgb(139, 92, 246), 690, out lblStatAdmin);
            pnlStats.Controls.AddRange([cardTotal, cardActive, cardLocked, cardAdmin]);

            // Toolbar items
            cboRole.Items.Clear();
            cboRole.Items.Add("Tất cả vai trò");
            foreach (var r in RoleLabels) cboRole.Items.Add(r);
            cboRole.SelectedIndex = 0;

            cboStatus.Items.Clear();
            cboStatus.Items.Add("Tất cả");
            foreach (var s in StatusLabels) cboStatus.Items.Add(s);
            cboStatus.SelectedIndex = 0;

            ThemeConfig.StyleActionBar(pnlActions, alignRight: true);
            ThemeConfig.StyleButton(btnRefresh, ButtonRole.Secondary, IconChar.RotateLeft);
            ThemeConfig.StyleButton(btnExport, ButtonRole.Outline, IconChar.FileExcel);
            ThemeConfig.StyleButton(btnPrevPage, ButtonRole.Outline, IconChar.ChevronLeft);
            ThemeConfig.StyleButton(btnNextPage, ButtonRole.Outline, IconChar.ChevronRight);
            ThemeConfig.StyleButton(btnAdd, ButtonRole.Success, IconChar.UserPlus);
            ThemeConfig.StyleButton(btnEdit, ButtonRole.Warning, IconChar.PenToSquare);

            // DataGridView setup
            if (dgvStaff.Columns.Count == 0)
            {
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "ID", Visible = false });
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSTT", HeaderText = "STT", Width = 50, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "colUsername", HeaderText = "Tên Đăng Nhập", Width = 140, DefaultCellStyle = { Font = new Font("Segoe UI", 9F, FontStyle.Bold) } });
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFullName", HeaderText = "Họ Và Tên", Width = 170 });
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEmail", HeaderText = "Email", Width = 185 });
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPhone", HeaderText = "Điện Thoại", Width = 115, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRole", HeaderText = "Vai Trò", Width = 140, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStatus", HeaderText = "Trạng Thái", Width = 100, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
                dgvStaff.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCreated", HeaderText = "Ngày Tạo", Width = 110, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
            }

            ThemeConfig.StyleDataGridView(dgvStaff);
            dgvStaff.CellFormatting += DgvStaff_CellFormatting;
            DataGridViewHighlightHelper.AttachSearchHighlighter(dgvStaff, () => txtKeyword.Text);

            // Detail items
            cboDetailStatus.Items.Clear();
            foreach (var s in StatusLabels) cboDetailStatus.Items.Add(s);
            cboDetailStatus.SelectedIndex = 0;

            cboRole2.Items.Clear();
            foreach (var r in RoleLabels) cboRole2.Items.Add(r);
            cboRole2.SelectedIndex = Roles.Length > 0 ? Roles.Length - 1 : 0;

            ThemeConfig.StyleButton(btnSave, ButtonRole.Primary, IconChar.FloppyDisk);
            ThemeConfig.StyleButton(btnCancel, ButtonRole.Secondary, IconChar.Xmark);
            ThemeConfig.StyleButton(btnDelete, ButtonRole.Danger, IconChar.Trash);
            ThemeConfig.StyleButton(btnResetPwd, ButtonRole.Outline, IconChar.Key);

            // Ô nhập liệu dãn ra viền panel chi tiết khi kéo SplitContainer.
            DetailLayoutHelper.StretchFull(pnlDetail,
                txtUsername, txtFullName, txtEmail, txtPhone,
                cboRole2, cboDetailStatus, txtNewPassword);

            SetDetailMode(false);
        }

        private Panel CreateStatCard(string title, string value, Color accent, int x, out Label valueLabel)
        {
            var card = new Panel
            {
                Size = new Size(215, 64),
                Location = new Point(x, 0),
                BackColor = Color.White
            };
            card.Controls.Add(new Panel { Size = new Size(4, 64), Location = new Point(0, 0), BackColor = accent });
            card.Controls.Add(new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(14, 10),
                AutoSize = true
            });
            valueLabel = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = accent,
                Location = new Point(14, 28),
                AutoSize = true
            };
            card.Controls.Add(valueLabel);
            card.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            return card;
        }

        // ==========================================
        // WIRE EVENTS
        // ==========================================
        private bool _isRefreshing = false;

        private void WireEvents()
        {
            // Dùng debounce pattern để tránh nhiều event fire đồng thời → DbContext concurrent
            txtKeyword.TextChanged += (s, e) => ScheduleRefresh();
            cboRole.SelectedIndexChanged += (s, e) => ScheduleRefresh();
            cboStatus.SelectedIndexChanged += (s, e) => ScheduleRefresh();

            btnRefresh.Click += async (s, e) => await LoadDataAsync();
            btnAdd.Click += (s, e) => StartAdd();
            btnEdit.Click += (s, e) => StartEdit();
            btnExport.Click += async (s, e) => await ExportAsync();

            dgvStaff.SelectionChanged += DgvStaff_SelectionChanged;
            btnPrevPage.Click += (s, e) => ChangePage(_currentPage - 1);
            btnNextPage.Click += (s, e) => ChangePage(_currentPage + 1);

            txtUsername.TextChanged += (s, e) => errorProviderMain.SetError(txtUsername, string.Empty);
            txtFullName.TextChanged += (s, e) => errorProviderMain.SetError(txtFullName, string.Empty);
            txtEmail.TextChanged += (s, e) => errorProviderMain.SetError(txtEmail, string.Empty);
            txtPhone.TextChanged += (s, e) => errorProviderMain.SetError(txtPhone, string.Empty);
            txtNewPassword.TextChanged += (s, e) => errorProviderMain.SetError(txtNewPassword, string.Empty);

            txtUsername.Validating += (s, e) => ValidateUsername();
            txtFullName.Validating += (s, e) => ValidateFullName();
            txtEmail.Validating += (s, e) => ValidateEmail();
            txtPhone.Validating += (s, e) => ValidatePhone();
            txtNewPassword.Validating += (s, e) => ValidatePassword();

            btnSave.Click += async (s, e) => await SaveAsync();
            btnCancel.Click += (s, e) => CancelEdit();
            btnDelete.Click += async (s, e) => await DeleteAsync();
            btnResetPwd.Click += async (s, e) => await ResetPasswordAsync();
        }

        // Timer debounce: chờ 300ms sau lần thay đổi cuối mới gọi query → tránh concurrent
        private System.Windows.Forms.Timer? _debounceTimer;

        private void ScheduleRefresh()
        {
            _debounceTimer?.Stop();
            _debounceTimer?.Dispose();
            _debounceTimer = new System.Windows.Forms.Timer { Interval = 300 };
            _debounceTimer.Tick += async (s, e) =>
            {
                _debounceTimer?.Stop();
                _debounceTimer?.Dispose();
                _debounceTimer = null;
                _currentPage = 1;
                await RefreshGridAsync();
            };
            _debounceTimer.Start();
        }

        private void ApplySecurity()
        {
            AuthorizationGuard.ApplyControlSecurity(
                SystemMenus.Staff,
                btnAdd: btnAdd, btnEdit: btnEdit, btnExport: btnExport,
                hideWhenDenied: true);
        }

        // ==========================================
        // LOAD / REFRESH DATA
        // ==========================================
        private async Task LoadDataAsync()
        {
            try
            {
                await RefreshGridAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task RefreshGridAsync()
        {
            if (_isRefreshing) return;
            _isRefreshing = true;
            try
            {
                var criteria = new AccountFilterCriteria
                {
                    Keyword = txtKeyword.Text,
                    Role = cboRole.SelectedIndex > 0 ? Roles[cboRole.SelectedIndex - 1] : "Tất cả",
                    Status = cboStatus.SelectedIndex switch { 1 => "Active", 2 => "Locked", _ => "Tất cả" }
                };

                var accounts = await _accountService.SearchAndFilterAccountsAsync(criteria);
                _loadedAccounts = accounts;
                RenderPage();
                UpdateStats(accounts);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lọc dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private void ChangePage(int page)
        {
            if (_isAdding || btnSave.Enabled) return;
            int target = Math.Clamp(page, 1, _totalPages);
            if (target == _currentPage) return;
            _currentPage = target;
            RenderPage();
        }

        private void RenderPage()
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling(_loadedAccounts.Count / (double)StaffPageSize));
            _currentPage = Math.Clamp(_currentPage, 1, totalPages);
            _totalPages = totalPages;

            int startIndex = (_currentPage - 1) * StaffPageSize;
            var pageItems = _loadedAccounts
                .Skip(startIndex)
                .Take(StaffPageSize)
                .ToList();

            RenderGrid(pageItems, startIndex);
            UpdatePageInfo();
        }

        private void RenderGrid(List<Account> accounts, int startIndex = 0)
        {
            dgvStaff.Rows.Clear();

            for (int i = 0; i < accounts.Count; i++)
            {
                var a = accounts[i];
                int idx = dgvStaff.Rows.Add(
                    a.Id,
                    startIndex + i + 1,
                    a.Username,
                    a.FullName,
                    a.Email ?? "—",
                    a.PhoneNumber ?? "—",
                    a.Role,
                    a.Status,
                    a.CreatedAt.ToString("dd/MM/yyyy")
                );

                var row = dgvStaff.Rows[idx];

                var statusCell = row.Cells["colStatus"];
                statusCell.Style.ForeColor = a.Status == "Active"
                    ? Color.FromArgb(16, 185, 129)
                    : Color.FromArgb(239, 68, 68);
                statusCell.Style.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

                var roleCell = row.Cells["colRole"];
                roleCell.Style.ForeColor = a.Role == SystemRoles.Manager
                    ? Color.FromArgb(139, 92, 246)
                    : ThemeConfig.TextMain;
            }
        }

        private void UpdatePageInfo()
        {
            lblPageInfo.Text = _loadedAccounts.Count == 0
                ? UiTranslator.Translate("Trang 1/1 • 0 bản ghi")
                : string.Format(UiTranslator.Translate("Trang {0}/{1} • {2} bản ghi"), _currentPage, _totalPages, _loadedAccounts.Count);
            btnPrevPage.Enabled = _currentPage > 1;
            btnNextPage.Enabled = _currentPage < _totalPages;
        }

        private void UpdateStats(List<Account> accounts)
        {
            lblStatTotal.Text = accounts.Count.ToString();
            lblStatActive.Text = accounts.Count(a => a.Status == "Active").ToString();
            lblStatLocked.Text = accounts.Count(a => a.Status == "Locked").ToString();
            lblStatAdmin.Text = accounts.Count(a => a.Role == SystemRoles.Manager).ToString();
        }

        // ==========================================
        // DETAIL PANEL LOGIC
        // ==========================================
        private void DgvStaff_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isAdding || dgvStaff.SelectedRows.Count == 0) return;

            ClearErrors();

            var row = dgvStaff.SelectedRows[0];
            _selectedAccountId = Convert.ToInt32(row.Cells["colId"].Value);
            FillDetailFromRow(row);
            SetDetailMode(isEditing: false);
        }

        private void FillDetailFromRow(DataGridViewRow row)
        {
            txtUsername.Text = row.Cells["colUsername"].Value?.ToString() ?? "";
            txtFullName.Text = row.Cells["colFullName"].Value?.ToString() ?? "";
            txtEmail.Text = (row.Cells["colEmail"].Value?.ToString() ?? "").Replace("—", "");
            txtPhone.Text = (row.Cells["colPhone"].Value?.ToString() ?? "").Replace("—", "");
            txtNewPassword.Text = "";

            string role = row.Cells["colRole"].Value?.ToString() ?? "";
            _selectedOriginalRole = role;
            int roleIdx = Array.IndexOf(Roles, role);
            cboRole2.SelectedIndex = roleIdx >= 0 ? roleIdx : Roles.Length - 1;

            string status = row.Cells["colStatus"].Value?.ToString() ?? "Active";
            _selectedOriginalStatus = status;
            cboDetailStatus.SelectedIndex = status == "Locked" ? 1 : 0;
        }

        private void SetDetailMode(bool isEditing)
        {
            bool canEdit = UserSession.HasPermission(SystemMenus.Staff, PermissionAction.Edit);
            bool canDelete = UserSession.HasPermission(SystemMenus.Staff, PermissionAction.Delete);

            bool fieldsEnabled = isEditing || _isAdding;

            txtUsername.ReadOnly = !fieldsEnabled || !_isAdding; // Username chỉ nhập khi Thêm mới
            txtFullName.ReadOnly = !fieldsEnabled;
            txtEmail.ReadOnly = !fieldsEnabled;
            txtPhone.ReadOnly = !fieldsEnabled;
            cboRole2.Enabled = fieldsEnabled;
            cboDetailStatus.Enabled = fieldsEnabled;
            // Cho phép nhập mật khẩu mới cả khi đang xem chi tiết để dùng nút Reset mật khẩu
            bool canTypePassword = fieldsEnabled || (_selectedAccountId.HasValue && canEdit);
            txtNewPassword.ReadOnly = !canTypePassword;
            txtNewPassword.Visible = true;
            lblPasswordHint.Visible = !_isAdding && (fieldsEnabled || (_selectedAccountId.HasValue && canEdit));

            btnAdd.Enabled = !fieldsEnabled && UserSession.HasPermission(SystemMenus.Staff, PermissionAction.Add);
            btnEdit.Enabled = !fieldsEnabled && _selectedAccountId.HasValue && canEdit;
            btnSave.Enabled = fieldsEnabled;
            btnCancel.Enabled = fieldsEnabled;
            btnDelete.Enabled = !fieldsEnabled && _selectedAccountId.HasValue && canDelete;
            btnResetPwd.Enabled = !fieldsEnabled && _selectedAccountId.HasValue && canEdit;
            pnlPagination.Enabled = !fieldsEnabled;
        }

        private void StartAdd()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Staff, PermissionAction.Add)) return;

            _isAdding = true;
            _selectedAccountId = null;
            dgvStaff.ClearSelection();

            lblDetailTitle.Text = "THÊM TÀI KHOẢN MỚI";
            txtUsername.Text = "";
            txtFullName.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtNewPassword.Text = "";
            cboRole2.SelectedIndex = cboRole2.Items.Count - 1;
            cboDetailStatus.SelectedIndex = 0;

            ClearErrors();
            SetDetailMode(isEditing: true);
            txtUsername.Focus();
        }

        private void StartEdit()
        {
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Staff, PermissionAction.Edit)) return;
            if (!_selectedAccountId.HasValue)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _isAdding = false;
            lblDetailTitle.Text = "CẬP NHẬT TÀI KHOẢN";
            ClearErrors();
            SetDetailMode(isEditing: true);
            txtFullName.Focus();
        }

        private void CancelEdit()
        {
            _isAdding = false;
            _selectedAccountId = null;
            lblDetailTitle.Text = "CHI TIẾT TÀI KHOẢN";
            SetDetailMode(isEditing: false);
            dgvStaff.ClearSelection();
            ClearDetail();
        }

        private void ClearDetail()
        {
            ClearErrors();
            txtUsername.Text = "";
            txtFullName.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtNewPassword.Text = "";
        }

        // ==========================================
        // CRUD OPERATIONS
        // ==========================================
        private async Task SaveAsync()
        {
            if (!ValidateInput()) return;

            var account = new Account
            {
                Id = _selectedAccountId ?? 0,
                Username = txtUsername.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                PhoneNumber = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                Role = cboRole2.SelectedIndex >= 0 && cboRole2.SelectedIndex < Roles.Length ? Roles[cboRole2.SelectedIndex] : SystemRoles.TicketStaff,
                Status = cboDetailStatus.SelectedIndex == 1 ? "Locked" : "Active"
            };

            if (_isAdding)
            {
                if (!AuthorizationGuard.CheckAccess(SystemMenus.Staff, PermissionAction.Add)) return;

                string password = txtNewPassword.Text;
                var (ok, msg, created) = await _accountService.CreateAccountAsync(account, password);
                if (ok)
                {
                    ClearErrors();
                    await WriteAuditAsync("Thêm", created!.Id.ToString(), $"Thêm tài khoản [{created.Username}] vai trò [{created.Role}]");
                    MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _isAdding = false;
                    lblDetailTitle.Text = "CHI TIẾT TÀI KHOẢN";
                    SetDetailMode(isEditing: false);
                    _currentPage = 1;
                    await RefreshGridAsync();
                }
                else
                {
                    MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (_selectedAccountId.HasValue)
            {
                if (!AuthorizationGuard.CheckAccess(SystemMenus.Staff, PermissionAction.Edit)) return;

                account.Id = _selectedAccountId.Value;
                var (ok, msg) = await _accountService.UpdateAccountAsync(account);
                if (ok)
                {
                    ClearErrors();
                    string changeInfo = $"Cập nhật tài khoản [{account.Username}]";
                    if (!string.Equals(_selectedOriginalRole, account.Role, StringComparison.Ordinal))
                        changeInfo += $" | Vai trò: {_selectedOriginalRole} → {account.Role}";
                    if (!string.Equals(_selectedOriginalStatus, account.Status, StringComparison.Ordinal))
                        changeInfo += $" | Trạng thái: {_selectedOriginalStatus} → {account.Status}";
                    lblDetailTitle.Text = "CHI TIẾT TÀI KHOẢN";
                    await WriteAuditAsync("Sửa", account.Id.ToString(), changeInfo);
                    _selectedOriginalRole = account.Role;
                    _selectedOriginalStatus = account.Status;
                    MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SetDetailMode(isEditing: false);
                    await RefreshGridAsync();
                }
                else
                {
                    MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async Task DeleteAsync()
        {
            if (!_selectedAccountId.HasValue) return;
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Staff, PermissionAction.Delete)) return;

            // Không cho xóa chính mình
            if (_selectedAccountId.Value == UserSession.CurrentUserId)
            {
                MessageBox.Show("Không thể xóa tài khoản của chính bạn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = txtUsername.Text;
            var result = MessageBox.Show(
                $"Xóa mềm tài khoản [{username}]? Lịch sử vé và nhật ký liên quan sẽ được giữ nguyên.",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            string deletedId = _selectedAccountId.Value.ToString();
            var (ok, msg) = await _accountService.DeleteAccountAsync(_selectedAccountId.Value);
            if (ok)
            {
                await WriteAuditAsync("Xóa mềm", deletedId, $"Xóa mềm tài khoản [{username}]");
                MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _selectedAccountId = null;
                ClearDetail();
                SetDetailMode(isEditing: false);
                await RefreshGridAsync();
            }
            else
            {
                MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ResetPasswordAsync()
        {
            if (!_selectedAccountId.HasValue) return;
            if (!AuthorizationGuard.CheckAccess(SystemMenus.Staff, PermissionAction.Edit)) return;

            string newPwd = txtNewPassword.Text.Trim();
            if (string.IsNullOrWhiteSpace(newPwd) || newPwd.Length < 6)
            {
                errorProviderMain.SetError(txtNewPassword, "Mật khẩu mới phải có ít nhất 6 ký tự");
                MessageBox.Show("Nhập mật khẩu mới (ít nhất 6 ký tự) vào ô Mật Khẩu trước khi Reset.",
                    "Hướng dẫn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNewPassword.Focus();
                return;
            }
            errorProviderMain.SetError(txtNewPassword, string.Empty);

            var result = MessageBox.Show(
                $"Đặt lại mật khẩu mới cho tài khoản [{txtUsername.Text}]?",
                "Xác nhận Reset mật khẩu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            var (ok, msg) = await _accountService.ResetPasswordAsync(_selectedAccountId.Value, newPwd);
            if (ok)
            {
                await WriteAuditAsync("Reset mật khẩu", _selectedAccountId.Value.ToString(),
                    $"Đặt lại MK cho [{txtUsername.Text}]");
                txtNewPassword.Text = "";
                MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ExportAsync()
        {
            btnExport.Enabled = false;
            try
            {
                using var exportGrid = DataExportHelper.CreateExportGrid(dgvStaff, _loadedAccounts.Select((a, i) => new object[]
                {
                    i + 1,
                    a.Username,
                    a.FullName,
                    a.Email ?? "—",
                    a.PhoneNumber ?? "—",
                    LocalizeRole(a.Role),
                    LocalizeStatus(a.Status),
                    a.CreatedAt.ToString("dd/MM/yyyy")
                }));
                await DataExportHelper.ExportDataGridViewWithDialogAsync(exportGrid, "DanhSach_NhanVien");
            }
            finally
            {
                AuthorizationGuard.ApplyControlSecurity(SystemMenus.Staff, btnExport: btnExport);
            }
        }

        // ==========================================
        // VALIDATION
        // ==========================================
        private bool ValidateUsername()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                errorProviderMain.SetError(txtUsername, "Vui lòng nhập tên đăng nhập");
                return false;
            }

            errorProviderMain.SetError(txtUsername, string.Empty);
            return true;
        }

        private bool ValidateFullName()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                errorProviderMain.SetError(txtFullName, "Vui lòng nhập họ và tên");
                return false;
            }

            errorProviderMain.SetError(txtFullName, string.Empty);
            return true;
        }

        private bool ValidateEmail()
        {
            string email = txtEmail.Text.Trim();
            if (!string.IsNullOrEmpty(email) &&
                (!MailAddress.TryCreate(email, out var addr) ||
                 !string.Equals(addr.Address, email, StringComparison.OrdinalIgnoreCase)))
            {
                errorProviderMain.SetError(txtEmail, "Email không hợp lệ");
                return false;
            }

            errorProviderMain.SetError(txtEmail, string.Empty);
            return true;
        }

        private bool ValidatePhone()
        {
            string phone = txtPhone.Text.Trim();
            if (!string.IsNullOrEmpty(phone) && !Regex.IsMatch(phone, @"^[0-9]{9,11}$"))
            {
                errorProviderMain.SetError(txtPhone, "Số điện thoại không hợp lệ");
                return false;
            }

            errorProviderMain.SetError(txtPhone, string.Empty);
            return true;
        }

        private bool ValidatePassword()
        {
            if (!_isAdding)
            {
                errorProviderMain.SetError(txtNewPassword, string.Empty);
                return true;
            }

            string password = txtNewPassword.Text;
            if (string.IsNullOrWhiteSpace(password))
            {
                errorProviderMain.SetError(txtNewPassword, "Vui lòng nhập mật khẩu");
                return false;
            }

            if (password.Length < 6)
            {
                errorProviderMain.SetError(txtNewPassword, "Mật khẩu phải có ít nhất 6 ký tự");
                return false;
            }

            errorProviderMain.SetError(txtNewPassword, string.Empty);
            return true;
        }

        private void ClearErrors()
        {
            errorProviderMain.Clear();
        }

        private bool ValidateInput()
        {
            bool isUsernameValid = ValidateUsername();
            bool isFullNameValid = ValidateFullName();
            bool isEmailValid = ValidateEmail();
            bool isPhoneValid = ValidatePhone();
            bool isPasswordValid = ValidatePassword();

            Control? firstInvalid =
                !isUsernameValid ? txtUsername :
                !isFullNameValid ? txtFullName :
                !isEmailValid ? txtEmail :
                !isPhoneValid ? txtPhone :
                !isPasswordValid ? txtNewPassword :
                null;

            if (firstInvalid != null)
            {
                firstInvalid.Focus();
                return false;
            }

            return true;
        }

        // ==========================================
        // AUDIT
        // ==========================================
        private async Task WriteAuditAsync(string action, string recordId, string details)
        {
            await _auditLogService.LogActionAsync(
                action, "Account", recordId,
                $"{details} | Người thực hiện: {UserSession.CurrentUsername} | {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e) { }
        private void dgvNhanSu_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
