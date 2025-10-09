namespace TicketBookingSystem.DTOs.ServiceDto
{
    public class UpdateServiceDto
    {
        public required string ServiceName { get; set; }
        public decimal Price { get; set; }
        public required string ServiceDescription { get; set; }
        public int PassengerId { get; set; }
        public int UserId { get; set; }
        public int UpdatedBy { get; set; }
    }
}