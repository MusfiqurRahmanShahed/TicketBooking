using Mapster;
using TicketBookingSystem.DataAccess.Interfaces;
using TicketBookingSystem.DTOs.UserDto;
using TicketBookingSystem.Manager.Interface;

namespace TicketBookingSystem.Domain.Manager.Implementation
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<GetDto>> GetAllUsersAsync()
        {
            var userList = await _userRepository.GetAllAsync();
            return userList.Adapt<IEnumerable<GetDto>>();
        }
    }
}
