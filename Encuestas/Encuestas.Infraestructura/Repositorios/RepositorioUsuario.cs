using Encuestas.Dominio.Entidades;
using Encuestas.Dominio.Interfaces;
using Encuestas.Infraestructura.Contexto;
using Microsoft.EntityFrameworkCore;

namespace Encuestas.Infraestructura.Repositorios;

public class RepositorioUsuario : IRepositorioUsuario
{
    private readonly EncuestasDbContext _context;

    public RepositorioUsuario(EncuestasDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> ObtenerPorCorreoAsync(string correo)
    {
        return await _context.Usuarios.FirstOrDefaultAsync(u => u.Correo == correo);
    }

    public async Task AgregarAsync(Usuario usuario)
    {
        await _context.Usuarios.AddAsync(usuario);
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }
}
