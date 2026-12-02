using AccesoDatos.Entidades;
using Microsoft.EntityFrameworkCore;

namespace AccesoDatos;

public class SegurosDbContext : DbContext
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Poliza> Polizas => Set<Poliza>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=seguros.db;Foreign Keys=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>().HasIndex(cliente => cliente.Dni).IsUnique();
        modelBuilder.Entity<Poliza>().HasIndex(poliza => poliza.Numero).IsUnique();

        modelBuilder.Entity<Poliza>()
            .HasOne(poliza => poliza.Cliente)
            .WithMany(cliente => cliente.Polizas)
            .HasForeignKey(poliza => poliza.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
