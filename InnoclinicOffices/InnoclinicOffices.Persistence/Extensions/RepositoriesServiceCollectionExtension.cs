using InnoclinicOffices.Application.Interfaces.Repositories;
using InnoclinicOffices.Persistence.Respositories;
using Microsoft.Extensions.DependencyInjection;

namespace InnoclinicOffices.Persistence.Extensions;

public static class RepositoriesServiceCollectionExtension
{
    public static IServiceCollection AddRepositories(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<IOfficeRepository, OfficeRepository>();
        serviceCollection.AddScoped<IUserRepository, UserRepository>();
        serviceCollection.AddScoped<IUserRoleRepository, UserRoleRepository>();

        return serviceCollection;
    }
}
