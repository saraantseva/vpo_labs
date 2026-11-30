using Blogers.Persistense.Data;
using Blogers.Persistense.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Blogers.Persistense;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        return services;
    }

    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        DbContextOptions options)
    {
        services.AddPersistence();

        services.AddScoped<AppDbContext>(provider =>
            new AppDbContext((DbContextOptions<AppDbContext>)options));

        return services;
    }
}