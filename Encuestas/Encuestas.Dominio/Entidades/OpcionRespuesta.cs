namespace Encuestas.Dominio.Entidades;

public class OpcionRespuesta
{
    public int Id { get; set; }

    public string Texto { get; set; } = null!;

    public int PreguntaId { get; set; }

    public Pregunta Pregunta { get; set; } = null!;
}

