using Encuestas.Dominio.Entidades;

namespace Encuestas.Dominio.Interfaces;

public interface IRepositorioEncuesta
{
    Task<IEnumerable<Encuesta>> ObtenerTodasAsync();
    Task<Encuesta?> ObtenerPorIdAsync(int id);
    Task CrearAsync(Encuesta encuesta);
    Task ActualizarAsync(Encuesta encuesta);
    Task EliminarAsync(Encuesta encuesta);
    Task GuardarCambiosAsync();
    Task<Encuesta?> ObtenerPorPreguntaIdAsync(int preguntaId);
    Task<IEnumerable<Encuesta>> ObtenerPublicasNoExpiradasAsync();
    Task<List<Pregunta>> ObtenerPreguntasDeEncuestaAsync(int encuestaId);
    Task<List<Respuesta>> ObtenerRespuestasPorUsuarioAsync(int usuarioId);
    Task<IEnumerable<Encuesta>> ObtenerPorIdsAsync(IEnumerable<int> ids);
    Task<IEnumerable<Pregunta>> ObtenerTodasPreguntasAsync();



}

