using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using TicketBookingSystem.Domain.DataAccess.Interfaces;
using TicketBookingSystem.DTOs.InvoiceDetialsDto;
using TicketBookingSystem.Manager.Interface;

namespace TicketBookingSystem.Manager.Implementation
{
    public class InvoiceDetailsService:IInvoiceDetailsService
    {
        private readonly IInvoiceDetailsRepository _invoiceDetailsRepository;

        public InvoiceDetailsService(IInvoiceDetailsRepository invoiceDetailsRepository)
        {
            _invoiceDetailsRepository = invoiceDetailsRepository;
        }

        public async Task<IEnumerable<GetInvoiceDetailsDto>> GetInvoiceDetailsDtosAsync()
        {
            var invoiceDetailList = await _invoiceDetailsRepository.GetAllAsync();
            return invoiceDetailList.Adapt<IEnumerable<GetInvoiceDetailsDto>>();
        }
    }
}
