
namespace ConnectionInfo.ConnectionChecks
{
    public readonly record struct ConnectionCheckResult(bool Success, long? LatencyMs, string? ErrorMessage)
    {
        public static ConnectionCheckResult Ok(long latencyMs) => new(true, latencyMs, null);
        public static ConnectionCheckResult Fail(string? message) => new(false, null, message);
    }

    public interface IConnectionCheck
    {
        string Name { get; }
        Task<ConnectionCheckResult> CheckAsync(CancellationToken ct);
    }
}