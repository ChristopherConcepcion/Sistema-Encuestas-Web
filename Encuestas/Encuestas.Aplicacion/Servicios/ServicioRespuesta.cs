using Encuestas.Dominio.Entidades;
using Encuestas.Dominio.Interfaces;
using Encuestas.Aplicacion.Helpers;

namespace Encuestas.Aplicacion.Servicios;

public class ServicioRespuesta
{
    private readonly IRepositorioRespuesta _repo;
    private readonly IRepositorioEncuesta _repoEncuestas;
    private readonly ServicioCorreo _correo;

    public ServicioRespuesta(
        IRepositorioRespuesta repo,
        IRepositorioEncuesta repoEncuestas,
        ServicioCorreo correo)
    {
        _repo = repo;
        _repoEncuestas = repoEncuestas;
        _correo = correo;
    }

    public async Task<IEnumerable<Respuesta>> ObtenerPorUsuarioAsync(int usuarioId)
    {
        return await _repo.ObtenerPorUsuarioAsync(usuarioId);
    }

    public async Task<IEnumerable<Respuesta>> ObtenerPorPreguntaAsync(int preguntaId)
    {
        return await _repo.ObtenerPorPreguntaAsync(preguntaId);
    }

    public async Task<string?> ResponderConMensajeAsync(Respuesta respuesta)
    {
        var encuesta = await _repoEncuestas.ObtenerPorPreguntaIdAsync(respuesta.PreguntaId);
        if (encuesta == null)
            return "La encuesta no existe";

        if (encuesta.FechaExpiracion < DateTime.Now)
            return "La encuesta ha expirado y ya no se puede responder";

        var yaRespondio = await _repo.YaRespondioAsync(respuesta.UsuarioId, respuesta.PreguntaId);
        if (yaRespondio)
            return "Ya has respondido esta pregunta";

        // Verificar si ya estaba completada antes de guardar esta respuesta
        var preguntas = await _repoEncuestas.ObtenerPreguntasDeEncuestaAsync(encuesta.Id);
        var respuestasUsuario = await _repo.ObtenerPorUsuarioAsync(respuesta.UsuarioId);
        var idsPreguntas = preguntas.Select(p => p.Id).ToList();

        int respondidasAntes = respuestasUsuario.Count(r => idsPreguntas.Contains(r.PreguntaId));

        // Guardar la nueva respuesta
        await _repo.AgregarAsync(respuesta);
        await _repo.GuardarCambiosAsync();

        // Verificar si ahora completó
        int respondidasTotales = respondidasAntes + 1;
        bool completadaAhora = preguntas.Count > 0 && respondidasTotales == preguntas.Count;

        if (completadaAhora)
        {
            var asunto = $"✅ Encuesta completada por usuario #{respuesta.UsuarioId}";
            var cuerpo = $"El usuario con ID {respuesta.UsuarioId} ha completado la encuesta \"{encuesta.Nombre}\" el {DateTime.Now:g}.";

            await _correo.EnviarNotificacionAsync(asunto, cuerpo);
        }

        return null; // éxito
    }

    public async Task<EstadoEncuestaDTO> ObtenerEstadoDeEncuestaAsync(int usuarioId, int encuestaId)
    {
        var preguntas = await _repoEncuestas.ObtenerPreguntasDeEncuestaAsync(encuestaId);
        var total = preguntas.Count;

        var respuestas = await _repo.ObtenerPorUsuarioAsync(usuarioId);

        var respondidas = respuestas
            .Where(r => preguntas.Any(p => p.Id == r.PreguntaId))
            .Count();

        return new EstadoEncuestaDTO
        (
            EncuestaId: encuestaId,
            TotalPreguntas: total,
            Respondidas: respondidas,
            Completada: total > 0 && total == respondidas
        );
    }

    public record EstadoEncuestaDTO(int EncuestaId, int TotalPreguntas, int Respondidas, bool Completada);
}


