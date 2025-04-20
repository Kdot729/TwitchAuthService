using Microsoft.AspNetCore.Mvc;
using Twitch.Shared.Controllers;
using TwitchAuthService.Utilities;

namespace TwitchAuthService.Controllers
{
    [ApiController]
    public class TwitchLoginController(TwitchUrlBuilder twitchUrlBuilder) : TwitchControllerBase
    {
        private readonly TwitchUrlBuilder _twitchUrlBuilder = twitchUrlBuilder;

        [HttpGet("login")]
        public IActionResult Login()
        {
            return Redirect(_twitchUrlBuilder.GetAuthorizationUrl());
        }
    }
}
