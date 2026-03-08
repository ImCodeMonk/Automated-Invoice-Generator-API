using Ardalis.GuardClauses;
using InvoiceGenerator.Application.DTO;
using InvoiceGenerator.Application.DTO.Dashboard;
using InvoiceGenerator.Application.DTO.Invoice;
using InvoiceGenerator.Application.Interfaces;
using InvoiceGenerator.Domain.Entities;
using InvoiceGenerator.Infrastructure.Persistence;
using MongoDB.Driver;

namespace InvoiceGenerator.Infrastructure.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly MongoDbContext _context;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IPdfService _pdfService;

        public InvoiceService(MongoDbContext context, IInvoiceRepository invoiceRepository, IPdfService pdfService)
        {
            Guard.Against.Null(context, nameof(context));
            Guard.Against.Null(invoiceRepository, nameof(invoiceRepository));
            Guard.Against.Null(pdfService, nameof(pdfService));

            _context = context;
            _invoiceRepository = invoiceRepository;
            _pdfService = pdfService;
        }

        public async Task<InvoiceResponseDto> CreateInvoiceAsync(CreateInvoiceDto dto)
        {
            // 1️⃣ Validate Client Exists
            var client = await _context.Clients
                .Find(c => c.Id == dto.ClientId)
                .FirstOrDefaultAsync();

            if (client == null)
                throw new Exception("Client not found.");

            if (dto.Items == null || !dto.Items.Any())
                throw new Exception("Invoice must contain at least one item.");

            // 2️⃣ Calculate Line Items
            var invoiceItems = new List<InvoiceItem>();

            foreach (var item in dto.Items)
            {
                if (item.Quantity <= 0 || item.UnitPrice <= 0)
                    throw new Exception("Quantity and Unit Price must be greater than zero.");

                var lineTotal = item.Quantity * item.UnitPrice;

                invoiceItems.Add(new InvoiceItem
                {
                    Description = item.Description,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    LineTotal = lineTotal
                });
            }

            // 3️⃣ Calculate Financials
            var subTotal = invoiceItems.Sum(i => i.LineTotal);
            var taxAmount = subTotal * (dto.TaxPercentage / 100);
            var totalAmount = subTotal + taxAmount;

            // 4️⃣ Generate Invoice Number
            var sequence = await GetNextInvoiceSequenceAsync();
            var invoiceNumber = $"INV-{sequence:D4}";

            // 5️⃣ Create Invoice Entity
            var invoice = new Invoice
            {
                InvoiceNumber = invoiceNumber,
                ClientId = client.Id,
                ClientName = client.Name,
                ClientEmail = client.Email,
                Items = invoiceItems,
                SubTotal = subTotal,
                TaxAmount = taxAmount,
                TotalAmount = totalAmount,
                Status = InvoiceStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(dto.DueInDays)
            };

            // 6️⃣ Save to MongoDB
            await _context.Invoices.InsertOneAsync(invoice);

            // 7️⃣ Return Response DTO
            return new InvoiceResponseDto
            {
                Id = invoice.Id,
                InvoiceNumber = invoice.InvoiceNumber,
                ClientName = invoice.ClientName,
                ClientEmail = invoice.ClientEmail,
                SubTotal = invoice.SubTotal,
                TaxAmount = invoice.TaxAmount,
                TotalAmount = invoice.TotalAmount,
                Status = invoice.Status.ToString(),
                DueDate = invoice.DueDate
            };
        }

        private async Task<int> GetNextInvoiceSequenceAsync()
        {
            var filter = Builders<Counter>.Filter.Eq(c => c.Id, "invoice");

            var update = Builders<Counter>.Update.Inc(c => c.SequenceValue, 1);

            var options = new FindOneAndUpdateOptions<Counter>
            {
                IsUpsert = true,
                ReturnDocument = ReturnDocument.After
            };

            var counter = await _context.Counters
                .FindOneAndUpdateAsync(filter, update, options);

            return counter.SequenceValue;
        }

        public async Task<List<InvoiceResponseDto>> GetInvoicesAsync(PaginationParams pagination)
        {
            var query = _context.Invoices.Find(_ => true);

            if (pagination.SortBy?.ToLower() == "createdat")
            {
                query = pagination.SortOrder == "desc"
                    ? query.SortByDescending(i => i.CreatedAt)
                    : query.SortBy(i => i.CreatedAt);
            }

            var invoices = await query
                .Skip((pagination.Page - 1) * pagination.PageSize)
                .Limit(pagination.PageSize)
                .ToListAsync();

            return invoices.Select(i => new InvoiceResponseDto
            {
                Id = i.Id,
                ClientId = i.ClientId,
                TaxAmount = i.TaxAmount,
                Status = i.Status.ToString(),
                CreatedAt = i.CreatedAt
            }).ToList();
        }

        public async Task<PagedResult<InvoiceResponseDto>> GetInvoicesByClientAsync(string clientId, int page, int pageSize)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var skip = (page - 1) * pageSize;

            var filter = Builders<Invoice>.Filter.Eq(i => i.ClientId, clientId);

            var totalCount = await _context.Invoices.CountDocumentsAsync(filter);

            var invoices = await _context.Invoices
                .Find(filter)
                .SortByDescending(i => i.CreatedAt)
                .Skip(skip)
                .Limit(pageSize)
                .ToListAsync();

            var items = invoices.Select(i => new InvoiceResponseDto
            {
                Id = i.Id,
                InvoiceNumber = i.InvoiceNumber,
                ClientId = i.ClientId,
                Status = i.Status.ToString(),
                TotalAmount = i.TotalAmount,
                CreatedAt = i.CreatedAt
            }).ToList();

            return new PagedResult<InvoiceResponseDto>
            {
                Items = items,
                TotalCount = (int)totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }

        public async Task<bool> MarkAsPaidAsync(string invoiceNumber)
        {
            var invoice = await _context.Invoices
                .Find(i => i.InvoiceNumber == invoiceNumber)
                .FirstOrDefaultAsync();

            if (invoice == null)
                throw new Exception("Invoice not found.");

            if (invoice.Status == InvoiceStatus.Paid)
                throw new Exception("Invoice already paid.");

            var update = Builders<Invoice>.Update
                .Set(i => i.Status, InvoiceStatus.Paid)
                .Set(i => i.PaidAt, DateTime.UtcNow);

            var result = await _context.Invoices
                .UpdateOneAsync(i => i.InvoiceNumber == invoiceNumber, update);

            return result.ModifiedCount > 0;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var invoices = await _invoiceRepository.GetAllAsync();

            var stats = new DashboardStatsDto();

            stats.TotalInvoices = invoices.Count;

            stats.PaidInvoices = invoices
                .Count(i => i.Status == InvoiceStatus.Paid);

            stats.PendingInvoices = invoices
                .Count(i => i.Status == InvoiceStatus.Pending);

            stats.OverdueInvoices = invoices
                .Count(i =>
                    i.Status == InvoiceStatus.Pending &&
                    i.DueDate < DateTime.UtcNow
                );

            stats.TotalRevenue = invoices
                .Where(i => i.Status == InvoiceStatus.Paid)
                .Sum(i => i.TotalAmount);

            return stats;
        }

        public async Task<List<InvoiceResponseDto>> GetOverdueInvoicesAsync()
        {
            var invoices = await _invoiceRepository.GetOverdueInvoicesAsync();

            return invoices.Select(i => new InvoiceResponseDto
            {
                Id = i.Id,
                InvoiceNumber = i.InvoiceNumber,
                ClientId = i.ClientId,
                ClientName = i.ClientName,
                CreatedAt = i.CreatedAt,
                ClientEmail = i.ClientEmail,
                DueDate = i.DueDate,
                Status = i.Status.ToString(),
                TotalAmount = i.TotalAmount
            }).ToList();
        }

        public async Task<bool> DeleteInvoiceAsync(string invoiceId)
        {
            return await _invoiceRepository.DeleteAsync(invoiceId);
        }

        public async Task<byte[]> GenerateInvoicePdfAsync(string invoiceId)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(invoiceId);

            if (invoice == null)
                return null;

            return _pdfService.GenerateInvoicePdf(invoice);
        }
    }
}