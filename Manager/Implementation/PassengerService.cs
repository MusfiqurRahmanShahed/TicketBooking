using Mapster;
using TicketBookingSystem.Domain.DataAccess.Interfaces;
using TicketBookingSystem.DTOs.PassengerDto;
using TicketBookingSystem.Manager.Interface;
using TicketBookingSystem.Models;

namespace TicketBookingSystem.Manager.Implementation
{
    public class PassengerService : IPassengerService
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

        public async Task<GetPassengerDto?> GetPassengerByIdAsync(int id)
        {
            var passenger = await _passengerRepository.GetByIdAsync(id);
            return passenger?.Adapt<GetPassengerDto>();
        }

        public async Task<GetPassengerDto?> UpdatePassengerAsync(int id, UpdatePassengerDto updatePassengerDto)
        {
            var existingPassenger = await _passengerRepository.GetByIdAsync(id);
            if (existingPassenger == null)
                return null;

            existingPassenger.PassengerName = updatePassengerDto.PassengerName;
            existingPassenger.PassengerPhone = updatePassengerDto.PassengerPhone;
            existingPassenger.passportNumber = updatePassengerDto.PassportNumber;
            existingPassenger.Gender = updatePassengerDto.Gender;
            existingPassenger.UpdatedOn = DateTime.UtcNow;

            await _passengerRepository.UpdateAsync(existingPassenger);
            return existingPassenger.Adapt<GetPassengerDto>();
        }

        public async Task<bool> DeletePassengerAsync(int id)
        {
            var passenger = await _passengerRepository.GetByIdAsync(id);
            if (passenger == null)
                return false;

            await _passengerRepository.DeleteAsync(id);
            return true;
        }
    }
}