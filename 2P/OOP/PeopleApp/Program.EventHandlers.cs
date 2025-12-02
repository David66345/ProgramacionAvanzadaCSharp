// Clases Parciales, pueden dividir las clases en multiples archivos, pero el compilador lo sigue tomando como un mismo archivo
//1. Tener "partial"
//2. Clase a la que pertene
using PA17B.Shared;
partial class Program
{
    //metodo que se le va a llamar al delegate
    static void Jared_Shout(object? sender, EventArgs e)
    {
        if(sender is null) return;
        Person? p = sender as Person;
        if(p is null) return;
        WriteLine($"{p.Name} is this Anger {p.AngerLevel}");//A quien se le va asignar
    }
}