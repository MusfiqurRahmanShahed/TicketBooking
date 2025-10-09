using TicketBookingSystem.DTOs.PassengerDto;

namespace TicketBookingSystem.Manager.Interface
{
    public interface IPassengerService
    {
        Task<IEnumerable<GetPassengerDto>> GetAllPassengersDtos();
        Task<GetPassengerDto?> GetPassengerByIdAsync(int id);
        Task<GetPassengerDto?> UpdatePassengerAsync(int id, UpdatePassengerDto updatePassengerDto);
        Task<bool> DeletePassengerAsync(int id);
    }
}