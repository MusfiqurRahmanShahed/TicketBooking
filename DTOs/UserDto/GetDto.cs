namespace TicketBookingSystem.DTOs.UserDto
{
    public class GetDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public DateTime ? CreatedAt { get; set; }

    }
}
