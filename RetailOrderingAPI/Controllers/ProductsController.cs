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
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [EnableRateLimiting("PublicBrowse")]
        [HttpGet]
        [Route("GetAll")]
        public async Task<IActionResult> GetAll(int? brandId, int? categoryId, int? packagingId)
        {
            var products = await _service.GetAllProducts(brandId, categoryId, packagingId);

            return Ok(products);
        }

        [EnableRateLimiting("PublicBrowse")]
        [HttpGet("GetById/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _service.GetProductById(id);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("StandardUser")]
        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> Create(ProductDTO data)
        {
            var result = await _service.AddProduct(data);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.ProductId },
                result);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("StandardUser")]
        [HttpPut("Update/{id:int}")]
        public async Task<IActionResult> Update(int id, ProductDTO data)
        {
            var result = await _service.UpdateProduct(id, data);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("StandardUser")]
        [HttpDelete("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteProduct(id);

            if (!result)
                return NotFound();

            return Ok("Product deleted successfully");
        }
    }
}
