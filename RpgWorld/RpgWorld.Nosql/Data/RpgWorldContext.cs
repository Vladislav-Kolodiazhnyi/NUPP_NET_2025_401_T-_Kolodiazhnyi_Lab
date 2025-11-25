using MongoDB.Driver;
using RpgWorld.Nosql.Models;

namespace RpgWorld.Nosql.Data
{
    public class RpgWorldContext
    {
        private readonly IMongoDatabase _database;

        public RpgWorldContext(string connectionString, string dbName)
        {
            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(dbName);
        }

        public IMongoCollection<WarriorModel> Warriors => _database.GetCollection<WarriorModel>("Warriors");
        public IMongoCollection<MageModel> Mages => _database.GetCollection<MageModel>("Mages");
        public IMongoCollection<WeaponModel> Weapons => _database.GetCollection<WeaponModel>("Weapons");
        public IMongoCollection<ItemModel> Items => _database.GetCollection<ItemModel>("Items");
        public IMongoCollection<InventoryModel> Inventories => _database.GetCollection<InventoryModel>("Inventories");
        public IMongoCollection<CharacterModel> Characters => _database.GetCollection<CharacterModel>("Characters");
    }
}
