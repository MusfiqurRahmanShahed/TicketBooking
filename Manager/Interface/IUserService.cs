using TicketBookingSystem.DTOs.UserDto;

namespace TicketBookingSystem.Manager.Interface
{
    public interface IUserService
    {
        Task<IEnumerable<GetDto>> GetAllUsersAsync();
    }
}
