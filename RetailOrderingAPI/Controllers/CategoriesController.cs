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
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService service)
        {
            _service = service;
        }

        [EnableRateLimiting("PublicBrowse")]
        [HttpGet]
        [Route("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _service.GetAllCategories();

            return Ok(categories);
        }

        [EnableRateLimiting("PublicBrowse")]
        [HttpGet("GetById/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _service.GetCategoryById(id);

            if (category == null)
                return NotFound();

            return Ok(category);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("StandardUser")]
        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> Create(CategoryDTO data)
        {
            var result = await _service.AddCategory(data);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.CategoryId },
                result);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("StandardUser")]
        [HttpPut("Update/{id:int}")]
        public async Task<IActionResult> Update(int id, CategoryDTO data)
        {
            var result = await _service.UpdateCategory(id, data);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("StandardUser")]
        [HttpDelete("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteCategory(id);

            if (!result)
                return NotFound();

            return Ok("Category deleted successfully");
        }
    }
}
