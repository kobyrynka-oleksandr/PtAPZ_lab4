using Microsoft.EntityFrameworkCore;
using PtAPZ_lab4.Data.Entities;

namespace PtAPZ_lab4.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<PropertyEntity> Properties { get; set; }
        public DbSet<UserEntity> Users { get; set; }
    }
}