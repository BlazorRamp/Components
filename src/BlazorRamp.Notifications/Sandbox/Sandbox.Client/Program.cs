using BlazorRamp.Core.Common.Extensions;
using BlazorRamp.Notifications.Common.Extensions;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddBlazorRampNotificationsService();
builder.Services.AddBlazorRampCore();
await builder.Build().RunAsync();
