using PtAPZ_lab4.Application.DTOs;

public interface IPropertyService
{
    Task<IEnumerable<PropertyDto>> SearchAsync(SearchListingsQuery query);
    Task<string> CreateListingAsync(CreateListingDto dto, int ownerId);
    Task ApproveListingAsync(string propertyId);
}