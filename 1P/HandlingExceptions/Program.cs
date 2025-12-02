using static System.Exception;
using static System.Console;

WriteLine("Before Parsing");
WriteLine("What is your age?");
string? input = ReadLine();
//Las excepciones sirven para caundo se presentan errores
//Un try-catch no deberia ponerse en el main, donde interactua el usuario, archivos y en conexions
try //un try puede tener muchos catch, pero no al reves, y solo puede caer en uno, excepcion generalizada hasta el final
{
    int age = int.Parse(input);//fuerza la conversion
    WriteLine($"your age is {age}");
}
catch(FormatException )
{
    WriteLine("Couldn't Convet");
}
catch(Exception ex)
{
    WriteLine($"{ex.GetType()}says{ex.Message}");//Excepcion general
}
WriteLine("After parsing"); //cacha la excepcion y sigue con el codigo


/*break: rompe el proceso y brinca el ambito en el que se encuentra, es decir, sigue a donde esta la llave de cierre
continue: salta a la siguiente linea
return: retorna algo

null != empty
null: no asigna espacios de memoria
empty: hay espacio de memoria, pero no hay nada en el
*/

Write("Enter an amount:");
string amount = ReadLine();

if(string.IsNullOrEmpty(amount))//se hace a nivel clase
return; //retorna algo, un empty, ya que esta vacio, termina el main

try
{
    decimal amountValue = decimal.Parse(amount);
    WriteLine($"Amount formatted as currency {amount:C}");//formato C, lo pone de acuerdo a la moneda de region a la que esta la computadora
}
catch(FormatException) when (amount.Contains("$"))//Si tiene el simbolo de pesos, multiples excepciones
{

}
catch(FormatException)
{

}

int max = 500;
for (byte i=0; i<max;i++)
{
    WriteLine(i);
}

