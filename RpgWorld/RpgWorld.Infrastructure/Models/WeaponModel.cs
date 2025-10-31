using System.ComponentModel.DataAnnotations.Schema;

namespace RpgWorld.Infrastructure.Models
{
    [Table("Weapons")]
    public class WeaponModel : ItemModel
    {
        public double Damage { get; set; }
        public string WeaponType { get; set; } = string.Empty;

        // Зворотні зв'язки для багато-до-багатьох
        public ICollection<WarriorModel> Warriors { get; set; } = new List<WarriorModel>();
        public ICollection<MageModel> Mages { get; set; } = new List<MageModel>();
    }
}
