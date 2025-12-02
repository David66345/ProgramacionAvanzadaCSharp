namespace CalculatorLib;//Es una carpeta virtual, tiene que ser el mismo para todos los que se desean vincular
//Las librerias solo se compila
//Genera un archivo ddl, el cual es dinamico
public class Calculator
{
    public double Add(double a, double b)
    {
        double resultado = a + b;
        if(a == 0 && b == 0)
        {
            throw new InvalidOperationException("No se puede realizar la operación");
        }
        if(resultado > double.MaxValue || resultado < double.MinValue)
        {
            throw new OverflowException("El resultado es demasiado grande");
        }
        if (!EsNumeroValido(b))
        {
            throw new FormatException("El segundo numero a sumar no es un numero");
        }
        if (!EsNumeroValido(a))
        {
            throw new ArgumentException("El primer numero a sumar no es un numero");
        }
        return resultado;
    }

    public double Division(double a, double b)
    {
        double resultado = a/b;
        if(b == 0)
        {
            throw new DivideByZeroException(message: "No se puede dividir entre cero");
        }
        if(a == 0 && b == 0)
        {
            throw new InvalidOperationException(message: "No se puede realizar la operación");
        }
        if(resultado > double.MaxValue || resultado < double.MinValue)
        {
            throw new OverflowException(message: "El resultado es demasiado grande");
        }
        if (!EsNumeroValido(b))
        {
            throw new ArgumentException(message: "El denominador debe ser un numero");
        }
        return resultado;
    }

    public bool EsNumeroValido(double valor)
    {
        // Verificar si el valor es un número válido
        return double.TryParse(valor.ToString(), out _);
        //se hace la conversion a una cadena de caracteres por medio del uso de ToString, out - funciona de tal forma que almacena el resultado de la conversion
    }
}
