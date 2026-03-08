using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

public class Invoice
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }

    public string InvoiceNumber { get; set; }

    public string ClientId { get; set; }

    public string ClientName { get; set; }
    public string ClientEmail { get; set; }

    public List<InvoiceItem> Items { get; set; }

    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public InvoiceStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? PaidAt { get; set; }
}

