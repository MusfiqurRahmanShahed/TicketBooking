using Mapster;
using TicketBookingSystem.Domain.DataAccess.Interfaces;
using TicketBookingSystem.DTOs.BookingDto;
using TicketBookingSystem.Manager.Interface;
using TicketBookingSystem.Models;

namespace TicketBookingSystem.Domain.Manager.Implementation
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;

        public BookingService(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<IEnumerable<GetBookingDto>> GetAllBookingDtos()
        {
            var bookingList = await _bookingRepository.GetAllAsync();
            return bookingList.Adapt<IEnumerable<GetBookingDto>>();
        }

        public async Task<GetBookingDto?> GetBookingByIdAsync(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            return booking?.Adapt<GetBookingDto>();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="createBookingDto"></param>
        /// <returns></returns>
        public async Task<GetBookingDto> CreateBookingAsync(CreateBookingDto createBookingDto)
        {
            var booking = createBookingDto.Adapt<Booking>();
            booking.status = createBookingDto.Status;
            booking.CreatedAt = DateTime.UtcNow;
            booking.UpdatedDate = DateTime.UtcNow;

            await _bookingRepository.AddAsync(booking);
            return booking.Adapt<GetBookingDto>();
        }

        public async Task<GetBookingDto?> UpdateBookingAsync(int id, UpdateBookingDto updateBookingDto)
        {
            var existingBooking = await _bookingRepository.GetByIdAsync(id);
            if (existingBooking == null)
                return null;

            existingBooking.Source = updateBookingDto.Source;
            existingBooking.Destination = updateBookingDto.Destination;
            existingBooking.status = updateBookingDto.Status;
            existingBooking.TotalFee = updateBookingDto.TotalFee;
            existingBooking.UpdatedDate = DateTime.UtcNow;

            await _bookingRepository.UpdateAsync(existingBooking);
            return existingBooking.Adapt<GetBookingDto>();
        }

        public async Task<bool> DeleteBookingAsync(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
                return false;

            await _bookingRepository.DeleteAsync(id);
            return true;
        }
    }
}