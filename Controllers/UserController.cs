using Microsoft.AspNetCore.Mvc;
using TicketBookingSystem.ApiResponse;
using TicketBookingSystem.Domain.DTOs.UserDto;
using TicketBookingSystem.DTOs.UserDto;
using TicketBookingSystem.Manager.Interface;

namespace TicketBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: api/User
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<GetDto>>>> GetAll()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(ApiResponseHelper.Success(users, "Users retrieved successfully"));
        }

        // GET: api/User/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<GetDto>>> GetById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);

            if (user == null)
                return NotFound(ApiResponseHelper.NotFound<GetDto>($"User with ID {id} not found"));

            return Ok(ApiResponseHelper.Success(user, "User retrieved successfully"));
        }

        // POST: api/User
        [HttpPost]
        public async Task<ActionResult<ApiResponse<GetDto>>> Create([FromBody] CreateUserDto createUserDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponseHelper.Error<GetDto>("Invalid model state", errors));
            }

            var user = await _userService.CreateUserAsync(createUserDto);
            return CreatedAtAction(nameof(GetById), new { id = user.Id },
                ApiResponseHelper.SuccessCreated(user, "User created successfully"));
        }

        // PUT: api/User/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<GetDto>>> Update(int id, [FromBody] UpdateUserDto updateUserDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponseHelper.Error<GetDto>("Invalid model state", errors));
            }

            var updatedUser = await _userService.UpdateUserAsync(id, updateUserDto);

            if (updatedUser == null)
                return NotFound(ApiResponseHelper.NotFound<GetDto>($"User with ID {id} not found"));

            return Ok(ApiResponseHelper.Success(updatedUser, "User updated successfully"));
        }

        // DELETE: api/User/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
        {
            var result = await _userService.DeleteUserAsync(id);

            if (!result)
                return NotFound(ApiResponseHelper.NotFound<string>($"User with ID {id} not found"));

            return Ok(ApiResponseHelper.Success("User deleted successfully", "User deleted successfully"));
        }
    }
}