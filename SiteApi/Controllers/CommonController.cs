using DataProcessor;
using Microsoft.AspNetCore.Mvc;
using Models;

namespace SiteApi
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommonController : ControllerBase
    {
        private readonly ILookupDataProcessor _lookupDataProcessor;

        public CommonController(ILookupDataProcessor lookupDataProcessor)
        {
            _lookupDataProcessor = lookupDataProcessor;
        }

        [HttpGet("lookup/{lookupType}")]
        public async Task<ActionResult<IEnumerable<LookupItem>>> GetLookupItems(string lookupType)
        {
            var items = await _lookupDataProcessor.GetLookupItems(lookupType);
            if (items == null || !items.Any())
            {
                return NotFound();
            }
            return Ok(items);
        }
    }
}