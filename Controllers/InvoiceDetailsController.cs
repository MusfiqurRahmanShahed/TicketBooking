using Microsoft.AspNetCore.Mvc;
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
        public async Task<ActionResult<IEnumerable<GetInvoiceDetailsDto>>> GetAll()
        {
            var invoiceDetails = await _invoiceDetailsService.GetInvoiceDetailsDtosAsync();
            return Ok(invoiceDetails);
        }

        // GET: api/InvoiceDetails/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GetInvoiceDetailsDto>> GetById(int id)
        {
            var invoiceDetail = await _invoiceDetailsService.GetInvoiceDetailsByIdAsync(id);

            if (invoiceDetail == null)
                return NotFound(new { message = $"InvoiceDetail with ID {id} not found" });

            return Ok(invoiceDetail);
        }

        // PUT: api/InvoiceDetails/5
        [HttpPut("{id}")]
        public async Task<ActionResult<GetInvoiceDetailsDto>> Update(int id, [FromBody] UpdateInvoiceDetailsDto updateInvoiceDetailsDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedInvoiceDetail = await _invoiceDetailsService.UpdateInvoiceDetailsAsync(id, updateInvoiceDetailsDto);

            if (updatedInvoiceDetail == null)
                return NotFound(new { message = $"InvoiceDetail with ID {id} not found" });

            return Ok(updatedInvoiceDetail);
        }

        // DELETE: api/InvoiceDetails/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _invoiceDetailsService.DeleteInvoiceDetailsAsync(id);

            if (!result)
                return NotFound(new { message = $"InvoiceDetail with ID {id} not found" });

            return NoContent();
        }
    }
}