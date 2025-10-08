using TicketBookingSystem.Models;

namespace TicketBookingSystem.Domain.DataAccess.Interfaces
{
    public interface IServiceRepository
    {
        Task<IEnumerable<Services>> GetAllAsync();
        Task<Services?> GetByIdAsync(int id);
        Task AddAsync(Services newServices);
        Task UpdateAsync(Services updateServices);
        Task DeleteAsync(int id);
    }
}
