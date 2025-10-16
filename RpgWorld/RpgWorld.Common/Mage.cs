namespace RpgWorld.Common
{
    public class Mage : Character
    {
        public double Mana { get; set; }
        public string Spell { get; set; }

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
    }
}
