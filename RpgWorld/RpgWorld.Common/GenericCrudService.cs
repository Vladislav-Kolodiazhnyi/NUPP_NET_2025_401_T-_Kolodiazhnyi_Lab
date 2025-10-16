using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace RpgWorld.Common
{
    public class GenericCrudService<T> : ICrudService<T> where T : class
    {
        private readonly List<T> _items = new List<T>();

        public void Create(T element) => _items.Add(element);

        public T Read(Guid id)
        {
            var prop = typeof(T).GetProperty("Id");
            return _items.FirstOrDefault(item => (Guid)prop.GetValue(item) == id);
        }

        public IEnumerable<T> ReadAll() => _items;

        public void Update(T element)
        {
            var prop = typeof(T).GetProperty("Id");
            var id = (Guid)prop.GetValue(element);
            var existing = _items.FirstOrDefault(item => (Guid)prop.GetValue(item) == id);
            if (existing != null)
            {
                var index = _items.IndexOf(existing);
                _items[index] = element;
            }
        }

        public void Remove(T element) => _items.Remove(element);

        // серіалізація
        public void Save(string filePath)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_items, options);
            File.WriteAllText(filePath, json);
        }

        public void Load(string filePath)
        {
            if (!File.Exists(filePath)) return;

            string json = File.ReadAllText(filePath);
            var items = JsonSerializer.Deserialize<List<T>>(json);
            if (items != null)
            {
                _items.Clear();
                _items.AddRange(items);
            }
        }
    }
}
