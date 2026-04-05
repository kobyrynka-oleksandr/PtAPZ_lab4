using Microsoft.Extensions.Caching.Memory;
using PtAPZ_lab4.Application.DTOs;
using PtAPZ_lab4.Data.Entities;

public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _repository;
    private readonly IMemoryCache _cache;

    public PropertyService(IPropertyRepository repository, IMemoryCache cache)
    {
        _repository = repository;
        _cache = cache;
    }

    public async Task<IEnumerable<PropertyDto>> SearchAsync(SearchListingsQuery query)
    {
        string cacheKey = $"search_{query.City}_{query.PriceMin}_{query.PriceMax}_{query.Rooms}_{query.Page}";

        if (!_cache.TryGetValue(cacheKey, out IEnumerable<PropertyDto> cachedResult))
        {
            var entities = await _repository.SearchPropertiesAsync(query);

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

    public async Task<string> CreateListingAsync(CreateListingDto dto, int ownerId)
    {
        string newId = "lst_" + Guid.NewGuid().ToString().Substring(0, 6);

        var entity = new PropertyEntity
        {
            Id = newId,
            Title = dto.Title,
            Description = dto.Description,
            PropertyType = dto.PropertyType,
            City = dto.Address.City,
            Price = dto.Price,
            Area = dto.Area,
            Rooms = dto.Rooms,
            OwnerId = ownerId,
            Status = "pending"
        };

        await _repository.AddPropertyAsync(entity);

        return newId;
    }

    public async Task ApproveListingAsync(string propertyId)
    {
        await _repository.ApprovePropertyAsync(propertyId);
    }
}