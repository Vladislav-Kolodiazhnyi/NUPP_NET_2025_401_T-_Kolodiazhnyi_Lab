using System;
using System.Linq;
using System.Text;
using RpgWorld.Common;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("Створюємо CRUD-сервіси для воїнів та магів...");
        var warriorService = new GenericCrudService<Warrior>();
        var mageService = new GenericCrudService<Mage>();

        Console.WriteLine("\nСтворюємо персонажів...");
        var w1 = new Warrior("Arthas", 5, 100, 20, "Sword");
        var w2 = new Warrior("Grom", 3, 80, 18, "Axe");

        var m1 = new Mage("Jaina", 4, 70, 100, "Frostbolt");
        var m2 = new Mage("Medivh", 6, 90, 150, "Arcane Blast");

        // підписка на подію
        Console.WriteLine("\nПідписуємося на подію зміни здоров’я для Arthas...");
        w1.OnHealthChanged += (sender, newHealth) =>
        {
            Console.WriteLine($"Подія: {sender.Name} тепер має {newHealth} HP");
        };

        Console.WriteLine("\nДодаємо воїнів у сервіс...");
        warriorService.Create(w1);
        warriorService.Create(w2);

        Console.WriteLine("Додаємо магів у сервіс...");
        mageService.Create(m1);
        mageService.Create(m2);

        Console.WriteLine("\nВиводимо всіх воїнів:");
        foreach (var w in warriorService.ReadAll())
            Console.WriteLine(w.GetInfo());

        Console.WriteLine("\nВиводимо всіх магів:");
        foreach (var m in mageService.ReadAll())
            Console.WriteLine(m.GetInfo());

        Console.WriteLine("\nОновлюємо рівень Arthas...");
        w1.Level = 6;
        warriorService.Update(w1);
        Console.WriteLine($"Оновлений воїн:\n{warriorService.Read(w1.Id).GetInfo()}");

        Console.WriteLine("\nВидаляємо мага Medivh...");
        mageService.Remove(m2);
        Console.WriteLine("Маги після видалення:");
        foreach (var m in mageService.ReadAll())
            Console.WriteLine(m.GetInfo());

        Console.WriteLine("\nВикликаємо методи персонажів...");
        Console.WriteLine($"{w1.Name} атакує: {w1.Attack()}");
        Console.WriteLine(m1.CastSpell());
        Console.WriteLine($"Чи живий {w1.Name}? {w1.IsAlive()}");

        // серіалізація
        string filePath = "warriors.json";
        Console.WriteLine($"\nЗберігаємо воїнів у файл: {filePath}");
        warriorService.Save(filePath);

        Console.WriteLine("\nОчищаємо сервіс воїнів...");
        warriorService = new GenericCrudService<Warrior>();
        Console.WriteLine($"Кількість після очистки: {warriorService.ReadAll().Count()}");

        Console.WriteLine("\nЗавантажуємо воїнів із файлу...");
        warriorService.Load(filePath);

        Console.WriteLine("\nВоїни після завантаження:");
        foreach (var w in warriorService.ReadAll())
            Console.WriteLine(w.GetInfo());

        Console.WriteLine("\nРобота завершена.");
    }
}
