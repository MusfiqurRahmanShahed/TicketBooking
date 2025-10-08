using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketBookingSystem.DataAccess.Data;
using TicketBookingSystem.DTOs.ServiceDto;
using TicketBookingSystem.Manager.Interface;
using TicketBookingSystem.Models;

namespace TicketBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesController : ControllerBase
    {
        private readonly IServiceService _serviceService;
        private readonly IMapper _mapper;

        public ServicesController(IServiceService serviceService, IMapper mapper)
        {
            _serviceService = serviceService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetServiceDto>>> GetAll()
        {
            var serviceList = await _serviceService.GetAllServicesDtos();
            return Ok(_mapper.Map<List<GetServiceDto>>(serviceList));
        }
    }
}
