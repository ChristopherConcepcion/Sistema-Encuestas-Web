using Encuestas.Dominio.Entidades;

namespace Encuestas.Dominio.Interfaces;

public interface IServicioUsuario
{
    Task RegistrarAsync(Usuario usuario, string contrasena);
    Task<(string token, string rol)?> LoginAsync(string correo, string contrasena);

}

