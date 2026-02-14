using ApexCharts;
using MudBlazor.Services;
using System.Reflection;

namespace Radsoft.DPLK.Front.App.Client;

public static class DependencyInjection
{
    public static IServiceCollection RegisterComponent(this IServiceCollection services)
    {
        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
        services.AddMudServices(config =>
        {
            config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.TopCenter;
            config.SnackbarConfiguration.ShowCloseIcon = true;
            config.SnackbarConfiguration.SnackbarVariant = Variant.Filled;
        });
        services.AddApexCharts();
        services.AddTransient<ITokenService, TokenService>();
        services.AddTransient<IBaseHttpRequestHelper, BaseHttpRequestHelper>();
        services.AddTransient<IHttpRequestHelper, HttpRequestHelper>();
        services.AddTransient<ITokenHttpRequestHelper, TokenHttpRequestHelper>();

        List<string> excludeServices = ["TokenService"];

        var appServices = Assembly
            .Load("Radsoft.DPLK.Front.App.Client")
            .GetTypes()
            .Where(s => s.Name.EndsWith("Service") && !excludeServices.Contains(s.Name) && s.IsInterface == false)
            .ToList();

        foreach (var appService in appServices)
        {
            services.AddTransient(appService.GetInterface($"I{appService.Name}"), appService);
        }
        return services;
    }
}
