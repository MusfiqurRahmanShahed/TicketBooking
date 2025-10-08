namespace TicketBookingSystem.DTOs.BookingDto
{
    public class GetBookingDto
    {
        public int Id { get; set; }
        public string? Source { get; set; }
        public string? Destination { get; set; }
        public string? status { get; set; }
        public decimal TotalFee { get; set; }
    }
}
