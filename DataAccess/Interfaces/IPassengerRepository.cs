using TicketBookingSystem.Models;

namespace TicketBookingSystem.Domain.DataAccess.Interfaces
{
    public interface IPassengerRepository
    {
        Task<IEnumerable<Passengers>> GetAllAsync();
        Task<Passengers?> GetByIdAsync(int id);
        Task UpdateAsync(Passengers updatePassenger);
        Task DeleteAsync(int id);
    }
}
