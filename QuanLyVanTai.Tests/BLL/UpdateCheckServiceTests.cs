using System.Net;
using System.Text;
using QuanLyVanTai.BLL.Services;
using Xunit;

namespace QuanLyVanTai.Tests.BLL
{
    public class UpdateCheckServiceTests
    {
        private sealed class FakeHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _handler;

            public FakeHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
            {
                _handler = handler;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => _handler(request, cancellationToken);
        }

        [Fact]
        public async Task CheckForUpdateAsync_HttpNewerVersion_ReturnsUpdateAvailable()
        {
            const string json = """
                {
                  "latestVersion": "1.3.0",
                  "releaseNotes": "Cập nhật tính năng mới",
                  "downloadUrl": "https://example.com/QuanLyVanTai-1.3.0.zip"
                }
                """;

            using var handler = new FakeHttpMessageHandler((_, _) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                }));
            using var client = new HttpClient(handler);
            var service = new UpdateCheckService(client);

            var result = await service.CheckForUpdateAsync("1.2.0+gitsha", new UpdateCheckOptions
            {
                Enabled = true,
                VersionSource = "https://example.com/version.json",
                TimeoutSeconds = 3
            });

            Assert.True(result.IsUpdateAvailable);
            Assert.Equal("1.2.0", result.CurrentVersionText);
            Assert.Equal("1.3.0", result.LatestVersionText);
            Assert.Equal("Cập nhật tính năng mới", result.ReleaseNotes);
            Assert.Equal("https://example.com/QuanLyVanTai-1.3.0.zip", result.DownloadUrl);
            Assert.Contains("v1.2.0", result.BuildUserNotificationMessage());
            Assert.Contains("v1.3.0", result.BuildUserNotificationMessage());
        }

        [Theory]
        [InlineData("1.2.0", "1.2.0")]
        [InlineData("1.2.0.0", "1.2.0")]
        [InlineData("1.2.0", "1.1.9")]
        public async Task CheckForUpdateAsync_EqualOrOlderVersion_ReturnsNoUpdate(string currentVer, string remoteVer)
        {
            string json = $$"""{ "latestVersion": "{{remoteVer}}" }""";

            using var handler = new FakeHttpMessageHandler((_, _) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                }));
            using var client = new HttpClient(handler);
            var service = new UpdateCheckService(client);

            var result = await service.CheckForUpdateAsync(currentVer, new UpdateCheckOptions
            {
                Enabled = true,
                VersionSource = "https://example.com/version.json"
            });

            Assert.False(result.IsUpdateAvailable);
        }

        [Fact]
        public async Task CheckForUpdateAsync_LocalJsonFileNewerVersion_ReturnsUpdateAvailable()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"qlvt_ver_{Guid.NewGuid():N}.json");
            try
            {
                await File.WriteAllTextAsync(tempFile, """
                    {
                      "version": "v2.0.1",
                      "notes": "Bản phát hành chính thức 2.0.1"
                    }
                    """);

                var service = new UpdateCheckService();
                var result = await service.CheckForUpdateAsync("1.2.0", new UpdateCheckOptions
                {
                    Enabled = true,
                    VersionSource = tempFile
                });

                Assert.True(result.IsUpdateAvailable);
                Assert.Equal("2.0.1", result.LatestVersionText);
                Assert.Equal("Bản phát hành chính thức 2.0.1", result.ReleaseNotes);
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        [Fact]
        public async Task CheckForUpdateAsync_NetworkFailure_DoesNotThrowAndReturnsFalse()
        {
            using var handler = new FakeHttpMessageHandler((_, _) =>
                throw new HttpRequestException("Không có kết nối mạng"));
            using var client = new HttpClient(handler);
            var service = new UpdateCheckService(client);

            var result = await service.CheckForUpdateAsync("1.2.0", new UpdateCheckOptions
            {
                Enabled = true,
                VersionSource = "https://offline.example.invalid/version.json",
                TimeoutSeconds = 2
            });

            Assert.False(result.IsUpdateAvailable);
            Assert.NotNull(result.DiagnosticMessage);
        }

        [Fact]
        public async Task CheckForUpdateAsync_Timeout_CancelsGracefullyAndReturnsFalse()
        {
            using var handler = new FakeHttpMessageHandler(async (_, ct) =>
            {
                await Task.Delay(TimeSpan.FromSeconds(10), ct);
                return new HttpResponseMessage(HttpStatusCode.OK);
            });
            using var client = new HttpClient(handler);
            var service = new UpdateCheckService(client);

            var result = await service.CheckForUpdateAsync("1.2.0", new UpdateCheckOptions
            {
                Enabled = true,
                VersionSource = "https://slow.example.invalid/version.json",
                TimeoutSeconds = 1
            });

            Assert.False(result.IsUpdateAvailable);
        }

        [Fact]
        public async Task CheckForUpdateAsync_DisabledOrMalformedJson_ReturnsFalseWithoutThrowing()
        {
            using var handler = new FakeHttpMessageHandler((_, _) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{ invalid json", Encoding.UTF8, "application/json")
                }));
            using var client = new HttpClient(handler);
            var service = new UpdateCheckService(client);

            var disabledResult = await service.CheckForUpdateAsync("1.2.0", new UpdateCheckOptions
            {
                Enabled = false,
                VersionSource = "https://example.com/version.json"
            });
            Assert.False(disabledResult.IsUpdateAvailable);

            var malformedResult = await service.CheckForUpdateAsync("1.2.0", new UpdateCheckOptions
            {
                Enabled = true,
                VersionSource = "https://example.com/version.json"
            });
            Assert.False(malformedResult.IsUpdateAvailable);
        }
    }
}
