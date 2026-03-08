using InvoiceGenerator.Application.DTO;
using InvoiceGenerator.Application.DTO.Dashboard;
using InvoiceGenerator.Application.DTO.Invoice;

public interface IInvoiceService
{
    Task<InvoiceResponseDto> CreateInvoiceAsync(CreateInvoiceDto dto);
    Task<List<InvoiceResponseDto>> GetInvoicesAsync(PaginationParams pagination);
    Task<PagedResult<InvoiceResponseDto>> GetInvoicesByClientAsync(string clientId, int page, int pageSize);
    Task<bool> MarkAsPaidAsync(string invoiceId);
    Task<DashboardStatsDto> GetDashboardStatsAsync();

    Task<List<InvoiceResponseDto>> GetOverdueInvoicesAsync();
    Task<bool> DeleteInvoiceAsync(string invoiceId);
    Task<byte[]> GenerateInvoicePdfAsync(string invoiceId);
}