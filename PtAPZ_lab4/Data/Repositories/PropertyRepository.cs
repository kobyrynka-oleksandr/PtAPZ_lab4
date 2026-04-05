using Microsoft.EntityFrameworkCore;
using PtAPZ_lab4.Application.DTOs;
using PtAPZ_lab4.Data.Entities;

namespace PtAPZ_lab4.Data.Repositories
{
    public class PropertyRepository : IPropertyRepository
    {
        private readonly AppDbContext _context;

        public PropertyRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PropertyEntity>> SearchPropertiesAsync(SearchListingsQuery query)
        {
            var dbQuery = _context.Properties.Where(p => p.Status == "approved").AsQueryable();

            if (!string.IsNullOrEmpty(query.City))
                dbQuery = dbQuery.Where(p => p.City.ToLower() == query.City.ToLower());

            if (query.PriceMin.HasValue)
                dbQuery = dbQuery.Where(p => p.Price >= query.PriceMin.Value);

            if (query.PriceMax.HasValue)
                dbQuery = dbQuery.Where(p => p.Price <= query.PriceMax.Value);

            if (query.Rooms.HasValue)
                dbQuery = dbQuery.Where(p => p.Rooms == query.Rooms.Value);

            if (!string.IsNullOrEmpty(query.PropertyType))
                dbQuery = dbQuery.Where(p => p.PropertyType == query.PropertyType);

            int skip = (query.Page - 1) * query.Limit;

            return await dbQuery.Skip(skip).Take(query.Limit).ToListAsync();
        }

        public async Task AddPropertyAsync(PropertyEntity property)
        {
            _context.Properties.Add(property);
            await _context.SaveChangesAsync();
        }

        public async Task ApprovePropertyAsync(string id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property != null)
            {
                property.Status = "approved";
                await _context.SaveChangesAsync();
            }
        }
    }
}