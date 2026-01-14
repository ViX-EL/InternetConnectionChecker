using ConnectionInfo;

public class ConnectionStatusPeriodicPoller : IDisposable
{
    private readonly PeriodicTimer _timer;
    private readonly ConnectionMonitor _connectionMonitor;

    public ConnectionStatusPeriodicPoller(ConnectionMonitor connectionMonitor, TimeSpan period)
    {
        _timer = new PeriodicTimer(period);
        _connectionMonitor = connectionMonitor;
    }

    public async Task StartAsync(CancellationToken ct)
    {
        try
        {
            await _connectionMonitor.CheckOnceAsync(ct);
            
            while (await _timer.WaitForNextTickAsync(ct))
            {
                await _connectionMonitor.CheckOnceAsync(ct);
            }
        }
        catch (OperationCanceledException)
        { }
    }

    public void Dispose()
    {
        _timer.Dispose();
    }
}