using TicketBookingSystem.DTOs.ServiceDto;

namespace TicketBookingSystem.DTOs.PassengerDto
{
    public class CreatePassengerDto
    {
        public string passengerName { get; set; } = string.Empty;
        public string PassengerPhone { get; set; } = string.Empty;
        public string passportNumber {  get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public List<CreateServiceDto>? createServices { get; set; }
    }
}
