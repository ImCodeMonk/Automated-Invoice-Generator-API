using System.ComponentModel.DataAnnotations;

namespace InvoiceGenerator.Application.DTOs;

public class CreateClientDto
{
    [Required]
    [MinLength(3)]
    public string Name { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [Phone]
    public string Phone { get; set; } = null!;

    [Required]
    [MinLength(5)]
    public string BillingAddress { get; set; } = null!;
}