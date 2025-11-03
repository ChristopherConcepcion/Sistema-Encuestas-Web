using Encuestas.Aplicacion.Servicios;
using Encuestas.Dominio.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Encuestas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PreguntasController : ControllerBase
{
    private readonly ServicioPregunta _servicio;

    public PreguntasController(ServicioPregunta servicio)
    {
        _servicio = servicio;
    }

    // Obtener todas las preguntas de una encuesta
    [HttpGet("encuesta/{encuestaId}")]
    public async Task<IActionResult> ListarPorEncuesta(int encuestaId)
    {
        var preguntas = await _servicio.ListarPorEncuestaAsync(encuestaId);
        return Ok(preguntas);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var pregunta = await _servicio.ObtenerAsync(id);
        if (pregunta == null) return NotFound("Pregunta no encontrada");
        return Ok(pregunta);
    }


    // Crear una pregunta (solo admin)
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Crear([FromBody] PreguntaCrearDTO dto)
    {
        var pregunta = new Pregunta
        {
            Texto = dto.Texto,
            Tipo = dto.Tipo,
            EncuestaId = dto.EncuestaId
        };

        await _servicio.CrearAsync(pregunta);

        return Ok(new
        {
            Id = pregunta.Id,
            Mensaje = "Pregunta creada correctamente"
        });
    }

    // Editar una pregunta (solo admin)
    [HttpPut("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Editar(int id, [FromBody] PreguntaCrearDTO dto)
    {
        var pregunta = new Pregunta
        {
            Id = id,
            Texto = dto.Texto,
            Tipo = dto.Tipo,
            EncuestaId = dto.EncuestaId
        };

        var exito = await _servicio.EditarAsync(pregunta);
        if (!exito) return NotFound();

        return Ok("Pregunta actualizada");
    }

    // Eliminar una pregunta (solo admin)
    [HttpDelete("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var exito = await _servicio.EliminarAsync(id);
        if (!exito) return NotFound();

        return Ok("Pregunta eliminada");
    }
}

// DTO usado para creación y edición
public record PreguntaCrearDTO(string Texto, string Tipo, int EncuestaId);

