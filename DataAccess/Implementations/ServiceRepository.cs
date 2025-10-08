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

        public Task AddAsync(Services newServices)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Services>> GetAllAsync()
        {
            return await _context.Services.ToListAsync();
        }

        public Task<Services?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(Services updateServices)
        {
            throw new NotImplementedException();
        }
    }
}
