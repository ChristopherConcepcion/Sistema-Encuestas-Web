using Encuestas.Dominio.Entidades;

namespace Encuestas.Dominio.Interfaces;

public interface IRepositorioUsuario
{
    Task<Usuario?> ObtenerPorCorreoAsync(string correo);
    Task AgregarAsync(Usuario usuario);
    Task GuardarCambiosAsync();
}
