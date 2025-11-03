namespace Encuestas.Dominio.Entidades;

public class Respuesta
{
    public int Id { get; set; }

    public string Valor { get; set; } = null!; // Respuesta textual o numérica

    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public int PreguntaId { get; set; }
    public Pregunta Pregunta { get; set; } = null!;
}
