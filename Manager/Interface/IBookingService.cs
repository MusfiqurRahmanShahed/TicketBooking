using TicketBookingSystem.ApiResponse;
using TicketBookingSystem.DTOs.BookingDto;

namespace TicketBookingSystem.Manager.Interface
{
    public interface IBookingService
    {
        Task<IEnumerable<GetBookingDto>> GetAllBookingDtos();
        Task<ApiResponse<GetBookingDto?>> GetBookingByIdAsync(int id);
        Task<ApiResponse<GetBookingDto>> CreateBookingAsync(CreateBookingDto createBookingDto);
        Task<ApiResponse<GetBookingDto?>> UpdateBookingAsync(int id, UpdateBookingDto updateBookingDto);
        Task<bool> DeleteBookingAsync(int id);
    }
}