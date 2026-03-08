namespace InvoiceGenerator.Application.Interfaces
{
    public interface IInvoiceRepository
    {
        Task InsertAsync(Invoice invoice);
        Task<Invoice?> GetByIdAsync(string id);
        Task<bool> MarkInvoiceAsPaidAsync(string invoiceId);
        Task<List<Invoice>> GetAllAsync();
        Task<List<Invoice>> GetOverdueInvoicesAsync();
        Task<bool> DeleteAsync(string invoiceId);
    }
}
