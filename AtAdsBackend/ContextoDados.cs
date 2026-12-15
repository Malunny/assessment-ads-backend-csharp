using AtAdsBackend.Modelos;
using Microsoft.EntityFrameworkCore;

namespace AtAdsBackend;

public class ContextoDados : DbContext
{
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Destino> Destinos { get; set; }
    public DbSet<Reserva> Reservas { get; set; }
    public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=banco.db");
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>()
            .HasKey(c => c.Id);
        modelBuilder.Entity<Cliente>()
            .Property(c => c.Id)
            .UseAutoincrement();
        
        modelBuilder.Entity<Destino>()
            .HasKey(c => c.Id);
        modelBuilder.Entity<Destino>()
            .Property(c => c.Id)
            .UseAutoincrement();
        
        modelBuilder.Entity<Reserva>()
            .HasKey(c => c.Id);
        modelBuilder.Entity<Reserva>()
            .Property(c => c.Id)
            .UseAutoincrement();
        
        modelBuilder.Entity<PacoteTuristico>()
            .HasKey(c => c.Id);
        modelBuilder.Entity<PacoteTuristico>()
            .Property(c => c.Id);
        
        base.OnModelCreating(modelBuilder);
    }
}