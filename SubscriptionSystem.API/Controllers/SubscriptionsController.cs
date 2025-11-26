using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubscriptionSystem.Application.DTO;
using SubscriptionSystem.Application.Dtos;
using SubscriptionSystem.Domain.Interfaces.IServices;

namespace SubscriptionSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionsController : ControllerBase
    {
        private readonly ISubscriptionsService _subscriptionsService;
        public SubscriptionsController(ISubscriptionsService subscriptionsService)
        {
            _subscriptionsService = subscriptionsService;
        }

        [HttpPost("subscribe")]
        [Authorize]
        public async Task<IActionResult> Subscribe([FromBody] SubscribeRequest request)
        {
            var result = await _subscriptionsService.Subscribe(request);

            if (!result.Success)
                return BadRequest(result.Error);

            return Ok(result.Data);
        }

        [HttpPost("unsubscribe")]
        [Authorize]
        public async Task<IActionResult> Unsubscribe([FromBody] UnSubscribeRequest request)
        {
            var result = await _subscriptionsService.UnSubscribe(request);

            if (!result.Success)
                return BadRequest(result.Error);

            return Ok(result.Data);
        }


        [HttpPost("check_status")]
        [Authorize]
        public async Task<IActionResult> CheckStatus([FromBody] SubscribeRequest request)
        {
            var result = await _subscriptionsService.CheckStatus(request);

            if (!result.Success)
                return BadRequest(result.Error);

            return Ok(result.Data);
        }
    }
}
