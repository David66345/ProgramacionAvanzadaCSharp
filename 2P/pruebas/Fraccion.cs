using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pruebas
{
    public class Fraccion
    {
        public int numerador;
        public int denominador;

        public Fraccion(int numerador, int denominador)
        {
            this.numerador = numerador;
            this.denominador = denominador;
            Simplificar();
        }

        public Fraccion()
        {
            
        }

        public static Fraccion Parse(string s)
        {
            string[] partes = s.Split('/');
            if (partes.Length != 2)
            {
                throw new FormatException("La cadena no representa una fracción válida.");
            }

            if (!int.TryParse(partes[0], out int numerador) || !int.TryParse(partes[1], out int denominador))
            {
                throw new FormatException("La cadena no representa una fracción válida.");
            }

            return new Fraccion(numerador, denominador);
        }

        public override string ToString()
        {
            return $"{numerador}/{denominador}";
        }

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

        public void Simplificar()
        {
            int mcd = CalcularMCD(numerador, denominador);
            numerador /= mcd;
            denominador /= mcd;
        }

        public static Fraccion operator +(Fraccion a, Fraccion b)
        {
            int nuevoDenominador = a.denominador * b.denominador;
            int nuevoNumerador = a.numerador * b.denominador + b.numerador * a.denominador;
            return new Fraccion(nuevoNumerador, nuevoDenominador);
        }

        public static Fraccion operator -(Fraccion a, Fraccion b)
        {
            int nuevoDenominador = a.denominador * b.denominador;
            int nuevoNumerador = a.numerador * b.denominador - b.numerador * a.denominador;
            return new Fraccion(nuevoNumerador, nuevoDenominador);
        }

        public static Fraccion operator *(Fraccion a, Fraccion b)
        {
            int nuevoNumerador = a.numerador * b.numerador;
            int nuevoDenominador = a.denominador * b.denominador;
            return new Fraccion(nuevoNumerador, nuevoDenominador);
        }

        public static Fraccion operator /(Fraccion a, Fraccion b)
        {
            int nuevoNumerador = a.numerador * b.denominador;
            int nuevoDenominador = a.denominador * b.numerador;
            return new Fraccion(nuevoNumerador, nuevoDenominador);
        }
    }
}