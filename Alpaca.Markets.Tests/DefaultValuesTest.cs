namespace Alpaca.Markets.Tests;

public sealed class DefaultValuesTest
{
    [Fact]
    public void BarTimeFrameWorks()
    {
        Assert.Equal(BarTimeFrame.Week, new BarTimeFrame(1, BarTimeFrameUnit.Week));
        Assert.Equal(BarTimeFrame.Month, new BarTimeFrame(1, BarTimeFrameUnit.Month));
        Assert.Equal(BarTimeFrame.Year, new BarTimeFrame(12, BarTimeFrameUnit.Month));
        Assert.Equal(BarTimeFrame.Quarter, new BarTimeFrame(3, BarTimeFrameUnit.Month));
        Assert.Equal(BarTimeFrame.HalfYear, new BarTimeFrame(6, BarTimeFrameUnit.Month));
    }

    [Fact]
    public void PositionQuantityWorks()
    {
        var inPercent = new PositionQuantity();
        var inShares = PositionQuantity.InShares(0M);

        Assert.Equal(0M, inPercent.Value);
        Assert.Equal(0M, inShares.Value);

        Assert.True(inPercent.IsInPercents);
        Assert.False(inPercent.IsInShares);

        Assert.NotEqual(inPercent, inShares);

        Assert.Throws<ArgumentException>(
            () => PositionQuantity.InPercents(-1M));
    }

    [Fact]
    public void OrderQuantityWorks()
    {
        var defaultValue = new OrderQuantity();
        var fromLong = OrderQuantity.FromInt64(0L);

        Assert.Equal(0M, defaultValue.Value);
        Assert.Equal(0M, fromLong.Value);

        Assert.False(fromLong.IsInDollars);
        Assert.True(fromLong.IsInShares);

        Assert.Equal(fromLong, defaultValue);
    }

    [Fact]
    public void TrailOffsetWorks()
    {
        var defaultValue = new TrailOffset();

        Assert.Equal(0M, defaultValue.Value);

        Assert.False(defaultValue.IsInDollars);
        Assert.True(defaultValue.IsInPercent);
    }

    [Fact]
    public void OpenCloseWorks()
    {
        var defaultValue = new OpenClose();

        Assert.Equal(new DateTimeOffset(), defaultValue.OpenEst);
        Assert.Equal(new DateTimeOffset(), defaultValue.CloseEst);

        var interval = defaultValue.ToInterval();

        Assert.False(interval.IsOpen());
        Assert.False(interval.IsEmpty());
    }

    [Fact]
    public void HistoryPeriodWorks()
    {
        var defaultValue = new HistoryPeriod();

        Assert.Equal(0, defaultValue.Value);
        Assert.Equal(HistoryPeriodUnit.Day, defaultValue.Unit);
    }

    [Fact]
    public void RestClientErrorExceptionWorks()
    {
        var defaultValue = new RestClientErrorException();

        Assert.NotNull(defaultValue.Message);
        Assert.Null(defaultValue.InnerException);

        var message = Guid.NewGuid().ToString("N");
        var withMessage = new RestClientErrorException(message);

        Assert.Equal(message, withMessage.Message);
        Assert.Null(withMessage.InnerException);

        var withInnerException = new RestClientErrorException(message, defaultValue);

        Assert.Equal(message, withInnerException.Message);
        Assert.Equal(defaultValue, withInnerException.InnerException);
    }

    [Fact]
    public void RateLimitExceededExceptionWorks()
    {
        var defaultValue = new RateLimitExceededException();

        Assert.NotNull(defaultValue.Message);
        Assert.Null(defaultValue.InnerException);
        Assert.Null(defaultValue.RateLimitValues);

        var message = Guid.NewGuid().ToString("N");
        var withMessage = new RateLimitExceededException(message);

        Assert.Equal(message, withMessage.Message);
        Assert.Null(withMessage.InnerException);

        var withInnerException = new RateLimitExceededException(message, defaultValue);

        Assert.Equal(message, withInnerException.Message);
        Assert.Equal(defaultValue, withInnerException.InnerException);

        IRateLimitValues rateLimitValues = new RateLimitValues(
            10, 0, new DateTime(2026, 12, 17, 12, 55, 26, DateTimeKind.Utc));
        var withRateLimitValues = new RateLimitExceededException(rateLimitValues, defaultValue);

        Assert.Equal(rateLimitValues, withRateLimitValues.RateLimitValues);
        Assert.Equal(defaultValue, withRateLimitValues.InnerException);
        Assert.Contains("429", withRateLimitValues.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void RateLimitHandlerTryParseWorks()
    {
        var headers = new Dictionary<String, IEnumerable<String>>
        {
            ["X-Ratelimit-Limit"] = ["10"],
            ["X-Ratelimit-Remaining"] = ["0"],
            ["X-Ratelimit-Reset"] = ["1797512126"]
        };

        Assert.True(RateLimitHandler.TryParse(
            name => headers.GetValueOrDefault(name), out var rateLimitValues));

        Assert.Equal(10, rateLimitValues.Limit);
        Assert.Equal(0, rateLimitValues.Remaining);
        Assert.Equal(new DateTime(2026, 12, 17, 12, 55, 26, DateTimeKind.Utc), rateLimitValues.ResetTimeUtc);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("bad")]
    [InlineData("0")]
    [InlineData("1797533790000")]
    public void RateLimitHandlerTryParseRejectsUnusableReset(
        String? reset)
    {
        var headers = new Dictionary<String, IEnumerable<String>>
        {
            ["X-Ratelimit-Limit"] = ["10"],
            ["X-Ratelimit-Remaining"] = ["0"]
        };
        if (reset is not null)
        {
            headers["X-Ratelimit-Reset"] = [reset];
        }

        Assert.False(RateLimitHandler.TryParse(
            name => headers.GetValueOrDefault(name), out _));
    }

    [Fact]
    public void RequestValidationExceptionWorks()
    {
        var defaultValue = new RequestValidationException();

        Assert.NotNull(defaultValue.Message);
        Assert.Null(defaultValue.InnerException);

        var message = Guid.NewGuid().ToString("N");
        var withMessage = new RequestValidationException(message);

        Assert.Equal(message, withMessage.Message);
        Assert.Null(withMessage.InnerException);

        var withInnerException = new RequestValidationException(message, defaultValue);

        Assert.Equal(message, withInnerException.Message);
        Assert.Equal(defaultValue, withInnerException.InnerException);
    }
}
