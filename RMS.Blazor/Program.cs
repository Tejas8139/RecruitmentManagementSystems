using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using RMS.Blazor;
using RMS.Blazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");

builder.Services.AddScoped<AuthSession>();

builder.Services.AddTransient<AuthTokenHandler>();

builder.Services.AddScoped(sp =>
{
    var handler = sp.GetRequiredService<AuthTokenHandler>();

    handler.InnerHandler = new HttpClientHandler();

    return new HttpClient(handler)
    {
        BaseAddress = new Uri("https://localhost:7078/")
    };
});

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<JobApplicationService>();
builder.Services.AddScoped<ResumeService>();

await builder.Build().RunAsync();