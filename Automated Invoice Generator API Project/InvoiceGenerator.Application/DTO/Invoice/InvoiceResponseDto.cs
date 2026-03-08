using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

public class InvoiceResponseDto
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }
    public string InvoiceNumber { get; set; }
    public string ClientId { get; set; } = null!;
    public string ClientName { get; set; }
    public string ClientEmail { get; set; }

    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public string Status { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
}