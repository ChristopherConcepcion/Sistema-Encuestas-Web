using Encuestas.Dominio.Entidades;

namespace Encuestas.Dominio.Interfaces;

public interface IRepositorioPregunta
{
    Task<IEnumerable<Pregunta>> ObtenerPorEncuestaAsync(int encuestaId);
    Task<Pregunta?> ObtenerPorIdAsync(int id);
    Task CrearAsync(Pregunta pregunta);
    Task ActualizarAsync(Pregunta pregunta);
    Task EliminarAsync(Pregunta pregunta);
    Task GuardarCambiosAsync();
    Task<Pregunta?> ObtenerPorIdConOpcionesAsync(int preguntaId);

}

