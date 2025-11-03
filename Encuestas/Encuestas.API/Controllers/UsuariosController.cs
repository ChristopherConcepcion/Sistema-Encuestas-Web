using Encuestas.Dominio.Entidades;
using Encuestas.Dominio.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;


namespace Encuestas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly IServicioUsuario _servicio;

    public UsuariosController(IServicioUsuario servicio)
    {
        _servicio = servicio;
    }

    //  Registro
    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([FromBody] UsuarioRegistroDTO dto)
    {
        var usuario = new Usuario
        {
            Correo = dto.Correo,
            Rol = dto.Rol
        };

        await _servicio.RegistrarAsync(usuario, dto.Contrasena);
        return Ok("Usuario registrado correctamente");
    }

    //  Login y generación del token
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UsuarioLoginDTO dto)
    {
        try
        {
            var resultado = await _servicio.LoginAsync(dto.Correo, dto.Contrasena);
            if (resultado == null) return Unauthorized();

            var (token, rol) = resultado.Value;


            return Ok(new
            {
                token,
                rol,
                tipo = "Bearer",
                mensaje = "Copia este token y pégalo en el botón Authorize"
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR >>>>>>>>>>");
            Console.WriteLine(ex.Message);
            return StatusCode(500, new { error = ex.Message });
        }
    }


    //  Ruta protegida por rol "Administrador"
    [HttpGet("protegido")]
    [Authorize(Roles = "Administrador")]
    public IActionResult RutaProtegida()
    {
        return Ok("✅ Acceso permitido. Eres un administrador.");
    }
}

// DTOs usados para registro y login
public record UsuarioRegistroDTO(string Correo, string Contrasena, string Rol);
public record UsuarioLoginDTO(string Correo, string Contrasena);

