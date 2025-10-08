using TicketBookingSystem.DTOs.ServiceDto;

namespace TicketBookingSystem.Manager.Interface
{
    public interface IServiceService
    {
        Task<IEnumerable<GetServiceDto>> GetAllServicesDtos();
    }
}
