using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace P2AlmacenistaUsuario
{
    public class Equipo
    {
        public Equipo()
        {

        }

        [XmlAttribute("Id")]
        public int Id { get; set; }
        [XmlAttribute("Modelo")]
        public string? Modelo { get; set; }
        [XmlAttribute("Descripcion")]
        public string? Descripcion { get; set; }
        [XmlAttribute("FechaEntrada")]
        public DateTime FechaEntrada { get; set; }
        [XmlAttribute("Marca")]
        public string? Marca { get; set; }
        [XmlAttribute("Categoria")]
        public string? Categoria { get; set; }
        [XmlAttribute("PrecioInicial")]
        public double PrecioInicial { get; set; }
        [XmlAttribute("PrecioActual")]
        public double PrecioActual { get; set; }
    }
}