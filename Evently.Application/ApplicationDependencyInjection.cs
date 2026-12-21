using Evently.Application.Behaviors;
using Evently.Application.Mappings.EventMapping;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Evently.Application;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);

            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddAutoMapper(
            cfg => { },
            typeof(EventMappingProfile).Assembly);

        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}