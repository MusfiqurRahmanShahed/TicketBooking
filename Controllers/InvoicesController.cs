using Microsoft.AspNetCore.Mvc;
using TicketBookingSystem.ApiResponse;
using TicketBookingSystem.DTOs.InvoiceDto;
using TicketBookingSystem.Manager.Interface;

namespace TicketBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;

        public InvoicesController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        // GET: api/Invoices
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<GetInvoiceDto>>>> GetAll()
        {
            var invoices = await _invoiceService.GetAllInvoiceDtos();
            return Ok(ApiResponseHelper.Success(invoices, "Invoices retrieved successfully"));
        }

        // GET: api/Invoices/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<GetInvoiceDto>>> GetById(int id)
        {
            var invoice = await _invoiceService.GetInvoiceByIdAsync(id);

            if (invoice == null)
                return NotFound(ApiResponseHelper.NotFound<GetInvoiceDto>($"Invoice with ID {id} not found"));

            return Ok(ApiResponseHelper.Success(invoice, "Invoice retrieved successfully"));
        }

        // PUT: api/Invoices/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<GetInvoiceDto>>> Update(int id, [FromBody] UpdateInvoiceDto updateInvoiceDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponseHelper.Error<GetInvoiceDto>("Invalid model state", errors));
            }

            var updatedInvoice = await _invoiceService.UpdateInvoiceAsync(id, updateInvoiceDto);

            if (updatedInvoice == null)
                return NotFound(ApiResponseHelper.NotFound<GetInvoiceDto>($"Invoice with ID {id} not found"));

            return Ok(ApiResponseHelper.Success(updatedInvoice, "Invoice updated successfully"));
        }

        // DELETE: api/Invoices/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
        {
            var result = await _invoiceService.DeleteInvoiceAsync(id);

            if (!result)
                return NotFound(ApiResponseHelper.NotFound<string>($"Invoice with ID {id} not found"));

            return Ok(ApiResponseHelper.Success("Invoice deleted successfully", "Invoice deleted successfully"));
        }
    }
}