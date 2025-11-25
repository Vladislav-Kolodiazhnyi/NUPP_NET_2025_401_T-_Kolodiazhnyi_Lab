using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace RpgWorld.Nosql.Models
{
    public class MageModel : CharacterModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public new Guid Id { get; set; } = Guid.NewGuid();

        public double Mana { get; set; }
        public string Spell { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.String)]
        public List<Guid> WeaponIds { get; set; } = new();
    }
}
