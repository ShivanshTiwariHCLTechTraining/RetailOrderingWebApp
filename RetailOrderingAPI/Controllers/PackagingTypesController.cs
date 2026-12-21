using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RetailOrdering.API.DTOs.Catalog;
using RetailOrdering.API.Services.Interfaces;

namespace RetailOrdering.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PackagingTypesController : ControllerBase
    {
        private readonly IPackagingTypeService _service;

        public PackagingTypesController(IPackagingTypeService service)
        {
            _service = service;
        }

        [EnableRateLimiting("PublicBrowse")]
        [HttpGet]
        [Route("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var packagingTypes = await _service.GetAllPackagingTypes();

            return Ok(packagingTypes);
        }

        [EnableRateLimiting("PublicBrowse")]
        [HttpGet("GetById/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var packagingType = await _service.GetPackagingTypeById(id);

            if (packagingType == null)
                return NotFound();

            return Ok(packagingType);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("StandardUser")]
        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> Create(PackagingTypeDTO data)
        {
            var result = await _service.AddPackagingType(data);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.PackagingId },
                result);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("StandardUser")]
        [HttpPut("Update/{id:int}")]
        public async Task<IActionResult> Update(int id, PackagingTypeDTO data)
        {
            var result = await _service.UpdatePackagingType(id, data);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("StandardUser")]
        [HttpDelete("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeletePackagingType(id);

            if (!result)
                return NotFound();

            return Ok("Packaging type deleted successfully");
        }
    }
}
