using Microsoft.EntityFrameworkCore;
using ApiBodegas.Models;

namespace ApiBodegas.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Bodega> Bodegas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bodega>().ToTable("bodegas");
        }
    }
}
