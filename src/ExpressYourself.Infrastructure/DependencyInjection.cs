using ExpressYourself.Application.UseCases;
using ExpressYourself.Infrastructure.Jobs;
using ExpressYourself.Application;
using ExpressYourself.Application.Abstractions;
using ExpressYourself.Infrastructure.Caching;
using ExpressYourself.Infrastructure.Ip2c;
using ExpressYourself.Infrastructure.Persistence.Commands;
using ExpressYourself.Infrastructure.Persistence.Queries;
using Microsoft.Extensions.DependencyInjection;
using MediatR;
using Quartz;

namespace ExpressYourself.Infrastructure;

public static class DependencyInjection
{

    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddSingleton<ICache, MemoryCacheStore>();
        services.AddSingleton<IIpCache, IpCache>();
        //added one time the caches for the countries 
        //services.AddSingleton<ICountryCache, CountryCache>();

        services.AddHttpClient<IIpSource, Ip2cLookup>(c =>
        {
            c.BaseAddress = new Uri("https://ip2c.org/");
        })
        .AddPolicyHandler(Ip2cResiliencePolicies.Combined()); // to policy retry mas

        
        services.AddScoped<ICountryReportReader, CountryReportReader>();   
        services.AddScoped<ICountryWriter, CountryWriter>();
        services.AddScoped<ICountryReader, CountryReader>();
        services.AddScoped<IIpPageReader, IpPageReader>(); // raw (χωρίς caching decorator)

        // country stores (refresh job)
        services.AddScoped<ICountryListReader, CountryListReader>();

        services.AddTransient<IRefreshIpsInfoUseCase, RefreshIpsInfoUseCase>();

        services.AddQuartz(q =>
        {
           var jobKey = new JobKey(nameof(RefreshIpsInfoQuartzJob));
           
           q.AddJob<RefreshIpsInfoQuartzJob>(opts => opts.WithIdentity(jobKey));
            
           q.AddTrigger(opts => opts
               .ForJob(jobKey)
               .WithIdentity($"{nameof(RefreshIpsInfoQuartzJob)}-trigger")
               .StartAt(DateTimeOffset.UtcNow.AddSeconds(15))
               .WithSimpleSchedule(x => x
                   .WithIntervalInSeconds(40)
                   .RepeatForever()
         ));

       });

       services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);


        return services;
    }
}