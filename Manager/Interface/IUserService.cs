using TicketBookingSystem.Domain.DTOs.UserDto;
using TicketBookingSystem.DTOs.UserDto;

namespace TicketBookingSystem.Manager.Interface
{
    public interface IUserService
    {
        Task<IEnumerable<GetDto>> GetAllUsersAsync();
        Task<GetDto?> GetUserByIdAsync(int id);
        Task<GetDto> CreateUserAsync(CreateUserDto createUserDto);
        Task<GetDto?> UpdateUserAsync(int id, UpdateUserDto updateUserDto);
        Task<bool> DeleteUserAsync(int id);
    }
}