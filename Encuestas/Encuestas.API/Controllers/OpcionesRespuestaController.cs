using Encuestas.Aplicacion.Servicios;
using Encuestas.Dominio.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Encuestas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OpcionesRespuestaController : ControllerBase
{
    private readonly ServicioOpcionRespuesta _servicio;

    public OpcionesRespuestaController(ServicioOpcionRespuesta servicio)
    {
        _servicio = servicio;
    }

    // Obtener opciones de una pregunta
    [HttpGet("pregunta/{preguntaId}")]
    public async Task<IActionResult> ObtenerPorPregunta(int preguntaId)
    {
        var opciones = await _servicio.ObtenerPorPreguntaAsync(preguntaId);
        return Ok(opciones);
    }

    // Crear opción (solo admin)
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Crear([FromBody] OpcionCrearDTO dto)
    {
        var opcion = new OpcionRespuesta
        {
            Texto = dto.Texto,
            PreguntaId = dto.PreguntaId
        };

        await _servicio.CrearAsync(opcion);

        return Ok(new
        {
            Id = opcion.Id,
            Mensaje = "Opción agregada correctamente"
        });
    }

    // Editar opción (solo admin)
    [HttpPut("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Editar(int id, [FromBody] OpcionCrearDTO dto)
    {
        var opcion = new OpcionRespuesta
        {
            Id = id,
            Texto = dto.Texto,
            PreguntaId = dto.PreguntaId
        };

        var exito = await _servicio.EditarAsync(opcion);
        if (!exito) return NotFound("Opción no encontrada");

        return Ok("Opción actualizada");
    }

    // Eliminar opción (solo admin)
    [HttpDelete("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var exito = await _servicio.EliminarAsync(id);
        if (!exito) return NotFound();

        return Ok("Opción eliminada");
    }

    // DTO definido en el mismo archivo
    public record OpcionCrearDTO(string Texto, int PreguntaId);
}


