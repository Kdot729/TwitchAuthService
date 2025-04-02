using System.Text.Json;

namespace TwitchAuthService.Utilities
{
    public static class JsonSerializerUtility
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public static Model? Deserialize<Model>(string json)
        {
            try
            {
                return JsonSerializer.Deserialize<Model>(json, _jsonOptions);
            }

            catch (JsonException exception)
            {
                Console.WriteLine($"Failed to parse JSON: {exception.Message}");
                return default;
            }
        }
    }
}
