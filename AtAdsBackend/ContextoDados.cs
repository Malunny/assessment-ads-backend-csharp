using AtAdsBackend.Modelos;
using Microsoft.EntityFrameworkCore;

namespace AtAdsBackend;

public class ContextoDados : DbContext
{
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Destino> Destinos { get; set; }
    public DbSet<Reserva> Reservas { get; set; }
    public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=banco.db");
        optionsBuilder.UseSeeding((context, _) =>
        {
            var destinos = new List<Destino>
            {
                new Destino { Id = 1, Nome = "Cabo Frio", Pais = "Brasil" },
                new Destino { Id = 2, Nome = "Arraial do Cabo", Pais = "Brasil" },
                new Destino { Id = 3, Nome = "Buzios", Pais = "Brasil" },
                new Destino { Id = 4, Nome = "São Pedro da Aldeia", Pais = "Brasil" },
                new Destino { Id = 5, Nome = "Iguaba Grande", Pais = "Brasil" },
            };

            var pacotesTuristicos = new List<PacoteTuristico>
            {
                new PacoteTuristico
                {
                    Id = 1,
                    CapacidadeMaxima = 20,
                    DataInicio = new DateTime(2027, 01, 2),
                    Destinos = destinos,
                    Preco = 1000M,
                    Titulo = "Passeio de Barco Completo da Região dos Lagos"
                },
                
                new PacoteTuristico
                {
                    Id = 2,
                    CapacidadeMaxima = 30,
                    DataInicio = new DateTime(2027, 01, 3),
                    Destinos = destinos.TakeWhile(destino => destino.Id <= 3).ToList(),
                    Preco = 700M,
                    Titulo = "Passeio de Barco das Melhores Praias da Região dos Lagos"
                }
            };
            
            context.Set<Destino>().AddRange(destinos);
            context.Set<PacoteTuristico>().AddRange(pacotesTuristicos);

            if (!context.Set<Usuario>().Any())
            {
                context.Set<Usuario>().AddRange(
                    new Usuario
                    {
                        Id = 1,
                        Nome = "Ana Trabalhadora",
                        Email = "ana.trabalhadora@kiki.com",
                        Senha = "Kiki123!",
                        Perfil = "Trabalhador"
                    },
                    new Usuario
                    {
                        Id = 2,
                        Nome = "Bruno Trabalhador",
                        Email = "bruno.trabalhador@kiki.com",
                        Senha = "Kiki456!",
                        Perfil = "Trabalhador"
                    });
            }

            context.SaveChanges();
        });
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

        modelBuilder.Entity<Usuario>()
            .HasKey(usuario => usuario.Id);
        modelBuilder.Entity<Usuario>()
            .Property(usuario => usuario.Id)
            .UseAutoincrement();
        modelBuilder.Entity<Usuario>()
            .HasIndex(usuario => usuario.Email)
            .IsUnique();

        modelBuilder.Entity<Destino>()
            .HasMany(destino => destino.PacoteTuristicos)
            .WithMany(pacote => pacote.Destinos);

        modelBuilder.Entity<Cliente>()
            .HasMany(cliente => cliente.Reservas)
            .WithOne(reserva => reserva.Cliente);
        
        modelBuilder.Entity<Reserva>()
            .HasOne(reserva => reserva.PacoteTuristico)
            .WithMany(pacote => pacote.Reservas);
        
        base.OnModelCreating(modelBuilder);
    }
}