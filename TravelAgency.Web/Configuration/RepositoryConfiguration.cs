using TravelAgency.Infrastructure.Repositories;

namespace TravelAgency.Web.Configuration;

public static class RepositoryConfiguration
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(Repository<>)); // общий репозиторий для любой сущности
        services.AddScoped<UserRepository>();

        return services;
    }
}
