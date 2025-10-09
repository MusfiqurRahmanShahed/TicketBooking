using Mapster;
using TicketBookingSystem.DataAccess.Interfaces;
using TicketBookingSystem.Domain.DTOs.UserDto;
using TicketBookingSystem.DTOs.UserDto;
using TicketBookingSystem.Manager.Interface;
using TicketBookingSystem.Models;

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

        public async Task<GetDto?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user?.Adapt<GetDto>();
        }

        public async Task<GetDto> CreateUserAsync(CreateUserDto createUserDto)
        {
            var user = createUserDto.Adapt<User>();
            //user.createdAt = DateTime.UtcNow;
            await _userRepository.AddAsync(user);
            return user.Adapt<GetDto>();
        }

        public async Task<GetDto?> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
        {
            var existingUser = await _userRepository.GetByIdAsync(id);
            if (existingUser == null)
                return null;

            //existingUser.UserName = updateUserDto.UserName;
            //existingUser.UserEmail = updateUserDto.UserEmail;

            await _userRepository.UpdateAsync(existingUser);
            return existingUser.Adapt<GetDto>();
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return false;

            await _userRepository.DeleteAsync(id);
            return true;
        }
    }
}