namespace InvoiceGenerator.Application.DTOs;

public class ClientResponseDto
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string BillingAddress { get; set; } = null!;
}