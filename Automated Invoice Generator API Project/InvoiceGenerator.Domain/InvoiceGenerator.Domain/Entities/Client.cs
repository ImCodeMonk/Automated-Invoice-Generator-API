using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace InvoiceGenerator.Domain.Entities
{
    public class Client
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string BillingAddress { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
