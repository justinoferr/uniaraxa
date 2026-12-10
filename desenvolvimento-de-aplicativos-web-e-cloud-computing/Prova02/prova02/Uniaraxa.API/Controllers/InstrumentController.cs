using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Service.Exceptions;
using Uniaraxa.Service.Services;

namespace Uniaraxa.API.Controllers
{
    [ApiController]
    [Route("api/instruments")]
    public class InstrumentController : ControllerBase
    {
        private readonly IInstrumentService _instrumentService;

        public InstrumentController(IInstrumentService instrumentService)
        {
            _instrumentService = instrumentService;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_instrumentService.GetAll());

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            try
            {
                return Ok(_instrumentService.GetById(id));
            }
            catch (NotFoundException exception)
            {
                return NotFound(exception.Message);
            }
        }

        [HttpPost]
        public IActionResult Add([FromBody] Instrument instrument)
        {
            try
            {
                var createdInstrument = _instrumentService.Add(instrument);
                return CreatedAtAction(nameof(GetById), new { id = createdInstrument.Id }, createdInstrument);
            }
            catch (BusinessRuleException exception)
            {
                return Conflict(exception.Message);
            }
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] Instrument instrument)
        {
            try
            {
                return Ok(_instrumentService.Update(id, instrument));
            }
            catch (NotFoundException exception)
            {
                return NotFound(exception.Message);
            }
            catch (BusinessRuleException exception)
            {
                return Conflict(exception.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _instrumentService.Delete(id);
                return NoContent();
            }
            catch (NotFoundException exception)
            {
                return NotFound(exception.Message);
            }
        }

        [HttpGet("category/{category}")]
        public IActionResult GetByCategory(string category) => Ok(_instrumentService.GetByCategory(category));

        [HttpGet("active")]
        public IActionResult GetActive() => Ok(_instrumentService.GetActive());
    }
}