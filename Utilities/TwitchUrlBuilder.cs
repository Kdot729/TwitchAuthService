using Microsoft.Extensions.Options;
using TwitchAuthService.Configurations;

namespace TwitchAuthService.Utilities
{
    public class TwitchUrlBuilder(IOptions<TwitchConfig> twitchConfig)
    {
        private readonly TwitchConfig _twitchConfig = twitchConfig.Value;

        private string GetBaseUrl() =>
            $"https://id.twitch.tv/oauth2/token" +
            $"?client_id={_twitchConfig.ClientId}" +
            $"&client_secret={_twitchConfig.ClientSecret}";

        public string GetTokenExchangeUrl(string code) =>
            GetBaseUrl() +
            $"&code={code}" +
            $"&grant_type=authorization_code" +
            $"&redirect_uri={_twitchConfig.RedirectUri}";

        public string GetRefreshTokenUrl(string refreshToken) =>
            GetBaseUrl() +
            $"&grant_type=refresh_token" +
            $"&refresh_token={refreshToken}";

        public string GetAuthorizationUrl()
        {
            var scope = "user:read:email";
            return $"https://id.twitch.tv/oauth2/authorize" +
                                     $"?client_id={_twitchConfig.ClientId}" +
                                     $"&redirect_uri={_twitchConfig.RedirectUri}" +
                                     $"&response_type=code" +
                                     $"&scope={scope}";
        }
    }
}
