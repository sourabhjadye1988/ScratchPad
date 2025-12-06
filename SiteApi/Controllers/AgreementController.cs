using DataProcessor;
using Microsoft.AspNetCore.Mvc;
using Models;

namespace SiteApi
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgreementController : ControllerBase
    {
        private readonly IAgreementDataProcessor agreementDataProcessor;
        public AgreementController(IAgreementDataProcessor _agreementDataProcessor)
        {
            agreementDataProcessor = _agreementDataProcessor;
        }

        // Define your endpoints here
        // GET: api/agreement
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Agreement>>> GetAllAgreements()
        {
            var agreements = await agreementDataProcessor.GetAllAgreements();
            return Ok(agreements);
        }

        // GET: api/agreement/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Agreement>> GetAgreement(int id)
        {
            var agreement = await agreementDataProcessor.GetAgreementById(id);
            if (agreement == null) return NotFound();
            return Ok(agreement);
        }

        // POST: api/agreement
        [HttpPost]
        public async Task<ActionResult<Agreement>> CreateAgreement([FromBody] Agreement agreement)
        {
            if (agreement == null) return BadRequest();
            await agreementDataProcessor.CreateAgreement(agreement);
            return CreatedAtAction(nameof(GetAgreement), new { id = agreement.Id }, agreement);
        }

        // PUT: api/agreement/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAgreement(int id, [FromBody] Agreement agreement)
        {
            if (agreement == null || id != agreement.Id) return BadRequest();
            var updated = await agreementDataProcessor.UpdateAgreement(agreement);
            if (!updated) return NotFound();
            return NoContent();
        }

        // DELETE: api/agreement/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteAgreement(int id)
        {
            var deleted = await agreementDataProcessor.DeleteAgreement(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}