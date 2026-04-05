using PtAPZ_lab4.Application.DTOs;
using PtAPZ_lab4.Data.Entities;

public interface IPropertyRepository
{
    Task<IEnumerable<PropertyEntity>> SearchPropertiesAsync(SearchListingsQuery query);
    Task AddPropertyAsync(PropertyEntity property);
    Task ApprovePropertyAsync(string id);
}