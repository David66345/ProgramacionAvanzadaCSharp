 
using static System.Console;//System Console = new 

#region Tipos Nativos
    
// tipos nativos
int number = 1;
float number2 = 2.3F;
double number3=3.9;
char character ='A';
#endregion 

//tipos complejos
string Name = "Gaby";
DateTime today = DateTime.Now;

//Print by position or parameter
//Todo lo que va a la terminal es texto (string)
WriteLine("Hola {0}, es {1}", arg0:Name, arg1:number2);//se tiene que pasar un parametro por referencia explicito

//por interpolación
//todo string se puede formatear
WriteLine($"Hello {Name}, today is: {today} and my number is {number3}");

#region SizeOf
// sizeof() es un operador, de que tamaño es el numero de variable que se le esta mandando
//:N0 formateo
WriteLine($"Size of Int is: {sizeof(int)}Bytes, min value {int.MinValue} and Max Value {int.MaxValue}");
WriteLine($"Size of float is: {sizeof(float)}Bytes, min value {float.MinValue} and Max Value {float.MaxValue}");
WriteLine($"Size of double is: {sizeof(double)}Bytes, min value {double.MinValue:N0} and Max Value {double.MaxValue:N0}");
WriteLine($"Size of decimal is: {sizeof(decimal)}Bytes, min value {decimal.MinValue} and Max Value {decimal.MaxValue}");//es mas exacto
WriteLine($"Size of char is: {sizeof(char)}Bytes, min value {char.MinValue} and Max Value {char.MaxValue}");
WriteLine($"Size of long is: {sizeof(long)}Bytes, min value {long.MinValue} and Max Value {long.MaxValue}");
#endregion