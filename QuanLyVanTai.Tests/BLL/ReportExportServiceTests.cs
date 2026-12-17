using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Text;
using System.Text.Json;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;

namespace QuanLyVanTai.Tests.BLL
{
    /// <summary>
    /// Kiểm thử các service xuất báo cáo mới:
    ///   • RouteJsonExportService  — JSON nghiệp vụ giữ nguyên tiếng Việt
    ///   • PdfImageDocumentBuilder — đóng gói PDF 1.4 từ trang JPEG
    ///   • RevenueReportPdfExportService — báo cáo doanh thu A4 ngang nhiều trang
    /// </summary>
    public class ReportExportServiceTests
    {
        // ── JSON ─────────────────────────────────────────────────────────────

        [Fact]
        public void Serialize_Routes_KeepsVietnameseTextUnescaped()
        {
            var routes = new List<RouteListDto>
            {
                new()
                {
                    Id = 1,
                    RouteCode = "T01",
                    RouteName = "Hà Nội - Hải Phòng",
                    DistanceKm = 120,
                    EstimatedHours = 2.5m,
                    BasePrice = 150_000m,
                    Status = "Active",
                    StationCount = 3,
                    StationNames = "Bến xe Mỹ Đình; Bến xe Hải Phòng"
                }
            };

            string json = RouteJsonExportService.Serialize(routes);

            Assert.Contains("Hà Nội - Hải Phòng", json);
            Assert.DoesNotContain("\\u", json);

            using var document = JsonDocument.Parse(json);
            var first = document.RootElement[0];
            Assert.Equal("T01", first.GetProperty("RouteCode").GetString());
            Assert.Equal("Hà Nội - Hải Phòng", first.GetProperty("RouteName").GetString());
            Assert.Equal(150_000m, first.GetProperty("BasePrice").GetDecimal());
        }

        [Fact]
        public void Serialize_EmptyList_ReturnsEmptyJsonArray()
        {
            string json = RouteJsonExportService.Serialize([]);
            Assert.Equal("[]", json.Trim());
        }

        // ── PDF Builder ───────────────────────────────────────────────────────

        [Fact]
        public void PdfImageDocumentBuilder_ProducesValidPdfStructure()
        {
            using var bitmap = CreateSolidBitmap(240, 160);
            byte[] jpeg = PdfImageDocumentBuilder.EncodeJpeg(bitmap, 80);

            // JPEG chuẩn bắt đầu bằng FF D8
            Assert.True(jpeg.Length > 100);
            Assert.Equal(0xFF, jpeg[0]);
            Assert.Equal(0xD8, jpeg[1]);

            byte[] pdf = PdfImageDocumentBuilder.BuildPdf([jpeg], 240, 160);

            Assert.StartsWith("%PDF-1.4", Encoding.ASCII.GetString(pdf, 0, 8));
            Assert.Contains("%%EOF", Encoding.ASCII.GetString(pdf));
            Assert.Contains("/MediaBox [ 0 0 240 160 ]", Encoding.ASCII.GetString(pdf));
        }

        [Fact]
        public void PdfImageDocumentBuilder_SupportsSeparatePageSize()
        {
            using var bitmap = CreateSolidBitmap(1684, 1190);
            byte[] jpeg = PdfImageDocumentBuilder.EncodeJpeg(bitmap, 60);

            byte[] pdf = PdfImageDocumentBuilder.BuildPdf([jpeg], 1684, 1190, 841.89, 595.28);
            string content = Encoding.ASCII.GetString(pdf);

            // Khổ A4 ngang tính bằng point, ảnh vẫn giữ độ phân giải pixel gốc
            Assert.Contains("/MediaBox [ 0 0 841.89 595.28 ]", content);
            Assert.Contains("/Width 1684 /Height 1190", content);
        }

        [Fact]
        public void PdfImageDocumentBuilder_EmptyPages_ReturnsEmptyArray()
        {
            byte[] pdf = PdfImageDocumentBuilder.BuildPdf([], 100, 100);
            Assert.Empty(pdf);
        }

        // ── Báo cáo doanh thu ─────────────────────────────────────────────────

        [Fact]
        public void RevenueReport_GeneratesPdfWithVietnameseContent()
        {
            var service = new RevenueReportPdfExportService();
            var report = BuildSampleReport(dailyDayCount: 7, routeCount: 4);

            byte[] pdf = service.GeneratePdf(report);

            Assert.True(pdf.Length > 20_000, $"PDF quá nhỏ ({pdf.Length} bytes) — có thể render lỗi.");
            Assert.StartsWith("%PDF-1.4", Encoding.ASCII.GetString(pdf, 0, 8));
            Assert.Contains("%%EOF", Encoding.ASCII.GetString(pdf));

            // 7 ngày + 4 tuyến gọn trong 1 trang
            Assert.Equal(1, CountPages(pdf));
        }

