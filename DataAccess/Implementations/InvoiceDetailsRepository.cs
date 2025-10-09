using Mapster;
using Microsoft.EntityFrameworkCore;
using TicketBookingSystem.DataAccess.Data;
using TicketBookingSystem.Domain.DataAccess.Interfaces;
using TicketBookingSystem.Models;

namespace TicketBookingSystem.DataAccess.Implementations
{
    public class InvoiceDetailsRepository:IInvoiceDetailsRepository
    {
        private readonly AppDbContext _context;
        public InvoiceDetailsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task DeleteAsync(int id)
        {
            var invoiceDetails = await _context.invoicesDetails.FindAsync(id);
            if (invoiceDetails != null)
            {
                _context.invoicesDetails.Remove(invoiceDetails);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<InvoiceDetails>> GetAllAsync()
        {
            return await _context.invoicesDetails.ToListAsync();
        }

        public async Task<InvoiceDetails?> GetByIdAsync(int id)
        {
            return await _context.invoicesDetails.FindAsync(id);
        }

        public async Task UpdateAsync(InvoiceDetails updateInvoiceDetails)
        {
            _context.invoicesDetails.Update(updateInvoiceDetails);
            await _context.SaveChangesAsync();

        }
    }
}
