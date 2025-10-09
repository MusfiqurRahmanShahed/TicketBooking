namespace TicketBookingSystem.DTOs.BookingDto
{
    public class UpdateBookingDto
    {
        public required string Source { get; set; }
        public required string Destination { get; set; }
        public required string Status { get; set; }
        public decimal TotalFee { get; set; }
    }
}