        [Fact]
        public void RevenueReport_PaginatesWhenTablesExceedPageHeight()
        {
            var service = new RevenueReportPdfExportService();
            // 60 ngày + 25 tuyến chắc chắn vượt 1 trang A4 ngang
            var report = BuildSampleReport(dailyDayCount: 60, routeCount: 25);

            byte[] pdf = service.GeneratePdf(report);

            Assert.True(CountPages(pdf) >= 2,
                "Bảng dài phải tự ngắt sang trang mới với tiêu đề lặp lại.");

            // Mỗi trang đều là ảnh JPEG nhúng hợp lệ
            string content = Encoding.ASCII.GetString(pdf);
            Assert.Contains("/Filter /DCTDecode", content);
        }

        [Fact]
        public void RevenueReport_SaveReportPdf_WritesFileToDisk()
        {
            var service = new RevenueReportPdfExportService();
            var report = BuildSampleReport(dailyDayCount: 3, routeCount: 2);

            string dir = Path.Combine(Path.GetTempPath(), "qlvt-tests", Guid.NewGuid().ToString("N"));
            string filePath = Path.Combine(dir, "BaoCao.pdf");

            try
            {
                service.SaveReportPdf(report, filePath);

                Assert.True(File.Exists(filePath));
                var bytes = File.ReadAllBytes(filePath);
                Assert.StartsWith("%PDF-1.4", Encoding.ASCII.GetString(bytes, 0, 8));
            }
            finally
            {
                if (Directory.Exists(dir))
                    Directory.Delete(dir, recursive: true);
            }
        }

        // ── Logo Header & PrintDocument (F1) ──────────────────────────────────

