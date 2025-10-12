using Microsoft.AspNetCore.Mvc;
using TicketBookingSystem.ApiResponse;
using TicketBookingSystem.DTOs.PassengerDto;
using TicketBookingSystem.Manager.Interface;

namespace TicketBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PassengersController : ControllerBase
    {
        private readonly IPassengerService _passengerService;

        public PassengersController(IPassengerService passengerService)
        {
            _passengerService = passengerService;
        }

        // GET: api/Passengers
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<GetPassengerDto>>>> GetAll()
        {
            var passengers = await _passengerService.GetAllPassengersDtos();
            return Ok(ApiResponseHelper.Success(passengers, "Passengers retrieved successfully"));
        }

        // GET: api/Passengers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<GetPassengerDto>>> GetById(int id)
        {
            var passenger = await _passengerService.GetPassengerByIdAsync(id);

            if (passenger == null)
                return NotFound(ApiResponseHelper.NotFound<GetPassengerDto>($"Passenger with ID {id} not found"));

            return Ok(ApiResponseHelper.Success(passenger, "Passenger retrieved successfully"));
        }

        // PUT: api/Passengers/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<GetPassengerDto>>> Update(int id, [FromBody] UpdatePassengerDto updatePassengerDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponseHelper.Error<GetPassengerDto>("Invalid model state", errors));
            }

            var updatedPassenger = await _passengerService.UpdatePassengerAsync(id, updatePassengerDto);

            if (updatedPassenger == null)
                return NotFound(ApiResponseHelper.NotFound<GetPassengerDto>($"Passenger with ID {id} not found"));

            return Ok(ApiResponseHelper.Success(updatedPassenger, "Passenger updated successfully"));
        }

        // DELETE: api/Passengers/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
        {
            var result = await _passengerService.DeletePassengerAsync(id);

            if (!result)
                return NotFound(ApiResponseHelper.NotFound<string>($"Passenger with ID {id} not found"));

            return Ok(ApiResponseHelper.Success("Passenger deleted successfully", "Passenger deleted successfully"));
        }
    }
}