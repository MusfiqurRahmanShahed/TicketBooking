namespace TicketBookingSystem.DTOs.PassengerDto
{
    public class UpdatePassengerDto
    {
        public required string PassengerName { get; set; }
        public required string PassengerPhone { get; set; }
        public required string PassportNumber { get; set; }
        public required string Gender { get; set; }
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public int UpdatedBy { get; set; }
    }
}