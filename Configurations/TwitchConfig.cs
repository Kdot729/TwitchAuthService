
namespace TwitchAuthService.Configurations
{
    public class TwitchConfig
    {
        public string ClientId { get; }
        public string ClientSecret { get; }
        public string RedirectUri { get; }

        public TwitchConfig(IConfiguration config)
        {
            ClientId = config["Twitch:ClientId"] ?? throw new ArgumentNullException(nameof(ClientId));
            ClientSecret = config["Twitch:ClientSecret"] ?? throw new ArgumentNullException(nameof(ClientSecret));
            RedirectUri = config["Twitch:RedirectUri"] ?? throw new ArgumentNullException(nameof(RedirectUri));
        }
    }
}
