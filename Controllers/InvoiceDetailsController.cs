using Microsoft.AspNetCore.Mvc;
using TicketBookingSystem.ApiResponse;
using TicketBookingSystem.DTOs.InvoiceDetialsDto;
using TicketBookingSystem.Manager.Interface;

namespace TicketBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceDetailsController : ControllerBase
    {
        private readonly IInvoiceDetailsService _invoiceDetailsService;

        public InvoiceDetailsController(IInvoiceDetailsService invoiceDetailsService)
        {
            _invoiceDetailsService = invoiceDetailsService;
        }

        // GET: api/InvoiceDetails
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<GetInvoiceDetailsDto>>>> GetAll()
        {
            var invoiceDetails = await _invoiceDetailsService.GetInvoiceDetailsDtosAsync();
            return Ok(ApiResponseHelper.Success(invoiceDetails, "Invoice details retrieved successfully"));
        }

        // GET: api/InvoiceDetails/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<GetInvoiceDetailsDto>>> GetById(int id)
        {
            var invoiceDetail = await _invoiceDetailsService.GetInvoiceDetailsByIdAsync(id);

            if (invoiceDetail == null)
                return NotFound(ApiResponseHelper.NotFound<GetInvoiceDetailsDto>($"Invoice detail with ID {id} not found"));

            return Ok(ApiResponseHelper.Success(invoiceDetail, "Invoice detail retrieved successfully"));
        }

        // PUT: api/InvoiceDetails/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<GetInvoiceDetailsDto>>> Update(int id, [FromBody] UpdateInvoiceDetailsDto updateInvoiceDetailsDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponseHelper.Error<GetInvoiceDetailsDto>("Invalid model state", errors));
            }

            var updatedInvoiceDetail = await _invoiceDetailsService.UpdateInvoiceDetailsAsync(id, updateInvoiceDetailsDto);

            if (updatedInvoiceDetail == null)
                return NotFound(ApiResponseHelper.NotFound<GetInvoiceDetailsDto>($"Invoice detail with ID {id} not found"));

            return Ok(ApiResponseHelper.Success(updatedInvoiceDetail, "Invoice detail updated successfully"));
        }

        // DELETE: api/InvoiceDetails/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
        {
            var result = await _invoiceDetailsService.DeleteInvoiceDetailsAsync(id);

            if (!result)
                return NotFound(ApiResponseHelper.NotFound<string>($"Invoice detail with ID {id} not found"));

            return Ok(ApiResponseHelper.Success("Invoice detail deleted successfully", "Invoice detail deleted successfully"));
        }
    }
}