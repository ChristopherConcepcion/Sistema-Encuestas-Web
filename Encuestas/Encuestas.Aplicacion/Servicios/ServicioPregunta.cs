using Encuestas.Dominio.Entidades;
using Encuestas.Dominio.Interfaces;

namespace Encuestas.Aplicacion.Servicios;

public class ServicioPregunta
{
    private readonly IRepositorioPregunta _repo;

    public ServicioPregunta(IRepositorioPregunta repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<Pregunta>> ListarPorEncuestaAsync(int encuestaId)
    {
        return await _repo.ObtenerPorEncuestaAsync(encuestaId);
    }

    public async Task<Pregunta?> ObtenerAsync(int id)
    {
        return await _repo.ObtenerPorIdAsync(id);
    }

    public async Task CrearAsync(Pregunta pregunta)
    {
        await _repo.CrearAsync(pregunta);
        await _repo.GuardarCambiosAsync();
    }

    public async Task<bool> EditarAsync(Pregunta pregunta)
    {
        var actual = await _repo.ObtenerPorIdAsync(pregunta.Id);
        if (actual == null) return false;

        actual.Texto = pregunta.Texto;
        actual.Tipo = pregunta.Tipo;

        await _repo.ActualizarAsync(actual);
        await _repo.GuardarCambiosAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var pregunta = await _repo.ObtenerPorIdAsync(id);
        if (pregunta == null) return false;

        await _repo.EliminarAsync(pregunta);
        await _repo.GuardarCambiosAsync();
        return true;
    }
}
