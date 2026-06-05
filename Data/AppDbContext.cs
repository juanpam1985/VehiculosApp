using Microsoft.EntityFrameworkCore;
using VehiculosApp.Models;

namespace VehiculosApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Marca> Marcas { get; set; }
    public DbSet<Vehiculo> Vehiculos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Relación uno a muchos:
        // Una Marca tiene muchos Vehículos.
        // Un Vehículo pertenece a una Marca mediante MarcaId.
        modelBuilder.Entity<Marca>()
            .HasMany(m => m.Vehiculos)
            .WithOne(v => v.Marca)
            .HasForeignKey(v => v.MarcaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
