using Mapster;
using ServiceBooking.Application.Common.Models;
using ServiceBooking.Domain.Entities;
using ServiceBooking.Domain.ValueObjects;

namespace ServiceBooking.Infrastructure.Persistence.Mapping;

public static class MapsterConfig
{
    public static void RegisterMappings()
    {
        // 1. Value Object conversions
        TypeAdapterConfig<Email, string>.NewConfig()
            .MapWith(src => src.Value);

        TypeAdapterConfig<Duration, int>.NewConfig()
            .MapWith(src => src.TotalMinutes);

        // 2. Entity -> DTO (Mapster handles child collections automatically)
        TypeAdapterConfig<BusinessProfile, BusinessProfileCacheDto>.NewConfig();

        // 3. DTO -> Entity (Must invoke Domain Reconstitution/Factory)
        TypeAdapterConfig<BusinessProfileCacheDto, BusinessProfile>.NewConfig()
            .ConstructUsing(src => BusinessProfile.Reconstitute(
                src.Id,
                src.Name,
                src.LogoUrl,
                src.Employees.Adapt<IEnumerable<Employee>>(),       // <-- Adapt Employees list
                src.Categories.Adapt<IEnumerable<ServiceCategory>>() // <-- Adapt Categories list
            ));
    }
}