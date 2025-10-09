using TicketBookingSystem.DTOs.ServiceDto;

namespace TicketBookingSystem.Manager.Interface
{
    public interface IServiceService
    {
        Task<IEnumerable<GetServiceDto>> GetAllServicesDtos();
        Task<GetServiceDto?> GetServiceByIdAsync(int id);
        Task<GetServiceDto?> UpdateServiceAsync(int id, UpdateServiceDto updateServiceDto);
        Task<bool> DeleteServiceAsync(int id);
    }
}