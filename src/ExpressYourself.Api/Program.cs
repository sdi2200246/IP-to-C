using ExpressYourself.Api.Middleware;
using ExpressYourself.Application;
using ExpressYourself.Infrastructure;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using NLog.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();                      
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

var connectionString = builder.Configuration.GetConnectionString("Connection")
    ?? throw new InvalidOperationException("Connection String Connections is not configured.");

builder.Services.AddDbContext<ExpressYourselfDbContext>(opt =>
    opt.UseSqlServer(connectionString));


builder.Host.UseServiceProviderFactory(
new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(
    containerBuilder =>{containerBuilder.RegisterModule<InfrastructureModule>();
    });


// NLog is the only log output; its rules are in nlog.config.
builder.Logging.ClearProviders();
builder.Host.UseNLog();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opt =>
        opt.SwaggerEndpoint("/openapi/v1.json", "ExpressYourself API"));
}

// First in the pipeline, so error logs from the exception handler are inside its scope.
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();    

app.MapControllers();                                 

app.Run();

public partial class Program;