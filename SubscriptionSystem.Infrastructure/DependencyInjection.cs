using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SubscriptionSystem.Domain.Interfaces.IServices;
using SubscriptionSystem.Infrastructure.Persistence;
using SubscriptionSystem.Infrastructure.Services.Implementation;

namespace SubscriptionSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var dbConn = configuration.GetConnectionString("DefaultConnection");

         services.AddDbContext<AppDbContext>(options =>
        options.UseMySql(dbConn, ServerVersion.AutoDetect(dbConn)));


        services.AddScoped<ISubscriptionsService, SubscriptionsService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddSingleton<ILog, Log>();

        return services;
    }
}
