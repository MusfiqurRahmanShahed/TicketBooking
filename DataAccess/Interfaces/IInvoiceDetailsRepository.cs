using TicketBookingSystem.Models;

namespace TicketBookingSystem.Domain.DataAccess.Interfaces
{
    public interface IInvoiceDetailsRepository
    {
        Task<IEnumerable<InvoiceDetails>> GetAllAsync();
        Task<InvoiceDetails?> GetByIdAsync(int id);
        Task AddAsync(InvoiceDetails newInvoiceDetails);
        Task UpdateAsync(InvoiceDetails updateInvoiceDetails);
        Task DeleteAsync(int id);
    }
}
