using InvoiceGenerator.Infrastructure.Settings;
using InvoiceGenerator.Domain.Entities;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace InvoiceGenerator.Infrastructure.Persistence
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IOptions<MongoSettings> settings)
        {
            var mongoClient = new MongoClient(settings.Value.ConnectionString);
            _database = mongoClient.GetDatabase(settings.Value.DatabaseName);

            CreateIndexes();
        }

        private void CreateIndexes()
        {
            var indexKeys = Builders<Client>.IndexKeys.Ascending(c => c.Email);
            var indexOptions = new CreateIndexOptions { Unique = true };

            var indexModel = new CreateIndexModel<Client>(indexKeys, indexOptions);

            Clients.Indexes.CreateOne(indexModel);
        }

        public IMongoCollection<T> GetCollection<T>(string name)
        {
            return _database.GetCollection<T>(name);
        }

        public IMongoCollection<Client> Clients => _database.GetCollection<Client>("Clients");

        public IMongoCollection<Invoice> Invoices => _database.GetCollection<Invoice>("Invoices");

        public IMongoCollection<Counter> Counters => _database.GetCollection<Counter>("Counters");
    }
}
