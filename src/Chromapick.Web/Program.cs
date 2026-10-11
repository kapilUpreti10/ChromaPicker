using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Chromapick.Core.Interfaces;
using Chromapick.Web;
using Chromapick.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<IColorPickerProvider, BrowserColorPickerProvider>();
builder.Services.AddScoped<IClipboardService, BrowserClipboardService>();
builder.Services.AddScoped<IStorageService, BrowserStorageService>();

await builder.Build().RunAsync();
