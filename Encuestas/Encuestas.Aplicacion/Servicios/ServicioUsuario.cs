using Encuestas.Aplicacion.Helpers;
using Encuestas.Dominio.Entidades;
using Encuestas.Dominio.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace Encuestas.Aplicacion.Servicios;

public class ServicioUsuario : IServicioUsuario
{
    private readonly IRepositorioUsuario _repo;
    
    private readonly JwtTokenGenerator _jwt;

    public ServicioUsuario(IRepositorioUsuario repo, JwtTokenGenerator jwt)
    {
        _repo = repo;
        _jwt = jwt;
    }

    public async Task RegistrarAsync(Usuario usuario, string contrasena)
    {
        usuario.ContrasenaHash = Hash(contrasena);
        await _repo.AgregarAsync(usuario);
        await _repo.GuardarCambiosAsync();
    }

    public async Task<(string token, string rol)?> LoginAsync(string correo, string contrasena)
    {
        var user = await _repo.ObtenerPorCorreoAsync(correo);
        if (user == null || user.ContrasenaHash != Hash(contrasena))
            return null;

        var token = _jwt.GenerarToken(user);
        return (token, user.Rol);
    }



    private string Hash(string input)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(input);
        return Convert.ToBase64String(sha.ComputeHash(bytes));
    }
}


