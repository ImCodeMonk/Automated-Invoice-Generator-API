using InvoiceGenerator.Application.DTOs;

namespace InvoiceGenerator.Application.Interfaces;

public interface IClientService
{
    Task<ClientResponseDto> CreateClientAsync(CreateClientDto dto);
    Task<List<ClientResponseDto>> GetAllClientsAsync();
    Task<ClientResponseDto?> GetClientByIdAsync(string id);
    Task<bool> UpdateClientAsync(string id, CreateClientDto dto);
    Task<bool> DeleteClientAsync(string id);
}