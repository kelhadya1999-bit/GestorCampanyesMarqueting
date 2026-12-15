using GestorCampanyesMarqueting.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace GestorCampanyesMarqueting.Data
{
    public class CampanyesDbContext(DbContextOptions<CampanyesDbContext> options) : DbContext(options)
    {
        public DbSet<Campanya> Campanyes => Set<Campanya>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Campanya>(campanya =>
            {
                campanya.HasKey(c => c.Id);
                campanya.Property(c => c.Nom).IsRequired();

                // Desa l'estat com a text ("Activa") i no com a número
                campanya.Property(c => c.Estat).HasConversion<string>();

                // SQLite no desa la zona horària: treballem sempre en UTC
                campanya.Property(c => c.DataInici).HasConversion(
                    d => d.ToUniversalTime(),
                    d => DateTime.SpecifyKind(d, DateTimeKind.Utc));
                campanya.Property(c => c.DataFi).HasConversion(
                    d => d.ToUniversalTime(),
                    d => DateTime.SpecifyKind(d, DateTimeKind.Utc));
            });
        }
    }
}
