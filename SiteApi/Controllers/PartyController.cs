using System.Threading.Tasks;
using DataProcessor;
using Microsoft.AspNetCore.Mvc;
using Models;

namespace SiteApi
{
    [ApiController]
    [Route("api/[controller]")]
    public class PartyController : ControllerBase
    {
        private readonly IPartyDataProcessor PartyDataProcessor;

        public PartyController(IPartyDataProcessor partyDataProcessor)
        {
            PartyDataProcessor = partyDataProcessor;
        }

        [HttpGet("All")]
        public async Task<IEnumerable<Party>> Get()
        {
            return await PartyDataProcessor.GetAllParties();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Party>> Get(int id)
        {
            if(id == 0)
            {
                return Ok(new Party());
            }
            var party = await PartyDataProcessor.GetPartyById(id);
            if (party == null)
            {
                return NotFound();
            }
            return Ok(party);
        }
        [HttpPost]
        public async Task<ActionResult<Party>> Post([FromBody] Party party)
        {
            await PartyDataProcessor.CreateParty(party);
            return CreatedAtAction(nameof(Get), new { id = party.Id }, party);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] Party party)
        {
            var existingParty = await PartyDataProcessor.GetPartyById(id);
            if (existingParty == null)
            {
                return NotFound();
            }
            party.Id = id; // Ensure the ID is set for the update
            await PartyDataProcessor.UpdateParty(party);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var existingParty = await PartyDataProcessor.GetPartyById(id);
            if (existingParty == null)
            {
                return NotFound();
            }
            await PartyDataProcessor.DeleteParty(id);
            return NoContent();
        }
    }
}