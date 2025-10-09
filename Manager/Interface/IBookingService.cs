using TicketBookingSystem.DTOs.BookingDto;

namespace TicketBookingSystem.Manager.Interface
{
    public interface IBookingService
    {
        Task<IEnumerable<GetBookingDto>> GetAllBookingDtos();
        Task<GetBookingDto?> GetBookingByIdAsync(int id);
        Task<GetBookingDto> CreateBookingAsync(CreateBookingDto createBookingDto);
        Task<GetBookingDto?> UpdateBookingAsync(int id, UpdateBookingDto updateBookingDto);
        Task<bool> DeleteBookingAsync(int id);
    }
}