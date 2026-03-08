using InvoiceGenerator.Domain.Entities;

namespace InvoiceGenerator.Application.Interfaces
{
    public interface IClientRepository
    {
        Task<Client?> GetByIdAsync(string id);
    }
}
