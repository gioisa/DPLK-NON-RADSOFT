using BitzArt.Blazor.Auth.Server;
using Radsoft.DPLK.Front.App.Client.Services;

namespace Radsoft.DPLK.Front.App;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var httpMode = builder.Configuration.GetValue<bool>("HttpMode");

        // Add services to the container.
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents(opt =>
            {
                opt.DetailedErrors = true;
            })
            .AddHubOptions(opt =>
            {
                opt.EnableDetailedErrors = true;
            })
            .AddInteractiveWebAssemblyComponents();

        builder.AddBlazorAuth<Radsoft.DPLK.Front.App.AuthenticationService>(config =>
        {
            config.DisableSecureCookieFlag = httpMode;
        });
        builder.Services.RegisterComponent();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseWebAssemblyDebugging();
        }
        else
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        app.UseAntiforgery();
        app.MapAuthEndpoints();
        app.MapLocalEndpoints();
        app.MapStaticAssets();
        app.MapRazorComponents<Components.App>()
            .AddInteractiveServerRenderMode()
            .AddInteractiveWebAssemblyRenderMode()
            .AddAdditionalAssemblies(typeof(Client._Imports).Assembly);

        app.Run();
    }
}
