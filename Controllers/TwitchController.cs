using Microsoft.AspNetCore.Mvc;
using TwitchAuthService.Models;
using TwitchAuthService.Services;
using TwitchAuthService.Utilities;

namespace TwitchAuthService.Controllers
{
    [ApiController]
    [Route("api/twitch")]
    public class TwitchController(TwitchOAuthService twitchAuthenticateService, TwitchTokenService twitchTokenService, TwitchUrlBuilder twitchUrlBuilder) : ControllerBase
    {
        private readonly TwitchOAuthService _twitchAuthenticateService = twitchAuthenticateService;
        private readonly TwitchTokenService _twitchTokenService = twitchTokenService;
        private readonly TwitchUrlBuilder _twitchUrlBuilder = twitchUrlBuilder;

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

        [HttpGet("token")]
        public async Task<IActionResult> GetUserToken()
        {
            var token = await _twitchAuthenticateService.RefreshUserTokenAsync();

            if (token == null)
            {
                return HandleMissingToken("retrieve");
            }

            return Ok(token);
        }

        [HttpGet("access-token")]
        public async Task<IActionResult> GetAccessToken()
        {
            var latestToken = await _twitchTokenService.GetLatestTokenAsync();

            if (latestToken == null)
            {
                return NotFound("No token found.");
            }

            return Ok(new TwitchAccessToken { AccessToken = latestToken.AccessToken });
        }
    }
}