        [Fact]
        public void PdfImageDocumentBuilder_TryLoadLogo_HandlesFileStreamAndInvalidInput()
        {
            Assert.Null(PdfImageDocumentBuilder.TryLoadLogo(null));
            Assert.Null(PdfImageDocumentBuilder.TryLoadLogo("   "));
            Assert.Null(PdfImageDocumentBuilder.TryLoadLogo(Path.Combine(Path.GetTempPath(), "non_existent_logo_qlvt.png")));
            Assert.Null(PdfImageDocumentBuilder.TryLoadLogoFromStream(null));

            using var invalidStream = new MemoryStream(Encoding.UTF8.GetBytes("not-an-image"));
            Assert.Null(PdfImageDocumentBuilder.TryLoadLogoFromStream(invalidStream));

            using var sourceLogo = CreateLogoBitmap(128, 96);
            using var pngStream = new MemoryStream();
            sourceLogo.Save(pngStream, ImageFormat.Png);
            pngStream.Position = 0;

            using Bitmap? loadedFromStream = PdfImageDocumentBuilder.TryLoadLogoFromStream(pngStream);
            Assert.NotNull(loadedFromStream);
            Assert.Equal(128, loadedFromStream!.Width);
            Assert.Equal(96, loadedFromStream.Height);

            string tempFile = Path.Combine(Path.GetTempPath(), $"qlvt_logo_{Guid.NewGuid():N}.png");
            try
            {
                File.WriteAllBytes(tempFile, pngStream.ToArray());
                using Bitmap? loadedFromFile = PdfImageDocumentBuilder.TryLoadLogo(tempFile);
                Assert.NotNull(loadedFromFile);
                Assert.Equal(128, loadedFromFile!.Width);

                // File trên đĩa không bị khóa sau khi đọc xong
                File.Delete(tempFile);
                Assert.False(File.Exists(tempFile));
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        [Fact]
        public void PdfImageDocumentBuilder_FitRectangle_PreservesAspectRatioAndCenters()
        {
            var box = new Rectangle(100, 50, 100, 100);
            Rectangle wideFit = PdfImageDocumentBuilder.FitRectangle(box, 200, 100);

            Assert.Equal(100, wideFit.Width);
            Assert.Equal(50, wideFit.Height);
            Assert.Equal(100, wideFit.X);
            Assert.Equal(75, wideFit.Y);
        }

        [Fact]
        public void RevenueReport_RendersLogoInHeaderOnEveryPage_WithoutOverlappingTitle()
        {
            var service = new RevenueReportPdfExportService();
            var multiPageReport = BuildSampleReport(dailyDayCount: 55, routeCount: 22);
            using Bitmap logo = CreateLogoBitmap(160, 160);

            List<Bitmap> pagesWithoutLogo = service.RenderReportPages(multiPageReport, logo: null);
            List<Bitmap> pagesWithLogo = service.RenderReportPages(multiPageReport, logo);

            try
            {
                Assert.True(pagesWithLogo.Count >= 2, "Báo cáo mẫu phải gồm ít nhất 2 trang để kiểm tra lặp header.");
                Assert.Equal(pagesWithoutLogo.Count, pagesWithLogo.Count);

                for (int pageIdx = 0; pageIdx < pagesWithLogo.Count; pageIdx++)
                {
                    Bitmap withoutLogo = pagesWithoutLogo[pageIdx];
                    Bitmap withLogo = pagesWithLogo[pageIdx];

                    // Vùng huy hiệu logo bên trái header (Margin=70, Y=32, 116x116) phải thay đổi rõ rệt khi có logo
                    int changedBadgePixels = CountDifferentPixels(
                        withoutLogo, withLogo, new Rectangle(72, 34, 112, 112));
                    Assert.True(changedBadgePixels > 3_000,
                        $"Trang {pageIdx + 1}: Logo chưa được vẽ rõ ràng vào header (chỉ đổi {changedBadgePixels} px).");

                    // Vùng chữ tiêu đề dịch sang phải (X >= 212) phải có điểm ảnh trắng của tiêu đề và không bị logo đè lên
                    bool hasWhiteTitlePixels = HasBrightTextPixels(withLogo, new Rectangle(212, 60, 520, 56));
                    Assert.True(hasWhiteTitlePixels,
                        $"Trang {pageIdx + 1}: Vùng tiêu đề chính phải hiển thị rõ ràng bên phải logo.");
                }

                byte[] pdfWithLogo = service.GeneratePdf(multiPageReport, logo);
                Assert.StartsWith("%PDF-1.4", Encoding.ASCII.GetString(pdfWithLogo, 0, 8));
                Assert.Equal(pagesWithLogo.Count, CountPages(pdfWithLogo));
            }
            finally
            {
                foreach (var p in pagesWithoutLogo) p.Dispose();
                foreach (var p in pagesWithLogo) p.Dispose();
            }
        }

        [Fact]
        public void RevenueReport_EmptyRevenue_StillRendersHeaderLogoAndValidPdf()
        {
            var service = new RevenueReportPdfExportService();
            using Bitmap logo = CreateLogoBitmap(120, 120);

            var emptyReport = new RevenueReportDto
            {
                FromDate = new DateTime(2026, 12, 1),
                ToDate = new DateTime(2026, 12, 7),
                GeneratedBy = "Quản trị viên",
                GeneratedAt = new DateTime(2026, 12, 17, 10, 0, 0),
                Summary = new DashboardSummaryDto(),
                DailyRevenue = [],
                RouteRevenue = []
            };

            List<Bitmap> pages = service.RenderReportPages(emptyReport, logo);
            try
            {
                Assert.Single(pages);
                // Tâm viền badge trắng quanh logo phải sáng hơn nền xanh đậm của header
                Color badgeCornerSample = pages[0].GetPixel(80, 44);
                Assert.True(badgeCornerSample.R > 220 && badgeCornerSample.G > 220 && badgeCornerSample.B > 220);
            }
            finally
            {
                foreach (var p in pages) p.Dispose();
            }

            byte[] pdf = service.GeneratePdf(emptyReport, logo);
            Assert.True(pdf.Length > 15_000);
            Assert.Equal(1, CountPages(pdf));
        }

        [Fact]
        public void RevenueReport_CreatePrintDocument_RendersAllPagesAndSupportsRepeatedPreview()
        {
            var service = new RevenueReportPdfExportService();
            var multiPageReport = BuildSampleReport(dailyDayCount: 50, routeCount: 20);
            using Bitmap logo = CreateLogoBitmap(120, 120);

            List<Bitmap> expectedPages = service.RenderReportPages(multiPageReport, logo);
            int expectedCount = expectedPages.Count;
            try
            {
                Assert.True(expectedCount >= 2);

                using PrintDocument doc = service.CreatePrintDocument(expectedPages, "BaoCao_TestPreview");
                Assert.True(doc.DefaultPageSettings.Landscape);

                // Lần xem trước thứ 1 qua PreviewPrintController
                var previewController1 = new PreviewPrintController();
                doc.PrintController = previewController1;
                doc.Print();
                PreviewPageInfo[] run1Pages = previewController1.GetPreviewPageInfo();
                Assert.Equal(expectedCount, run1Pages.Length);
                Assert.All(run1Pages, info => Assert.NotNull(info.Image));

                // Lần xem trước thứ 2 trên cùng PrintDocument (chứng minh BeginPrint reset lại chỉ số trang)
                var previewController2 = new PreviewPrintController();
                doc.PrintController = previewController2;
                doc.Print();
                PreviewPageInfo[] run2Pages = previewController2.GetPreviewPageInfo();
                Assert.Equal(expectedCount, run2Pages.Length);
            }
            finally
            {
                foreach (var p in expectedPages) p.Dispose();
            }
        }

        // ── Helpers ──────────────────────────────────────────────────────────

        private static Bitmap CreateSolidBitmap(int width, int height)
        {
            var bitmap = new Bitmap(width, height);
            using var g = Graphics.FromImage(bitmap);
            g.Clear(Color.White);
            using var brush = new SolidBrush(Color.FromArgb(37, 99, 235));
            g.FillRectangle(brush, 10, 10, width / 2, height / 2);
            return bitmap;
        }

        private static Bitmap CreateLogoBitmap(int width, int height)
        {
            var bitmap = new Bitmap(width, height);
            using var g = Graphics.FromImage(bitmap);
            g.Clear(Color.Transparent);
            using var navy = new SolidBrush(Color.FromArgb(25, 47, 89));
            using var orange = new SolidBrush(Color.FromArgb(245, 158, 11));
            g.FillEllipse(navy, 8, 8, width - 16, height - 16);
            g.FillRectangle(orange, width / 4, height / 3, width / 2, height / 3);
            return bitmap;
        }

        private static int CountDifferentPixels(Bitmap a, Bitmap b, Rectangle region)
        {
            int diff = 0;
            for (int y = region.Top; y < region.Bottom; y += 2)
            {
                for (int x = region.Left; x < region.Right; x += 2)
                {
                    if (a.GetPixel(x, y).ToArgb() != b.GetPixel(x, y).ToArgb())
                        diff++;
                }
            }
            return diff * 4;
        }

        private static bool HasBrightTextPixels(Bitmap bmp, Rectangle region)
        {
            int brightCount = 0;
            for (int y = region.Top; y < region.Bottom; y += 2)
            {
                for (int x = region.Left; x < region.Right; x += 2)
                {
                    Color c = bmp.GetPixel(x, y);
                    if (c.R >= 235 && c.G >= 235 && c.B >= 235)
                        brightCount++;
                }
            }
            return brightCount > 150;
        }

        private static int CountPages(byte[] pdf)
            => CountOccurrences(Encoding.ASCII.GetString(pdf), "/Type /Page /Parent");

        private static int CountOccurrences(string text, string token)
        {
            int count = 0;
            int index = 0;
            while ((index = text.IndexOf(token, index, StringComparison.Ordinal)) >= 0)
            {
                count++;
                index += token.Length;
            }
            return count;
        }

        private static RevenueReportDto BuildSampleReport(int dailyDayCount, int routeCount)
        {
            var start = new DateTime(2026, 10, 1);
            var days = Enumerable.Range(0, dailyDayCount)
                .Select(i => new RevenueByDateDto
                {
                    Date = start.AddDays(i),
                    DateLabel = start.AddDays(i).ToString("dd/MM"),
                    Revenue = 1_000_000m + i * 125_000m,
                    TicketCount = 20 + i
                })
                .ToList();

            var routes = Enumerable.Range(1, routeCount)
                .Select(i => new RevenueByRouteDto
                {
                    RouteId = i,
                    RouteCode = $"T{i:D2}",
                    RouteName = $"Tuyến số {i} - Hà Nội đi tỉnh lẻ",
                    Revenue = 5_000_000m / i,
                    TicketCount = 100 / i,
                    Percentage = Math.Round(100.0 / routeCount, 1)
                })
                .ToList();

            return new RevenueReportDto
            {
                FromDate = days[0].Date,
                ToDate = days[^1].Date,
                GeneratedBy = "Nguyễn Văn Kiểm Thử",
                GeneratedAt = new DateTime(2026, 11, 23, 9, 30, 0),
                Summary = new DashboardSummaryDto
                {
                    TotalRevenue = days.Sum(d => d.Revenue),
                    TotalTickets = days.Sum(d => d.TicketCount),
                    ActiveRoutes = routeCount,
                    ActiveVehicles = routeCount + 3,
                    TodayRevenue = days[^1].Revenue,
                    TodayTickets = days[^1].TicketCount
                },
                DailyRevenue = days,
                RouteRevenue = routes
            };
        }
    }
}
