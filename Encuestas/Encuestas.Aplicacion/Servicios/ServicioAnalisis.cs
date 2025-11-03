using Encuestas.Aplicacion.Analisis;
using Encuestas.Dominio.Interfaces;

namespace Encuestas.Aplicacion.Servicios;

public class ServicioAnalisis
{
    private readonly IRepositorioPregunta _repoPreguntas;
    private readonly IRepositorioRespuesta _repoRespuestas;

    public ServicioAnalisis(IRepositorioPregunta repoPreguntas, IRepositorioRespuesta repoRespuestas)
    {
        _repoPreguntas = repoPreguntas;
        _repoRespuestas = repoRespuestas;
    }

    public async Task<IEnumerable<AnalisisPreguntaDTO>> AnalizarEncuestaAsync(int encuestaId)
    {
        var preguntas = await _repoPreguntas.ObtenerPorEncuestaAsync(encuestaId);
        var resultado = new List<AnalisisPreguntaDTO>();

        foreach (var pregunta in preguntas)
        {
            var respuestas = await _repoRespuestas.ObtenerPorPreguntaAsync(pregunta.Id);
            var estrategia = AnalisisFactory.Crear(pregunta.Tipo);
            var respuestasTexto = respuestas.Select(r => r.Valor);

            object? opcionesExtra = null;
            if (pregunta.Tipo.ToLower() is "multiple" or "opcion")
            {
                opcionesExtra = pregunta.Opciones.Select(o => (o.Id, o.Texto));
            }


            var resultadoAnalisis = estrategia.Analizar(respuestasTexto, opcionesExtra);

            resultado.Add(new AnalisisPreguntaDTO(
                PreguntaId: pregunta.Id,
                Texto: pregunta.Texto,
                Tipo: pregunta.Tipo,
                Resultado: resultadoAnalisis
            ));
        }

        return resultado;
    }

    public record AnalisisPreguntaDTO(int PreguntaId, string Texto, string Tipo, object Resultado);
}

