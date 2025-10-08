using Mapster;
using TicketBookingSystem.Domain.DataAccess.Interfaces;
using TicketBookingSystem.DTOs.ServiceDto;
using TicketBookingSystem.Manager.Interface;

namespace TicketBookingSystem.Manager.Implementation
{
    public class ServiceService:IServiceService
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
    }
}
