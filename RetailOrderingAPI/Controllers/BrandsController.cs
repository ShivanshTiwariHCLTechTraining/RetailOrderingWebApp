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
    public class BrandsController : ControllerBase
    {
        private readonly IBrandService _service;

        public BrandsController(IBrandService service)
        {
            _service = service;
        }

        [EnableRateLimiting("PublicBrowse")]
        [HttpGet]
        [Route("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var brands = await _service.GetAllBrands();

            return Ok(brands);
        }

        [EnableRateLimiting("PublicBrowse")]
        [HttpGet("GetById/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var brand = await _service.GetBrandById(id);

            if (brand == null)
                return NotFound();

            return Ok(brand);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("StandardUser")]
        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> Create(BrandDTO data)
        {
            var result = await _service.AddBrand(data);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.BrandId },
                result);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("StandardUser")]
        [HttpPut("Update/{id:int}")]
        public async Task<IActionResult> Update(int id, BrandDTO data)
        {
            var result = await _service.UpdateBrand(id, data);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("StandardUser")]
        [HttpDelete("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteBrand(id);

            if (!result)
                return NotFound();

            return Ok("Brand deleted successfully");
        }
    }
}
