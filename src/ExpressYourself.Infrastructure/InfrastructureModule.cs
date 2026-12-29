using Autofac;
using ExpressYourself.Application.Abstractions;
using ExpressYourself.Infrastructure.Caching;
using ExpressYourself.Infrastructure.Persistence;
using ExpressYourself.Infrastructure.Persistence.Commands;
using ExpressYourself.Infrastructure.Persistence.Queries;

namespace ExpressYourself.Infrastructure;

public class InfrastructureModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<CountryCache>()
               .As<ICountryCache>()
               .SingleInstance();

        builder.RegisterType<IpReader>()
               .As<IIpReader>()
               .InstancePerLifetimeScope();
        builder.RegisterDecorator<CachedIpReader, IIpReader>();

        builder.RegisterType<IpWriter>()
               .As<IIpWriter>()
               .InstancePerLifetimeScope();
        builder.RegisterDecorator<CachedIpWriter, IIpWriter>();

        builder.RegisterType<CountryWriter>()
                .As<ICountryWriter>()
                .InstancePerLifetimeScope();
        builder.RegisterDecorator<CachedCountryWriter, ICountryWriter>();

        builder.RegisterType<CountryReader>()
                .As<ICountryReader>()
                .InstancePerLifetimeScope();
        builder.RegisterDecorator<CachedCountryReader, ICountryReader>();

        builder.RegisterType<CountryBatchWriter>()
               .As<ICountryBatchWriter>()
               .InstancePerLifetimeScope();
        builder.RegisterDecorator<CachedCountryBatchWriter, ICountryBatchWriter>();

        builder.RegisterType<IpBatchWriter>()
               .As<IIpBatchWriter>()
               .InstancePerLifetimeScope();
       builder.RegisterDecorator<CachedIpBatchWriter, IIpBatchWriter>();
    }
}