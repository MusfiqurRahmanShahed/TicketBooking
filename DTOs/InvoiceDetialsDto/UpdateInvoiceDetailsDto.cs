namespace TicketBookingSystem.DTOs.InvoiceDetialsDto
{
    public class UpdateInvoiceDetailsDto
    {
        public required string ItemDescription { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public int InvoiceId { get; set; }
        public int UserId { get; set; }
        public int UpdatedBy { get; set; }
    }
}