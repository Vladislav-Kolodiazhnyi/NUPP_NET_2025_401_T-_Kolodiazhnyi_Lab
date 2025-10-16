using System;

namespace RpgWorld.Common
{
    public class Character
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }

        private double health;
        public double Health
        {
            get => health;
            set
            {
                health = value;
                OnHealthChanged?.Invoke(this, health);
            }
        }

        // конструктор
        public Character(string name, int level, double health)
        {
            Id = Guid.NewGuid();
            Name = name;
            Level = level;
            Health = health;
            TotalCharacters++;
        }

        // конструктор за замовчуванням
        public Character() { Id = Guid.NewGuid(); TotalCharacters++; }

        // статичне поле
        public static int TotalCharacters;

        // статичний конструктор
        static Character() { TotalCharacters = 0; }

        // делегат і подія
        public delegate void HealthChangedHandler(Character sender, double newHealth);
        public event HealthChangedHandler OnHealthChanged;

        // метод
        public string GetInfo()
        {
            return $"ID: {Id}, Name: {Name}, Level: {Level}, Health: {Health}";
        }

        // статичний метод
        public static Character GetHigherLevel(Character c1, Character c2)
        {
            return c1.Level >= c2.Level ? c1 : c2;
        }
    }
}
