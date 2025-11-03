using Encuestas.Dominio.Entidades;

namespace Encuestas.Dominio.Interfaces;

public interface IRepositorioOpcionRespuesta
{
    Task<IEnumerable<OpcionRespuesta>> ObtenerPorPreguntaAsync(int preguntaId);
    Task<OpcionRespuesta?> ObtenerPorIdAsync(int id);
    Task CrearAsync(OpcionRespuesta opcion);
    Task EliminarAsync(OpcionRespuesta opcion);
    Task<int> GuardarCambiosAsync(); // ✅ Esto es lo correcto

}
