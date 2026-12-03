using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBooking.Application.Common.Models;

public record BusinessProfileCacheDto
{
    public string Id { get; init; } = null!;
    public string Name { get; init; } = null!;
    public string? LogoUrl { get; init; }
    public List<EmployeeCacheDto> Employees { get; init; } = new();
    public List<ServiceCategoryCacheDto> Categories { get; init; } = new();
}

public record EmployeeCacheDto
{
    public string Id { get; init; } = null!;
    public string Name { get; init; } = null!;
    public string? Email { get; init; }
}

public record ServiceCategoryCacheDto
{
    public string Id { get; init; } = null!;
    public string Name { get; init; } = null!;
    public List<ServiceCacheDto> Services { get; init; } = new();
}

public record ServiceCacheDto
{
    public string Id { get; init; } = null!;
    public string Name { get; init; } = null!;
    public decimal Price { get; init; }
    public int DurationMinutes { get; init; }
}