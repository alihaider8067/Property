using Property.Application.Contract.Identity;
using Property.Application.Models;
using Property.Identity.Services;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Property.Identity;

public static class IdentityServiceRegistration
{
    public static IServiceCollection ConfigureIdentityServices(
       this IServiceCollection services,
       IConfiguration configuration)
    {
        // JWT Settings
        services.Configure<JwtSetting>(
            configuration.GetSection("JwtSettings"));

        // Database Connection
        var connectionString =
            configuration.GetConnectionString("PropertyIdentity")
            ?? throw new InvalidOperationException(
               "ConnectionStrings:PropertyIdentity is missing.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                connectionString,
                sql => sql.MigrationsAssembly(
                    typeof(ApplicationDbContext).Assembly.GetName().Name)));

        // ASP.NET Core Identity
        services.AddIdentityCore<ApplicationUser>(o =>
        {
            o.Password.RequiredLength = 8;
            o.User.RequireUniqueEmail = true;
        })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        // Dependency Injection
        services.AddScoped<IAuthService, AuthService>();


        return services;
    }

   
}
