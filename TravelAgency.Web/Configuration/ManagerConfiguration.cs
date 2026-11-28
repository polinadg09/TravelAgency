using TravelAgency.Web.Exceptions;
using TravelAgency.Web.Managers;

namespace TravelAgency.Web.Configuration;

public static class ManagerConfiguration
{
    public static IServiceCollection AddManagers(this IServiceCollection services)
    {
        services.AddScoped<UserManager>();

        return services;
    }

    public static IServiceCollection AddExceptionHandling(this IServiceCollection services)
    {
        services.AddExceptionHandler<BusinessExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}
