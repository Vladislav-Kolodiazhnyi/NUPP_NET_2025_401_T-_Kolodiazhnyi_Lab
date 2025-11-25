using System.ComponentModel.DataAnnotations;

namespace RpgWorld.REST.Models
{
    public class MageWriteDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 999)]
        public int Level { get; set; }

        [Range(1, 99999)]
        public double Health { get; set; }

        [Range(1, 9999)]
        public double Mana { get; set; }

        public string Spell { get; set; } = string.Empty;
    }
}