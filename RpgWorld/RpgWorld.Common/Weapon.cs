namespace RpgWorld.Common
{
    public class Weapon : Item
    {
        public double Damage { get; set; }
        public string WeaponType { get; set; }

        // конструктор
        public Weapon(string name, double value, double damage, string weaponType) : base(name, value)
        {
            Damage = damage;
            WeaponType = weaponType;
        }
    }
}
