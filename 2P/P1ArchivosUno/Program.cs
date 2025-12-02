using static System.Console;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using static pruebas.Fraccion;
using static System.Environment;

internal class Program
{
    static void Main(string[] args)
    {
        try
        {
            string textFile = Path.Combine(GetFolderPath(SpecialFolder.MyDocuments), "operaciones.txt");
            AdecuarFormato(textFile);
            string[] lineas = File.ReadAllLines(textFile);
            List<string> lineasTexto = new List<string>();
            CalcularResultados(lineas, lineasTexto);
            ImprimirLineas(lineasTexto, textFile);

        }
        catch(FileNotFoundException fNFEx)
        {
            WriteLine($"No se encontro el archivo {fNFEx}");
        }
    }

    static void AdecuarFormato(string textFile)
    {
        try
        {
            string contenido = File.ReadAllText(textFile);
            contenido = Regex.Replace(contenido, @"/+", "\n/\n"); // Agrega saltos de línea alrededor de las barras
            File.WriteAllText(textFile, contenido);
            contenido = Regex.Replace(contenido, @"\s+", "\n"); // Elimina espacios en blanco
            File.WriteAllText(textFile, contenido);
            contenido = Regex.Replace(contenido, @"res\n=", "res ="); // Asegura que haya un espacio antes del igual
            File.WriteAllText(textFile, contenido);
            contenido = Regex.Replace(contenido, @"res=", "res ="); // Asegura que haya un espacio antes del igual
            File.WriteAllText(textFile, contenido);
            WriteLine("Archivo formateado correctamente.");
        }
        catch (Exception ex)
        {
            WriteLine($"Ocurrió un error al procesar el archivo: {ex.Message}");
        }
    }

    static void ImprimirLineas(List<string> lineasTexto, string textFile)
    {
        try
        {
            StreamWriter textWriter = File.CreateText(textFile);
            foreach(string linea in lineasTexto)
            {
                WriteLine(linea);
                textWriter.WriteLine(linea);
            }

            textWriter.Close();
        }
        catch(Exception ex)
        {
            WriteLine($"Ocurrió un error al eliminar el contenido del archivo: {ex.Message}");
        }
    }

    static void CalcularResultados(string[] lineas, List<string> lineasTexto)
    {
        for (int i = 0; i < lineas.Length; i++)
        {
            try
            {
                EncontrarLetras(lineas[i], lineasTexto);

                if (EsFraccion(lineas[i]) && EsOperador(lineas[i + 2]) && EsFraccion(lineas[i + 4]) && lineas[i + 6] == "res =")
                {
                    Console.WriteLine("Es una fraccion");
                    int numerador1 = int.Parse(lineas[i - 1]);
                    int denominador1 = int.Parse(lineas[i + 1]);
                    int numerador2 = int.Parse(lineas[i + 3]);
                    int denominador2 = int.Parse(lineas[i + 5]);
                    int nuevoNumerador = CalcularFraccionNumerador(numerador1, denominador1, numerador2, denominador2, lineas[i + 2]);
                    int nuevoDenominador = CalcularFraccionDenominador(numerador1, denominador1, numerador2, denominador2, lineas[i + 2]);
                    string fraccionSimplificada = SimplificarFraccion(nuevoNumerador, nuevoDenominador);
                    if(nuevoNumerador < int.MaxValue || nuevoDenominador < int.MaxValue)
                    {
                        lineasTexto.Add($"{numerador1}/{denominador1}");
                        lineasTexto.Add($"{lineas[i + 2]}");
                        lineasTexto.Add($"{numerador2}/{denominador2}");
                        lineasTexto.Add($"res = {fraccionSimplificada}");
                    }
                }
                else if (EsOperador(lineas[i]) && lineas[i + 2] == "res =") // Si es un operador, calcula y muestra el resultado
                {
                    int num1 = int.Parse(lineas[i - 1]);
                    int num2 = int.Parse(lineas[i + 1]);
                    int resultadoOperacion = CalcularOperacion(num1, num2, lineas[i]);
                    string fraccionSimplificada = SimplificarFraccion(num1, num2);
                    if(num1 < int.MaxValue || num2 < int.MaxValue)
                    {
                        if (EsFraccion(lineas[i]))
                        {
                            lineasTexto.Add($"{num1}");
                            lineasTexto.Add($"{lineas[i]}");
                            lineasTexto.Add($"{num2}");
                            lineasTexto.Add($"res = {fraccionSimplificada}");
                        }
                        else
                        {
                            lineasTexto.Add($"{num1}");
                            lineasTexto.Add($"{lineas[i]}");
                            lineasTexto.Add($"{num2}");
                            lineasTexto.Add($"res = {resultadoOperacion}");
                        }
                    }
                }
                else if(EsOperador(lineas[i]) && EsOperador(lineas[i+3]))
                {
                    lineasTexto.Add($"{lineas[i - 2]}");
                    lineasTexto.Add($"{lineas[i - 1]}");
                    lineasTexto.Add($"{lineas[i]}");
                    lineasTexto.Add($"{lineas[i + 1]}");
                    lineasTexto.Add($"No cuenta con 'res =' ");
                }
            }
            catch(FormatException fEx)
            {
                lineasTexto.Add($"{lineas[i - 1]}");
                lineasTexto.Add($"{lineas[i]}");
                lineasTexto.Add($"{lineas[i + 1]}");
                lineasTexto.Add($"res = {fEx.Message}");
            }
            catch(OverflowException oEx)
            {
                lineasTexto.Add($"{lineas[i - 1]}/{lineas[i + 1]}");
                lineasTexto.Add($"{lineas[i + 2]}");
                lineasTexto.Add($"{lineas[i + 3]}/{lineas[i + 5]}");
                lineasTexto.Add($"res = {oEx.Message}");
            }
            catch(IndexOutOfRangeException iOOREx)
            {
                lineasTexto.Add($"{lineas[i - 2]}");
                lineasTexto.Add($"{lineas[i - 1]}");
                lineasTexto.Add($"{lineas[i]}");
                lineasTexto.Add($"{lineas[i + 1]}");
                lineasTexto.Add($"{iOOREx.Message}");
            }
        }
    }

