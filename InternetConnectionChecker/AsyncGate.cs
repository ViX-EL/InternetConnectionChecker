
namespace Utilities
{
public sealed class AsyncGate : IDisposable
{
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public async Task<IDisposable?> TryEnterAsync(CancellationToken ct)
    {
        if (!await _semaphore.WaitAsync(0, ct))
            return null;

        return new Releaser(_semaphore);
    }

    public void Dispose() => _semaphore.Dispose();

    private sealed class Releaser : IDisposable
    {
        private SemaphoreSlim? _sem;
        public Releaser(SemaphoreSlim sem) => _sem = sem;

        public void Dispose()
        {
            _sem?.Release();
            _sem = null;
        }
    }
}
}