using static System.Console;
using static System.Convert;

byte[] byteArreglo = new byte[128]; //arreglo unidimensional de tipo byte de espacio 128
Random random= new Random();//instancia que se utilizara para generar valores aleatorios
random.NextBytes(byteArreglo);//llena el arreglo
ImprimirArregloHexa(byteArreglo);//se pasa como argumento el arreglo byteArreglo
ConvertirBase64(byteArreglo);//se pasa como argumento el arreglo byteArreglo

static void ImprimirArregloHexa(byte[] byteArreglo)//funcion para imprimir el arreglo de Bytes en Hexadecimal
{
    WriteLine("\nBinary Object as bytes:");
    foreach (byte b in byteArreglo)//foreach para recorrer cada elemento a traves de cada byte en el arreglo
    {
        Write($"{b:X2} ");//formato X2, es para imprimir en hexadecimal con dos digitos
    }
    Write("\n");
}

static void ConvertirBase64(byte[] byteArreglo){//funcion para convertir a String Base 64
    string stringBase64 = Convert.ToBase64String(byteArreglo);//se hace la conversion a una cadena en formato Base64
    WriteLine("\nBinary Object as Base64:");
    WriteLine(stringBase64);
}