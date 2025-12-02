namespace P2AlmacenistaUsuario;
using System.Collections.Generic;
using System.Xml.Serialization;

public class Usuario
{
    public Usuario()
    {

    }
    public int Id { get; set; }
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? NombreUsuario { get; set; }
    public string? Contrasena { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public string? TipoUsuario { get; set; }

    //public Equipo equipo = new();

}