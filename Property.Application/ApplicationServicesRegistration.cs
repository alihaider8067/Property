using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Property.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection ConfigureApplicationServices(
        this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(
                Assembly.GetExecutingAssembly()));

        return services;
    }
}