//Unary Operators, un solo operador
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

int a =3;
a ++;//Primero suma y luego lo asigna
a --;
++ a;//Primero lo asigna y luego lo suma, recorrer negativamente arreglos
-- a;

//Binary Operators, neesitan dos operadores
decimal b = 11;
decimal c = 3;
WriteLine($"b + c = {b + c}");
WriteLine($"b - c = {b - c}");
WriteLine($"b * c = {b * c}");
WriteLine($"b / c = {b / c}");
WriteLine($"b % c = {b % c}");

//Assignment Operators
int d = 6;
d  += 3;
d -= 3;
d *= 3;
d /= 3;

WriteLine($"d += 3 {d += 3}");
WriteLine($"d -= 3 {d -= 3}");
WriteLine($"d *= 3 {d *= 3}");
WriteLine($"d /= 3 {d /= 3}");

//Logical Operators
// & |
bool e = true;
bool f = false;
WriteLine("AND Table");
WriteLine("AND e    |      f");
WriteLine($"e| {e & e, -5} | {e & f, -5}");
WriteLine($"f| {f & e, -5} | {f & f, -5}");

WriteLine("OR Table");
WriteLine("OR e    |      f");
WriteLine($"e| {e | e, -5} | {e | f, -5}");
WriteLine($"f| {f | e, -5} | {f | f, -5}");

WriteLine("XOR Table");
WriteLine("XOR e    |      f");
WriteLine($"e| {e ^ e, -5} | {e ^ f, -5}");
WriteLine($"f| {f ^ e, -5} | {f ^ f, -5}");

//Conditional Operators
// && ||
static bool DoStuff(){
    WriteLine("I'm working... wink wink");
    return true;

}

WriteLine($"e & DoStuff() = {e & DoStuff()}");//{expression}
WriteLine($"f & DoStuff() = {f & DoStuff()}");
WriteLine($"e & DoStuff() = {e && DoStuff()}");//verifica que ambos sean true, si es asi lo ejecuta
WriteLine($"f & DoStuff() = {f && DoStuff()}");

//Miscellaneous Operators
//sizeof(), nameof(), getType(), son unarios, obtienen del operador
int age = 12;
char firstDigit = age.ToString()[0];
//() Operador de Invocacion
//[] Operador de Indice
//. Operador de Acceso
//= Operador de asignacion
