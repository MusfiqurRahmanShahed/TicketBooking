using Mapster;
using TicketBookingSystem.Domain.DataAccess.Interfaces;
using TicketBookingSystem.DTOs.InvoiceDto;
using TicketBookingSystem.Manager.Interface;
using TicketBookingSystem.Models;

namespace TicketBookingSystem.Manager.Implementation
{
    public class InvoiceService : IInvoiceService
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

        public async Task<GetInvoiceDto?> GetInvoiceByIdAsync(int id)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(id);
            return invoice?.Adapt<GetInvoiceDto>();
        }


        public async Task<GetInvoiceDto?> UpdateInvoiceAsync(int id, UpdateInvoiceDto updatetInvoiceDto)
        {
            var existingInvoice = await _invoiceRepository.GetByIdAsync(id);
            if (existingInvoice == null)
                return null;

            existingInvoice.TotalAmount = updatetInvoiceDto.TotalAmount;
            existingInvoice.BookingId = updatetInvoiceDto.BookingId;
            existingInvoice.UpdatedDate = DateTime.UtcNow;

            await _invoiceRepository.UpdateAsync(existingInvoice);
            return existingInvoice.Adapt<GetInvoiceDto>();
        }

        public async Task<bool> DeleteInvoiceAsync(int id)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(id);
            if (invoice == null)
                return false;

            await _invoiceRepository.DeleteAsync(id);
            return true;
        }

    }
}