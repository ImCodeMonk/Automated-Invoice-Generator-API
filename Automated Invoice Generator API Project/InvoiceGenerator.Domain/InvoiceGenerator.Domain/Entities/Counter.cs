using MongoDB.Bson.Serialization.Attributes;

namespace InvoiceGenerator.Domain.Entities
{
    public class Counter
    {
        [BsonId]
        public string Id { get; set; }
        public int SequenceValue { get; set; }
    }
}
