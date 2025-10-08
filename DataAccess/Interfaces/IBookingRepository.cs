using TicketBookingSystem.Models;

namespace TicketBookingSystem.Domain.DataAccess.Interfaces
{
    public interface IBookingRepository
    {
        Task<IEnumerable<Booking>> GetAllAsync();
        Task<Booking?> GetByIdAsync(int id);
        Task AddAsync(Booking newBooking);
        Task UpdateAsync(Booking updateBooking);
        Task DeleteAsync(int id);
    }
}
