using Microsoft.AspNetCore.Mvc;
using TicketBookingSystem.ApiResponse;
using TicketBookingSystem.DTOs.BookingDto;
using TicketBookingSystem.Manager.Interface;

namespace TicketBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        // GET: api/Bookings
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<GetBookingDto>>>> GetAllBooking()
        {
            var bookings = await _bookingService.GetAllBookingDtos();
            return Ok(ApiResponseHelper.Success(bookings, "Bookings retrieved successfully"));
        }

        // GET: api/Bookings/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<GetBookingDto>>> GetBookingById(int id)
        {
            var booking = await _bookingService.GetBookingByIdAsync(id);

            if (booking == null)
                return NotFound(ApiResponseHelper.NotFound<GetBookingDto>($"Booking with ID {id} not found"));

            return Ok(ApiResponseHelper.Success(booking, "Booking retrieved successfully"));
        }

        // POST: api/Bookings
        [HttpPost]
        public async Task<ActionResult<ApiResponse<GetBookingDto>>> CreateBooking([FromBody] CreateBookingDto createBookingDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponseHelper.Error<GetBookingDto>("Invalid model state", errors));
            }

            var response= await _bookingService.CreateBookingAsync(createBookingDto);
            return CreatedAtAction(nameof(GetBookingById), new { id = response.Data.Id },
                ApiResponseHelper.SuccessCreated(response, "Booking created successfully"));
        }

        // PUT: api/Bookings/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<GetBookingDto>>> UpdateBooking(int id, [FromBody] UpdateBookingDto updateBookingDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponseHelper.Error<GetBookingDto>("Invalid model state", errors));
            }

            var updatedBooking = await _bookingService.UpdateBookingAsync(id, updateBookingDto);

            if (updatedBooking == null)
                return NotFound(ApiResponseHelper.NotFound<GetBookingDto>($"Booking with ID {id} not found"));

            return Ok(ApiResponseHelper.Success(updatedBooking, "Booking updated successfully"));
        }

        // DELETE: api/Bookings/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<string>>> DeleteBooking(int id)
        {
            var result = await _bookingService.DeleteBookingAsync(id);

            if (!result)
                return NotFound(ApiResponseHelper.NotFound<string>($"Booking with ID {id} not found"));

            return Ok(ApiResponseHelper.Success("Booking deleted successfully", "Booking deleted successfully"));
        }
    }
}