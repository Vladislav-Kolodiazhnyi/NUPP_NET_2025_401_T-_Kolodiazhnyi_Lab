using RpgWorld.Nosql.Repositories;

namespace RpgWorld.Nosql.Services
{
    public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : class
    {
        private readonly IRepository<T> _repository;

        public CrudServiceAsync(IRepository<T> repository)
        {
            _repository = repository;
        }

        public async Task<bool> CreateAsync(T element)
        {
            try
            {
                await _repository.AddAsync(element);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CreateAsync error: {ex.Message}");
                return false;
            }
        }

        public async Task<T?> ReadAsync(Guid id) => await _repository.GetByIdAsync(id);

        public async Task<IEnumerable<T>> ReadAllAsync() => await _repository.GetAllAsync();

        public async Task<bool> UpdateAsync(T element)
        {
            try
            {
                await _repository.UpdateAsync(element);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateAsync error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteAsync(T element)
        {
            try
            {
                await _repository.DeleteAsync(element);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DeleteAsync error: {ex.Message}");
                return false;
            }
        }
    }
}
