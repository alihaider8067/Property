

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Property.Application.Contract.Persistence;
using Property.Persistence.Repositories;


namespace Property.Persistence;

public static class PersistenceServicesRegister
{
 

    public static IServiceCollection AddPersistenceServices(
 
        this IServiceCollection services, IConfiguration configuration)
    {
            services.AddDbContext<PropertyDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("GymProConnectionString")));

           
         
            services.AddScoped<IPropertyRepository, PropertyRepository>();

            return services;
    }
}
