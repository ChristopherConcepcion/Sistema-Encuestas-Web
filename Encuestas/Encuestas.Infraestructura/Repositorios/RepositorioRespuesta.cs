using Encuestas.Dominio.Entidades;
using Encuestas.Dominio.Interfaces;
using Encuestas.Infraestructura.Contexto;
using Microsoft.EntityFrameworkCore;

namespace Encuestas.Infraestructura.Repositorios;

public class RepositorioRespuesta : IRepositorioRespuesta
{
    private readonly EncuestasDbContext _context;

    public RepositorioRespuesta(EncuestasDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Respuesta>> ObtenerPorUsuarioAsync(int usuarioId)
    {
        return await _context.Respuestas
            .Where(r => r.UsuarioId == usuarioId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Respuesta>> ObtenerPorPreguntaAsync(int preguntaId)
    {
        return await _context.Respuestas
            .Where(r => r.PreguntaId == preguntaId)
            .ToListAsync();
    }

    public async Task<Respuesta?> ObtenerPorUsuarioYPreguntaAsync(int usuarioId, int preguntaId)
    {
        return await _context.Respuestas
            .FirstOrDefaultAsync(r => r.UsuarioId == usuarioId && r.PreguntaId == preguntaId);
    }

    public async Task CrearAsync(Respuesta respuesta)
    {
        await _context.Respuestas.AddAsync(respuesta);
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }
    public async Task<bool> YaRespondioAsync(int usuarioId, int preguntaId)
    {
        return await _context.Respuestas
            .AnyAsync(r => r.UsuarioId == usuarioId && r.PreguntaId == preguntaId);
    }

    public async Task AgregarAsync(Respuesta respuesta)
    {
        await _context.Respuestas.AddAsync(respuesta);
    }
    public async Task<IEnumerable<int>> ObtenerEncuestaIdsPorUsuarioAsync(int usuarioId)
    {
        return await _context.Respuestas
            .Where(r => r.UsuarioId == usuarioId)
            .Select(r => r.Pregunta.EncuestaId)
            .Distinct()
            .ToListAsync();
    }


}
