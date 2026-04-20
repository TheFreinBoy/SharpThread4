namespace SharpThread4;

public class PhilosopherTwoWaiters
{
    private readonly TableTwoWaiters _table;
    private readonly int _leftFork, _rightFork;
    private readonly int _id;

    public PhilosopherTwoWaiters(int id, TableTwoWaiters table)
    {
        this._id = id;
        this._table = table;
        _leftFork = id;
        _rightFork = (id + 1) % 5;
    }

    public void Start()
    {
        for (int i = 0; i < 2; i++)
        {
            Console.WriteLine($"[ФІЛОСОФ {_id}] думає.");
            Thread.Sleep(500);

            bool hasEaten = false;
            while (!hasEaten)
            {
                if (_table.TryGetToken())
                {
                    try
                    {
                        Console.WriteLine($"[ФІЛОСОФ {_id}] отримав дозвіл від офіціанта.");
                            
                        _table.GetFork(_leftFork);
                        Console.WriteLine($"[ФІЛОСОФ {_id}] взяв ліву виделку {_leftFork}");
                            
                        _table.GetFork(_rightFork);
                        Console.WriteLine($"[ФІЛОСОФ {_id}] взяв праву виделку {_rightFork}");

                        Console.WriteLine($"====> [ФІЛОСОФ {_id}] ЇСТЬ <====");
                        Thread.Sleep(1000);

                        _table.PutFork(_leftFork);
                        Console.WriteLine($"[ФІЛОСОФ {_id}] поклав ліву виделку {_leftFork}");
                            
                        _table.PutFork(_rightFork);
                        Console.WriteLine($"[ФІЛОСОФ {_id}] поклав праву виделку {_rightFork}");

                        hasEaten = true; 
                    }
                    finally
                    {
                        _table.ReleaseToken(); 
                        Console.WriteLine($"[ФІЛОСОФ {_id}] відпустив офіціанта.");
                    }
                }
                else
                {
                    Console.WriteLine($"[ФІЛОСОФ {_id}] чекає вільного офіціанта...");
                    Thread.Sleep(800);
                }
            }
        }
        Console.WriteLine($"[ФІЛОСОФ {_id}] наївся і закінчив участь.");
    }
}