namespace SharpThread4;

public class TableAsymmetric
{
    private readonly Semaphore[] _forks = new Semaphore[5];

    public TableAsymmetric()
    {
        for (int i = 0; i < 5; i++)
        {
            _forks[i] = new Semaphore(1, 1);
        }
    }
    public void GetFork(int forkId) => _forks[forkId].WaitOne();
    public void PutFork(int forkId) => _forks[forkId].Release();
}