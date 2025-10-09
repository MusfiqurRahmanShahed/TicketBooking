using Mapster;
using TicketBookingSystem.Domain.DataAccess.Interfaces;
using TicketBookingSystem.DTOs.ServiceDto;
using TicketBookingSystem.Manager.Interface;
using TicketBookingSystem.Models;

namespace TicketBookingSystem.Manager.Implementation
{
    public class ServiceService : IServiceService
    {
        private readonly IServiceRepository _serviceRepository;

        public ServiceService(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }

        public async Task<IEnumerable<GetServiceDto>> GetAllServicesDtos()
        {
            var serviceList = await _serviceRepository.GetAllAsync();
            return serviceList.Adapt<IEnumerable<GetServiceDto>>();
        }

        public async Task<GetServiceDto?> GetServiceByIdAsync(int id)
        {
            var service = await _serviceRepository.GetByIdAsync(id);
            return service?.Adapt<GetServiceDto>();
        }


        public async Task<GetServiceDto?> UpdateServiceAsync(int id, UpdateServiceDto updateServiceDto)
        {
            var existingService = await _serviceRepository.GetByIdAsync(id);
            if (existingService == null)
                return null;

            existingService.ServiceName = updateServiceDto.ServiceName;
            existingService.Price = updateServiceDto.Price;
            existingService.ServiceDescription = updateServiceDto.ServiceDescription;
            existingService.UpdatedOn = DateTime.UtcNow;

            await _serviceRepository.UpdateAsync(existingService);
            return existingService.Adapt<GetServiceDto>();
        }

        public async Task<bool> DeleteServiceAsync(int id)
        {
            var service = await _serviceRepository.GetByIdAsync(id);
            if (service == null)
                return false;

            await _serviceRepository.DeleteAsync(id);
            return true;
        }
    }
}