using System.Linq;
using Encuestas.Dominio.Entidades;
using Encuestas.Dominio.Interfaces;

namespace Encuestas.Aplicacion.Servicios;

public class ServicioEncuesta
{
    private readonly IRepositorioEncuesta _repoEncuestas;
    private readonly IRepositorioRespuesta _repoRespuestas;

    public ServicioEncuesta(IRepositorioEncuesta repoEncuestas, IRepositorioRespuesta repoRespuestas)
    {
        _repoEncuestas = repoEncuestas;
        _repoRespuestas = repoRespuestas;
    }

    public async Task<IEnumerable<Encuesta>> ListarAsync() => await _repoEncuestas.ObtenerTodasAsync();

    public async Task<Encuesta?> ObtenerAsync(int id) => await _repoEncuestas.ObtenerPorIdAsync(id);

    public async Task CrearAsync(Encuesta encuesta)
    {
        await _repoEncuestas.CrearAsync(encuesta);
        await _repoEncuestas.GuardarCambiosAsync();
    }

    public async Task<bool> EditarAsync(Encuesta encuesta)
    {
        var actual = await _repoEncuestas.ObtenerPorIdAsync(encuesta.Id);
        if (actual == null) return false;

        actual.Nombre = encuesta.Nombre;
        actual.Descripcion = encuesta.Descripcion;
        actual.EsPublica = encuesta.EsPublica;
        actual.FechaExpiracion = encuesta.FechaExpiracion;

        await _repoEncuestas.ActualizarAsync(actual);
        await _repoEncuestas.GuardarCambiosAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var encuesta = await _repoEncuestas.ObtenerPorIdAsync(id);
        if (encuesta == null) return false;

        await _repoEncuestas.EliminarAsync(encuesta);
        await _repoEncuestas.GuardarCambiosAsync();
        return true;
    }

    public async Task<IEnumerable<Encuesta>> ObtenerEncuestasRespondidasAsync(int usuarioId)
    {
        var idsRespondidas = await _repoRespuestas.ObtenerEncuestaIdsPorUsuarioAsync(usuarioId);
        return await _repoEncuestas.ObtenerPorIdsAsync(idsRespondidas);
    }

    public async Task<IEnumerable<EncuestaDisponibleDTO>> ObtenerEncuestasDisponiblesAsync(int usuarioId)
    {
        var todas = await _repoEncuestas.ObtenerPublicasNoExpiradasAsync();
        var respuestas = await _repoEncuestas.ObtenerRespuestasPorUsuarioAsync(usuarioId);
        var preguntas = await _repoEncuestas.ObtenerTodasPreguntasAsync(); // Método que debe retornar Id y EncuestaId

        var preguntaEncuestaMap = preguntas
            .GroupBy(p => p.Id)
            .ToDictionary(g => g.Key, g => g.First().EncuestaId);

        var respondidas = respuestas
            .Where(r => preguntaEncuestaMap.ContainsKey(r.PreguntaId))
            .Select(r => preguntaEncuestaMap[r.PreguntaId])
            .Distinct()
            .ToHashSet();

        var resultado = new List<EncuestaDisponibleDTO>();

        foreach (var encuesta in todas)
        {
            if (respondidas.Contains(encuesta.Id)) continue;

            resultado.Add(new EncuestaDisponibleDTO(
                Id: encuesta.Id,
                Nombre: encuesta.Nombre,
                Descripcion: encuesta.Descripcion,
                FechaExpiracion: encuesta.FechaExpiracion,
                YaRespondida: false
            ));
        }

        return resultado;
    }


    public record EncuestaDisponibleDTO(
        int Id,
        string Nombre,
        string Descripcion,
        DateTime FechaExpiracion,
        bool YaRespondida
    );
}


