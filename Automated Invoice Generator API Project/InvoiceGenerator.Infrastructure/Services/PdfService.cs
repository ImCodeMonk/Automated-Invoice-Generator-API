using InvoiceGenerator.Application.Interfaces;
using QuestPDF.Fluent;

namespace InvoiceGenerator.Infrastructure.Services
{
    public class PdfService : IPdfService
    {
        public byte[] GenerateInvoicePdf(Invoice invoice)
        {
            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);
                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("Invoice Generator").FontSize(20).Bold();
                            col.Item().Text("contact@invoicegenerator.com");
                        });

                        row.ConstantItem(200).Column(col =>
                        {
                            col.Item().Text($"Invoice #: {invoice.Id}");
                            col.Item().Text($"Date: {invoice.CreatedAt:dd MMM yyyy}");
                        });
                    });

                    page.Content().Column(col =>
                    {
                        col.Spacing(20);
                        col.Item().Text("Bill To").Bold();
                        col.Item().Text(invoice.ClientName);
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.ConstantColumn(120);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("Description").Bold();
                                header.Cell().AlignRight().Text("Amount").Bold();
                            });

                            foreach (var item in invoice.Items)
                            {
                                table.Cell().Text(item.Description);
                                table.Cell().AlignRight().Text($"₹ {item.UnitPrice}");
                            }
                        });

                        col.Item().AlignRight().Text($"Tax Amount: ₹ {invoice.TaxAmount}").Bold().FontSize(14);
                        col.Item().AlignRight().Text($"Total: ₹ {invoice.TotalAmount}").Bold().FontSize(14);
                    });

                    page.Footer().AlignCenter().Text("Thank you for your business!");
                });
            });

            return pdf.GeneratePdf();
        }
    }
}
