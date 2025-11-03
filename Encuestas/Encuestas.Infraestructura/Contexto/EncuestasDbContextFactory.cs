using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Encuestas.Infraestructura.Contexto;

public class EncuestasDbContextFactory : IDesignTimeDbContextFactory<EncuestasDbContext>
{
    public EncuestasDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<EncuestasDbContext>();
        optionsBuilder.UseSqlServer("Server=LAPTOP-RF33CQO0;Database=EncuestasDB;Trusted_Connection=True;TrustServerCertificate=True");

        return new EncuestasDbContext(optionsBuilder.Options);
    }
}
