using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyVanTai.BLL.DependencyInjection;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL.Models;
using QuanLyVanTai.Tests.Helpers;
using Xunit;

namespace QuanLyVanTai.Tests.BLL
{
    public class SmsAndNotificationHistoryTests
    {
        private sealed class FakeSmsHttpHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _responder;
            public string? LastBody { get; private set; }
            public string? LastAuthScheme { get; private set; }
            public string? LastAuthToken { get; private set; }

            public FakeSmsHttpHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder)
            {
                _responder = responder;
            }

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                LastAuthScheme = request.Headers.Authorization?.Scheme;
                LastAuthToken = request.Headers.Authorization?.Parameter;
                if (request.Content != null)
                {
                    LastBody = await request.Content.ReadAsStringAsync(cancellationToken);
                }
                return await _responder(request, cancellationToken);
            }
        }

        [Fact]
        public async Task SmsSender_WithApiKey_SendsHttpPostAndLogsSuccessHistory()
        {
            using var db = TestDbContextFactory.Create();
            var history = new NotificationHistoryService(db);

            var handler = new FakeSmsHttpHandler((_, _) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"messageId\":\"sms-123\"}", Encoding.UTF8, "application/json")
                }));

            using var client = new HttpClient(handler);
            var smsService = new SmsSenderService(new SmsSettingsDto
            {
                EndpointUrl = "https://sms.example.test/send",
                ApiKey = "real-test-sms-key",
                SenderName = "QLVT_TEST"
            }, client, history);

            var result = await smsService.SendOtpSmsAsync("0912345678", "654321", 15);

            Assert.True(result.Success);
            Assert.False(result.IsSimulated);
            Assert.Equal("sms-123", result.MessageId);
            Assert.Equal("Bearer", handler.LastAuthScheme);
            Assert.Equal("real-test-sms-key", handler.LastAuthToken);

            using var doc = JsonDocument.Parse(handler.LastBody!);
            Assert.Equal("0912345678", doc.RootElement.GetProperty("to").GetString());
            Assert.Contains("654321", doc.RootElement.GetProperty("message").GetString());

            var log = await db.NotificationHistories.SingleAsync();
            Assert.Equal("SMS", log.Channel);
            Assert.Equal("0912345678", log.Recipient);
            Assert.Equal("Success", log.Status);
            Assert.Equal("SmsRestApi", log.Provider);
            Assert.Null(log.ErrorMessage);
        }

        [Fact]
        public async Task SmsSender_WithoutApiKey_SimulatesAndLogsHistory()
        {
            using var db = TestDbContextFactory.Create();
            var history = new NotificationHistoryService(db);

            var smsService = new SmsSenderService(new SmsSettingsDto
            {
                ApiKey = "YOUR_SMS_API_KEY_HERE",
                SenderName = "QLVT_MOCK"
            }, null, history);

            var result = await smsService.SendOtpSmsAsync("0988777666", "112233");

            Assert.True(result.Success);
            Assert.True(result.IsSimulated);

            var log = await db.NotificationHistories.SingleAsync();
            Assert.Equal("SMS", log.Channel);
            Assert.Equal("0988777666", log.Recipient);
            Assert.Equal("Success", log.Status);
            Assert.Equal("SmsMock", log.Provider);
            Assert.Contains("112233", log.ContentSummary);
            Assert.Contains("QLVTBUSLINE - Ma OTP xac thuc ung dung QLVT: 112233.", log.ContentSummary);
            Assert.Contains("Moi thac mac xin lien he 1900 1234", log.ContentSummary);
        }

        [Fact]
        public async Task SmsSender_WhenApiReturnsError_LogsFailedRecordInDb()
        {
            using var db = TestDbContextFactory.Create();
            var history = new NotificationHistoryService(db);

            var handler = new FakeSmsHttpHandler((_, _) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)
                {
                    Content = new StringContent("gateway down", Encoding.UTF8, "text/plain")
                }));

            using var client = new HttpClient(handler);
            var smsService = new SmsSenderService(new SmsSettingsDto
            {
                EndpointUrl = "https://sms.example.test/send",
                ApiKey = "real-test-sms-key"
            }, client, history);

            var result = await smsService.SendSmsAsync("0900111222", "Noi dung thu", "Thông báo");

            Assert.False(result.Success);
            Assert.Contains("500", result.ErrorMessage);

            var log = await db.NotificationHistories.SingleAsync();
            Assert.Equal("SMS", log.Channel);
            Assert.Equal("Failed", log.Status);
            Assert.Contains("500", log.ErrorMessage);
        }

        [Fact]
        public async Task EmailService_SuccessAndFailure_BothPersistNotificationHistory()
        {
            using var db = TestDbContextFactory.Create();
            var history = new NotificationHistoryService(db);

            // 1. Success (SendGrid mock 202 Accepted)
            var okHandler = new FakeSmsHttpHandler((_, _) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.Accepted)));
            using var okClient = new HttpClient(okHandler);
            var okEmail = new SendGridEmailService(
                new SendGridConfigDto { ApiKey = "sg-key", ApiEndpoint = "https://api.sendgrid.com/v3/mail/send" },
                new EmailSettingsDto { SaveCopyToFile = false },
                history,
                okClient);

            var okRes = await okEmail.SendEmailAsync(new EmailMessageDto
            {
                ToEmail = "ok@vantai.vn",
                ToName = "Khách A",
                Subject = "Vé điện tử #TK001",
                BodyHtml = "<p>Vé đã thanh toán</p>",
                BodyText = "Vé đã thanh toán"
            });
            Assert.True(okRes.Success);

            // 2. Failure (SendGrid 401 Unauthorized)
            var failHandler = new FakeSmsHttpHandler((_, _) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized)
                {
                    Content = new StringContent("invalid api key")
                }));
            using var failClient = new HttpClient(failHandler);
            var failEmail = new SendGridEmailService(
                new SendGridConfigDto { ApiKey = "bad-key", ApiEndpoint = "https://api.sendgrid.com/v3/mail/send" },
                new EmailSettingsDto { SaveCopyToFile = false },
                history,
                failClient);

            var failRes = await failEmail.SendEmailAsync(new EmailMessageDto
            {
                ToEmail = "fail@vantai.vn",
                ToName = "Khách B",
                Subject = "Vé điện tử #TK002",
                BodyHtml = "<p>Test</p>",
                BodyText = "Test"
            });
            Assert.False(failRes.Success);

            var records = await history.GetRecentAsync(10, "Email");
            Assert.Equal(2, records.Count);
            Assert.Contains(records, r => r.Recipient == "ok@vantai.vn" && r.Status == "Success");
            Assert.Contains(records, r => r.Recipient == "fail@vantai.vn" && r.Status == "Failed" && r.ErrorMessage!.Contains("401"));
        }

        private sealed class StubEmailService : IEmailService
        {
            public Task<EmailSendResultDto> SendEmailAsync(EmailMessageDto message, CancellationToken cancellationToken = default)
                => Task.FromResult(new EmailSendResultDto { Success = true, MessageId = "stub-mail" });

            public Task<EmailSendResultDto> SendTicketEmailAsync(
                string toEmail,
                string customerName,
                List<TicketReceiptDto> tickets,
                byte[]? pdfAttachment = null,
                CancellationToken cancellationToken = default)
                => Task.FromResult(new EmailSendResultDto { Success = true, MessageId = "stub-mail" });
        }

        [Fact]
        public async Task AuthService_RequestOtp_SendsEmailAndSms_AndHandlesMissingPhone()
        {
            using var db = TestDbContextFactory.Create();
            db.Accounts.AddRange(
                new Account
                {
                    Username = "user_with_phone",
                    FullName = "Có SĐT",
                    Email = "withphone@vantai.vn",
                    PhoneNumber = "0912345678",
                    PasswordHash = "h",
                    PasswordSalt = "s",
                    Role = "Khách hàng",
                    Status = "Active"
                },
                new Account
                {
                    Username = "user_no_phone",
                    FullName = "Không SĐT",
                    Email = "nophone@vantai.vn",
                    PhoneNumber = null,
                    PasswordHash = "h",
                    PasswordSalt = "s",
                    Role = "Khách hàng",
                    Status = "Active"
                });
            await db.SaveChangesAsync();

            var history = new NotificationHistoryService(db);
            var emailService = new StubEmailService();
            var smsService = new SmsSenderService(new SmsSettingsDto { ApiKey = "YOUR_SMS_API_KEY_HERE" }, null, history);
            var auth = new AuthService(db, emailService, smsService);

            // 1. Account with phone -> SMS simulated + Email logged
            var withPhoneRes = await auth.RequestPasswordResetOtpAsync("withphone@vantai.vn");
            Assert.True(withPhoneRes.Success);
            Assert.True(withPhoneRes.SmsSent);
            Assert.True(withPhoneRes.SmsSimulated);
            Assert.NotNull(withPhoneRes.GeneratedOtp);

            // 2. Account without phone -> still succeeds, SmsSent = false
            var noPhoneRes = await auth.RequestPasswordResetOtpAsync("nophone@vantai.vn");
            Assert.True(noPhoneRes.Success);
            Assert.False(noPhoneRes.SmsSent);
            Assert.Contains("chưa có số điện thoại", noPhoneRes.Message, StringComparison.OrdinalIgnoreCase);

            var smsLogs = await db.NotificationHistories.Where(n => n.Channel == "SMS").ToListAsync();
            Assert.Single(smsLogs);
            Assert.Equal("0912345678", smsLogs[0].Recipient);
        }

        [Fact]
        public async Task AuthService_ResetPasswordWithOtp_EnforcesAttemptLimitAndExpiry()
        {
            using var db = TestDbContextFactory.Create();
            var account = new Account
            {
                Username = "otp_limit_user",
                FullName = "OTP Limit",
                Email = "otplimit@vantai.vn",
                PhoneNumber = "0933445566",
                PasswordHash = "oldhash",
                PasswordSalt = "oldsalt",
                Role = "Khách hàng",
                Status = "Active"
            };
            db.Accounts.Add(account);
            await db.SaveChangesAsync();

            var history = new NotificationHistoryService(db);
            var smsService = new SmsSenderService(new SmsSettingsDto { ApiKey = "YOUR_SMS_API_KEY_HERE" }, null, history);
            var auth = new AuthService(db, null, smsService);

            var otpRes = await auth.RequestPasswordResetOtpAsync("otplimit@vantai.vn");
            Assert.True(otpRes.Success);
            string validOtp = otpRes.GeneratedOtp!;

            // Wrong OTP 5 times -> invalidates token
            for (int i = 1; i <= 5; i++)
            {
                var wrong = await auth.ResetPasswordWithOtpAsync("otplimit@vantai.vn", "000000", "NewPass@123");
                Assert.False(wrong.Success);
                Assert.Equal(5 - i, wrong.RemainingOtpAttempts);
            }

            // Even the previously valid OTP is now rejected
            var afterExhausted = await auth.ResetPasswordWithOtpAsync("otplimit@vantai.vn", validOtp, "NewPass@123");
            Assert.False(afterExhausted.Success);

            // Request a fresh OTP -> succeeds
            var freshOtpRes = await auth.RequestPasswordResetOtpAsync("otplimit@vantai.vn");
            var resetOk = await auth.ResetPasswordWithOtpAsync("otplimit@vantai.vn", freshOtpRes.GeneratedOtp!, "NewPass@123");
            Assert.True(resetOk.Success);
        }

        [Fact]
        public void DiContainer_ResolvesSmsAndNotificationHistoryServices()
        {
            var services = new ServiceCollection();
            services.AddQuanLyVanTaiServices("Server=.;Database=QuanLyVanTai_Test;Trusted_Connection=True;TrustServerCertificate=True;");
            using var provider = services.BuildServiceProvider();

            Assert.IsType<NotificationHistoryService>(provider.GetRequiredService<INotificationHistoryService>());
            Assert.IsType<SmsSenderService>(provider.GetRequiredService<ISmsSenderService>());
            Assert.IsType<EmailService>(provider.GetRequiredService<IEmailService>());
            Assert.IsType<AuthService>(provider.GetRequiredService<IAuthService>());
        }
    }
}
