using TwitchAuthService.Models;
using TwitchAuthService.Utilities;

namespace TwitchAuthService.Services
{
    public class TwitchTokenRefresher(TwitchTokenService twitchTokenService, TwitchUrlBuilder twitchUrlBuilder, HttpRequestProcessor httpRequestProcessor)
    {
        private readonly TwitchTokenService _twitchTokenService = twitchTokenService;
        private readonly TwitchUrlBuilder _twitchUrlBuilder = twitchUrlBuilder;
        private readonly HttpRequestProcessor _httpRequestProcessor = httpRequestProcessor;

        public async Task<TwitchToken?> RefreshTokenIfExpiredAsync()
        {
            var latestToken = await _twitchTokenService.GetLatestTokenAsync();

            if (latestToken == null || !TokenExpirationHelper.IsTokenExpired(latestToken))
            {
                return latestToken;
            }

            var url = _twitchUrlBuilder.GetRefreshTokenUrl(latestToken.RefreshToken);
            var responseContent = await _httpRequestProcessor.GetResponseContentAsync(url);

            if (responseContent == null)
            {
                return null;
            }

            var tokenData = JsonSerializerUtility.Deserialize<TwitchToken>(responseContent);

            if (tokenData == null)
            {
                Console.WriteLine("Error: Failed to deserialize refreshed token.");
                return null;
            }

            TokenExpirationHelper.SetTokenCreationTime(tokenData);

            if (string.IsNullOrEmpty(tokenData.RefreshToken))
            {
                tokenData.RefreshToken = latestToken.RefreshToken;
            }

            await _twitchTokenService.DeleteOldTokensAsync();
            await _twitchTokenService.StoreTokenAsync(tokenData);

            return tokenData;
        }
    }
}

