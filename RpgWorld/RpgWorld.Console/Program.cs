using Microsoft.EntityFrameworkCore;
using RpgWorld.Infrastructure.Data;
using RpgWorld.Infrastructure.Models;
using RpgWorld.Infrastructure.Repositories;
using RpgWorld.Infrastructure.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var options = new DbContextOptionsBuilder<RpgWorldContext>()
    .UseSqlite("Data Source=RpgWorld.db")
    .Options;

using var context = new RpgWorldContext(options);

// Ініціалізація сервісів
var weaponService = new CrudServiceAsync<WeaponModel>(new Repository<WeaponModel>(context));
var warriorService = new CrudServiceAsync<WarriorModel>(new Repository<WarriorModel>(context));
var mageService = new CrudServiceAsync<MageModel>(new Repository<MageModel>(context));
var inventoryService = new CrudServiceAsync<InventoryModel>(new Repository<InventoryModel>(context));
var itemService = new CrudServiceAsync<ItemModel>(new Repository<ItemModel>(context));

// Перестворення бази даних
Console.WriteLine("Перестворюємо базу даних...");
await context.Database.EnsureDeletedAsync();
await context.Database.EnsureCreatedAsync();
Console.WriteLine("База даних створена.\n");


// CREATE
Console.WriteLine("Створюємо тестові дані...");

// Зброя
var sword = new WeaponModel { Name = "Excalibur", Value = 1000, Damage = 75, WeaponType = "Sword" };
var axe = new WeaponModel { Name = "Dwarven Axe", Value = 850, Damage = 60, WeaponType = "Axe" };
var staff = new WeaponModel { Name = "Staff of Wisdom", Value = 950, Damage = 50, WeaponType = "Staff" };
var dagger = new WeaponModel { Name = "Shadow Dagger", Value = 600, Damage = 40, WeaponType = "Dagger" };
var bow = new WeaponModel { Name = "Elven Bow", Value = 700, Damage = 55, WeaponType = "Bow" };
var orb = new WeaponModel { Name = "Orb of Fire", Value = 1100, Damage = 65, WeaponType = "Orb" };

foreach (var w in new[] { sword, axe, staff, dagger, bow, orb })
    await weaponService.CreateAsync(w);

// Воїни
var warrior1 = new WarriorModel { Name = "Thorin", Level = 15, Health = 300, Strength = 90, WeaponType = "Axe" };
var warrior2 = new WarriorModel { Name = "Leonidas", Level = 18, Health = 350, Strength = 95, WeaponType = "Spear" };
var warrior3 = new WarriorModel { Name = "Aragorn", Level = 20, Health = 320, Strength = 88, WeaponType = "Sword" };

foreach (var w in new[] { warrior1, warrior2, warrior3 })
    await warriorService.CreateAsync(w);

// Маги
var mage1 = new MageModel { Name = "Gandalf", Level = 25, Health = 220, Mana = 150, Spell = "Lightning" };
var mage2 = new MageModel { Name = "Merlin", Level = 22, Health = 200, Mana = 180, Spell = "Fireball" };
var mage3 = new MageModel { Name = "Morgana", Level = 19, Health = 210, Mana = 160, Spell = "Ice Blast" };

foreach (var m in new[] { mage1, mage2, mage3 })
    await mageService.CreateAsync(m);

// Інвентар
var inventories = new List<InventoryModel>
{
    new() { Capacity = 10, CharacterId = warrior1.Id },
    new() { Capacity = 8, CharacterId = warrior2.Id },
    new() { Capacity = 12, CharacterId = warrior3.Id },
    new() { Capacity = 6, CharacterId = mage1.Id },
    new() { Capacity = 9, CharacterId = mage2.Id },
    new() { Capacity = 7, CharacterId = mage3.Id },
};
foreach (var inv in inventories)
    await inventoryService.CreateAsync(inv);

