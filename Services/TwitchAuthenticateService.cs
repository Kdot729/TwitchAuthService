using System.Text.Json;
using TwitchAuthService.Configurations;
using TwitchAuthService.Models;

namespace TwitchAuthService.Services
{
    public class TwitchAuthenticateService(HttpClient httpClient, TwitchTokenService twitchTokenService, TwitchConfig twitchConfig)
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly HttpClient _httpClient = httpClient;
        private readonly TwitchTokenService _twitchTokenService = twitchTokenService;
        private readonly TwitchConfig _twitchConfig = twitchConfig;

        private static string GetBaseUrl(TwitchConfig twitchConfig) =>
            $"https://id.twitch.tv/oauth2/token" +
            $"?client_id={twitchConfig.ClientId}" +
            $"&client_secret={twitchConfig.ClientSecret}";

        public async Task<TwitchToken?> ExchangeCodeForTokenAsync(string code)
        {
            var url = GetBaseUrl(_twitchConfig) +
                      $"&code={code}" +
                      $"&grant_type=authorization_code" +
                      $"&redirect_uri={_twitchConfig.RedirectUri}";

            var response = await _httpClient.PostAsync(url, null);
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

                tokenData.CreatedAt = DateTime.UtcNow;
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

            if (latestToken == null)
            {
                return null;
            }

            if (DateTime.UtcNow < latestToken.CreatedAt.AddSeconds(latestToken.ExpiresIn - 60))
            {
                return latestToken;
            }

            var url = GetBaseUrl(_twitchConfig) +
                      $"?grant_type=refresh_token" +
                      $"&refresh_token={latestToken.RefreshToken}";

            var response = await _httpClient.PostAsync(url, null);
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

            tokenData.CreatedAt = DateTime.UtcNow;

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
