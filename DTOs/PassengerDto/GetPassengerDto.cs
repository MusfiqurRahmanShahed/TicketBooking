namespace TicketBookingSystem.DTOs.PassengerDto
{
    public class GetPassengerDto
    {
        public int Id { get; set; }
        public required string PassengerName { get; set; }
        public required string PassengerPhone { get; set; }
        public required string passportNumber { get; set; }
        public required string Gender { get; set; }

        public int BookingId { get; set; }
    }
}
