using TwitchAuthService.Models;
using TwitchAuthService.Repositories;
using TwitchAuthService.Utilities;

namespace TwitchAuthService.Services
{
    public class TwitchTokenRefresher(TwitchTokenRepository twitchTokenRepository, TwitchUrlBuilder twitchUrlBuilder, HttpRequestProcessor httpRequestProcessor)
    {
        private readonly TwitchTokenRepository _twitchTokenRepository = twitchTokenRepository;
        private readonly TwitchUrlBuilder _twitchUrlBuilder = twitchUrlBuilder;
        private readonly HttpRequestProcessor _httpRequestProcessor = httpRequestProcessor;

        public async Task<TwitchToken?> RefreshTokenIfExpiredAsync()
        {
            var latestToken = await _twitchTokenRepository.GetLatestTokenAsync();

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

            await _twitchTokenRepository.DeleteOldTokensAsync();
            await _twitchTokenRepository.StoreTokenAsync(tokenData);

            return tokenData;
        }
    }
}

