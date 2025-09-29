namespace RpgWorld.Common
{
    public class Warrior : Character
    {
        public double Strength { get; set; }
        public string WeaponType { get; set; }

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
    }
}
