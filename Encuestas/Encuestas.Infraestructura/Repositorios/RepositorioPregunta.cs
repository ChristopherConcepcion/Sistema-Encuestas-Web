using Encuestas.Dominio.Entidades;
using Encuestas.Dominio.Interfaces;
using Encuestas.Infraestructura.Contexto;
using Microsoft.EntityFrameworkCore;

namespace Encuestas.Infraestructura.Repositorios;

public class RepositorioPregunta : IRepositorioPregunta
{
    private readonly EncuestasDbContext _context;

    public RepositorioPregunta(EncuestasDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Pregunta>> ObtenerPorEncuestaAsync(int encuestaId)
    {
        return await _context.Preguntas
            .Where(p => p.EncuestaId == encuestaId)
            .Include(p => p.Opciones) // 👈 agrega esto
            .ToListAsync();
    }


    public async Task<Pregunta?> ObtenerPorIdAsync(int id)
    {
        return await _context.Preguntas.FindAsync(id);
    }

    public async Task CrearAsync(Pregunta pregunta)
    {
        await _context.Preguntas.AddAsync(pregunta);
    }

    public async Task ActualizarAsync(Pregunta pregunta)
    {
        _context.Preguntas.Update(pregunta);
        await Task.CompletedTask;
    }

    public async Task EliminarAsync(Pregunta pregunta)
    {
        _context.Preguntas.Remove(pregunta);
        await Task.CompletedTask;
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }
    public async Task<Pregunta?> ObtenerPorIdConOpcionesAsync(int preguntaId)
    {
        return await _context.Preguntas
            .Include(p => p.Opciones)
            .FirstOrDefaultAsync(p => p.Id == preguntaId);
    }

}

