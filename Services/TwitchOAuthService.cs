using System.Text.Json;
using TwitchAuthService.Configurations;
using TwitchAuthService.Models;
using TwitchAuthService.Utilities;

namespace TwitchAuthService.Services
{
    public class TwitchOAuthService(HttpClient httpClient, TwitchTokenService twitchTokenService, TwitchUrlBuilder twitchUrlBuilder)
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly HttpClient _httpClient = httpClient;
        private readonly TwitchTokenService _twitchTokenService = twitchTokenService;
        private readonly TwitchUrlBuilder _twitchUrlBuilder = twitchUrlBuilder;

        public async Task<TwitchToken?> ExchangeCodeForTokenAsync(string code)
        {
            var response = await _httpClient.PostAsync(_twitchUrlBuilder.GetTokenExchangeUrl(code), null);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Error exchanging code for token: {response.StatusCode}");
                return null;
            }

            try
            {
                var tokenData = JsonSerializer.Deserialize<TwitchToken>(responseContent, _jsonOptions);

                if (tokenData == null || string.IsNullOrEmpty(tokenData.AccessToken))
                {
                    Console.WriteLine("Error: Access Token is null after deserialization.");
                    return null;
                }

                TokenExpirationHelper.SetTokenCreationTime(tokenData);

                await _twitchTokenService.DeleteOldTokensAsync();
                await _twitchTokenService.StoreTokenAsync(tokenData);

                return tokenData;
            }

            catch (JsonException exception)
            {
                Console.WriteLine($"Failed to parse JSON response: {exception.Message}");
                return null;
            }
        }

        public async Task<TwitchToken?> RefreshUserTokenAsync()
        {
            var latestToken = await _twitchTokenService.GetLatestTokenAsync();

            if (latestToken == null || !TokenExpirationHelper.IsTokenExpired(latestToken))
            {
                return latestToken;
            }

            var response = await _httpClient.PostAsync(_twitchUrlBuilder.GetTokenExchangeUrl(latestToken.RefreshToken), null);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Error refreshing token: {response.StatusCode}");
                return null;
            }

            var tokenData = JsonSerializer.Deserialize<TwitchToken>(responseContent, _jsonOptions);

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
