
using Utilities;
using ConnectionInfo.ConnectionChecks;

namespace ConnectionInfo
{
    public sealed class ConnectionMonitor : IDisposable
    {
        private readonly IReadOnlyList<IConnectionCheck> _checks;
        private readonly ILogger? _logger;
        private readonly AsyncGate _gate = new();
        private IProgress<ConnectionStatus>? _progress;

        public ConnectionMonitor(IEnumerable<IConnectionCheck> checks, ILogger? logger, IProgress<ConnectionStatus>? progress = null)
        {
            _logger = logger;
            _checks = checks.ToList();
            _progress = progress;
        }

        public void SubscribeUpdateUI(IProgress<ConnectionStatus> progress) => _progress = progress;

        public async Task<ConnectionStatus?> CheckOnceAsync(CancellationToken ct)
        {
            using var enter = await _gate.TryEnterAsync(ct);
            if (enter is null)
                { return null; }

            var results = new List<(string Name, ConnectionCheckResult Result)>(_checks.Count);

            foreach (var check in _checks)
            {
                try
                {
                    var result = await check.CheckAsync(ct);
                    results.Add((check.Name, result));

                    if (!result.Success)
                        { _logger?.LogError($"{check.Name} check failed: {result.ErrorMessage}"); }
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger?.LogError($"{check.Name} check crashed: {ex.Message}");
                    results.Add((check.Name, ConnectionCheckResult.Fail(ex.Message)));
                }
            }

            var status = ConnectionStatus.From(results);
            _progress?.Report(status);
            return status;
        }

        public void Dispose()
        {
            foreach (var c in _checks)
                { if (c is IDisposable d) d.Dispose(); }

            _gate.Dispose();
        }
    }


}
