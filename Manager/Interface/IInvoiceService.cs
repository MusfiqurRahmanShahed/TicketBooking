using TicketBookingSystem.DTOs.InvoiceDto;

namespace TicketBookingSystem.Manager.Interface
{
    public interface IInvoiceService
    {
        Task<IEnumerable<GetInvoiceDto>> GetAllInvoiceDtos();
        Task<GetInvoiceDto?> GetInvoiceByIdAsync(int id);
        Task<GetInvoiceDto?> UpdateInvoiceAsync(int id, UpdateInvoiceDto updatetInvoiceDto);
        Task<bool> DeleteInvoiceAsync(int id);
    }
}