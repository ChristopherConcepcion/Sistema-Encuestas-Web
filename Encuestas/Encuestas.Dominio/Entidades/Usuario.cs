namespace Encuestas.Dominio.Entidades;

public class Usuario
{
    public int Id { get; set; }
    public string Correo { get; set; } = null!;
    public string ContrasenaHash { get; set; } = null!;
    public string Rol { get; set; } = "Usuario"; // Usuario o Administrador
    public List<Respuesta> Respuestas { get; set; } = new();

}

