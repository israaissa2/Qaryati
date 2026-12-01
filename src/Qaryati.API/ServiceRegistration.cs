using Qaryati.Application.DTOs;
using Qaryati.Application.Interfaces;
using Qaryati.Application.Services;

namespace Qaryati.API;

public static class ServiceRegistration
{
    public static IServiceCollection AddQaryatiServices(
        this IServiceCollection services)
    {
        services.AddScoped<AuditWriter>();
        services.AddScoped<GeocodingService>();
        services.AddScoped<AuditQueryService>();

        services.AddScoped<IVillageService, VillageService>();

        services.AddScoped<
            IGovernorateService, GovernorateService>();

        services.AddScoped<ISourceService, SourceService>();

        services.AddScoped<
            IVillageRecordService<
                PopulationRecordDto,
                CreatePopulationRecordRequest,
                UpdatePopulationRecordRequest>,
            PopulationService>();

        services.AddScoped<
            IVillageRecordService<
                VillageNameDto,
                CreateVillageNameRequest,
                UpdateVillageNameRequest>,
            VillageNameService>();

        services.AddScoped<
            IVillageRecordService<
                KnowledgeEntryDto,
                CreateKnowledgeEntryRequest,
                UpdateKnowledgeEntryRequest>,
            KnowledgeEntryService>();

        services.AddScoped<
            IVillageRecordService<
                NearbyPlaceDto,
                CreateNearbyPlaceRequest,
                UpdateNearbyPlaceRequest>,
            NearbyPlaceService>();

        return services;
    }
}

