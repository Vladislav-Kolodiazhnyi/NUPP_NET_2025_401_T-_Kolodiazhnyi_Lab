using System;

namespace RpgWorld.Common
{
    public class Mage : Character
    {
        public double Mana { get; set; }
        public string Spell { get; set; }

        private static readonly Random rand = new Random();

        // конструктор
        public Mage(string name, int level, double health, double mana, string spell) : base(name, level, health)
        {
            Mana = mana;
            Spell = spell;
        }

        // метод
        public string CastSpell()
        {
            Mana -= 10;
            return $"{Name} casts {Spell}!";
        }

        // статичний метод для створення випадкового мага
        public static Mage CreateNew()
        {
            string[] names = { "Jaina", "Medivh", "Khadgar", "Kael", "Meryl" };
            string[] spells = { "Frostbolt", "Fireball", "Arcane Blast", "Ice Lance" };

            return new Mage(
                names[rand.Next(names.Length)],
                rand.Next(1, 20),          // Level
                rand.Next(50, 150),        // Health
                rand.Next(50, 200),        // Mana
                spells[rand.Next(spells.Length)]
            );
        }
    }
}
