namespace TicketBookingSystem.DTOs.BookingDto
{
    public class CreateBookingDto
    {
        public required string Source { get; set; } 
        public required string Destination { get; set; }
        public required string Status { get; set; }
        public decimal TotalFee { get; set; }
        public int UserId { get; set; }
        //public int UpdatedBy { get; set; }
    }
}