using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace RpgWorld.Common
{
    public class GenericCrudServiceAsync<T> : IEnumerable<T> where T : class
    {
        private readonly List<T> _items;
        private readonly object _lock;
        private readonly SemaphoreSlim _semaphore;

        public GenericCrudServiceAsync()
        {
            _items = new List<T>();
            _lock = new object();
            _semaphore = new SemaphoreSlim(1, 1);
        }

        public Task<bool> CreateAsync(T element)
        {
            return Task.Run(() =>
            {
                lock (_lock)
                {
                    _items.Add(element);
                    return true;
                }
            });
        }

        public Task<T> ReadAsync(Guid id)
        {
            return Task.Run(() =>
            {
                lock (_lock)
                {
                    foreach (var item in _items)
                    {
                        var prop = item.GetType().GetProperty("Id");
                        if (prop != null && (Guid)prop.GetValue(item) == id)
                            return item;
                    }
                    return null;
                }
            });
        }

        public Task<IEnumerable<T>> ReadAllAsync()
        {
            return Task.Run(() =>
            {
                lock (_lock)
                {
                    return _items.ToList().AsEnumerable();
                }
            });
        }

        public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
        {
            return Task.Run(() =>
            {
                lock (_lock)
                {
                    return _items.Skip((page - 1) * amount).Take(amount).ToList().AsEnumerable();
                }
            });
        }

        public Task<bool> UpdateAsync(T element)
        {
            return Task.Run(() =>
            {
                var idProp = element.GetType().GetProperty("Id");
                if (idProp == null)
                    return false;

                var id = (Guid)idProp.GetValue(element);

                lock (_lock)
                {
                    for (int i = 0; i < _items.Count; i++)
                    {
                        var currentIdProp = _items[i].GetType().GetProperty("Id");
                        if (currentIdProp != null && (Guid)currentIdProp.GetValue(_items[i]) == id)
                        {
                            _items[i] = element;
                            return true;
                        }
                    }
                    return false;
                }
            });
        }

        public Task<bool> RemoveAsync(T element)
        {
            return Task.Run(() =>
            {
                lock (_lock)
                {
                    return _items.Remove(element);
                }
            });
        }

        public Task<bool> SaveAsync(string filePath)
        {
            return Task.Run(() =>
            {
                _semaphore.Wait();
                try
                {
                    string json = JsonSerializer.Serialize(_items);
                    using (var writer = new StreamWriter(filePath, false))
                    {
                        writer.Write(json);
                    }
                    return true;
                }
                catch
                {
                    return false;
                }
                finally
                {
                    _semaphore.Release();
                }
            });
        }

        public Task<bool> LoadAsync(string filePath)
        {
            return Task.Run(() =>
            {
                if (!File.Exists(filePath))
                    return false;

                _semaphore.Wait();
                try
                {
                    string json;
                    using (var reader = new StreamReader(filePath))
                    {
                        json = reader.ReadToEnd();
                    }
                    var items = JsonSerializer.Deserialize<List<T>>(json);
                    if (items != null)
                    {
                        lock (_lock)
                        {
                            _items.Clear();
                            _items.AddRange(items);
                        }
                    }
                    return true;
                }
                catch
                {
                    return false;
                }
                finally
                {
                    _semaphore.Release();
                }
            });
        }

        public IEnumerator<T> GetEnumerator()
        {
            lock (_lock)
            {
                return _items.ToList().GetEnumerator();
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
