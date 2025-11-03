using Encuestas.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Encuestas.Infraestructura.Contexto;

public class EncuestasDbContext : DbContext
{
    public EncuestasDbContext(DbContextOptions<EncuestasDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios { get; set; } = null!;
    public DbSet<Encuesta> Encuestas { get; set; } = null!;
    public DbSet<Pregunta> Preguntas { get; set; } = null!;
    public DbSet<Respuesta> Respuestas { get; set; } = null!;
    public DbSet<OpcionRespuesta> OpcionesRespuesta { get; set; } = null!;




    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>().ToTable("Usuarios");
        modelBuilder.Entity<Encuesta>().ToTable("Encuestas");
        modelBuilder.Entity<Pregunta>().ToTable("Preguntas");
        modelBuilder.Entity<Respuesta>().ToTable("Respuestas");
        modelBuilder.Entity<OpcionRespuesta>().ToTable("OpcionesRespuesta");


    }

}
