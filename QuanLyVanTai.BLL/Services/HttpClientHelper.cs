using System.Collections.Concurrent;
using System.Net;
using System.Runtime.ExceptionServices;
using Core.Logging;

namespace QuanLyVanTai.BLL.Services
{
    /// <summary>
    /// Cấu hình retry và cache cho tầng gọi HTTP dùng chung.
    /// </summary>
    public class HttpClientRetryOptions
    {
        public int MaxRetries { get; set; } = 3;
        public TimeSpan BaseDelay { get; set; } = TimeSpan.FromMilliseconds(250);
        public TimeSpan MaxDelay { get; set; } = TimeSpan.FromSeconds(5);
        public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromSeconds(10);
        public TimeSpan DefaultCacheTtl { get; set; } = TimeSpan.FromSeconds(45);
        public bool UseJitter { get; set; } = true;
    }

    /// <summary>
    /// Helper HTTP dùng chung cho các cổng thanh toán:
    /// quản lý HttpClient có BaseAddress, retry lỗi tạm thời (5xx/429/network/timeout)
    /// với exponential backoff + jitter, và cache thread-safe theo TTL cho truy vấn trạng thái.
    /// </summary>
    public class HttpClientHelper
    {
        private static readonly ConcurrentDictionary<string, HttpClient> SharedClients = new(StringComparer.OrdinalIgnoreCase);
        private static readonly ConcurrentDictionary<string, HttpClientHelper> SharedHelpers = new(StringComparer.OrdinalIgnoreCase);

        private readonly HttpClient _httpClient;
        private readonly HttpClientRetryOptions _options;
        private readonly TimeProvider _timeProvider;
        private readonly ConcurrentDictionary<string, CacheEntry> _cache = new(StringComparer.Ordinal);
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _cacheLocks = new(StringComparer.Ordinal);

        public HttpClient Client => _httpClient;
        public Uri? BaseAddress => _httpClient.BaseAddress;

        public HttpClientHelper(
            HttpClient httpClient,
            HttpClientRetryOptions? options = null,
            TimeProvider? timeProvider = null)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _options = options ?? new HttpClientRetryOptions();
            _timeProvider = timeProvider ?? TimeProvider.System;
        }

        /// <summary>
        /// Tạo hoặc tái sử dụng HttpClient có BaseAddress cố định theo gateway.
        /// </summary>
        public static HttpClient GetOrCreateClient(string gatewayKey, string? configuredUrl, TimeSpan? timeout = null)
        {
            string normalizedBase = NormalizeBaseAddress(configuredUrl) ?? "http://localhost/";
            string dictKey = $"{gatewayKey}:{normalizedBase}";

            return SharedClients.GetOrAdd(dictKey, _ =>
            {
                var handler = new SocketsHttpHandler
                {
                    PooledConnectionLifetime = TimeSpan.FromMinutes(10)
                };

                return new HttpClient(handler)
                {
                    BaseAddress = new Uri(normalizedBase, UriKind.Absolute),
                    Timeout = timeout ?? TimeSpan.FromSeconds(15)
                };
            });
        }

        /// <summary>
        /// Lấy HttpClientHelper dùng chung theo gateway (chia sẻ HttpClient và cache an toàn luồng).
        /// </summary>
        public static HttpClientHelper GetSharedGatewayHelper(
            string gatewayKey,
            string? configuredUrl,
            HttpClientRetryOptions? options = null)
        {
            string normalizedBase = NormalizeBaseAddress(configuredUrl) ?? "http://localhost/";
            string dictKey = $"{gatewayKey}:{normalizedBase}";

            return SharedHelpers.GetOrAdd(dictKey, _ =>
            {
                var client = GetOrCreateClient(gatewayKey, normalizedBase, options?.RequestTimeout);
                return new HttpClientHelper(client, options);
            });
        }

