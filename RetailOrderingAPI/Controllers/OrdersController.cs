using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RetailOrdering.API.DTOs.Orders;
using RetailOrdering.API.Services.Interfaces;

namespace RetailOrdering.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrdersController(IOrderService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Customer")]
        [EnableRateLimiting("OrderWrite")]
        [HttpPost]
        [Route("PlaceOrder")]
        public async Task<IActionResult> PlaceOrder(PlaceOrderDTO data)
        {
            var result = await _service.PlaceOrder(GetUserId(), data);

            if (result == null)
                return BadRequest("Unable to place order");

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.OrderId },
                result);
        }

        [EnableRateLimiting("StandardUser")]
        [HttpGet("GetById/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _service.GetOrderById(id, GetUserId(), GetUserRole());

            if (order == null)
                return NotFound();

            return Ok(order);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("StandardUser")]
        [HttpGet]
        [Route("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _service.GetAllOrders();

            return Ok(orders);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("StandardUser")]
        [HttpPut("UpdateStatus/{id:int}")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateOrderStatusDTO data)
        {
            var result = await _service.UpdateOrderStatus(id, data);

            if (result == null)
                return BadRequest("Unable to update order status");

            return Ok(result);
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        private string GetUserRole()
        {
            return User.FindFirstValue(ClaimTypes.Role) ?? "";
        }
    }
}
