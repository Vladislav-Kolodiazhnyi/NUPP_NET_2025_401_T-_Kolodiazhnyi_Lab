using MongoDB.Driver;

namespace RpgWorld.Nosql.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly IMongoCollection<T> _collection;

        public Repository(IMongoCollection<T> collection)
        {
            _collection = collection;
        }

        public async Task AddAsync(T entity)
        {
            await _collection.InsertOneAsync(entity);
        }

        public async Task DeleteAsync(T entity)
        {
            var idProp = typeof(T).GetProperty("Id");
            if (idProp == null) return;

            var idValue = idProp.GetValue(entity)?.ToString();
            if (idValue == null) return;

            var filter = Builders<T>.Filter.Eq("Id", idValue);
            await _collection.DeleteOneAsync(filter);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            var filter = Builders<T>.Filter.Eq("Id", id.ToString());
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            var idProp = typeof(T).GetProperty("Id");
            if (idProp == null) return;

            var idValue = idProp.GetValue(entity)?.ToString();
            if (idValue == null) return;

            var filter = Builders<T>.Filter.Eq("Id", idValue);

            await _collection.ReplaceOneAsync(filter, entity, new ReplaceOptions { IsUpsert = false });
        }
    }
}
