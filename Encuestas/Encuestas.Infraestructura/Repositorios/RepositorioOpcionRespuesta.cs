using Encuestas.Dominio.Entidades;
using Encuestas.Dominio.Interfaces;
using Encuestas.Infraestructura.Contexto;
using Microsoft.EntityFrameworkCore;

namespace Encuestas.Infraestructura.Repositorios;

public class RepositorioOpcionRespuesta : IRepositorioOpcionRespuesta
{
    private readonly EncuestasDbContext _context;

    public RepositorioOpcionRespuesta(EncuestasDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<OpcionRespuesta>> ObtenerPorPreguntaAsync(int preguntaId)
    {
        return await _context.OpcionesRespuesta
            .Where(o => o.PreguntaId == preguntaId)
            .ToListAsync();
    }

    public async Task<OpcionRespuesta?> ObtenerPorIdAsync(int id)
    {
        return await _context.OpcionesRespuesta.FindAsync(id);
    }

    public async Task CrearAsync(OpcionRespuesta opcion)
    {
        await _context.OpcionesRespuesta.AddAsync(opcion);
    }

    public async Task EliminarAsync(OpcionRespuesta opcion)
    {
        _context.OpcionesRespuesta.Remove(opcion);
        await Task.CompletedTask;
    }

    public async Task<int> GuardarCambiosAsync()
    {
        return await _context.SaveChangesAsync(); // ✅ Devuelve int
    }

}

