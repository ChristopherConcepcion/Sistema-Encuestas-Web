using Encuestas.Aplicacion.Servicios;
using Encuestas.Dominio.Entidades;
using Encuestas.Dominio.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Encuestas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EncuestasController : ControllerBase
{
    private readonly ServicioEncuesta _servicio;
    private readonly IRepositorioUsuario _repoUsuarios;

    public EncuestasController(
    ServicioEncuesta servicio,
    IRepositorioUsuario repoUsuarios)
    {
        _servicio = servicio;
        _repoUsuarios = repoUsuarios;
    }

    // Listar todas (público o autenticado)
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var encuestas = await _servicio.ListarAsync();
        return Ok(encuestas);
    }

    // Obtener por ID
    [HttpGet("{id}")]
    public async Task<IActionResult> Obtener(int id)
    {
        var encuesta = await _servicio.ObtenerAsync(id);
        if (encuesta == null) return NotFound();
        return Ok(encuesta);
    }

    // Crear (solo Administrador)
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Crear([FromBody] EncuestaCrearDTO dto, [FromServices] IRepositorioUsuario repoUsuarios)
    {
        // Recuperar el correo desde el token
        var correo = User.Identity?.Name;

        if (correo == null) return Unauthorized("Token inválido");

        var usuario = await repoUsuarios.ObtenerPorCorreoAsync(correo);

        if (usuario == null) return Unauthorized("Usuario no encontrado");

        var encuesta = new Encuesta
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            EsPublica = dto.EsPublica,
            FechaExpiracion = dto.FechaExpiracion,
            UsuarioId = usuario.Id
        };

        await _servicio.CrearAsync(encuesta);
        return Ok(new
        {
            Id = encuesta.Id,
            Mensaje = "Encuesta creada correctamente"
        });

    }

    [HttpGet("respondidas")]
    [Authorize(Roles = "Usuario")]
    public async Task<IActionResult> EncuestasRespondidas()
    {
        var correo = User.Identity?.Name;
        if (correo == null) return Unauthorized();

        var usuario = await _repoUsuarios.ObtenerPorCorreoAsync(correo);
        if (usuario == null) return Unauthorized();

        var respondidas = await _servicio.ObtenerEncuestasRespondidasAsync(usuario.Id);
        return Ok(respondidas);
    }



    // Editar (solo Administrador)
    [HttpPut("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Editar(int id, [FromBody] Encuesta encuesta)
    {
        encuesta.Id = id;
        var exito = await _servicio.EditarAsync(encuesta);
        if (!exito) return NotFound();
        return Ok("Encuesta actualizada");
    }

    // Eliminar (solo Administrador)
    [HttpDelete("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var exito = await _servicio.EliminarAsync(id);
        if (!exito) return NotFound();
        return Ok("Encuesta eliminada");
    }

    [HttpGet("disponibles")]
    [Authorize]
    public async Task<IActionResult> ObtenerDisponibles()
    {
        var correo = User.Identity?.Name;
        if (correo == null) return Unauthorized();

        var usuario = await _repoUsuarios.ObtenerPorCorreoAsync(correo);
        if (usuario == null) return Unauthorized();

        var encuestas = await _servicio.ObtenerEncuestasDisponiblesAsync(usuario.Id);
        return Ok(encuestas);
    }


}

public record EncuestaCrearDTO(
    string Nombre,
    string Descripcion,
    bool EsPublica,
    DateTime FechaExpiracion
);



