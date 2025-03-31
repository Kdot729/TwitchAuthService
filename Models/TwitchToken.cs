using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;

namespace TwitchAuthService.Models
{
    public class TwitchToken
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("access_token")]
        [JsonPropertyName("access_token")]
        public required string AccessToken { get; set; }

        [BsonElement("expires_in")]
        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [BsonElement("token_type")]
        [JsonPropertyName("token_type")]
        public required string TokenType { get; set; }

        [BsonElement("refresh_token")]
        [JsonPropertyName("refresh_token")]
        public required string RefreshToken { get; set; }

        [BsonElement("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}
