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

        [HttpGet]
        public async Task<IEnumerable<Party>> Get()
        {
            return await PartyDataProcessor.GetAllParties();
        }

        [HttpGet("{id}")]
        public ActionResult<Party> Get(int id)
        {
            var party = PartyDataProcessor.GetPartyById(id);
            if (party == null)
            {
                return NotFound();
            }
            return Ok(party);
        }
        [HttpPost]
        public ActionResult Post([FromBody] Party party)
        {
            PartyDataProcessor.CreateParty(party);
            return CreatedAtAction(nameof(Get), new { id = party.Id }, party);
        }
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Party party)
        {
            var existingParty = PartyDataProcessor.GetPartyById(id);
            if (existingParty == null)
            {
                return NotFound();
            }
            party.Id = id; // Ensure the ID is set for the update
            PartyDataProcessor.UpdateParty(party);
            return NoContent();
        }
    }
}