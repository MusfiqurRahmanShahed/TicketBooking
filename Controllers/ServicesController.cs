using Microsoft.AspNetCore.Mvc;
using TicketBookingSystem.DTOs.ServiceDto;
using TicketBookingSystem.Manager.Interface;

namespace TicketBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesController : ControllerBase
    {
        private readonly IServiceService _serviceService;

        public ServicesController(IServiceService serviceService)
        {
            _serviceService = serviceService;
        }

        // GET: api/Services
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetServiceDto>>> GetAll()
        {
            var services = await _serviceService.GetAllServicesDtos();
            return Ok(services);
        }

        // GET: api/Services/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GetServiceDto>> GetById(int id)
        {
            var service = await _serviceService.GetServiceByIdAsync(id);

            if (service == null)
                return NotFound(new { message = $"Service with ID {id} not found" });

            return Ok(service);
        }


        // PUT: api/Services/5
        [HttpPut("{id}")]
        public async Task<ActionResult<GetServiceDto>> Update(int id, [FromBody] UpdateServiceDto updatetServiceDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedService = await _serviceService.UpdateServiceAsync(id, updatetServiceDto);

            if (updatedService == null)
                return NotFound(new { message = $"Service with ID {id} not found" });

            return Ok(updatedService);
        }

        // DELETE: api/Services/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _serviceService.DeleteServiceAsync(id);

            if (!result)
                return NotFound(new { message = $"Service with ID {id} not found" });

            return NoContent();
        }
    }
}