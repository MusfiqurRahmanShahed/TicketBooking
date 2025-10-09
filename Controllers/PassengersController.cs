using Microsoft.AspNetCore.Mvc;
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
        public async Task<ActionResult<IEnumerable<GetPassengerDto>>> GetAll()
        {
            var passengers = await _passengerService.GetAllPassengersDtos();
            return Ok(passengers);
        }

        // GET: api/Passengers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GetPassengerDto>> GetById(int id)
        {
            var passenger = await _passengerService.GetPassengerByIdAsync(id);

            if (passenger == null)
                return NotFound(new { message = $"Passenger with ID {id} not found" });

            return Ok(passenger);
        }


        // PUT: api/Passengers/5
        [HttpPut("{id}")]
        public async Task<ActionResult<GetPassengerDto>> Update(int id, [FromBody] UpdatePassengerDto updatePassengerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedPassenger = await _passengerService.UpdatePassengerAsync(id, updatePassengerDto);

            if (updatedPassenger == null)
                return NotFound(new { message = $"Passenger with ID {id} not found" });

            return Ok(updatedPassenger);
        }

        // DELETE: api/Passengers/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _passengerService.DeletePassengerAsync(id);

            if (!result)
                return NotFound(new { message = $"Passenger with ID {id} not found" });

            return NoContent();
        }
    }
}