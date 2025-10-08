using Microsoft.EntityFrameworkCore;
using TicketBookingSystem.DataAccess.Data;
using TicketBookingSystem.Domain.DataAccess.Interfaces;
using TicketBookingSystem.Models;

namespace TicketBookingSystem.DataAccess.Implementations
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly AppDbContext _context;
        public InvoiceRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(Invoices newInvoice)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Invoices>> GetAllAsync()
        {
            return await _context.invoices.ToListAsync();
        }

        public Task GetAllInvoiceDtos()
        {
            throw new NotImplementedException();
        }

        public Task<Invoices?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(Invoices updateInvoice)
        {
            throw new NotImplementedException();
        }
    }
}
