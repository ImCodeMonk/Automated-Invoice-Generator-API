using InvoiceGenerator.Application.DTOs;
using InvoiceGenerator.Application.Interfaces;
using InvoiceGenerator.Domain.Entities;
using InvoiceGenerator.Infrastructure.Persistence;
using MongoDB.Driver;

namespace InvoiceGenerator.Infrastructure.Services;

public class ClientService : IClientService
{
    private readonly MongoDbContext _context;

    public ClientService(MongoDbContext context)
    {
        _context = context;
    }

    //Create Client
    public async Task<ClientResponseDto> CreateClientAsync(CreateClientDto dto)
    {
        var existingClient = await _context.Clients.Find(c => c.Email == dto.Email).FirstOrDefaultAsync();

        if (existingClient != null)
        {
            throw new InvalidOperationException("Client with this email already exists.");
        }

        var client = new Client
        {
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            BillingAddress = dto.BillingAddress,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Clients.InsertOneAsync(client);

        return new ClientResponseDto
        {
            Id = client.Id,
            Name = client.Name,
            Email = client.Email,
            Phone = client.Phone,
            BillingAddress = client.BillingAddress
        };
    }

    //GetAll Clients
    public async Task<List<ClientResponseDto>> GetAllClientsAsync()
    {
        var clients = await _context.Clients.Find(_ => true).ToListAsync();

        return clients.Select(c => new ClientResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            Email = c.Email,
            Phone = c.Phone,
            BillingAddress = c.BillingAddress
        }).ToList();
    }

    public async Task<ClientResponseDto?> GetClientByIdAsync(string id)
    {
        var client = await _context.Clients
            .Find(c => c.Id == id)
            .FirstOrDefaultAsync();

        if (client == null) return null;

        return new ClientResponseDto
        {
            Id = client.Id,
            Name = client.Name,
            Email = client.Email,
            Phone = client.Phone,
            BillingAddress = client.BillingAddress
        };
    }

    public async Task<bool> UpdateClientAsync(string id, CreateClientDto dto)
    {
        var update = Builders<Client>.Update
            .Set(c => c.Name, dto.Name)
            .Set(c => c.Email, dto.Email)
            .Set(c => c.Phone, dto.Phone)
            .Set(c => c.BillingAddress, dto.BillingAddress);

        var result = await _context.Clients
            .UpdateOneAsync(c => c.Id == id, update);

        return result.ModifiedCount > 0;
    }

    public async Task<bool> DeleteClientAsync(string id)
    {
        var result = await _context.Clients
            .DeleteOneAsync(c => c.Id == id);

        return result.DeletedCount > 0;
    }

}