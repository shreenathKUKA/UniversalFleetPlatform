using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UFP.Modules.Licensing.Application;
using UFP.Modules.Licensing.Application.Abstractions;
using UFP.Modules.Licensing.Infrastructure.Licensing;
using UFP.Modules.Licensing.Infrastructure.Services;

namespace UFP.Modules.Licensing.Infrastructure.DependencyInjection;

public static class LicenseDI
{
    public static IServiceCollection AddLicensingModule(this IServiceCollection services, IConfiguration configuration)
    {
    

        services.AddSingleton<ILicenseProvider, LicenseProvider>();

        

        return services;
    }
}