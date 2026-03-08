using InvoiceGenerator.Application.DTO;
using InvoiceGenerator.Application.DTO.Dashboard;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceGenerator.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;

        public InvoicesController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateInvoice([FromBody] CreateInvoiceDto dto)
        {
            var result = await _invoiceService.CreateInvoiceAsync(dto);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetInvoices([FromQuery] PaginationParams pagination)
        {
            var invoices = await _invoiceService.GetInvoicesAsync(pagination);

            return Ok(invoices);
        }

        [HttpGet("client/{clientId}")]
        public async Task<IActionResult> GetByClient(string clientId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _invoiceService
                .GetInvoicesByClientAsync(clientId, page, pageSize);

            return Ok(result);
        }

        [HttpPost("{id}/pay")]
        public async Task<IActionResult> MarkAsPaid(string id)
        {
            var result = await _invoiceService.MarkAsPaidAsync(id);

            if (!result)
                return NotFound("Invoice not found");

            return Ok("Invoice marked as paid");
        }

        [HttpGet("dashboard")]
        public async Task<ActionResult<DashboardStatsDto>> GetDashboardStats()
        {
            var stats = await _invoiceService.GetDashboardStatsAsync();

            return Ok(stats);
        }

        [HttpGet("overdue")]
        public async Task<ActionResult<List<InvoiceResponseDto>>> GetOverdueInvoices()
        {
            var invoices = await _invoiceService.GetOverdueInvoicesAsync();
            return Ok(invoices);
        }

        [HttpDelete("{invoiceId}")]
        public async Task<IActionResult> DeleteInvoice(string invoiceId)
        {
            var result = await _invoiceService.DeleteInvoiceAsync(invoiceId);

            if (!result)
                return NotFound("Invoice not found");

            return Ok("Invoice deleted successfully");
        }

        [HttpGet("{invoiceId}/pdf")]
        public async Task<IActionResult> DownloadInvoicePdf(string invoiceId)
        {
            var pdf = await _invoiceService.GenerateInvoicePdfAsync(invoiceId);

            if (pdf == null)
                return NotFound("Invoice not found");

            return File(pdf, "application/pdf", $"Invoice_{invoiceId}.pdf");
        }
    }
}