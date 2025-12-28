using EMS.UI;
using EMS.UI.Auth;
using EMS.UI.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Configuration.AddJsonFile(
    "appsettings.json",
    optional: false,
    reloadOnChange: true
);

builder.Services.AddScoped(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();

    return new HttpClient
    {
        BaseAddress = new Uri(config["ApiBaseUrl"])
    };
});
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
builder.Services.AddScoped<LocalStorageService>();
builder.Services.AddScoped<AuthStateInitializer>();

await builder.Build().RunAsync();
