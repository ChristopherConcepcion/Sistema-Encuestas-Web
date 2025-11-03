namespace Encuestas.Dominio.Entidades;

public class Pregunta
{
    public int Id { get; set; }

    public string Texto { get; set; } = null!;

    public string Tipo { get; set; } = null!; // Ej: "Texto", "Multiple", "Escala"

    public int EncuestaId { get; set; }

    public Encuesta Encuesta { get; set; } = null!;
    public List<Respuesta> Respuestas { get; set; } = new();
    public List<OpcionRespuesta> Opciones { get; set; } = new();


}

