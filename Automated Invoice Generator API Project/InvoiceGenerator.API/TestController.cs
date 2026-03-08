using Microsoft.AspNetCore.Mvc;
using InvoiceGenerator.Infrastructure.Persistence;

namespace InvoiceGenerator.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly MongoDbContext _context;

    public TestController(MongoDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult TestConnection()
    {
        return Ok("MongoDB Connected Successfully!");
    }
}