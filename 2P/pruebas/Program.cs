using static System.Console;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using static pruebas.Fraccion;

internal class Program
{
    static void Main(string[] args)
    {
        string? maximoInt = ReadLine();
        int salida;
        
        if(int.TryParse(maximoInt, out salida))
        {
            WriteLine($"El numero {salida} cabe en un int");
        }
        else
        {
            WriteLine($"El numero {salida} no cabe dentro de un int");
        }

        /*string textFile = Path.Combine(Directory.GetCurrentDirectory(), "operaciones.txt");
        AdecuarFormato(textFile);
        string[] lineas = File.ReadAllLines(textFile);
        List<string> lineasTexto = new List<string>();
        CalcularResultados(lineas, lineasTexto, textFile);
        ImprimirLineas(lineasTexto, textFile);*/
    }

    static void AdecuarFormato(string textFile)
    {
        try
        {
            string contenido = File.ReadAllText(textFile);
            contenido = Regex.Replace(contenido, @"/+", "\n/\n");
            File.WriteAllText(textFile, contenido);
            contenido = Regex.Replace(contenido, @"\s+", "\n");
            File.WriteAllText(textFile, contenido);
            contenido = Regex.Replace(contenido, @"res\n=+", "res =");
            File.WriteAllText(textFile, contenido);
            WriteLine("Espacios en blanco eliminados y archivo formateado correctamente.");
        }
        catch(Exception ex)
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

    static void CalcularResultados(string[] lineas, List<string> lineasTexto, string textFile)
    {
        for (int i = 0; i < lineas.Length; i++)
        {
            if(EsFraccion(lineas[i]) && EsOperador(lineas[i + 2]) && EsFraccion(lineas[i + 4]) && lineas[i + 6] == "res =")
            {
                WriteLine("Es una fraccion");
                int numerador1 = int.Parse(lineas[i - 1]);
                int denominador1 = int.Parse(lineas[i + 1]);
                int numerador2 = int.Parse(lineas[i + 3]);
                int denominador2 = int.Parse(lineas[i + 5]);
                int nuevoNumerador = CalcularFraccionNumerador(numerador1, denominador1, numerador2, denominador2, lineas[i + 2]);
                int nuevoDenominador = CalcularFraccionDenominador(numerador1, denominador1, numerador2, denominador2, lineas[i + 2]);
                string fraccionSimplificada = SimplificarFraccion(nuevoNumerador, nuevoDenominador);
                lineasTexto.Add($"{numerador1}/{denominador1}");
                lineasTexto.Add($"{lineas[i + 2]}");
                lineasTexto.Add($"{numerador2}/{denominador2}");
                lineasTexto.Add($"res = {fraccionSimplificada}");
            }
            else if (EsOperador(lineas[i]) && lineas[i+2] == "res =") // Si es un operador, calcula y muestra el resultado
            {

                int num1 = int.Parse(lineas[i - 1]);
                int num2 = int.Parse(lineas[i + 1]);
                int resultadoOperacion = CalcularOperacion(num1, num2, lineas[i]);
                if(EsFraccion(lineas[i]))
                {
                    string fraccionSimplificada = SimplificarFraccion(num1, num2);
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
                resultado = den1*den2;
                break;
            case "-":
                resultado = den1*den2;
                break;
            case "*":
                resultado = den1*den2;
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
        return $"{numerador}/{denominador}";
    }
}

