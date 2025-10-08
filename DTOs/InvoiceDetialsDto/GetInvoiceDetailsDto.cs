namespace TicketBookingSystem.DTOs.InvoiceDetialsDto
{
    public class GetInvoiceDetailsDto
    {
        public int Id { get; set; }
        public required string ItemDescription { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public int InvoiceId { get; set; }
    }
}
