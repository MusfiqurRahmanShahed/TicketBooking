using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;
using TicketBookingSystem.DataAccess.Data;
using TicketBookingSystem.Domain.DataAccess.Interfaces;
using TicketBookingSystem.Models;

namespace TicketBookingSystem.DataAccess.Implementations
{
    public class ServiceRepository:IServiceRepository
    {
        private readonly AppDbContext _context;
        public ServiceRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task DeleteAsync(int id)
        {
            var service = await _context.Services.FindAsync(id); ;
            if (service != null) { 
                _context.Services.Remove(service);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Services>> GetAllAsync()
        {
            return await _context.Services.ToListAsync();
        }

        public async Task<Services?> GetByIdAsync(int id)
        {
            return await _context.Services.FindAsync(id);
        }

        public async Task UpdateAsync(Services updateServices)
        {
            _context.Services.Update(updateServices);
            await _context.SaveChangesAsync();
        }
    }
}
