using static System.Console;

static bool EsValido(string s)
{
    // Creamos una pila para almacenar los corchetes abiertos
    Stack<char> pila = new Stack<char>();

    // Iteramos a través de cada carácter en la cadena
    foreach (char c in s)
    {
        if (c == '(' || c == '[' || c == '{')
        {
            // Si encontramos un corchete abierto, lo agregamos a la pila
            pila.Push(c);
        }
        else
        {
            // Si encontramos un corchete cerrado, verificamos si la pila está vacía
            if (pila.Count == 0)
            {
                return false; // No hay un corchete abierto correspondiente
            }
            // Verificamos si el corchete cerrado coincide con el último corchete abierto
            char ultimoAbierto = pila.Pop();
            if (c == ')' && ultimoAbierto != '(' ||
                c == ']' && ultimoAbierto != '[' ||
                c == '}' && ultimoAbierto != '{')
            {
                return false; // Los corchetes no coinciden
            }
        }
    }

    // Verificamos si quedan corchetes abiertos sin cerrar
    return pila.Count == 0;
}


string ejemplo1 = "{(]}";
string ejemplo2 = "()[]{}";
string ejemplo3 = "({[]})";

WriteLine("Escribe una serie de parentesis (), corchetes [] o llaves{}: ");
string? ejemploEscrito = ReadLine();

WriteLine(EsValido(ejemplo1)); // Debería imprimir False
WriteLine(EsValido(ejemplo2)); // Debería imprimir True
WriteLine(EsValido(ejemplo3)); // Debería imprimir True
WriteLine(EsValido(ejemploEscrito));//Imprimira de acuerdo a lo que se introduzca