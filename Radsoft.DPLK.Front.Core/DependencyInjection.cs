using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Radsoft.DPLK.Front.Core.Attributes;
using System.Reflection;
using WkHtmlToPdfDotNet.Contracts;
using WkHtmlToPdfDotNet;

namespace Radsoft.DPLK.Front.Core;

public static class DependencyInjection
{
    public static IServiceCollection RegisterCore(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IConverter>(new SynchronizedConverter(new PdfTools()));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.Configure<ApplicationConfig>(options => configuration.Bind(nameof(ApplicationConfig), options));

        var type = typeof(DependencyInjection);
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        services.AddMemoryCache();

        services.AddHttpClient();
        services.AddHttpClient<IHttpRequestHelper, HttpRequestHelper>();

        services.AddScoped<ITokenHelper, TokenHelper>();
        services.AddScoped<IPasswordHasherHelper, PasswordHasherHelper>();
        services.AddScoped<IValidateHelper, ValidateHelper>();
        services.AddScoped<IFluentEmailHelper, FluentEmailHelper>();
        services.AddScoped<ICompressHelper, CompressHelper>();
        services.AddScoped<ISchedulingService, SchedulingService>();
        return services;
    }
}
