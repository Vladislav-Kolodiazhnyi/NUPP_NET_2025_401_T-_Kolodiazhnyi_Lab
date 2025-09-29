using System;

namespace RpgWorld.Common
{
    public class Item
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public double Value { get; set; }

        // конструктор
        public Item(string name, double value)
        {
            Id = Guid.NewGuid();
            Name = name;
            Value = value;
        }
    }
}
