public interface IPropertyService
{
    Task<IEnumerable<PropertyDto>> SearchAsync(string city);
    Task CreateListingAsync(CreatePropertyDto dto, int ownerId);
    Task ApproveListingAsync(int propertyId);
}
