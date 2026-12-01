using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Qaryati.Application.Interfaces;
using Qaryati.Application.Services;
using Qaryati.Domain.Entities;
using Qaryati.Infrastructure.Persistence;
using Qaryati.Infrastructure.Persistence.Repositories;

namespace Qaryati.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddQaryatiPersistence(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<QaryatiDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped(
            typeof(IRepository<>),
            typeof(EfRepository<>));

        services.AddScoped(
            typeof(IVillageRecordRepository<>),
            typeof(VillageRecordRepository<>));

        services.AddScoped<IVillageRepository, VillageRepository>();

        services.AddScoped<IPopulationRepository, PopulationRepository>();

        services.AddScoped<IVillageRecordRepository<PopulationRecord>>(
            provider => provider.GetRequiredService<IPopulationRepository>());

        services.AddScoped<IAuditRepository, AuditRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
