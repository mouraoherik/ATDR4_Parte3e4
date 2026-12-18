using ATDR4_Parte3e4.Data.Configurations;
using ATDR4_Parte3e4.Models;
using Microsoft.EntityFrameworkCore;

namespace ATDR4_Parte3e4.Data;

public class ATDR4Context : DbContext
{
    public ATDR4Context(DbContextOptions<ATDR4Context> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>()
            .HasMany(c => c.Reservas);

        modelBuilder.Entity<PacoteTuristico>()
            .HasMany(c => c.Destinos);

        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.Cliente)
            .WithMany(c => c.Reservas)
            .HasForeignKey(r => r.ClienteId);

        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.PacoteTuristico);
        
        modelBuilder.ApplyConfiguration(new ClienteConfiguration());
        modelBuilder.ApplyConfiguration(new DestinoConfiguration());
        modelBuilder.ApplyConfiguration(new PacoteTuristicoConfiguration());
        modelBuilder.ApplyConfiguration(new ReservaConfiguration());
    }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Destino> Destinos { get; set; }
    public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }
    public DbSet<Reserva> Reservas { get; set; }
}