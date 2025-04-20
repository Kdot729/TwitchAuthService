using Microsoft.AspNetCore.Mvc;
using Twitch.Shared.Controllers;
using TwitchAuthService.Services;

namespace TwitchAuthService.Controllers
{
    [ApiController]
    public class TwitchCallbackController(TwitchOAuthService twitchOAuthService) : TwitchControllerBase
    {
        private readonly TwitchOAuthService _twitchOAuthService = twitchOAuthService;

        [HttpGet("callback")]
        public async Task<IActionResult> Callback([FromQuery] string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return BadRequest("Authorization code is missing.");
            }

            var token = await _twitchOAuthService.ExchangeCodeForTokenAsync(code);

            if (token == null)
            {
                return BadRequest($"Failed to obtain user token.");
            }

            return Ok(token);
        }
    }
}
