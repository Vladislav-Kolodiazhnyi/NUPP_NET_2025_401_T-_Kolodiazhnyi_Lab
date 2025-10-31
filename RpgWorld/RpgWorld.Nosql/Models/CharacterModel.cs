using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace RpgWorld.Nosql.Models
{
    public class CharacterModel
    {
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
        public double Health { get; set; }

        [BsonRepresentation(BsonType.String)]
        public List<Guid> ItemIds { get; set; } = new();

        [BsonRepresentation(BsonType.String)]
        public Guid? InventoryId { get; set; }
    }
}
