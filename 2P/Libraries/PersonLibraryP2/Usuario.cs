namespace P2AlmacenistaUsuario;
using System.Collections.Generic;
using System.Xml.Serialization; // [xmlAttributes]

public class Usuario
{
    public Usuario()
    {

    }

    [XmlAttribute("Id")]
    public int Id { get; set; }
    [XmlAttribute("Nombre")]
    public string? Nombre { get; set; }
    [XmlAttribute("Apellido")]
    public string? Apellido { get; set; }
    [XmlAttribute("Contrasena")]
    public string? Contrasena { get; set; }
    [XmlAttribute("FechaNacimiento")]
    public DateTime FechaNacimiento { get; set; }
    [XmlAttribute("TipoUsuario")]
    public string? TipoUsuario { get; set; }
}