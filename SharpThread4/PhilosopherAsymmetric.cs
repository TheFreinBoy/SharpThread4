namespace SharpThread4;

public class PhilosopherAsymmetric
{
    private readonly TableAsymmetric _table;
    private readonly int _firstFork, _secondFork;
    private readonly int _id;

    public PhilosopherAsymmetric(int id, TableAsymmetric table)
    {
        this._id = id;
        this._table = table;
        int leftFork = id;
        int rightFork = (id + 1) % 5;
            
        if (id == 4)
        {
            _firstFork = rightFork;
            _secondFork = leftFork;
        }
        else
        {
            _firstFork = leftFork;
            _secondFork = rightFork;
        }
    }

    public void Start()
    {
        for (int i = 0; i < 2; i++) 
        {
            Console.WriteLine($"[ФІЛОСОФ {_id}] думає.");
            Thread.Sleep(500);

            _table.GetFork(_firstFork);
            Console.WriteLine($"[ФІЛОСОФ {_id}] взяв першу виделку {_firstFork}");
                
            _table.GetFork(_secondFork);
            Console.WriteLine($"[ФІЛОСОФ {_id}] взяв другу виделку {_secondFork}");
                
            Console.WriteLine($"====> [ФІЛОСОФ {_id}] ЇСТЬ <====");
            Thread.Sleep(1000);
                
            _table.PutFork(_secondFork);
            Console.WriteLine($"[ФІЛОСОФ {_id}] поклав другу виделку {_secondFork}");
                
            _table.PutFork(_firstFork);
            Console.WriteLine($"[ФІЛОСОФ {_id}] поклав першу виделку {_firstFork}");
        }
        Console.WriteLine($"[ФІЛОСОФ {_id}] наївся і закінчив участь.");
    }
}