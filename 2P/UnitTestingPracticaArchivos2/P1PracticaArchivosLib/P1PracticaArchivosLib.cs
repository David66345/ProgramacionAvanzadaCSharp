using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using static System.Console;

namespace P1PracticaArchivosLib
{
    public class P1PracticaArchivos
    {
        // Método principal para realizar todas las operaciones en el archivo de texto.
        public void RealizarOperaciones(string textFile)
        {
            try
            {
                // Formatear el archivo y luego procesarlo
                AdecuarFormato(textFile);
                string[] lineas = File.ReadAllLines(textFile);
                List<string> lineasTexto = new List<string>();
                CalcularResultados(lineas, lineasTexto);
                ImprimirLineas(lineasTexto, textFile);
            }
            catch(FileNotFoundException fNFEx)
            {
                WriteLine($"No se encontro el archivo {fNFEx}");
                throw new FileNotFoundException("No se encontro el archivo");
            }
        }

        // Método para adecuar el formato del archivo.
        public void AdecuarFormato(string textFile)
        {
            try
            {
                // Reemplazar barras diagonales repetidas con saltos de línea.
                string contenido = File.ReadAllText(textFile);
                contenido = Regex.Replace(contenido, @"/+", "\n/\n");
                File.WriteAllText(textFile, contenido);
                
                // Reemplazar espacios en blanco con saltos de línea.
                contenido = Regex.Replace(contenido, @"\s+", "\n");
                File.WriteAllText(textFile, contenido);
                
                // Reemplazar "res=" con "res ="
                contenido = Regex.Replace(contenido, @"res\n=+", "res =");
                File.WriteAllText(textFile, contenido);

                // Reemplazar "res=" con "res ="
                contenido = Regex.Replace(contenido, @"res=", "res ="); // Asegura que haya un espacio antes del igual
                File.WriteAllText(textFile, contenido);
                
                Console.WriteLine("Espacios en blanco eliminados y archivo formateado correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocurrió un error al procesar el archivo: {ex.Message}");
            }
        }

        // Método para imprimir las líneas procesadas en el archivo.
        public void ImprimirLineas(List<string> lineasTexto, string textFile)
        {
            try
            {
                StreamWriter textWriter = File.CreateText(textFile);
                foreach (string linea in lineasTexto)
                {
                    Console.WriteLine(linea);
                    textWriter.WriteLine(linea);
                }
                textWriter.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocurrió un error al eliminar el contenido del archivo: {ex.Message}");
            }
        }

        // Método para calcular los resultados de las operaciones en las líneas del archivo.
        public void CalcularResultados(string[] lineas, List<string> lineasTexto)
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

        // Método para comprobar si una cadena es un operador válido.
        public bool EsOperador(string operador)
        {
            return operador == "+" || operador == "-" || operador == "*" || operador == "/";
        }

        // Método para comprobar si una cadena es una fracción.
        public bool EsFraccion(string operador)
        {
            return operador == "/";
        }

        // Método para calcular el resultado de una operación matemática.
        public int CalcularOperacion(int num1, int num2, string operador)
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

        // Métodos para calcular el numerador y denominador de una fracción simplificada.
        public int CalcularFraccionNumerador(int num1, int den1, int num2, int den2, string operador)
        {
            int resultado = 0;
            switch (operador)
            {
                case "+":
                    resultado = num1 * den2 + num2 * den1;
                    break;
                case "-":
                    resultado = num1 * den2 - num2 * den1;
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

        public int CalcularFraccionDenominador(int num1, int den1, int num2, int den2, string operador)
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

        // Método para calcular el MCD de dos números.
        public int CalcularMCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        // Método para simplificar una fracción.
        public string SimplificarFraccion(int numerador, int denominador)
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
                throw new DivideByZeroException(message: "Attempted to divide by zero.");
            }
            else
            {
                return $"{numerador}/{denominador}";
            }
        }

        public void EncontrarLetras(string lineas, List<string> lineasTexto)
        {
            // Utiliza una expresión regular para encontrar todas las letras en la línea
            MatchCollection letrasMatches = Regex.Matches(lineas, @"a+");

            // Concatena las letras encontradas sin el signo en una sola cadena
            string letrasSinSigno = string.Join("", letrasMatches);

            // Agrega la cadena de letras sin signo a la lista
            lineasTexto.Add($"{letrasSinSigno}");

        }
    }
}
