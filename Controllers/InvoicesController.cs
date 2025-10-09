using Microsoft.AspNetCore.Mvc;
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
        public async Task<ActionResult<IEnumerable<GetInvoiceDto>>> GetAll()
        {
            var invoices = await _invoiceService.GetAllInvoiceDtos();
            return Ok(invoices);
        }

        // GET: api/Invoices/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GetInvoiceDto>> GetById(int id)
        {
            var invoice = await _invoiceService.GetInvoiceByIdAsync(id);

            if (invoice == null)
                return NotFound(new { message = $"Invoice with ID {id} not found" });

            return Ok(invoice);
        }


        // PUT: api/Invoices/5
        [HttpPut("{id}")]
        public async Task<ActionResult<GetInvoiceDto>> Update(int id, [FromBody] UpdateInvoiceDto updateInvoiceDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedInvoice = await _invoiceService.UpdateInvoiceAsync(id, updateInvoiceDto);

            if (updatedInvoice == null)
                return NotFound(new { message = $"Invoice with ID {id} not found" });

            return Ok(updatedInvoice);
        }

        // DELETE: api/Invoices/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _invoiceService.DeleteInvoiceAsync(id);

            if (!result)
                return NotFound(new { message = $"Invoice with ID {id} not found" });

            return NoContent();
        }
    }
}