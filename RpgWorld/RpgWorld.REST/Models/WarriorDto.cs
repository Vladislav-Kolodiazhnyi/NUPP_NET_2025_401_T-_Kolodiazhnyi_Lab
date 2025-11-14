namespace RpgWorld.REST.Models
{
    public class WarriorDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
        public double Health { get; set; }
        public double Strength { get; set; }
        public string WeaponType { get; set; } = string.Empty;
    }
}