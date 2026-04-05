using Microsoft.EntityFrameworkCore;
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

        public async Task<IEnumerable<PropertyEntity>> SearchPropertiesAsync(string city)
        {
            return await _context.Properties
                .Where(p => p.City == city && p.IsApproved)
                .ToListAsync();
        }

        public async Task AddPropertyAsync(PropertyEntity property)
        {
            _context.Properties.Add(property);
            await _context.SaveChangesAsync();
        }

        public async Task ApprovePropertyAsync(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property != null)
            {
                property.IsApproved = true;
                await _context.SaveChangesAsync();
            }
        }
    }
}