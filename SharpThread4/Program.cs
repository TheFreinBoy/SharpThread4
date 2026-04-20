using System.Text;

namespace SharpThread4
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Оберіть спосіб вирішення проблеми філософів:");
            Console.WriteLine("1 - Асиметричний спосіб (Один філософ бере виделки навпаки)");
            Console.WriteLine("2 - Спосіб з двома офіціантами (Дозвіл їсти лише двом одночасно)");

            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                Console.WriteLine("\n--- Запуск Асиметричного способу ---\n");
                TableAsymmetric table = new TableAsymmetric();
                Thread[] tasks = new Thread[5];
                for (int i = 0; i < 5; i++)
                {
                    int id = i;
                    tasks[i] = new Thread(() => new PhilosopherAsymmetric(id, table).Start());
                    tasks[i].Start();
                }
            }
            else if (choice == "2")
            {
                Console.WriteLine("\n--- Запуск способу з 2 офіціантами ---\n");
                TableTwoWaiters table = new TableTwoWaiters();
                Thread[] tasks = new Thread[5];
                for (int i = 0; i < 5; i++)
                {
                    int id = i;
                    tasks[i] = new Thread(() => new PhilosopherTwoWaiters(id, table).Start());
                    tasks[i].Start();
                }
            }
            else
            {
                Console.WriteLine("Невірний вибір. Будь ласка, перезапустіть програму та введіть 1 або 2.");
            }
        }
    }
}