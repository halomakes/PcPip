using Microsoft.AspNetCore.Components.Web;
using BlazorDesktop.Hosting;
using PcPip.Components;

var builder = BlazorDesktopHostBuilder.CreateDefault(args);

builder.Services.AddLucideIcons();

builder.Window
    .UseWidth(1280)
    .UseHeight(1024)
    .UseResizable(false)
    .UseFrame(false);

builder.RootComponents.Add<Routes>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

if (builder.HostEnvironment.IsDevelopment())
{
    builder.UseDeveloperTools();
}

await builder.Build().RunAsync();