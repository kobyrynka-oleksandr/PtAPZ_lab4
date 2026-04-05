using Microsoft.Extensions.Caching.Memory;
using PtAPZ_lab4.Data.Entities;
using PtAPZ_lab4.Data.Repositories;

public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _repository;
    private readonly IMemoryCache _cache;

    public PropertyService(IPropertyRepository repository, IMemoryCache cache)
    {
        _repository = repository;
        _cache = cache;
    }

    public async Task<IEnumerable<PropertyDto>> SearchAsync(string city)
    {
        string cacheKey = $"search_{city.ToLower()}";

        if (!_cache.TryGetValue(cacheKey, out IEnumerable<PropertyDto> cachedResult))
        {
            var entities = await _repository.SearchPropertiesAsync(city);

            cachedResult = entities.Select(e => new PropertyDto
            {
                Id = e.Id,
                Title = e.Title,
                Price = e.Price
            });

            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));
            _cache.Set(cacheKey, cachedResult, cacheOptions);
        }

        return cachedResult;
    }

    public async Task CreateListingAsync(CreatePropertyDto dto, int ownerId)
    {
        var entity = new PropertyEntity
        {
            Title = dto.Title,
            City = dto.City,
            Price = dto.Price,
            OwnerId = ownerId,
            IsApproved = false
        };

        await _repository.AddPropertyAsync(entity);
    }

    public async Task ApproveListingAsync(int propertyId)
    {
        await _repository.ApprovePropertyAsync(propertyId);
    }
}