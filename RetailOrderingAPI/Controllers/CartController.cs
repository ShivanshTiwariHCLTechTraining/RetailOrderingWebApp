using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RetailOrdering.API.DTOs.Cart;
using RetailOrdering.API.Services.Interfaces;

namespace RetailOrdering.API.Controllers
{
    [Authorize(Roles = "Customer")]
    [EnableRateLimiting("StandardUser")]
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _service;

        public CartController(ICartService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("GetMyCart")]
        public async Task<IActionResult> GetMyCart()
        {
            var items = await _service.GetMyCart(GetUserId());

            return Ok(items);
        }

        [HttpPost]
        [Route("AddItem")]
        public async Task<IActionResult> AddItem(AddToCartDTO data)
        {
            var result = await _service.AddToCart(GetUserId(), data);

            if (result == null)
                return BadRequest("Unable to add item to cart");

            return Ok(result);
        }

        [HttpPut("UpdateQty/{id:int}")]
        public async Task<IActionResult> UpdateQty(int id, UpdateCartQtyDTO data)
        {
            var result = await _service.UpdateCartItemQty(GetUserId(), id, data);

            if (result == null)
                return BadRequest("Unable to update cart item");

            return Ok(result);
        }

        [HttpDelete("RemoveItem/{id:int}")]
        public async Task<IActionResult> RemoveItem(int id)
        {
            var result = await _service.RemoveCartItem(GetUserId(), id);

            if (!result)
                return NotFound();

            return Ok("Cart item removed successfully");
        }

        [HttpDelete]
        [Route("Clear")]
        public async Task<IActionResult> Clear()
        {
            var result = await _service.ClearCart(GetUserId());

            if (!result)
                return NotFound("Cart is already empty");

            return Ok("Cart cleared successfully");
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }
    }
}
