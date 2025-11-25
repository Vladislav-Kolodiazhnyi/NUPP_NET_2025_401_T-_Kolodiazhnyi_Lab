namespace RpgWorld.REST.Models
{
    public class ItemDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Value { get; set; }
        public Guid? CharacterId { get; set; }
    }
}