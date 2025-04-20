using System.Text.Json;
using TwitchAuthService.Models;
using TwitchAuthService.Repositories;
using TwitchAuthService.Utilities;

namespace TwitchAuthService.Services
{
    public class TwitchOAuthService(TwitchTokenRepository twitchTokenRepository, TwitchUrlBuilder twitchUrlBuilder, HttpRequestProcessor httpRequestProcessor)
    {
        private readonly TwitchTokenRepository _twitchTokenRepository = twitchTokenRepository;
        private readonly TwitchUrlBuilder _twitchUrlBuilder = twitchUrlBuilder;
        private readonly HttpRequestProcessor _httpRequestProcessor = httpRequestProcessor;

        public async Task<TwitchToken?> ExchangeCodeForTokenAsync(string code)
        {
            var url = _twitchUrlBuilder.GetTokenExchangeUrl(code);
            var responseContent = await _httpRequestProcessor.GetResponseContentAsync(url);

            if (responseContent == null)
            {
                return null;
            }

            try
            {
                var tokenData = JsonSerializerUtility.Deserialize<TwitchToken>(responseContent);

                if (tokenData == null || string.IsNullOrEmpty(tokenData.AccessToken))
                {
                    Console.WriteLine("Error: Access Token is null after deserialization.");
                    return null;
                }

                TokenExpirationHelper.SetTokenCreationTime(tokenData);

                await _twitchTokenRepository.DeleteOldTokensAsync();
                await _twitchTokenRepository.StoreTokenAsync(tokenData);

                return tokenData;
            }

            catch (JsonException exception)
            {
                Console.WriteLine($"Failed to parse JSON response: {exception.Message}");
                return null;
            }
        }
    }
}
