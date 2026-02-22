using InnoclinicOffices.Application.UseCases.Offices.Queries.GetOfficesList;
using Microsoft.Extensions.DependencyInjection;

namespace InnoclinicOffices.Infrastructure.Extensions;

public static class MediatRServiceCollectionExtension
{
    public static IServiceCollection AddMediatRComponents(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining(typeof(GetOfficesListQueryHandler)));

        return serviceCollection;
    }
}
