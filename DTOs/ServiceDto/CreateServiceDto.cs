namespace TicketBookingSystem.DTOs.ServiceDto
{
    public class CreateServiceDto
    {
        public  string ServiceName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ServiceDescription { get; set; } = string.Empty;
    }
}
