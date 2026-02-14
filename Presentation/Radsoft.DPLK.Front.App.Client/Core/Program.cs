using BitzArt.Blazor.Auth.Client;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace Radsoft.DPLK.Front.App.Client;

internal class Program
{
    static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);

        builder.AddBlazorAuth();
        builder.Services.RegisterComponent();

        await builder.Build().RunAsync();
    }
}
