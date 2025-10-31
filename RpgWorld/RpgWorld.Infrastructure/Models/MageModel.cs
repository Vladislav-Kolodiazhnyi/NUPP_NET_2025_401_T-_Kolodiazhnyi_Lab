using System.ComponentModel.DataAnnotations.Schema;

namespace RpgWorld.Infrastructure.Models
{
    [Table("Mages")]
    public class MageModel : CharacterModel
    {
        public double Mana { get; set; }
        public string Spell { get; set; } = string.Empty;

        // Зв'язок багато-до-багатьох: Mage може мати кілька Weapon
        public ICollection<WeaponModel> Weapons { get; set; } = new List<WeaponModel>();
    }
}
