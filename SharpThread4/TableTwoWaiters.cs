namespace SharpThread4;

public class TableTwoWaiters
{
    private readonly Semaphore[] _forks = new Semaphore[5];
        
    private readonly Semaphore _waiters = new Semaphore(2, 2); 

    public TableTwoWaiters()
    {
        for (int i = 0; i < 5; i++)
        {
            _forks[i] = new Semaphore(1, 1);
        }
    }

    public bool TryGetToken() => _waiters.WaitOne(0);
    public void ReleaseToken() => _waiters.Release();
    public void GetFork(int id) => _forks[id].WaitOne();
    public void PutFork(int id) => _forks[id].Release();
}