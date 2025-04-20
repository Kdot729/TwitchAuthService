using Microsoft.AspNetCore.Mvc;
using TwitchAuthService.Services;
using Twitch.Shared.Dtos;
using Twitch.Shared.Controllers;

namespace TwitchAuthService.Controllers
{
    [ApiController]
    public class TwitchAccessTokenController(TwitchTokenRefresher twitchTokenRefresher) : TwitchControllerBase
    {
        private readonly TwitchTokenRefresher _twitchTokenRefresher = twitchTokenRefresher;

        [HttpGet("access-token")]
        public async Task<IActionResult> GetAccessToken()
        {
            var token = await _twitchTokenRefresher.RefreshTokenIfExpiredAsync();

            if (token == null)
            {
                return NotFound("Unable to refresh or retrieve a valid token.");
            }

            return Ok(new AccessTokenDTO { AccessToken = token.AccessToken });
        }
    }
}
