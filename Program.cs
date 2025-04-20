namespace TwitchAuthService;

using Twitch.Shared.Configurations;
using Twitch.Shared.Repositories;
using TwitchAuthService.Repositories;
using TwitchAuthService.Services;
using TwitchAuthService.Utilities;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();

        builder.Services.Configure<TwitchConfig>(
            builder.Configuration.GetSection("TwitchConfig"));
        builder.Services.Configure<MongoConfig>(
            builder.Configuration.GetSection("MongoConfig"));

        builder.Services.AddSingleton<MongoClientProvider>();
        builder.Services.AddScoped<TwitchOAuthService>();
        builder.Services.AddScoped<TwitchTokenRefresher>();
        builder.Services.AddScoped<AccessTokenRetriever>();
        builder.Services.AddSingleton<TwitchTokenRepository>();
        builder.Services.AddSingleton<TwitchUrlBuilder>();
        builder.Services.AddHttpClient<HttpRequestProcessor>();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseRouting();
        app.UseAuthorization();
        app.MapControllers();

        await app.RunAsync();
    }
}