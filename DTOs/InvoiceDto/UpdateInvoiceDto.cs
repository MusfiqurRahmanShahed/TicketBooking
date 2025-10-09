namespace TicketBookingSystem.DTOs.InvoiceDto
{
    public class UpdateInvoiceDto
    {
        public decimal TotalAmount { get; set; }
        public int BookingId { get; set; }
        public int UserId { get; set; }
    }
}
