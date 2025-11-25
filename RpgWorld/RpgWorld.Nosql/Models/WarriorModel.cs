using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace RpgWorld.Nosql.Models
{
    public class WarriorModel : CharacterModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public new Guid Id { get; set; } = Guid.NewGuid();

        public double Strength { get; set; }
        public string WeaponType { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.String)]
        public List<Guid> WeaponIds { get; set; } = new();
    }
}
