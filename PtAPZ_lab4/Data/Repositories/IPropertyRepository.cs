using PtAPZ_lab4.Data.Entities;

namespace PtAPZ_lab4.Data.Repositories
{
    public interface IPropertyRepository
    {
        Task<IEnumerable<PropertyEntity>> SearchPropertiesAsync(string city);
        Task AddPropertyAsync(PropertyEntity property);
        Task ApprovePropertyAsync(int id);
    }
}
