using RpgWorld.Nosql.Data;
using RpgWorld.Nosql.Models;
using RpgWorld.Nosql.Repositories;
using RpgWorld.Nosql.Services;
using MongoDB.Driver;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Підключення до MongoDB
var mongoConnection = "mongodb+srv://RpgUser:Rpg12345@rpgworld.rzdfvoa.mongodb.net/?appName=RpgWorld";
var mongoDbName = "RpgWorld";
var context = new RpgWorldContext(mongoConnection, mongoDbName);

// Очищення колекцій
await context.Weapons.DeleteManyAsync(Builders<WeaponModel>.Filter.Empty);
await context.Warriors.DeleteManyAsync(Builders<WarriorModel>.Filter.Empty);
await context.Mages.DeleteManyAsync(Builders<MageModel>.Filter.Empty);
await context.Items.DeleteManyAsync(Builders<ItemModel>.Filter.Empty);
await context.Inventories.DeleteManyAsync(Builders<InventoryModel>.Filter.Empty);

// Сервіси
var weaponService = new CrudServiceAsync<WeaponModel>(new Repository<WeaponModel>(context.Weapons));
var warriorService = new CrudServiceAsync<WarriorModel>(new Repository<WarriorModel>(context.Warriors));
var mageService = new CrudServiceAsync<MageModel>(new Repository<MageModel>(context.Mages));
var inventoryService = new CrudServiceAsync<InventoryModel>(new Repository<InventoryModel>(context.Inventories));
var itemService = new CrudServiceAsync<ItemModel>(new Repository<ItemModel>(context.Items));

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
var warrior1 = new WarriorModel { Name = "Thorin", Level = 15, Health = 300, Strength = 90 };
var warrior2 = new WarriorModel { Name = "Leonidas", Level = 18, Health = 350, Strength = 95 };
var warrior3 = new WarriorModel { Name = "Aragorn", Level = 20, Health = 320, Strength = 88 };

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

// Прив'язка зброї до персонажів
warrior1.WeaponIds.Add(axe.Id);
warrior2.WeaponIds.Add(sword.Id);
warrior3.WeaponIds.Add(bow.Id);

mage1.WeaponIds.Add(staff.Id);
mage2.WeaponIds.Add(orb.Id);
mage3.WeaponIds.Add(dagger.Id);

// Прив'язка інвентаря та предметів
warrior1.InventoryId = inventories[0].Id;
warrior1.ItemIds.Add(items[0].Id);
warrior1.ItemIds.Add(items[1].Id);

warrior2.InventoryId = inventories[1].Id;
warrior2.ItemIds.Add(items[2].Id);

warrior3.InventoryId = inventories[2].Id;
warrior3.ItemIds.Add(items[3].Id);

mage1.InventoryId = inventories[3].Id;
mage1.ItemIds.Add(items[4].Id);

mage2.InventoryId = inventories[4].Id;
mage2.ItemIds.Add(items[5].Id);

mage3.InventoryId = inventories[5].Id;
mage3.ItemIds.Add(items[6].Id);

// Оновлення персонажів
await warriorService.UpdateAsync(warrior1);
await warriorService.UpdateAsync(warrior2);
await warriorService.UpdateAsync(warrior3);

await mageService.UpdateAsync(mage1);
await mageService.UpdateAsync(mage2);
await mageService.UpdateAsync(mage3);

Console.WriteLine("Створення даних завершено.\n");

// READ
Console.WriteLine("Всі персонажі:");

var allWarriors = await warriorService.ReadAllAsync();
var allMages = await mageService.ReadAllAsync();

foreach (var w in allWarriors)
{
    var inv = inventories.FirstOrDefault(i => i.Id == w.InventoryId);
    var wItems = items.Where(i => i.CharacterId == w.Id).Select(i => i.Name).ToList();
    var wWeapons = (await weaponService.ReadAllAsync()).Where(we => w.WeaponIds.Contains(we.Id)).Select(we => we.Name).ToList();

    Console.WriteLine($"\n  Warrior: {w.Name} (Lvl {w.Level}, HP {w.Health}, STR {w.Strength})");
    Console.WriteLine($"  Inventory Capacity: {inv?.Capacity}");
    Console.WriteLine($"  Weapons: {string.Join(", ", wWeapons)}");
    Console.WriteLine($"  Items: {string.Join(", ", wItems)}");
}

foreach (var m in allMages)
{
    var inv = inventories.FirstOrDefault(i => i.Id == m.InventoryId);
    var mItems = items.Where(i => i.CharacterId == m.Id).Select(i => i.Name).ToList();
    var mWeapons = (await weaponService.ReadAllAsync()).Where(we => m.WeaponIds.Contains(we.Id)).Select(we => we.Name).ToList();

    Console.WriteLine($"\n  Mage: {m.Name} (Lvl {m.Level}, HP {m.Health}, Mana {m.Mana}, Spell: {m.Spell})");
    Console.WriteLine($"  Inventory Capacity: {inv?.Capacity}");
    Console.WriteLine($"  Weapons: {string.Join(", ", mWeapons)}");
    Console.WriteLine($"  Items: {string.Join(", ", mItems)}");
}

// UPDATE
warrior1.Health += 50;
mage3.Mana += 30;
await warriorService.UpdateAsync(warrior1);
await mageService.UpdateAsync(mage3);

// DELETE
await mageService.DeleteAsync(mage2);
await weaponService.DeleteAsync(dagger);

Console.WriteLine("\nОновлення та видалення завершено.");
