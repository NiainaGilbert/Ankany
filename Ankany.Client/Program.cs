using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Web;
using Ankany.Client;
using Ankany.Application.Services.Interfaces;
using Ankany.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<IIdentityService, ClientIdentityService>();
builder.Services.AddScoped<IStatsService, ClientStatsService>();
builder.Services.AddScoped<ISalleService, ClientSalleService>();
builder.Services.AddScoped<IReservationService, ClientReservationService>();
builder.Services.AddScoped<ICurrentUserService, ClientCurrentUserService>();

await builder.Build().RunAsync();
