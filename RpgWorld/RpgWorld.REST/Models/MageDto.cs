namespace RpgWorld.REST.Models
{
    public class MageDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
        public double Health { get; set; }
        public double Mana { get; set; }
        public string Spell { get; set; } = string.Empty;
    }
}