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

        public async Task DeleteAsync(int id)
        {
            var invoice = await _context.invoices.FindAsync(id);
            if (invoice != null)
            {
                _context.invoices.Remove(invoice);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Invoices>> GetAllAsync()
        {
            return await _context.invoices.ToListAsync();
        }

        public async Task<Invoices?> GetByIdAsync(int id)
        {
            return await _context.invoices.FindAsync(id);
        }

        public async Task UpdateAsync(Invoices updateInvoice)
        {
            _context.invoices.Update(updateInvoice);
            await _context.SaveChangesAsync();
        }
    }
}
