using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Web;
using Ankany.Client;
using Ankany.Application.Services.Interfaces;
using Ankany.Client.Services;
using Ankany.Client.Providers;
using Ankany.Client.Handlers;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
builder.Services.AddTransient<JwtAuthorizationMessageHandler>();

builder.Services.AddScoped(sp => {
    var handler = sp.GetRequiredService<JwtAuthorizationMessageHandler>();
    handler.InnerHandler = new HttpClientHandler();
    return new HttpClient(handler) { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };
});

builder.Services.AddScoped<IIdentityService, ClientIdentityService>();
builder.Services.AddScoped<IStatsService, ClientStatsService>();
builder.Services.AddScoped<ISalleService, ClientSalleService>();
builder.Services.AddScoped<IReservationService, ClientReservationService>();
builder.Services.AddScoped<ICurrentUserService, ClientCurrentUserService>();

await builder.Build().RunAsync();
