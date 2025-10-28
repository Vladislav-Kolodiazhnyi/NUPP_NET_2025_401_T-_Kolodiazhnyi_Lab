using RpgWorld.Common;

namespace RpgWorld.Tests
{
    public class UnitTest
    {
        [Fact(DisplayName = "Створення та зчитування об'єкта Warrior")]
        public async Task CreateAndReadWarriorTest()
        {
            var service = new GenericCrudServiceAsync<Warrior>();

            var warrior = Warrior.CreateNew();
            bool created = await service.CreateAsync(warrior);

            Assert.True(created);

            var readWarrior = await service.ReadAsync(warrior.Id);
            Assert.NotNull(readWarrior);
            Assert.Equal(warrior.Id, readWarrior.Id);
        }

        [Fact(DisplayName = "Оновлення даних об'єкта Warrior")]
        public async Task UpdateWarriorTest()
        {
            var service = new GenericCrudServiceAsync<Warrior>();
            var warrior = Warrior.CreateNew();
            await service.CreateAsync(warrior);

            warrior.Level += 1;
            bool updated = await service.UpdateAsync(warrior);

            Assert.True(updated);

            var readWarrior = await service.ReadAsync(warrior.Id);
            Assert.Equal(warrior.Level, readWarrior.Level);
        }

        [Fact(DisplayName = "Видалення об'єкта Warrior")]
        public async Task RemoveWarriorTest()
        {
            var service = new GenericCrudServiceAsync<Warrior>();
            var warrior = Warrior.CreateNew();
            await service.CreateAsync(warrior);

            bool removed = await service.RemoveAsync(warrior);
            Assert.True(removed);

            var readWarrior = await service.ReadAsync(warrior.Id);
            Assert.Null(readWarrior);
        }

        [Fact(DisplayName = "Перевірка пагінації під час зчитування об'єктів")]
        public async Task ReadAllWithPaginationTest()
        {
            var service = new GenericCrudServiceAsync<Warrior>();

            for (int i = 0; i < 10; i++)
            {
                await service.CreateAsync(Warrior.CreateNew());
            }

            var page1 = await service.ReadAllAsync(1, 5);
            var page2 = await service.ReadAllAsync(2, 5);

            Assert.Equal(5, page1.Count());
            Assert.Equal(5, page2.Count());
        }

        [Fact(DisplayName = "Збереження та завантаження колекції об'єктів у файл JSON")]
        public async Task SaveAndLoadTest()
        {
            var service = new GenericCrudServiceAsync<Warrior>();
            var warrior = Warrior.CreateNew();
            await service.CreateAsync(warrior);

            string filePath = "test_warrior.json";

            bool saved = await service.SaveAsync(filePath);
            Assert.True(saved);

            var newService = new GenericCrudServiceAsync<Warrior>();
            bool loaded = await newService.LoadAsync(filePath);
            Assert.True(loaded);

            var readWarrior = await newService.ReadAsync(warrior.Id);
            Assert.NotNull(readWarrior);
            Assert.Equal(warrior.Id, readWarrior.Id);

            // Очистимо файл після тесту
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }
    }
}
