namespace TicketBookingSystem.DTOs.InvoiceDto
{
    public class GetInvoiceDto
    {
        public int Id { get; set; } // PK
        public decimal TotalAmount { get; set; }
        public int BookingId { get; set; } // FK
    }
}
