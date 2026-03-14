using AssetManagementMT6.Services;
using AssetManagemetMT6.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagemetMT6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetsController : ControllerBase
    {
         private readonly IAssetService _service;

        // Service injected via DI
        public AssetsController(IAssetService service)
        {
            _service = service;
        }

        #region 1 - Get all assets
        // GET: api/assets
        [HttpGet]
        [Authorize(Roles = "Purchase Manager")]
        public async Task<IActionResult> GetAll()
        {
            var assets = await _service.GetAllAssetsAsync();
            return Ok(assets);
        }
        #endregion

        #region 2 - Get asset by Id
        // GET: api/assets/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var asset = await _service.GetAssetByIdAsync(id);
            if (asset == null) return NotFound("Asset not found.");
            return Ok(asset);
        }
        #endregion

        #region 3 - Create asset
        // POST: api/assets
        [HttpPost]
        [Authorize(Roles = "Purchase Manager")]
        public async Task<IActionResult> Create( AssetMaster asset)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var id = await _service.CreateAssetAsync(asset);
            if (id == 0) return BadRequest("Asset creation failed.");

            return Ok(new { Message = "Asset created successfully.", AssetId = id });
        }
        #endregion

        #region 4 - Update asset
        // PUT: api/assets/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,  AssetMaster asset)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var success = await _service.UpdateAssetAsync(id, asset);
            if (!success) return NotFound("Asset not found.");

            return Ok("Asset updated successfully.");
        }
        #endregion
    }
}
