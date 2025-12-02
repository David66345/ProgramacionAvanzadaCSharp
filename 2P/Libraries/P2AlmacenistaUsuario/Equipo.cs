namespace P2AlmacenistaUsuario;

public class Equipo
{
    public int Id { get; set; }
    public string Modelo { get; set; }
    public string Descripcion { get; set; }
    public DateTime FechaEntrada { get; set; }
    public string Marca { get; set; }
    public string Categoria { get; set; }
    public double PrecioInicial { get; set; }
    public double PrecioActual { get; set; }
}