namespace Models.Utilities;

public sealed class AsyncLock(int maxCount = 1): IDisposable {
    private readonly SemaphoreSlim semaphore = new(maxCount, maxCount);

    public event Action<bool>? StateChanged;

    public IDisposable LockSynced() {
        if (semaphore.CurrentCount == maxCount) {
            StateChanged?.Invoke(true);
        }
        semaphore.Wait();
        return new Releaser(this);
    }

    public async Task<IDisposable> Lock() {
        if (semaphore.CurrentCount == maxCount) {
            StateChanged?.Invoke(true);
        }
        await semaphore.WaitAsync();
        return new Releaser(this);
    }

    public void Dispose() => semaphore.Dispose();

    private void Release() {
        semaphore.Release();
        if (semaphore.CurrentCount == maxCount) {
            StateChanged?.Invoke(false);
        }
    }

    private sealed class Releaser(AsyncLock owner): IDisposable {
        private AsyncLock? owner = owner;

        public void Dispose() {
            if (Interlocked.Exchange(ref owner, null) is { } value) {
                value.Release();
            }
        }
    }
}
