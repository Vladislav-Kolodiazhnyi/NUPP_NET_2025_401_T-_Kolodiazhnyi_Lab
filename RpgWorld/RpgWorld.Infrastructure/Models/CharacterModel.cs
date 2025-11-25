using System.ComponentModel.DataAnnotations;

namespace RpgWorld.Infrastructure.Models
{
    // Базовий клас для Table-per-Type
    public class CharacterModel
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public int Level { get; set; }
        public double Health { get; set; }

        // Зв'язок один-до-багатьох: персонаж може мати багато предметів
        public ICollection<ItemModel> Items { get; set; } = new List<ItemModel>();

        // Зв'язок один-до-одного: у персонажа може бути інвентар
        public InventoryModel? Inventory { get; set; }
    }
}
