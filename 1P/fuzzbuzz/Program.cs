using static System.Console;

Random? random = new Random();

WriteLine("Escribe cuantos numeros random quieres: ");
string? cantidadRandomEscrita = ReadLine();
int cantidadRandom = int.Parse(cantidadRandomEscrita);
int[] numerosRandom = new int[cantidadRandom + 1];

WriteLine("Sus numeros son: ");
for(int i = 0; i < cantidadRandom;i++)
{
    numerosRandom[i] = random.Next(0, 10000);
    Write(numerosRandom[i]);

    if(numerosRandom[i]%3 == 0)
    {
        Write($"{" - fuzz",-5}");
    } 
    else if(numerosRandom[i]%5 == 0)
    {
        Write($"{" - buzz",-5}");
    }
    else if(numerosRandom[i]%8 == 0)
    {
        Write($"{" - fuzzbuzz",-5}");
    }
    WriteLine();

}
