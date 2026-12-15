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
            btnXuat.Click += (s, e) => DataExportHelper.ExportDataGridViewWithDialog(dgvAuditLog, "NhatKyHoatDong");

            _ = LoadLogsAsync();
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
            dgvAuditLog.Rows.Clear();

            if (logs.Count == 0)
            {
                ThemLog(DateTime.Now.ToString("dd/MM/yyyy HH:mm"), UserSession.CurrentUsername, UserSession.CurrentRole, "Khởi chạy", "Hệ thống", UserSession.CurrentIpAddress);
            }
            else
            {
                foreach (var log in logs)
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
