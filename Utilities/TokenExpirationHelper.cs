using TwitchAuthService.Models;

namespace TwitchAuthService.Utilities
{
    public static class TokenExpirationHelper
    {
        public static bool IsTokenExpired(TwitchToken token)
        {
            return DateTime.UtcNow >= token.CreatedAt.AddSeconds(token.ExpiresIn - 60);
        }

        public static void SetTokenCreationTime(TwitchToken token)
        {
            token.CreatedAt = DateTime.UtcNow;
        }
    }
}