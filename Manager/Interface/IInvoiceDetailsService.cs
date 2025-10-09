using TicketBookingSystem.DTOs.InvoiceDetialsDto;

namespace TicketBookingSystem.Manager.Interface
{
    public interface IInvoiceDetailsService
    {
        Task<IEnumerable<GetInvoiceDetailsDto>> GetInvoiceDetailsDtosAsync();
        Task<GetInvoiceDetailsDto?> GetInvoiceDetailsByIdAsync(int id);
        Task<GetInvoiceDetailsDto?> UpdateInvoiceDetailsAsync(int id, UpdateInvoiceDetailsDto updateInvoiceDetailsDto);
        Task<bool> DeleteInvoiceDetailsAsync(int id);
    }
}