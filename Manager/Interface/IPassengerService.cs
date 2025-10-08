using TicketBookingSystem.DTOs.PassengerDto;

namespace TicketBookingSystem.Manager.Interface
{
    public interface IPassengerService
    {
        Task<IEnumerable<GetPassengerDto>> GetAllPassengersDtos();
    }
}
