using TwitchAuthService.Configurations;
using TwitchAuthService.Services;
using TwitchAuthService.Utilities;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.Configure<TwitchConfig>(builder.Configuration.GetSection("TwitchConfig"));

builder.Services.AddScoped<TwitchOAuthService>();
builder.Services.AddScoped<TwitchTokenRefresher>();
builder.Services.AddSingleton<TwitchTokenService>();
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
app.Run();
