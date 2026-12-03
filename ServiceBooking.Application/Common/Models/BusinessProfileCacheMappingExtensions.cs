
using global::ServiceBooking.Domain.Entities;
using ServiceBooking.Application.Common.Models;
using ServiceBooking.Domain.Entities;


namespace ServiceBooking.Application.Common.Models;

    public static class BusinessProfileCacheMappingExtensions
{
    // --- 1. Entity -> Cache DTO ---
    public static BusinessProfileCacheDto ToCacheDto(this BusinessProfile entity)
    {
        return new BusinessProfileCacheDto
        {
            Id = entity.Id,
            Name = entity.Name,
            LogoUrl = entity.LogoUrl,
            Employees = entity.Employees.Select(e => new EmployeeCacheDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email
            }).ToList(),
            Categories = entity.ServiceCategories.Select(c => new ServiceCategoryCacheDto
            {
                Id = c.Id,
                Name = c.Name,
                Services = c.Services.Select(s => new ServiceCacheDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Price = s.Price,
                    DurationMinutes = s.Duration.TotalMinutes
                }).ToList()
            }).ToList()
        };
    }

    // --- 2. Cache DTO -> Domain Entity (Reconstitution) ---
    public static BusinessProfile ToDomain(this BusinessProfileCacheDto dto)
    {
        var employees = dto.Employees
            .Select(e => Employee.Reconstitute(e.Id, e.Name, e.Email));

        var categories = dto.Categories
            .Select(c => ServiceCategory.Reconstitute(
                c.Id,
                c.Name,
                c.Services.Select(s => Service.Reconstitute(s.Id, s.Name, s.Price, s.DurationMinutes))
            ));

        return BusinessProfile.Reconstitute(
            dto.Id,
            dto.Name,
            dto.LogoUrl,
            employees,
            categories
        );
    }
}