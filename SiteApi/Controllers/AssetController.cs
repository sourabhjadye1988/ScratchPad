using DataProcessor;
using Microsoft.AspNetCore.Mvc;
using Models;

namespace SiteApi
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssetController : ControllerBase
    {
        private readonly IAssetDataProcessor _assetService;

        public AssetController(IAssetDataProcessor assetService)
        {
            _assetService = assetService;
        }

        // Define your endpoints here
        [HttpGet]
        public async Task<IEnumerable<Asset>> GetAllAssets()
        {
            return await _assetService.GetAllAssets();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetAssetById(int id)
        {
            if(id == 0)
            {
                return Ok(new Asset());
            }
            var asset = await _assetService.GetAssetById(id);
            if (asset == null)
            {
                return NotFound();
            }
            return Ok(asset);
        }
        [HttpPost]
        public async Task<ActionResult<Asset>> CreateAsset([FromBody] Asset asset)
        {
            if (asset == null)
            {
                return BadRequest("Asset cannot be null");
            }
            return await _assetService.CreateAsset(asset);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsset(int id, [FromBody] Asset asset)
        {
            if (asset == null || asset.Id != id)
            {
                return BadRequest("Asset ID mismatch");
            }
            var existingAsset = await _assetService.GetAssetById(id);
            if (existingAsset == null)
            {
                return NotFound();
            }
            await _assetService.UpdateAsset(asset);
            return NoContent();
        }   
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsset(int id)
        {
            var existingAsset = await _assetService.GetAssetById(id);
            if (existingAsset == null)
            {
                return NotFound();
            }
            await _assetService.DeleteAsset(id);
            return NoContent();
        }
    }
}