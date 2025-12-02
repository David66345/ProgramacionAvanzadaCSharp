using System;
using static System.Console;
class Program
{
    // Funcion para sumar dos cadenas binarias y devolver el resultado como una cadena binaria, tal cual aparece en LeetCode
    static string AddBinary(string a, string b)
    {
        int carry = 0;      // Inicializamos el carry en 0, es necesario por las reglas para sumar numeros binarios, donde si es mayor de 2 se comienza a tener 1
        int i = a.Length - 1;  // Inicializamos el indice i en la ultima posición de a
        int j = b.Length - 1;  // Inicializamos el indice j en la ultima posición de b
        string result = "";   // Inicializamos el resultado como una cadena vacía

        // Mientras tengamos dígitos en a, b o un acarreo pendiente
        while (i >= 0 || j >= 0 || carry > 0)
        {
            int sum = carry;  // Inicializamos la suma con el valor del acarreo

            // Si todavía quedan dígitos en a, los sumamos
            if (i >= 0)
            {
                sum += a[i] - '0'; // Lo convertimos de char a entero
                // WriteLine($"{sum}");
                i--;  // Movemos el índice a la izquierda en a
            }

            // Si todavía quedan dígitos en b, los sumamos
            if (j >= 0)
            {
                sum += b[j] - '0'; // Lo convertimos de char a entero
                // WriteLine($"{sum}");
                j--;  // Movemos el índice a la izquierda en b
            }

            // Agregamos el dígito de la suma al resultado y calculamos el nuevo acarreo
            result = (sum % 2) + result;  // Agregamos el dígito al principio del resultado
            // WriteLine($"Resultado = {result}");
            carry = sum / 2;  // Calculamos el acarreo para la siguiente iteración
            // WriteLine($"Acarreo = {carry}");
        }

        return result;  // Devolvemos el resultado como una cadena binaria (string pero de 1 y 0).
    }

    static void Main(string[] args)
    {
        /*
        string a = "11";
        string b = "1";
        
        string result1 = AddBinary(a, b);
        WriteLine("Ejemplo 1:");
        WriteLine($"Entrada: a = {a}, b = {b}");
        WriteLine($"Suma: {a} + {b}");
        WriteLine($"Salida: {result}");
        WriteLine();

        a = "1010";
        b = "1011";
        
        string result2 = AddBinary(a, b);
        WriteLine("Ejemplo 2:");
        WriteLine($"Entrada: a = {a}, b = {b}");
        WriteLine($"Suma: {a} + {b}");
        WriteLine($"Salida: {result}");
        */

        Write("Entrada a = ");
        string? a = ReadLine();
        
        Write("Entrada b = ");
        string? b = ReadLine();

        string result = AddBinary(a, b);

        WriteLine($"Suma: {a} + {b}");
        WriteLine($"Salida: {result}");

    }
}
