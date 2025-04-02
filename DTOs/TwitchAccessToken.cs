using System.Text.Json.Serialization;

namespace TwitchAuthService.Models
{
    public class TwitchAccessToken
    {
        [JsonPropertyName("access_token")]
        public required string AccessToken { get; set; }
    }
}