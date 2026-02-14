using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data;

public static class DependencyInjection
{
    public static IServiceCollection RegisterData(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDBContext>(x =>
            x.UseSqlServer(configuration.GetConnectionString("MainConnection"), option =>
            {
                option.EnableRetryOnFailure(5, TimeSpan.FromSeconds(30), null);
                option.CommandTimeout(3600);
                option.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
            }));
        services.AddScoped(typeof(IUnitOfWork<>), typeof(UnitOfWork<>));
        return services;
    }
}
