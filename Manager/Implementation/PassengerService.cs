using Mapster;
using TicketBookingSystem.Domain.DataAccess.Interfaces;
using TicketBookingSystem.DTOs.PassengerDto;
using TicketBookingSystem.Manager.Interface;

namespace TicketBookingSystem.Manager.Implementation
{
    public class PassengerService:IPassengerService
    {
        private readonly IPassengerRepository _passengerRepository;

        public PassengerService(IPassengerRepository passengerRepository)
        {
            _passengerRepository = passengerRepository;
        }

        public async Task<IEnumerable<GetPassengerDto>> GetAllPassengersDtos()
        {
            var passengerList = await _passengerRepository.GetAllAsync();

            return passengerList.Adapt<IEnumerable<GetPassengerDto>>();
        }
    }
}
