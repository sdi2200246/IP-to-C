using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Behaviors;
using ExpressYourself.Application.Caching;
using ExpressYourself.Application.Services;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace ExpressYourself.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(new CacheOptions());   // μετακομίζει εδώ (Application type)

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));   // κόβει bad input
        });

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<IIpBatchRefresher , IpBatchRefresher>(); 


        return services;
    }
}