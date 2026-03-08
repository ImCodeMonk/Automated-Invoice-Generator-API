public class CreateInvoiceDto
{
    public string ClientId { get; set; }
    public List<CreateInvoiceItemDto> Items { get; set; }
    public decimal TaxPercentage { get; set; }
    public int DueInDays { get; set; }
}