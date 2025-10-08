using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TicketBookingSystem.DTOs.UserDto;
using TicketBookingSystem.Manager.Interface;


namespace TicketBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        //private readonly AppDbContext _context;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
 
        public UserController(IUserService userService, IMapper mapper)
        {
            _mapper = mapper;
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetDto>>> GetAll()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(_mapper.Map<List<GetDto>>(users));
        }

    }
}
