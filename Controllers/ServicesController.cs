using Microsoft.AspNetCore.Mvc;
using TicketBookingSystem.ApiResponse;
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
        public async Task<ActionResult<ApiResponse<IEnumerable<GetServiceDto>>>> GetAll()
        {
            var services = await _serviceService.GetAllServicesDtos();
            return Ok(ApiResponseHelper.Success(services, "Services retrieved successfully"));
        }

        // GET: api/Services/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<GetServiceDto>>> GetById(int id)
        {
            var service = await _serviceService.GetServiceByIdAsync(id);

            if (service == null)
                return NotFound(ApiResponseHelper.NotFound<GetServiceDto>($"Service with ID {id} not found"));

            return Ok(ApiResponseHelper.Success(service, "Service retrieved successfully"));
        }

        // PUT: api/Services/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<GetServiceDto>>> Update(int id, [FromBody] UpdateServiceDto updateServiceDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponseHelper.Error<GetServiceDto>("Invalid model state", errors));
            }

            var updatedService = await _serviceService.UpdateServiceAsync(id, updateServiceDto);

            if (updatedService == null)
                return NotFound(ApiResponseHelper.NotFound<GetServiceDto>($"Service with ID {id} not found"));

            return Ok(ApiResponseHelper.Success(updatedService, "Service updated successfully"));
        }

        // DELETE: api/Services/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
        {
            var result = await _serviceService.DeleteServiceAsync(id);

            if (!result)
                return NotFound(ApiResponseHelper.NotFound<string>($"Service with ID {id} not found"));

            return Ok(ApiResponseHelper.Success("Service deleted successfully", "Service deleted successfully"));
        }
    }
}