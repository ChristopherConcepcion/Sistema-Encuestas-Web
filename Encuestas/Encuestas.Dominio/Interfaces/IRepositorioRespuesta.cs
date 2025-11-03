using Encuestas.Dominio.Entidades;

namespace Encuestas.Dominio.Interfaces;

public interface IRepositorioRespuesta
{
    Task<IEnumerable<Respuesta>> ObtenerPorUsuarioAsync(int usuarioId);
    Task<IEnumerable<Respuesta>> ObtenerPorPreguntaAsync(int preguntaId);
    Task<Respuesta?> ObtenerPorUsuarioYPreguntaAsync(int usuarioId, int preguntaId);
    Task CrearAsync(Respuesta respuesta);
    Task GuardarCambiosAsync();
    Task<bool> YaRespondioAsync(int usuarioId, int preguntaId);
    Task AgregarAsync(Respuesta respuesta);
    Task<IEnumerable<int>> ObtenerEncuestaIdsPorUsuarioAsync(int usuarioId);


}
