using System.ComponentModel.DataAnnotations.Schema;

namespace RpgWorld.Infrastructure.Models
{
    [Table("Warriors")]
    public class WarriorModel : CharacterModel
    {
        public double Strength { get; set; }
        public string WeaponType { get; set; } = string.Empty;

        // Зв'язок багато-до-багатьох: Warrior може мати кілька Weapon
        public ICollection<WeaponModel> Weapons { get; set; } = new List<WeaponModel>();
    }
}
