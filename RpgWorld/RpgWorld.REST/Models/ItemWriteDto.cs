using System.ComponentModel.DataAnnotations;

namespace RpgWorld.REST.Models
{
    public class ItemWriteDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Range(0, 100000)]
        public double Value { get; set; }

        public Guid? CharacterId { get; set; }
    }
}