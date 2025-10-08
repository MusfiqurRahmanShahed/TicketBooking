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

        public Task AddAsync(InvoiceDetails newInvoiceDetails)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<InvoiceDetails>> GetAllAsync()
        {
            return await _context.invoicesDetails.ToListAsync();
        }

        public Task<InvoiceDetails?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(InvoiceDetails updateInvoiceDetails)
        {
            throw new NotImplementedException();
        }
    }
}
