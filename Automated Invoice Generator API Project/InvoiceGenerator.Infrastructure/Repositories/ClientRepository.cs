using InvoiceGenerator.Application.Interfaces;
using InvoiceGenerator.Domain.Entities;
using InvoiceGenerator.Infrastructure.Persistence;
using MongoDB.Driver;

namespace InvoiceGenerator.Infrastructure.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly MongoDbContext _context;

        public ClientRepository(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<Client?> GetByIdAsync(string id)
        {
            return await _context.Clients.Find(c => c.Id == id).FirstOrDefaultAsync();
        }
    }
}
