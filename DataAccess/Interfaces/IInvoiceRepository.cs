using TicketBookingSystem.Models;

namespace TicketBookingSystem.Domain.DataAccess.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<IEnumerable<Invoices>> GetAllAsync();
        Task<Invoices?> GetByIdAsync(int id);
        Task AddAsync(Invoices newInvoice);
        Task UpdateAsync(Invoices updateInvoice);
        Task DeleteAsync(int id);
        Task GetAllInvoiceDtos();
    }
}
