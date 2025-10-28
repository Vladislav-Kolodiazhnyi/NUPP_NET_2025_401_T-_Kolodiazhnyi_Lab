using System;

namespace RpgWorld.Common
{
    public class Warrior : Character
    {
        public double Strength { get; set; }
        public string WeaponType { get; set; }

        private static readonly Random rand = new Random();

        // конструктор
        public Warrior(string name, int level, double health, double strength, string weaponType) : base(name, level, health)
        {
            Strength = strength;
            WeaponType = weaponType;
        }

        // конструктор за замовчуванням
        public Warrior() : base("Unknown", 1, 100)
        {
            Strength = 10;
            WeaponType = "Sword";
        }

        // метод
        public double Attack()
        {
            return Strength * 1.5;
        }

        // статичний метод для створення випадкового воїна
        public static Warrior CreateNew()
        {
            string[] names = { "Arthas", "Grom", "Varian", "Lothar", "Ragnar" };
            string[] weapons = { "Sword", "Axe", "Hammer", "Spear" };

            return new Warrior(
                names[rand.Next(names.Length)],
                rand.Next(1, 20),            // Level
                rand.Next(50, 200),          // Health
                rand.Next(10, 50),           // Strength
                weapons[rand.Next(weapons.Length)]
            );
        }
    }
}
