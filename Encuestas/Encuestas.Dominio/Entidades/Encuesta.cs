namespace Encuestas.Dominio.Entidades;

public class Encuesta
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;
    public string Descripcion { get; set; } = null!;

    public bool EsPublica { get; set; }

    public DateTime FechaExpiracion { get; set; }

    // Relación con el usuario que la creó (opcional por ahora)
    public int? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public List<Pregunta> Preguntas { get; set; } = new();
}
