using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RetailOrdering.API.DTOs.Auth;
using RetailOrdering.API.Services.Interfaces;

namespace RetailOrdering.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [EnableRateLimiting("AuthStrict")]
        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register(RegisterDTO data)
        {
            var result = await _service.Register(data);

            if (result == null)
                return BadRequest("Registration failed or email already exists");

            return Ok(result);
        }

        [EnableRateLimiting("AuthStrict")]
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login(LoginDTO data)
        {
            var result = await _service.Login(data);

            if (result == null)
                return Unauthorized("Invalid email or password");

            return Ok(result);
        }

        [Authorize]
        [EnableRateLimiting("StandardUser")]
        [HttpGet]
        [Route("Me")]
        public async Task<IActionResult> Me()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var result = await _service.GetUserById(userId);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}