    static bool EsOperador(string operador)
    {
        return operador == "+" || operador == "-" || operador == "*" || operador == "/";
    }

    static bool EsFraccion(string operador)
    {
        return operador == "/";
    }

    static int CalcularOperacion(int num1, int num2, string operador)
    {
        int resultado = 0;

        switch (operador)
        {
            case "+":
                resultado = num1 + num2;
                break;
            case "-":
                resultado = num1 - num2;
                break;
            case "*":
                resultado = num1 * num2;
                break;
            case "/":
                resultado = num1 / num2;
                break;
        }

        return resultado;
    }

    static int CalcularFraccionNumerador(int num1, int den1, int num2, int den2, string operador)
    {
        int resultado = 0;

        switch (operador)
        {
            case "+":
                resultado = num1*den2 + num2*den1;
                break;
            case "-":
                resultado = num1*den2 - num2*den1;
                break;
            case "*":
                resultado = num1 * num2;
                break;
            case "/":
                resultado = num1 * den2;
                break;
        }

        return resultado;
    }

    static int CalcularFraccionDenominador(int num1, int den1, int num2, int den2, string operador)
    {
        int resultado = 0;

        switch (operador)
        {
            case "+":
            case "-":
            case "*":
                resultado = den1 * den2;
                break;
            case "/":
                resultado = num2 * den1;
                break;
        }

        return resultado;
    }

    static int CalcularMCD(int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    static string SimplificarFraccion(int numerador, int denominador)
    {
        int mcd = CalcularMCD(numerador, denominador);
        numerador /= mcd;
        denominador /= mcd;
        if (denominador == 1 || numerador == 0)
        {
            return $"{numerador}";
        }
        else if (denominador == 0)
        {
            return $"No se puede dividir entre cero";
        }
        else
        {
            return $"{numerador}/{denominador}";
        }
    }

    static void EncontrarLetras(string lineas, List<string> lineasTexto)
    {
        // Utiliza una expresión regular para encontrar todas las letras en la línea
        MatchCollection letrasMatches = Regex.Matches(lineas, @"a+");

        // Concatena las letras encontradas sin el signo en una sola cadena
        string letrasSinSigno = string.Join("", letrasMatches);

        // Agrega la cadena de letras sin signo a la lista
        lineasTexto.Add($"{letrasSinSigno}");

    }
}