// Предмети
var items = new List<ItemModel>
{
    new() { Name = "Healing Potion", Value = 50, CharacterId = warrior1.Id },
    new() { Name = "Shield", Value = 150, CharacterId = warrior1.Id },
    new() { Name = "Helmet", Value = 120, CharacterId = warrior2.Id },
    new() { Name = "Armor", Value = 300, CharacterId = warrior3.Id },
    new() { Name = "Magic Scroll", Value = 200, CharacterId = mage1.Id },
    new() { Name = "Crystal Shard", Value = 250, CharacterId = mage2.Id },
    new() { Name = "Ancient Tome", Value = 180, CharacterId = mage3.Id },
};
foreach (var item in items)
    await itemService.CreateAsync(item);

// Зв’язки між персонажами і зброєю
warrior1.Weapons.Add(axe);
warrior2.Weapons.Add(sword);
warrior3.Weapons.Add(bow);
mage1.Weapons.Add(staff);
mage2.Weapons.Add(orb);
mage3.Weapons.Add(dagger);

foreach (var w in new[] { warrior1, warrior2, warrior3 })
    await warriorService.UpdateAsync(w);

foreach (var m in new[] { mage1, mage2, mage3 })
    await mageService.UpdateAsync(m);

await context.SaveChangesAsync();

Console.WriteLine("Створення даних завершено.\n");


// READ
Console.WriteLine("Зчитуємо всі сутності...");
Console.WriteLine($"  Warriors: {(await warriorService.ReadAllAsync()).Count()}");
Console.WriteLine($"  Mages: {(await mageService.ReadAllAsync()).Count()}");
Console.WriteLine($"  Weapons: {(await weaponService.ReadAllAsync()).Count()}");
Console.WriteLine($"  Inventories: {(await inventoryService.ReadAllAsync()).Count()}");
Console.WriteLine($"  Items: {(await itemService.ReadAllAsync()).Count()}\n");

// Виведення всіх даних
Console.WriteLine("Виводимо воїнів та магів разом із їхніми інвентарями, зброєю та предметами:");
var allWarriors = await context.Warriors
    .Include(w => w.Weapons)
    .Include(w => w.Items)
    .Include(w => w.Inventory)
    .ToListAsync();

var allMages = await context.Mages
    .Include(m => m.Weapons)
    .Include(m => m.Items)
    .Include(m => m.Inventory)
    .ToListAsync();

foreach (var w in allWarriors)
{
    Console.WriteLine($"\n  Warrior: {w.Name} (Lvl {w.Level}, HP {w.Health}, STR {w.Strength})");
    Console.WriteLine($"  Inventory Capacity: {w.Inventory?.Capacity}");
    Console.WriteLine($"  Weapons: {string.Join(", ", w.Weapons.Select(x => x.Name))}");
    Console.WriteLine($"  Items: {string.Join(", ", w.Items.Select(x => x.Name))}");
}

foreach (var m in allMages)
{
    Console.WriteLine($"\n  Mage: {m.Name} (Lvl {m.Level}, HP {m.Health}, Mana {m.Mana})");
    Console.WriteLine($"  Inventory Capacity: {m.Inventory?.Capacity}");
    Console.WriteLine($"  Weapons: {string.Join(", ", m.Weapons.Select(x => x.Name))}");
    Console.WriteLine($"  Items: {string.Join(", ", m.Items.Select(x => x.Name))}");
}

// UPDATE
Console.WriteLine("\nОновлюємо деякі дані...");

warrior1.Health += 50;
warrior2.Strength += 10;
mage3.Mana += 30;

await warriorService.UpdateAsync(warrior1);
await warriorService.UpdateAsync(warrior2);
await mageService.UpdateAsync(mage3);
await context.SaveChangesAsync();

Console.WriteLine("Оновлення даних завершено.\n");


// DELETE
Console.WriteLine("Видаляємо одного мага та одну зброю...");

await mageService.RemoveAsync(mage2);
await weaponService.RemoveAsync(dagger);
await context.SaveChangesAsync();

Console.WriteLine("Видалення завершено.");
