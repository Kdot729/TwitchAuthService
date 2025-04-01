using TwitchAuthService.Configurations;
using TwitchAuthService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHttpClient();

builder.Services.AddSingleton<TwitchConfig>();
builder.Services.AddHttpClient<TwitchAuthenticateService>();
builder.Services.AddSingleton<TwitchTokenService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseRouting();
app.UseAuthorization();
app.MapControllers();
app.Run();
