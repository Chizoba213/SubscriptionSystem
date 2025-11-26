using Microsoft.AspNetCore.Mvc;
using SubscriptionSystem.Application.DTO;
using SubscriptionSystem.Application.Dtos;
using SubscriptionSystem.Domain.Interfaces.IServices;

namespace SubscriptionSystem.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthRequest request)
        {

            var token = await _authService.Authenticate(request);

            if (token == null)
                return Unauthorized();

            return Ok(new { Token = token });
        }
    }
}
