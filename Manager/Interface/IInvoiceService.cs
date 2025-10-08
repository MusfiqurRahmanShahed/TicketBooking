using TicketBookingSystem.DTOs.BookingDto;
using TicketBookingSystem.DTOs.InvoiceDto;

namespace TicketBookingSystem.Manager.Interface
{
    public interface IInvoiceService
    {
        Task<IEnumerable<GetInvoiceDto>> GetAllInvoiceDtos();
    }
}
