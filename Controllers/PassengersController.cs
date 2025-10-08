using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketBookingSystem.DataAccess.Data;
using TicketBookingSystem.Domain.DataAccess.Interfaces;
using TicketBookingSystem.DTOs.PassengerDto;
using TicketBookingSystem.Manager.Interface;
using TicketBookingSystem.Models;

namespace TicketBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PassengersController : ControllerBase
    {
        private readonly IPassengerService _passengerService;
        private readonly IMapper _mapper;

        public PassengersController(IPassengerService passengerService, IMapper mapper)
        {
            _passengerService = passengerService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetPassengerDto>>> GetAll()
        {
            var passengerList = await _passengerService.GetAllPassengersDtos();

            return Ok(_mapper.Map<List<GetPassengerDto>>(passengerList));
        }
    }
}
