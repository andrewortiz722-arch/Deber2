using Deber2.Models;
using Microsoft.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore;
using Deber2.Models;

namespace Deber2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Vehiculo> Vehiculos { get; set; }

        public DbSet<TipoMantenimiento> TiposMantenimiento { get; set; }

        public DbSet<Mantenimiento> Mantenimientos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Vehiculo>()
                .HasIndex(v => v.Placa)
                .IsUnique();

            modelBuilder.Entity<Mantenimiento>()
                .HasOne(m => m.Vehiculo)
                .WithMany(v => v.Mantenimientos)
                .HasForeignKey(m => m.IdVehiculo);

            modelBuilder.Entity<Mantenimiento>()
                .HasOne(m => m.TipoMantenimiento)
                .WithMany(t => t.Mantenimientos)
                .HasForeignKey(m => m.IdTipoMantenimiento);
        }
    }
}