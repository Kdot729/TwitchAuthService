using Microsoft.AspNetCore.Mvc;
using TwitchAuthService.DTOs;
using TwitchAuthService.Services;
using TwitchAuthService.Utilities;

namespace TwitchAuthService.Controllers
{
    [ApiController]
    [Route("api/twitch")]
    public class TwitchController(TwitchOAuthService twitchAuthenticateService, TwitchTokenService twitchTokenService, TwitchUrlBuilder twitchUrlBuilder, TwitchTokenRefresher twitchTokenRefresher) : ControllerBase
    {
        private readonly TwitchOAuthService _twitchAuthenticateService = twitchAuthenticateService;
        private readonly TwitchTokenService _twitchTokenService = twitchTokenService;
        private readonly TwitchUrlBuilder _twitchUrlBuilder = twitchUrlBuilder;
        private readonly TwitchTokenRefresher _twitchTokenRefresher = twitchTokenRefresher;

        [HttpGet("login")]
        public IActionResult Login()
        {
            return Redirect(_twitchUrlBuilder.GetAuthorizationUrl());
        }

        private BadRequestObjectResult HandleMissingToken(string reason)
        {
            return BadRequest($"Failed to {reason} user token.");
        }

        [HttpGet("callback")]
        public async Task<IActionResult> Callback([FromQuery] string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return BadRequest("Authorization code is missing.");
            }

            var token = await _twitchAuthenticateService.ExchangeCodeForTokenAsync(code);

            if (token == null)
            {
                return HandleMissingToken("obtain");
            }

            return Ok(token);
        }

        [HttpGet("access-token")]
        public async Task<IActionResult> GetAccessToken()
        {
            var token = await _twitchTokenRefresher.RefreshTokenIfExpiredAsync();

            if (token == null)
            {
                return NotFound("Unable to refresh or retrieve a valid token.");
            }

            return Ok(new TwitchAccessToken { AccessToken = token.AccessToken });
        }
    }
}
