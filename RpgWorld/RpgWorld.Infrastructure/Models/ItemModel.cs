using System.ComponentModel.DataAnnotations;

namespace RpgWorld.Infrastructure.Models
{
    public class ItemModel
    {
        [Key]
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public double Value { get; set; }

        // Зв'язок один-до-багатьох: предмет належить персонажу
        public Guid? CharacterId { get; set; }
        public CharacterModel? Character { get; set; }
    }
}
