using Core.Configs;
using Core.Helpers;
using Core.Security;
using FontAwesome.Sharp;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL.Models;
using UserSession = Core.Security.UserSession;

namespace QuanLyVanTai.UI.UserControls
{
    public partial class UcAuditLog : UserControl
    {
        private readonly AuditLogService _auditLogService = new();

        private const int AuditPageSize = 20;
        private int _currentPage = 1;
        private int _totalPages = 1;
        private List<AuditLog> _loadedLogs = [];

        public UcAuditLog()
        {
            InitializeComponent();

            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || this.DesignMode)
            {
                return;
            }

            SetupGiaoDien();
            SetupFilterControls();

            btnTimKiem.Click += async (s, e) => await LoadLogsAsync();
            btnXuat.Click += (s, e) => ExportLogs();
            btnPrevPage.Click += (s, e) => ChangePage(_currentPage - 1);
            btnNextPage.Click += (s, e) => ChangePage(_currentPage + 1);

            CultureHelper.CultureChanged += OnCultureChanged;
            this.Disposed += (_, _) => CultureHelper.CultureChanged -= OnCultureChanged;

            _ = LoadLogsAsync();
        }

        private void OnCultureChanged()
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                Invoke(new Action(OnCultureChanged));
                return;
            }
            UpdatePageInfo();
        }

        private void SetupFilterControls()
        {
            this.Font = ThemeConfig.MainFont;
            this.BackColor = ThemeConfig.BackgroundColor;

            dateTimePicker1.Value = DateTime.Today.AddDays(-7);
            dateTimePicker2.Value = DateTime.Today;

            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(["Tất cả", "quanly", "nhanvien", "khachhang"]);
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.SelectedIndex = 0;

            ThemeConfig.StyleActionBar(pnlActions);
            ThemeConfig.StyleButton(btnTimKiem, ButtonRole.Primary, IconChar.Search);
            ThemeConfig.StyleButton(btnXuat, ButtonRole.Outline, IconChar.FileExport);
            ThemeConfig.StyleButton(btnPrevPage, ButtonRole.Outline, IconChar.ChevronLeft);
            ThemeConfig.StyleButton(btnNextPage, ButtonRole.Outline, IconChar.ChevronRight);
        }

        private void SetupGiaoDien()
        {
            ThemeConfig.StyleDataGridView(dgvAuditLog);
            DataGridViewHighlightHelper.AttachSearchHighlighter(dgvAuditLog, () => comboBox1.SelectedItem?.ToString() == "Tất cả" ? "" : comboBox1.SelectedItem?.ToString() ?? "");
        }

        private async Task LoadLogsAsync()
        {
            var criteria = new AuditLogFilterCriteria
            {
                FromDate = dateTimePicker1.Value.Date,
                ToDate = dateTimePicker2.Value.Date,
                Username = comboBox1.SelectedItem?.ToString()
            };

            var logs = await _auditLogService.SearchLogsAsync(criteria);
            _loadedLogs = logs;
            _currentPage = 1;
            RenderLogsPage();
        }

        private void ChangePage(int page)
        {
            int target = Math.Clamp(page, 1, _totalPages);
            if (target == _currentPage) return;
            _currentPage = target;
            RenderLogsPage();
        }

        private void RenderLogsPage()
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling(_loadedLogs.Count / (double)AuditPageSize));
            _currentPage = Math.Clamp(_currentPage, 1, totalPages);
            _totalPages = totalPages;

            dgvAuditLog.Rows.Clear();

            if (_loadedLogs.Count == 0)
            {
                ThemLog(DateTime.Now.ToString("dd/MM/yyyy HH:mm"), UserSession.CurrentUsername, UserSession.CurrentRole, "Khởi chạy", "Hệ thống", UserSession.CurrentIpAddress);
            }
            else
            {
                foreach (var log in _loadedLogs.Skip((_currentPage - 1) * AuditPageSize).Take(AuditPageSize))
                {
                    ThemLog(
                        log.Timestamp.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss"),
                        log.Username,
                        log.Role,
                        log.Action,
                        $"{log.EntityName} (#{log.RecordId ?? "N/A"}) - {log.Details}",
                        log.IpAddress
                    );
                }
            }

            UpdatePageInfo();
        }

        private void UpdatePageInfo()
        {
            lblPageInfo.Text = _loadedLogs.Count == 0
                ? UiTranslator.Translate("Trang 1/1 • 0 bản ghi")
                : string.Format(UiTranslator.Translate("Trang {0}/{1} • {2} bản ghi"), _currentPage, _totalPages, _loadedLogs.Count);
            btnPrevPage.Enabled = _currentPage > 1;
            btnNextPage.Enabled = _currentPage < _totalPages;
        }

        private void ExportLogs()
        {
            var rows = _loadedLogs.Count == 0
                ? new List<object[]>
                {
                    new object[]
                    {
                        DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                        UserSession.CurrentUsername,
                        UserSession.CurrentRole,
                        "Khởi chạy",
                        "Hệ thống",
                        UserSession.CurrentIpAddress
                    }
                }
                : _loadedLogs.Select(log => new object[]
                {
                    log.Timestamp.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss"),
                    log.Username,
                    log.Role,
                    log.Action,
                    $"{log.EntityName} (#{log.RecordId ?? "N/A"}) - {log.Details}",
                    log.IpAddress
                }).ToList();

            using var exportGrid = DataExportHelper.CreateExportGrid(dgvAuditLog, rows);
            DataExportHelper.ExportDataGridViewWithDialog(exportGrid, "NhatKyHoatDong");
        }

        private void ThemLog(string thoiGian, string nguoiDung, string vaiTro, string hanhDong, string doiTuong, string diaChiIP)
        {
            dgvAuditLog.Rows.Add(thoiGian, nguoiDung, vaiTro, hanhDong, doiTuong, diaChiIP);
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }
    }
}
