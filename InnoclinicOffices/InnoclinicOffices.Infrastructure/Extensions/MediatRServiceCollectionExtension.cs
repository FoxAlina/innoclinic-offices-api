using FluentValidation;
using InnoclinicOffices.Application.Behavior;
using InnoclinicOffices.Application.UseCases.Behavior;
using InnoclinicOffices.Application.UseCases.Offices.Commands.CreateOffice;
using InnoclinicOffices.Application.UseCases.Offices.Queries.GetOfficesList;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace InnoclinicOffices.Infrastructure.Extensions;

public static class MediatRServiceCollectionExtension
{
    public static IServiceCollection AddMediatRComponents(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining(typeof(GetOfficesListQueryHandler)));
        serviceCollection.AddValidatorsFromAssemblyContaining(typeof(CreateOfficeCommandValidator));

        serviceCollection.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        serviceCollection.AddTransient(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehaviour<,>));

        return serviceCollection;
    }
}
