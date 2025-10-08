using Mapster;
using TicketBookingSystem.Domain.DataAccess.Interfaces;
using TicketBookingSystem.DTOs.InvoiceDto;
using TicketBookingSystem.Manager.Interface;

namespace TicketBookingSystem.Manager.Implementation
{
    public class InvoiceService:IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;

        public InvoiceService(IInvoiceRepository invoiceRepository)
        {
            _invoiceRepository = invoiceRepository;
        }

        public async Task<IEnumerable<GetInvoiceDto>> GetAllInvoiceDtos()
        {
            var invoiceList = await _invoiceRepository.GetAllAsync();
            return invoiceList.Adapt<IEnumerable<GetInvoiceDto>>();
        }
    }
}
