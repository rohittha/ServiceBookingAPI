using Mapster;
using ServiceBooking.Application.Common.Interfaces;
using ServiceBooking.Application.Common.Models;
using ServiceBooking.Domain.Entities;

namespace ServiceBooking.Infrastructure.Persistence.Repositories;

public class CachedBusinessProfileRepository : IBusinessProfileRepository
{
    private readonly BusinessProfileRepository _innerRepository;
    private readonly ICacheService _cache;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(60);

    public CachedBusinessProfileRepository(
        BusinessProfileRepository innerRepository,
        ICacheService cache)
    {
        _innerRepository = innerRepository;
        _cache = cache;
    }

    public async Task<BusinessProfile?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"business-profile:{id}";

        // 1. Fetch from Redis
        var cachedDto = await _cache.GetAsync<BusinessProfileCacheDto>(cacheKey, cancellationToken);
        if (cachedDto != null)
        {
            // Explicit, fast, type-safe conversion
            return cachedDto.ToDomain();
        }

        // 2. Fetch from Cosmos DB on cache miss
        var profile = await _innerRepository.GetByIdAsync(id, cancellationToken);

        // 3. Save to Redis
        if (profile != null)
        {
            await _cache.SetAsync(cacheKey, profile.ToCacheDto(), CacheDuration, cancellationToken);
        }


        return profile;
    }

    public async Task UpdateAsync(BusinessProfile profile, CancellationToken cancellationToken = default)
    {
        await _innerRepository.UpdateAsync(profile, cancellationToken);

        // Cache Invalidation: Evict stale data on update
        var cacheKey = $"business-profile:{profile.Id}";
        await _cache.RemoveAsync(cacheKey, cancellationToken);
    }
}