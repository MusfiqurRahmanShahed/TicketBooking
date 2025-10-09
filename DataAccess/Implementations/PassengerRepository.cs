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

        public async Task DeleteAsync(int id)
        {
            var passenger = await _context.Passengers.FindAsync(id);
            if (passenger != null)
            {
                _context.Passengers.Remove(passenger);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Passengers>> GetAllAsync()
        {
            return await _context.Passengers.ToListAsync();
        }

        public async Task<Passengers?> GetByIdAsync(int id)
        {
            return await _context.Passengers.FindAsync(id);
        }

        public async Task UpdateAsync(Passengers updatePassenger)
        {
            _context.Passengers.Update(updatePassenger);
            await _context.SaveChangesAsync();
        }
    }
}
