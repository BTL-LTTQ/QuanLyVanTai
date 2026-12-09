namespace QuanLyVanTai.UI.Forms
{
    partial class FrmTicketPrintPreview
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tsTool = new ToolStrip();
            btnZoomIn = new ToolStripButton();
            btnZoomOut = new ToolStripButton();
            btnFit = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            btnPrevPage = new ToolStripButton();
            lblPageInfo = new ToolStripLabel();
            btnNextPage = new ToolStripButton();
            flpActions = new FlowLayoutPanel();
            btnPrint = new FontAwesome.Sharp.IconButton();
            btnExportPdf = new FontAwesome.Sharp.IconButton();
            btnClose = new FontAwesome.Sharp.IconButton();
            ssStatus = new StatusStrip();
            lblTicketSummary = new ToolStripStatusLabel();
            lblPrinterName = new ToolStripStatusLabel();
            printPreviewControl = new PrintPreviewControl();
            tsTool.SuspendLayout();
            flpActions.SuspendLayout();
            ssStatus.SuspendLayout();
            SuspendLayout();
            // 
            // tsTool
            // 
            tsTool.BackColor = Color.White;
            tsTool.Font = new Font("Segoe UI", 9.5F);
            tsTool.GripStyle = ToolStripGripStyle.Hidden;
            tsTool.ImageScalingSize = new Size(20, 20);
            tsTool.Items.AddRange(new ToolStripItem[] { btnZoomIn, btnZoomOut, btnFit, toolStripSeparator2, btnPrevPage, lblPageInfo, btnNextPage });
            tsTool.Location = new Point(0, 0);
            tsTool.Name = "tsTool";
            tsTool.Padding = new Padding(9, 5, 9, 5);
            tsTool.Size = new Size(1120, 38);
            tsTool.TabIndex = 0;
            tsTool.Text = "tsTool";
            // 
            // btnZoomIn
            // 
            btnZoomIn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnZoomIn.Name = "btnZoomIn";
            btnZoomIn.Size = new Size(103, 25);
            btnZoomIn.Text = "🔍 Phóng to";
            // 
            // btnZoomOut
            // 
            btnZoomOut.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnZoomOut.Name = "btnZoomOut";
            btnZoomOut.Size = new Size(97, 25);
            btnZoomOut.Text = "🔍 Thu nhỏ";
            // 
            // btnFit
            // 
            btnFit.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnFit.Name = "btnFit";
            btnFit.Size = new Size(108, 25);
            btnFit.Text = "📐 Vừa trang";
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 28);
            // 
            // btnPrevPage
            // 
            btnPrevPage.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnPrevPage.Name = "btnPrevPage";
            btnPrevPage.Size = new Size(53, 25);
            btnPrevPage.Text = "◀ Lùi";
            // 
            // lblPageInfo
            // 
            lblPageInfo.Font = new Font("Segoe UI Semibold", 9F);
            lblPageInfo.ForeColor = Color.FromArgb(71, 85, 105);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(78, 25);
            lblPageInfo.Text = "Trang 1 / 1";
            // 
            // btnNextPage
            // 
            btnNextPage.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(61, 25);
            btnNextPage.Text = "Tiếp ▶";
            // 
            // flpActions
            // 
            flpActions.BackColor = Color.White;
            flpActions.Controls.Add(btnPrint);
            flpActions.Controls.Add(btnExportPdf);
            flpActions.Controls.Add(btnClose);
            flpActions.Dock = DockStyle.Bottom;
            flpActions.FlowDirection = FlowDirection.RightToLeft;
            flpActions.Location = new Point(0, 792);
            flpActions.Name = "flpActions";
            flpActions.Padding = new Padding(12, 10, 12, 8);
            flpActions.Size = new Size(1120, 58);
            flpActions.TabIndex = 2;
            flpActions.WrapContents = true;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.White;
            btnPrint.Cursor = Cursors.Hand;
            btnPrint.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnPrint.FlatAppearance.BorderSize = 1;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrint.ForeColor = Color.FromArgb(37, 99, 235);
            btnPrint.IconChar = FontAwesome.Sharp.IconChar.Print;
            btnPrint.IconColor = Color.FromArgb(37, 99, 235);
            btnPrint.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnPrint.IconSize = 18;
            btnPrint.Margin = new Padding(0);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(140, 38);
            btnPrint.TabIndex = 0;
            btnPrint.Text = " In vé ngay";
            btnPrint.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPrint.UseVisualStyleBackColor = false;
            // 
            // btnExportPdf
            // 
            btnExportPdf.BackColor = Color.White;
            btnExportPdf.Cursor = Cursors.Hand;
            btnExportPdf.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnExportPdf.FlatAppearance.BorderSize = 1;
            btnExportPdf.FlatStyle = FlatStyle.Flat;
            btnExportPdf.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportPdf.ForeColor = Color.FromArgb(37, 99, 235);
            btnExportPdf.IconChar = FontAwesome.Sharp.IconChar.FilePdf;
            btnExportPdf.IconColor = Color.FromArgb(37, 99, 235);
            btnExportPdf.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnExportPdf.IconSize = 18;
            btnExportPdf.Margin = new Padding(0, 0, 8, 0);
            btnExportPdf.Name = "btnExportPdf";
            btnExportPdf.Size = new Size(150, 38);
            btnExportPdf.TabIndex = 1;
            btnExportPdf.Text = " Xuất ra PDF";
            btnExportPdf.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnExportPdf.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.White;
            btnClose.Cursor = Cursors.Hand;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(71, 85, 105);
            btnClose.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            btnClose.IconColor = Color.FromArgb(71, 85, 105);
            btnClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnClose.IconSize = 18;
            btnClose.Margin = new Padding(0, 0, 8, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 38);
            btnClose.TabIndex = 2;
            btnClose.Text = " Đóng";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = false;
            // 
            // ssStatus
            // 
            ssStatus.BackColor = Color.White;
            ssStatus.Font = new Font("Segoe UI", 9F);
            ssStatus.ImageScalingSize = new Size(20, 20);
            ssStatus.Items.AddRange(new ToolStripItem[] { lblTicketSummary, lblPrinterName });
            ssStatus.Location = new Point(0, 850);
            ssStatus.Name = "ssStatus";
            ssStatus.Padding = new Padding(1, 0, 16, 0);
            ssStatus.Size = new Size(1120, 30);
            ssStatus.TabIndex = 1;
            ssStatus.Text = "ssStatus";
            // 
            // lblTicketSummary
            // 
            lblTicketSummary.Font = new Font("Segoe UI Semibold", 9F);
            lblTicketSummary.ForeColor = Color.FromArgb(37, 99, 235);
            lblTicketSummary.Name = "lblTicketSummary";
            lblTicketSummary.Size = new Size(142, 24);
            lblTicketSummary.Text = "Tổng cộng: 1 thẻ vé";
            // 
            // lblPrinterName
            // 
            lblPrinterName.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblPrinterName.BorderStyle = Border3DStyle.Etched;
            lblPrinterName.ForeColor = Color.FromArgb(71, 85, 105);
            lblPrinterName.Name = "lblPrinterName";
            lblPrinterName.Size = new Size(961, 24);
            lblPrinterName.Spring = true;
            lblPrinterName.Text = "Khổ giấy: A5 Landscape (Khổ ngang tiêu chuẩn vé xe liên tỉnh)";
            lblPrinterName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // printPreviewControl
            // 
            printPreviewControl.AutoZoom = false;
            printPreviewControl.BackColor = Color.FromArgb(203, 213, 225);
            printPreviewControl.Dock = DockStyle.Fill;
            printPreviewControl.Location = new Point(0, 38);
            printPreviewControl.Margin = new Padding(3, 4, 3, 4);
            printPreviewControl.Name = "printPreviewControl";
            printPreviewControl.Size = new Size(1120, 812);
            printPreviewControl.TabIndex = 2;
            printPreviewControl.Zoom = 1D;
            // 
            // FrmTicketPrintPreview
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            CancelButton = btnClose;
            ClientSize = new Size(1120, 880);
            Controls.Add(printPreviewControl);
            Controls.Add(flpActions);
            Controls.Add(ssStatus);
            Controls.Add(tsTool);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(935, 731);
            Name = "FrmTicketPrintPreview";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Xem Trước & In Vé Xe Điện Tử Có Mã QR - Boarding Pass Preview";
            tsTool.ResumeLayout(false);
            tsTool.PerformLayout();
            flpActions.ResumeLayout(false);
            ssStatus.ResumeLayout(false);
            ssStatus.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip tsTool;
        private ToolStripButton btnZoomIn;
        private ToolStripButton btnZoomOut;
        private ToolStripButton btnFit;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton btnPrevPage;
        private ToolStripLabel lblPageInfo;
        private ToolStripButton btnNextPage;
        private FlowLayoutPanel flpActions;
        private FontAwesome.Sharp.IconButton btnPrint;
        private FontAwesome.Sharp.IconButton btnExportPdf;
        private FontAwesome.Sharp.IconButton btnClose;
        private StatusStrip ssStatus;
        private ToolStripStatusLabel lblTicketSummary;
        private ToolStripStatusLabel lblPrinterName;
        private PrintPreviewControl printPreviewControl;
    }
}
