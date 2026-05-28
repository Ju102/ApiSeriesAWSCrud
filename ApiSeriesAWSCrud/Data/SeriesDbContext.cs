using ApiSeriesAWSCrud.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiSeriesAWSCrud.Data
{
    public class SeriesDbContext : DbContext
    {
        public SeriesDbContext(DbContextOptions<SeriesDbContext> options) : base(options) { }
        public DbSet<Serie> Series { get; set; }
    }
}
