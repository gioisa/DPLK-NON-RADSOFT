using EntityFrameworkCore.Scaffolding.Handlebars.Internal;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;

namespace Radsoft.DPLK.Front.Data.CodeTemplates.CodeGenerator;

internal class ScaffoldingDesignTimeServices : IDesignTimeServices
{
    [ExcludeFromCodeCoverage]
    public void ConfigureDesignTimeServices(IServiceCollection services)
    {
        //System.Diagnostics.Debugger.Launch();

        services.AddHandlebarsScaffolding();
        #pragma warning disable EF1001 // Rethrow to preserve stack details
        services.AddSingleton<ICSharpDbContextGenerator, CodeGenerator>();
        #pragma warning restore EF1001 // Rethrow to preserve stack details
    }
}
