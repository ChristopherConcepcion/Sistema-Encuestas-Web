using Encuestas.Dominio.Entidades;
using Encuestas.Dominio.Interfaces;

namespace Encuestas.Aplicacion.Servicios;

public class ServicioOpcionRespuesta
{
    private readonly IRepositorioOpcionRespuesta _repo;

    public ServicioOpcionRespuesta(IRepositorioOpcionRespuesta repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<OpcionRespuesta>> ObtenerPorPreguntaAsync(int preguntaId)
    {
        return await _repo.ObtenerPorPreguntaAsync(preguntaId);
    }

    public async Task CrearAsync(OpcionRespuesta opcion)
    {
        await _repo.CrearAsync(opcion);
        await _repo.GuardarCambiosAsync();
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var opcion = await _repo.ObtenerPorIdAsync(id);
        if (opcion == null) return false;

        await _repo.EliminarAsync(opcion);
        await _repo.GuardarCambiosAsync();
        return true;
    }
    public async Task<bool> EditarAsync(OpcionRespuesta opcion)
    {
        var existente = await _repo.ObtenerPorIdAsync(opcion.Id);
        if (existente == null) return false;

        existente.Texto = opcion.Texto;
        return await _repo.GuardarCambiosAsync() > 0;
    }

}
