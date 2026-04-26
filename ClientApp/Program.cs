using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ClientApp;
using ClientApp.Configuration;
using ClientApp.Services;
using Microsoft.Extensions.Options;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddOptions<BackendServiceSettings>()
    .BindConfiguration("BackendServiceSettings");

builder.Services.AddHttpClient("BackendClient",
    (sp, client) => { client.BaseAddress = sp.GetRequiredService<IOptions<BackendServiceSettings>>().Value.Url; });
builder.Services.AddScoped<BackendService>();

await builder.Build().RunAsync();