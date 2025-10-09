using Mapster;
using TicketBookingSystem.Domain.DataAccess.Interfaces;
using TicketBookingSystem.DTOs.InvoiceDetialsDto;
using TicketBookingSystem.Manager.Interface;
using TicketBookingSystem.Models;

namespace TicketBookingSystem.Manager.Implementation
{
    public class InvoiceDetailsService : IInvoiceDetailsService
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

        public async Task<GetInvoiceDetailsDto?> GetInvoiceDetailsByIdAsync(int id)
        {
            var invoiceDetail = await _invoiceDetailsRepository.GetByIdAsync(id);
            return invoiceDetail?.Adapt<GetInvoiceDetailsDto>();
        }


        public async Task<GetInvoiceDetailsDto?> UpdateInvoiceDetailsAsync(int id, UpdateInvoiceDetailsDto updateInvoiceDetailsDto)
        {
            var existingInvoiceDetail = await _invoiceDetailsRepository.GetByIdAsync(id);
            if (existingInvoiceDetail == null)
                return null;

            existingInvoiceDetail.ItemDescription = updateInvoiceDetailsDto.ItemDescription;
            existingInvoiceDetail.Quantity = updateInvoiceDetailsDto.Quantity;
            existingInvoiceDetail.UnitPrice = updateInvoiceDetailsDto.UnitPrice;
            existingInvoiceDetail.TotalAmount = updateInvoiceDetailsDto.TotalAmount;
            existingInvoiceDetail.UpdatedOn = DateTime.UtcNow;

            await _invoiceDetailsRepository.UpdateAsync(existingInvoiceDetail);
            return existingInvoiceDetail.Adapt<GetInvoiceDetailsDto>();
        }

        public async Task<bool> DeleteInvoiceDetailsAsync(int id)
        {
            var invoiceDetail = await _invoiceDetailsRepository.GetByIdAsync(id);
            if (invoiceDetail == null)
                return false;

            await _invoiceDetailsRepository.DeleteAsync(id);
            return true;
        }
    }
}