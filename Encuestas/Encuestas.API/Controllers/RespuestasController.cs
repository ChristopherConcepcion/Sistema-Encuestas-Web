using Encuestas.Aplicacion.Servicios;
using Encuestas.Dominio.Entidades;
using Encuestas.Dominio.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Encuestas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RespuestasController : ControllerBase
{
    private readonly ServicioRespuesta _servicio;
    private readonly IRepositorioUsuario _repoUsuarios;
    private readonly IRepositorioPregunta _repoPreguntas;

    public RespuestasController(
        ServicioRespuesta servicio,
        IRepositorioUsuario repoUsuarios,
        IRepositorioPregunta repoPreguntas)
    {
        _servicio = servicio;
        _repoUsuarios = repoUsuarios;
        _repoPreguntas = repoPreguntas;
    }

    //  Enviar una respuesta a una pregunta
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Responder([FromBody] RespuestaCrearDTO dto)
    {
        var correo = User.Identity?.Name;
        if (correo == null) return Unauthorized("Token inválido");

        var usuario = await _repoUsuarios.ObtenerPorCorreoAsync(correo);
        if (usuario == null) return Unauthorized("Usuario no encontrado");

        var pregunta = await _repoPreguntas.ObtenerPorIdConOpcionesAsync(dto.PreguntaId);
        if (pregunta == null) return NotFound("Pregunta no encontrada");

        string valorFinal = dto.Texto ?? dto.Escala?.ToString() ?? "";

        if (pregunta.Tipo.ToLower() is "multiple" or "opcion")
        {
            if (dto.OpcionId is null)
                return BadRequest("Debes seleccionar una opción");

            var opcionValida = pregunta.Opciones.Any(o => o.Id == dto.OpcionId);
            if (!opcionValida) return BadRequest("Opción no válida");

            valorFinal = dto.OpcionId.Value.ToString();
        }


        if (pregunta.Tipo.ToLower() == "escala")
        {
            if (dto.Escala is null || dto.Escala < 1 || dto.Escala > 5)
                return BadRequest("La escala debe estar entre 1 y 5");

            valorFinal = dto.Escala.Value.ToString();
        }

        if (pregunta.Tipo.ToLower() == "texto")
        {
            if (string.IsNullOrWhiteSpace(dto.Texto))
                return BadRequest("El texto no puede estar vacío");

            valorFinal = dto.Texto!;
        }

        var respuesta = new Respuesta
        {
            UsuarioId = usuario.Id,
            PreguntaId = dto.PreguntaId,
            Valor = valorFinal
        };

        var mensaje = await _servicio.ResponderConMensajeAsync(respuesta);
        if (mensaje != null)
            return BadRequest(mensaje);

        return Ok("Respuesta registrada correctamente");

    }

    //  Obtener respuestas del usuario autenticado
    [HttpGet("mis-respuestas")]
    [Authorize]
    public async Task<IActionResult> MisRespuestas()
    {
        var correo = User.Identity?.Name;
        if (correo == null) return Unauthorized();

        var usuario = await _repoUsuarios.ObtenerPorCorreoAsync(correo);
        if (usuario == null) return Unauthorized();

        var respuestas = await _servicio.ObtenerPorUsuarioAsync(usuario.Id);
        return Ok(respuestas);
    }

    //  Obtener todas las respuestas a una pregunta específica
    [HttpGet("pregunta/{preguntaId}")]
    public async Task<IActionResult> PorPregunta(int preguntaId)
    {
        var respuestas = await _servicio.ObtenerPorPreguntaAsync(preguntaId);
        return Ok(respuestas);
    }

    [HttpGet("completadas/{encuestaId}")]
    [Authorize]
    public async Task<IActionResult> EstadoDeEncuesta(int encuestaId)
    {
        var correo = User.Identity?.Name;
        if (correo == null) return Unauthorized();

        var usuario = await _repoUsuarios.ObtenerPorCorreoAsync(correo);
        if (usuario == null) return Unauthorized();

        var estado = await _servicio.ObtenerEstadoDeEncuestaAsync(usuario.Id, encuestaId);
        return Ok(estado);
    }


    // DTO flexible para todo tipo de respuesta
    public record RespuestaCrearDTO(int PreguntaId, string? Texto, int? OpcionId, int? Escala);
}
