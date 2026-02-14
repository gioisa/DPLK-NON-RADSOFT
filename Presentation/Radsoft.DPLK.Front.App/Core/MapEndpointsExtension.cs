using System.Reflection;

namespace Radsoft.DPLK.Front.App;

public static class MapEndpointsExtension
{
    public static IEndpointRouteBuilder MapLocalEndpoints(this IEndpointRouteBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.MapGet("/UrlApi", () =>
        {
            var config = builder.ServiceProvider.GetService<IConfiguration>();
            var apiUrl = config.GetValue<string>("APIUrl");
            return Results.Ok<string>(apiUrl);
        });

        builder.MapGet("/RenderMode", () =>
        {
            var config = builder.ServiceProvider.GetService<IConfiguration>();
            var apiUrl = config.GetValue<string>("RenderMode");
            return Results.Ok<string>(apiUrl);
        });

        builder.MapGet("/BuildDate", () =>
        {
            var config = builder.ServiceProvider.GetService<IConfiguration>();
            var assembly = Assembly.GetExecutingAssembly();
            var filePath = assembly.Location;
            var dotNetVersion = System.Environment.Version;
            var runtimeVersion = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription;
            var obj = new
            {
                DotNetVersion = dotNetVersion,
                RuntimeVersion = runtimeVersion,
                BaseUrlAPI = config.GetValue<string>("APIUrl"),
                BuildDate = System.IO.File.GetLastWriteTime(filePath).ToString("dd MMMM yyyy HH:mm:ss"),
                RenderMode = config.GetValue<string>("RenderMode"),
                HttpMode = config.GetValue<bool>("HttpMode")
            };
            return Results.Json(obj, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            });
        });

        return builder;
    }
}
