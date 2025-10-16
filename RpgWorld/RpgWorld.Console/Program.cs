using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using RpgWorld.Common;

class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        var warriorService = new GenericCrudServiceAsync<Warrior>();
        var mageService = new GenericCrudServiceAsync<Mage>();

        int totalWarriors = 1000;
        int totalMages = 1000;

        object warriorLock = new object();
        SemaphoreSlim mageSemaphore = new SemaphoreSlim(5); // максимум 5 потоків одночасно
        AutoResetEvent warriorsDone = new AutoResetEvent(false);
        AutoResetEvent magesDone = new AutoResetEvent(false);

        Console.WriteLine("Створення об’єктів у паралельних потоках");

        // Паралельне створення воїнів із lock і Monitor
        Task warriorTask = Task.Run(() =>
        {
            Parallel.For(0, totalWarriors, i =>
            {
                var w = Warrior.CreateNew();

                // Використання lock
                lock (warriorLock)
                {
                    warriorService.CreateAsync(w).Wait();
                }

                // Демонстрація Monitor (альтернатива lock)
                bool lockTaken = false;
                try
                {
                    Monitor.Enter(warriorLock, ref lockTaken);
                    // тут можна робити додаткові операції з колекцією
                }
                finally
                {
                    if (lockTaken)
                        Monitor.Exit(warriorLock);
                }
            });

            warriorsDone.Set(); // сигнал завершення
        });

        // Паралельне створення магів із SemaphoreSlim
        Task mageTask = Task.Run(() =>
        {
            Parallel.For(0, totalMages, async i =>
            {
                await mageSemaphore.WaitAsync();
                try
                {
                    var m = Mage.CreateNew();
                    await mageService.CreateAsync(m);
                }
                finally
                {
                    mageSemaphore.Release();
                }
            });

            magesDone.Set(); // сигнал завершення
        });

        // Чекаємо завершення обох потоків
        WaitHandle.WaitAll(new WaitHandle[] { warriorsDone, magesDone });

        Console.WriteLine("Створення об’єктів завершено.\n");

        // Обчислення статистики
        var allWarriors = (await warriorService.ReadAllAsync()).ToList();
        var allMages = (await mageService.ReadAllAsync()).ToList();

        Console.WriteLine("Статистика Warriors");
        Console.WriteLine($"Min Level: {allWarriors.Min(w => w.Level)}, Max Level: {allWarriors.Max(w => w.Level)}, Avg Level: {allWarriors.Average(w => w.Level):F2}");
        Console.WriteLine($"Min Health: {allWarriors.Min(w => w.Health)}, Max Health: {allWarriors.Max(w => w.Health)}, Avg Health: {allWarriors.Average(w => w.Health):F2}");
        Console.WriteLine($"Min Strength: {allWarriors.Min(w => w.Strength)}, Max Strength: {allWarriors.Max(w => w.Strength)}, Avg Strength: {allWarriors.Average(w => w.Strength):F2}");

        Console.WriteLine("\nСтатистика Mages");
        Console.WriteLine($"Min Level: {allMages.Min(m => m.Level)}, Max Level: {allMages.Max(m => m.Level)}, Avg Level: {allMages.Average(m => m.Level):F2}");
        Console.WriteLine($"Min Health: {allMages.Min(m => m.Health)}, Max Health: {allMages.Max(m => m.Health)}, Avg Health: {allMages.Average(m => m.Health):F2}");
        Console.WriteLine($"Min Mana: {allMages.Min(m => m.Mana)}, Max Mana: {allMages.Max(m => m.Mana)}, Avg Mana: {allMages.Average(m => m.Mana):F2}");

        // Асинхронне збереження у JSON
        string warriorFile = "warriors.json";
        string mageFile = "mages.json";

        Console.WriteLine("\nЗбереження у файли");
        bool warriorSaved = await warriorService.SaveAsync(warriorFile);
        bool mageSaved = await mageService.SaveAsync(mageFile);

        Console.WriteLine(warriorSaved ? $"Warriors збережено до {warriorFile}" : "Помилка збереження Warriors");
        Console.WriteLine(mageSaved ? $"Mages збережено до {mageFile}" : "Помилка збереження Mages");

        Console.WriteLine("\nЗавершення програми");
    }
}
