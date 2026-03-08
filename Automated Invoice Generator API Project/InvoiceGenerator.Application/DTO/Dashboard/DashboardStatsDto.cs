namespace InvoiceGenerator.Application.DTO.Dashboard
{
    public class DashboardStatsDto
    {
        public int TotalInvoices { get; set; }

        public int PaidInvoices { get; set; }

        public int PendingInvoices { get; set; }

        public int OverdueInvoices { get; set; }

        public decimal TotalRevenue { get; set; }
    }
}
