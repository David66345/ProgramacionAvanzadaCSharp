partial class Program
{
    static void SectionTitle(string title)
    {
        //ForegrouundColor : Color de la letra
        //previousColor : Color del fondo, es un tipo
        ConsoleColor previousColor = ForegroundColor;
        ForegroundColor = ConsoleColor.Yellow;
        WriteLine("*");
        WriteLine($"* {title}");
        WriteLine("*");
        ForegroundColor = previousColor;
    }
}