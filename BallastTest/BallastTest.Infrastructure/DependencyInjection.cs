using BallastTest.Domain.Ballast;
using BallastTest.Infrastructure.Persistence;
using BallastTest.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BallastTest.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IBallastRecordRepository, BallastRecordRepository>();
        services.AddScoped<IPublisher, DomainEventPublisher>();

        return services;
    }
}
