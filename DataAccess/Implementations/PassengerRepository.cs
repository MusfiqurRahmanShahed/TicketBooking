using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;
using TicketBookingSystem.DataAccess.Data;
using TicketBookingSystem.Domain.DataAccess.Interfaces;
using TicketBookingSystem.Models;

namespace TicketBookingSystem.DataAccess.Implementations
{
    public class PassengerRepository:IPassengerRepository
    {
        private readonly AppDbContext _context;
        public PassengerRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(Passengers newPassenger)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Passengers>> GetAllAsync()
        {
            return await _context.Passengers.ToListAsync();
        }

        public Task<Passengers?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(Passengers updatePassenger)
        {
            throw new NotImplementedException();
        }
    }
}
