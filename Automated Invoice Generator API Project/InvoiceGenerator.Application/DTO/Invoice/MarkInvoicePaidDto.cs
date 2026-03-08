using System.ComponentModel.DataAnnotations;

namespace InvoiceGenerator.Application.DTO.Invoice
{
    public class MarkInvoicePaidDto
    {
        [Required]
        public string InvoiceId { get; set; } = null!;
    }
}
