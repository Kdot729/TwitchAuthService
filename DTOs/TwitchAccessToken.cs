using System.Text.Json.Serialization;

namespace TwitchAuthService.DTOs
{
    public class TwitchAccessToken
    {
        [JsonPropertyName("access_token")]
        public required string AccessToken { get; set; }
    }
}