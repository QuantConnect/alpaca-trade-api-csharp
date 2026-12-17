using System.Globalization;
using System.Net.Http.Headers;

namespace Alpaca.Markets;

internal sealed class RateLimitHandler : IDisposable
{
    private readonly ReaderWriterLockSlim _lock = new(LockRecursionPolicy.NoRecursion);

    private static readonly Int64 _maxUnixTimeSeconds = DateTimeOffset.MaxValue.ToUnixTimeSeconds();

    private RateLimitValues _current;

    public void TryUpdate(
        HttpHeaders headers)
    {
        var updated = Parse(name =>
            headers.TryGetValues(name, out var values) ? values : null);

        _lock.EnterWriteLock();
        try
        {
            var compareResult = updated.ResetTimeUtc.CompareTo(_current.ResetTimeUtc);
            if ((compareResult == 0 && updated.Remaining < _current.Remaining) ||
                compareResult > 0)
            {
                _current = updated;
            }
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    public RateLimitValues GetCurrent()
    {
        _lock.EnterReadLock();
        try
        {
            return _current;
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }

    public static RateLimitValues Parse(
        Func<String, IEnumerable<String>?> getHeaderValues) =>
        new(
            tryParseInt32(getHeaderValues("X-Ratelimit-Limit")?.FirstOrDefault()),
            tryParseInt32(getHeaderValues("X-Ratelimit-Remaining")?.FirstOrDefault()),
            tryParseInt64(getHeaderValues("X-Ratelimit-Reset")?.FirstOrDefault()).FromUnixTimeSeconds());

    public static Boolean TryParse(
        Func<String, IEnumerable<String>?> getHeaderValues,
        out RateLimitValues rateLimitValues)
    {
        var reset = tryParseInt64(getHeaderValues("X-Ratelimit-Reset")?.FirstOrDefault());
        if (reset <= 0 || reset > _maxUnixTimeSeconds)
        {
            rateLimitValues = default;
            return false;
        }

        rateLimitValues = Parse(getHeaderValues);
        return true;
    }

    public void Dispose() => _lock.Dispose();

    private static Int32 tryParseInt32(
        String? headerValue) =>
        Int32.TryParse(headerValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : 0;

    private static Int64 tryParseInt64(
        String? headerValue) =>
        Int64.TryParse(headerValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : 0;
}
