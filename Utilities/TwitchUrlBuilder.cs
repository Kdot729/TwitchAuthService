using TwitchAuthService.Configurations;

namespace TwitchAuthService.Utilities
{
    public class TwitchUrlBuilder(TwitchConfig twitchConfig)
    {
        private readonly TwitchConfig _twitchConfig = twitchConfig;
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
    }
}
