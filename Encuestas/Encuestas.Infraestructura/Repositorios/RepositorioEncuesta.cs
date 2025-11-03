using Encuestas.Dominio.Entidades;
using Encuestas.Dominio.Interfaces;
using Encuestas.Infraestructura.Contexto;
using Microsoft.EntityFrameworkCore;

namespace Encuestas.Infraestructura.Repositorios;

public class RepositorioEncuesta : IRepositorioEncuesta
{
    private readonly EncuestasDbContext _context;

    public RepositorioEncuesta(EncuestasDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Encuesta>> ObtenerTodasAsync()
    {
        return await _context.Encuestas.ToListAsync();
    }

    public async Task<Encuesta?> ObtenerPorIdAsync(int id)
    {
        return await _context.Encuestas.FindAsync(id);
    }

    public async Task CrearAsync(Encuesta encuesta)
    {
        await _context.Encuestas.AddAsync(encuesta);
    }

    public async Task ActualizarAsync(Encuesta encuesta)
    {
        _context.Encuestas.Update(encuesta);
        await Task.CompletedTask;
    }

    public async Task EliminarAsync(Encuesta encuesta)
    {
        _context.Encuestas.Remove(encuesta);
        await Task.CompletedTask;
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }
    public async Task<Encuesta?> ObtenerPorPreguntaIdAsync(int preguntaId)
    {
        return await _context.Preguntas
            .Where(p => p.Id == preguntaId)
            .Select(p => p.Encuesta)
            .FirstOrDefaultAsync();
    }
    public async Task<IEnumerable<Encuesta>> ObtenerPublicasNoExpiradasAsync()
    {
        return await _context.Encuestas
            .Where(e => e.EsPublica && e.FechaExpiracion > DateTime.Now)
            .ToListAsync();
    }

    public async Task<List<Pregunta>> ObtenerPreguntasDeEncuestaAsync(int encuestaId)
    {
        return await _context.Preguntas
            .Where(p => p.EncuestaId == encuestaId)
            .ToListAsync();
    }

    public async Task<List<Respuesta>> ObtenerRespuestasPorUsuarioAsync(int usuarioId)
    {
        return await _context.Respuestas
            .Where(r => r.UsuarioId == usuarioId)
            .ToListAsync();
    }
    public async Task<IEnumerable<Encuesta>> ObtenerPorIdsAsync(IEnumerable<int> ids)
    {
        return await _context.Encuestas
            .Where(e => ids.Contains(e.Id))
            .ToListAsync();
    }
    public async Task<IEnumerable<Pregunta>> ObtenerTodasPreguntasAsync()
    {
        return await _context.Preguntas
            .Select(p => new Pregunta { Id = p.Id, EncuestaId = p.EncuestaId })
            .ToListAsync();
    }


}

