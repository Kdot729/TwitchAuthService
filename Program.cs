using TwitchAuthService.Configurations;
using TwitchAuthService.Services;
using TwitchAuthService.Utilities;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHttpClient();

builder.Services.AddSingleton<TwitchConfig>();
builder.Services.AddHttpClient<TwitchOAuthService>();
builder.Services.AddSingleton<TwitchTokenService>();
builder.Services.AddSingleton<TwitchUrlBuilder>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseRouting();
app.UseAuthorization();
app.MapControllers();
app.Run();
