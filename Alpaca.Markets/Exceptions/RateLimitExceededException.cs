namespace Alpaca.Markets;

/// <summary>
/// Represents a web socket connection request rejected by Alpaca with the HTTP 429 (Too Many Requests) status code.
/// </summary>
public sealed class RateLimitExceededException : Exception
{
    /// <summary>
    /// Creates new instance of <see cref="RateLimitExceededException"/> class.
    /// </summary>
    public RateLimitExceededException()
    {
    }

    /// <summary>
    /// Creates new instance of <see cref="RateLimitExceededException"/> class with specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public RateLimitExceededException(
        String message)
        : base(message)
    {
    }

    /// <summary>
    /// Creates new instance of <see cref="RateLimitExceededException"/> class with
    /// specified error message and reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="inner">The exception that is the cause of this exception.</param>
    public RateLimitExceededException(
        String message,
        Exception inner)
        : base(message, inner)
    {
    }

    /// <summary>
    /// Creates new instance of <see cref="RateLimitExceededException"/> class with the rate limit values
    /// returned by the server and reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="rateLimitValues">The rate limit values returned by the server with the rejected request.</param>
    /// <param name="inner">The exception that is the cause of this exception.</param>
    public RateLimitExceededException(
        IRateLimitValues rateLimitValues,
        Exception inner)
        : base(getMessage(rateLimitValues.EnsureNotNull()), inner) =>
        RateLimitValues = rateLimitValues;

    /// <summary>
    /// Gets the rate limit values returned by the server with the rejected request, if any.
    /// </summary>
    public IRateLimitValues? RateLimitValues { get; }

    private static String getMessage(
        IRateLimitValues rateLimitValues) =>
        FormattableString.Invariant(
            $"The server returned status code '429': the rate limit of {rateLimitValues.Limit} requests is reached, {rateLimitValues.Remaining} remaining, the limit resets at {rateLimitValues.ResetTimeUtc:u}.");
}
