using InvoiceGenerator.Application.DTOs;
using InvoiceGenerator.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceGenerator.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;

    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateClient(CreateClientDto dto)
    {
        var result = await _clientService.CreateClientAsync(dto);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetClients()
    {
        var result = await _clientService.GetAllClientsAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetClient(string id)
    {
        var client = await _clientService.GetClientByIdAsync(id);

        if (client == null)
            return NotFound();

        return Ok(client);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateClient(string id, CreateClientDto dto)
    {
        var updated = await _clientService.UpdateClientAsync(id, dto);

        if (!updated)
            return NotFound();

        return Ok("Client updated successfully");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClient(string id)
    {
        var deleted = await _clientService.DeleteClientAsync(id);

        if (!deleted)
            return NotFound();

        return Ok("Client deleted successfully");
    }
}