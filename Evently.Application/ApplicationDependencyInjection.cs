using AutoMapper;
using Evently.Application.Mappings;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Evently.Application;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        services.AddAutoMapper(
            cfg => { },
            typeof(EventMappingProfile).Assembly

        );
        services.AddValidatorsFromAssembly(
     Assembly.GetExecutingAssembly());
        return services;
    }
}