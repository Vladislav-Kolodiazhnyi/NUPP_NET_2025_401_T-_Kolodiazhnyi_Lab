using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace RpgWorld.Nosql.Models
{
    public class InventoryModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; } = Guid.NewGuid();

        public int Capacity { get; set; }

        [BsonRepresentation(BsonType.String)]
        public Guid? CharacterId { get; set; }
    }
}
