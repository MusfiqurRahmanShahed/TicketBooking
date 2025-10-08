using TicketBookingSystem.DTOs.InvoiceDetialsDto;

namespace TicketBookingSystem.Manager.Interface
{
    public interface IInvoiceDetailsService
    {
        Task<IEnumerable<GetInvoiceDetailsDto>> GetInvoiceDetailsDtosAsync();
    }
}
