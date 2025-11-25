namespace RpgWorld.Nosql.Services
{
    public interface ICrudServiceAsync<T> where T : class
    {
        Task<bool> CreateAsync(T element);
        Task<T?> ReadAsync(Guid id);
        Task<IEnumerable<T>> ReadAllAsync();
        Task<bool> UpdateAsync(T element);
        Task<bool> DeleteAsync(T element);
    }
}
