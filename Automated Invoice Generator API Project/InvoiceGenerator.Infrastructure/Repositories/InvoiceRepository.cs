using InvoiceGenerator.Application.Interfaces;
using InvoiceGenerator.Infrastructure.Persistence;
using MongoDB.Driver;

namespace InvoiceGenerator.Infrastructure.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly IMongoCollection<Invoice> _invoices;

        public InvoiceRepository(MongoDbContext context)
        {
            _invoices = context.Invoices;
        }

        public async Task InsertAsync(Invoice invoice)
        {
            await _invoices.InsertOneAsync(invoice);
        }

        public async Task<Invoice?> GetByIdAsync(string invoiceId)
        {
            return await _invoices.Find(i => i.Id == invoiceId).FirstOrDefaultAsync();
        }

        public async Task<bool> MarkInvoiceAsPaidAsync(string invoiceId)
        {
            var update = Builders<Invoice>.Update.Set(i => i.Status, InvoiceStatus.Paid).Set(i => i.PaidAt, DateTime.UtcNow);

            var result = await _invoices.UpdateOneAsync(
                i => i.Id == invoiceId,
                update
            );

            return result.ModifiedCount > 0;
        }

        public async Task<List<Invoice>> GetAllAsync()
        {
            return await _invoices.Find(_ => true).ToListAsync();
        }

        public async Task<List<Invoice>> GetOverdueInvoicesAsync()
        {
            var filter = Builders<Invoice>.Filter.And(Builders<Invoice>.Filter.Eq(i => i.Status, InvoiceStatus.Pending),
                         Builders<Invoice>.Filter.Lt(i => i.DueDate, DateTime.UtcNow)
            );

            return await _invoices.Find(filter).ToListAsync();
        }

        public async Task<bool> DeleteAsync(string invoiceId)
        {
            var result = await _invoices.DeleteOneAsync(i => i.Id == invoiceId);
            return result.DeletedCount > 0;
        }
    }
}
