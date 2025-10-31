using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace RpgWorld.Nosql.Models
{
    public class ItemModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = string.Empty;
        public double Value { get; set; }

        [BsonRepresentation(BsonType.String)]
        public Guid? CharacterId { get; set; }
    }
}
