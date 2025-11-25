using System.ComponentModel.DataAnnotations;

namespace RpgWorld.Infrastructure.Models
{
    public class InventoryModel
    {
        [Key]
        public Guid Id { get; set; }

        public int Capacity { get; set; }

        // Зв'язок один-до-одного: інвентар належить одному персонажу
        public Guid? CharacterId { get; set; }
        public CharacterModel? Character { get; set; }
    }
}