        /// <summary>
        /// Chuẩn hóa URL cấu hình thành BaseAddress kết thúc bằng dấu '/'.
        /// </summary>
        public static string? NormalizeBaseAddress(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;

            if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri))
                return null;

            string authority = uri.GetLeftPart(UriPartial.Authority);
            return authority.EndsWith('/') ? authority : $"{authority}/";
        }

        /// <summary>
        /// Chuyển URL đích sang relative URI nếu trùng BaseAddress của HttpClient.
        /// </summary>
        public Uri ResolveRequestUri(string targetUrl)
        {
            if (string.IsNullOrWhiteSpace(targetUrl))
                throw new ArgumentException("URL yêu cầu không được để trống.", nameof(targetUrl));

            if (_httpClient.BaseAddress != null &&
                Uri.TryCreate(targetUrl, UriKind.Absolute, out var absoluteUri) &&
                string.Equals(_httpClient.BaseAddress.Scheme, absoluteUri.Scheme, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(_httpClient.BaseAddress.Authority, absoluteUri.Authority, StringComparison.OrdinalIgnoreCase))
            {
                return _httpClient.BaseAddress.MakeRelativeUri(absoluteUri);
            }

            return new Uri(targetUrl, UriKind.RelativeOrAbsolute);
        }

        /// <summary>
        /// Gửi HTTP request kèm retry với exponential backoff + jitter cho lỗi tạm thời
        /// (HttpRequestException, timeout, HTTP 5xx, HTTP 429). Không retry lỗi 4xx.
        /// </summary>
        public async Task<HttpResponseMessage> SendWithRetryAsync(
            Func<HttpRequestMessage> requestFactory,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(requestFactory);

            int maxRetries = Math.Max(0, _options.MaxRetries);

            for (int attempt = 0; ; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                using var request = requestFactory();
                using var attemptCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                if (_options.RequestTimeout > TimeSpan.Zero && _options.RequestTimeout != Timeout.InfiniteTimeSpan)
                {
                    attemptCts.CancelAfter(_options.RequestTimeout);
                }

                try
                {
                    var response = await _httpClient.SendAsync(request, attemptCts.Token).ConfigureAwait(false);

                    if (!IsTransientStatusCode(response.StatusCode) || attempt >= maxRetries)
                    {
                        return response;
                    }

                    int statusCode = (int)response.StatusCode;
                    string? requestUri = request.RequestUri?.ToString();
                    response.Dispose();

                    TimeSpan delay = CalculateDelay(attempt);
                    LogRetry($"HTTP {statusCode} từ {requestUri}", attempt + 1, maxRetries, delay);
                    await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException ex) when (cancellationToken.IsCancellationRequested)
                {
                    throw new OperationCanceledException("Yêu cầu HTTP đã bị hủy.", ex, cancellationToken);
                }
                catch (Exception ex) when (ex is HttpRequestException || ex is OperationCanceledException)
                {
                    if (attempt >= maxRetries)
                    {
                        if (ex is OperationCanceledException)
                        {
                            throw new TimeoutException(
                                $"Yêu cầu HTTP quá thời gian chờ sau {maxRetries + 1} lần thử.", ex);
                        }

                        ExceptionDispatchInfo.Capture(ex).Throw();
                    }

                    TimeSpan delay = CalculateDelay(attempt);
                    string reason = ex is OperationCanceledException ? "Timeout" : ex.Message;
                    LogRetry($"{reason} ({request.RequestUri})", attempt + 1, maxRetries, delay);
                    await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
                }
            }
        }

        /// <summary>
        /// Thực thi truy vấn có cache thread-safe theo TTL, hỗ trợ bypassCache khi cần làm mới.
        /// </summary>
        public async Task<T> GetOrExecuteCachedAsync<T>(
            string cacheKey,
            Func<CancellationToken, Task<(T Result, bool ShouldCache)>> factory,
            TimeSpan? ttl = null,
            bool bypassCache = false,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(cacheKey))
                throw new ArgumentException("Cache key không được để trống.", nameof(cacheKey));
            ArgumentNullException.ThrowIfNull(factory);

            TimeSpan effectiveTtl = ttl ?? _options.DefaultCacheTtl;

            if (!bypassCache && TryGetValidCache<T>(cacheKey, out var cachedValue))
            {
                return cachedValue;
            }

            var keyLock = _cacheLocks.GetOrAdd(cacheKey, _ => new SemaphoreSlim(1, 1));
            await keyLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (!bypassCache && TryGetValidCache<T>(cacheKey, out cachedValue))
                {
                    return cachedValue;
                }

                var (result, shouldCache) = await factory(cancellationToken).ConfigureAwait(false);
                if (shouldCache && effectiveTtl > TimeSpan.Zero)
                {
                    DateTimeOffset expiresAt = _timeProvider.GetUtcNow().Add(effectiveTtl);
                    _cache[cacheKey] = new CacheEntry(result!, expiresAt);
                }

                return result;
            }
            finally
            {
                keyLock.Release();
            }
        }

        public void InvalidateCache(string cacheKey)
        {
            if (!string.IsNullOrWhiteSpace(cacheKey))
            {
                _cache.TryRemove(cacheKey, out _);
            }
        }

        public void ClearCache() => _cache.Clear();

        private bool TryGetValidCache<T>(string cacheKey, out T value)
        {
            if (_cache.TryGetValue(cacheKey, out var entry))
            {
                if (_timeProvider.GetUtcNow() < entry.ExpiresAtUtc && entry.Value is T typed)
                {
                    value = typed;
                    return true;
                }

                _cache.TryRemove(cacheKey, out _);
            }

            value = default!;
            return false;
        }

        private static bool IsTransientStatusCode(HttpStatusCode statusCode)
        {
            int code = (int)statusCode;
            return code >= 500 || statusCode == HttpStatusCode.TooManyRequests;
        }

        private TimeSpan CalculateDelay(int attempt)
        {
            double baseMs = Math.Max(1, _options.BaseDelay.TotalMilliseconds);
            double expMs = baseMs * Math.Pow(2, attempt);
            double jitterMs = _options.UseJitter
                ? Random.Shared.NextDouble() * (baseMs * 0.5)
                : 0d;

            double totalMs = Math.Min(expMs + jitterMs, _options.MaxDelay.TotalMilliseconds);
            return TimeSpan.FromMilliseconds(totalMs);
        }

        private static void LogRetry(string reason, int nextRetryNumber, int maxRetries, TimeSpan delay)
        {
            string message = $"[HttpClientHelper] {reason}. Thử lại lần {nextRetryNumber}/{maxRetries} sau {delay.TotalMilliseconds:F0}ms.";
            LoggerService.Warning(message);
            System.Diagnostics.Debug.WriteLine(message);
        }

        private sealed record CacheEntry(object Value, DateTimeOffset ExpiresAtUtc);
    }
}
