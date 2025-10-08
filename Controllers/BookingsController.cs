using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TicketBookingSystem.DTOs.BookingDto;
using TicketBookingSystem.DTOs.UserDto;
using TicketBookingSystem.Manager.Interface;
using TicketBookingSystem.Models;


namespace TicketBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        //private readonly AppDbContext _context;
        private readonly IBookingService _bookingService;
        private readonly IMapper _mapper;

        public BookingsController(IBookingService bookingService, IMapper mapper)
        {
            _mapper = mapper;
            _bookingService = bookingService; 
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetBookingDto>>> GetAllBooking()
        {
            var bookings = await _bookingService.GetAllBookingDtos();
            var bookingDtos = _mapper.Map<List<GetBookingDto>>(bookings);

            return Ok(bookingDtos);
        }
    }
}
