using Microsoft.AspNetCore.Mvc;
using TwitchAuthService.Services;
using Twitch.Shared.Dtos;
using Twitch.Shared.Controllers;

namespace TwitchAuthService.Controllers
{
    [ApiController]
    public class TwitchAccessTokenController(TwitchTokenRefresher twitchTokenRefresher, AccessTokenRetriever accessTokenRetriever) : TwitchControllerBase
    {
        private readonly TwitchTokenRefresher _twitchTokenRefresher = twitchTokenRefresher;
        private readonly AccessTokenRetriever _accessTokenRetriever = accessTokenRetriever;

        [HttpGet("access-token")]
        public async Task<IActionResult> GetAccessToken()
        {
            await _twitchTokenRefresher.RefreshTokenIfExpiredAsync();

            AccessTokenDTO? accessTokenDTO = await _accessTokenRetriever.GetAccessTokenAsync();

            if (accessTokenDTO == null)
            {
                return NotFound("Unable to refresh or retrieve a valid token.");
            }

            return Ok(accessTokenDTO);
        }
    }
}
