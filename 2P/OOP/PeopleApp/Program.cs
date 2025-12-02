using PA17B.Shared;
using System.Collections.Generic;//libreria que contiene todas la colecciones 
using static PA17B.Shared.Person;

Person kaleb = new(Name: "Kaleb",
dateOfBirth: new DateTime(2005,12,21),
favoriteFood: FavoriteFood.Tacos,
wantChildren: true);
WriteLine($"Kaleb is {kaleb.ToString}");

WriteLine(format: "{0} was born on {1:dddd: d MMMM yyyy}",arg0:kaleb.Name,arg1:kaleb.DateOfBirth);
//Todo se puede poner en una coleccion
//Una coleccion nunca se debe de inicializar en el main

//se inicializa la lista
kaleb.Children!.Add(//! : omite los posible null references
    new Person{
        Name = "Kaleb Jr",
        DateOfBirth = new DateTime(2023, 09, 18)
    }
);

//Iterate through collection Children
//foreach solo aplica a colecciones que tienen el puntero next
//int[] arr = new int[] {1,2,3,4,5,9};
//El item debe de ser del mismo tipo de la coleccion, var se encarga de saber cual es
//foreach (item iterator in COLLECTION) 
foreach(var children in kaleb.Children)//Solo funciona para colecciones
{
    WriteLine($"A children of {kaleb.Name} is {children.Name}");//accede a sus campos, todavia no son propiedades
}

Person perla = new Person(Name: "Perla",
dateOfBirth: new DateTime(2004,06,04),
favoriteFood: FavoriteFood.Pozole,
wantChildren: false);

BankAccount.InterestRate = 0.012M;
perla.bankAccount.AccountName = "Retiro a los 40";
perla.bankAccount.Balance = 1600M;
WriteLine($"Perla has invested {perla.bankAccount.Balance * BankAccount.InterestRate}");

//AddRange: toma el primer objeto que se tomara, y el indice donde esta, metodo de las colecciones
//AddRange(item, index)
//AddRange(item, [index,index])
//Count: es una propiedad, determina el numero de elementos que contiene la coleccion
//Next: toda coleccion tiene este puntero, el puntero apunta al siguiente

//Dictionary
//Can have multiple keys, and duplicated keys
//Can have multiples values and duplicated ones

//Los Genericos usualmente son colecciones, y son cualquier tipo
//Los diccionarios necesitan una tupla, es de dos, necesita <TKey, TValue>
//Los diccionarios pueden guardar elementos, y ser duplicados, son colecciones
Dictionary<int, string> lookUpInString = new();
lookUpInString.Add(1, "Alpha");
lookUpInString.Add(2, "Delta");
lookUpInString.Add(3, "Gamma");
lookUpInString.Add(4, "Tetha");
//Rule N1: Generic Types need the key to be the SAME type, llave del mismo tipo
//lookUpInString.Add(perla, "Alpha");// so... this shit is an error, deberia ser tipo Person para que acepte a perla
//specifically cannot convert from Person int

//Como iterar, toda coleccion con Keys debe iterarse a traves de ellas

foreach(var key in lookUpInString.Keys)//En vez de guardar un solo valor es una tupla
{
    WriteLine($"Key is : {key} has value of : {lookUpInString[key]}");//La Key ayuda a encontrar el value
}

//Diccionario de diccionario: Dic < , Dic < , > > = new();
//Contains() : busca dentro del diccionario
//Count() : cuenta lo que tiene el diccionario

//Delegates, llamadas anonimas
//Es un puntero o variable que tiene la referencia de una funcion a la cual apunta
//Es una variable que manda a llamar a un metodo
//Primera regla que las Signature hagan matching
Person Jared = new();
int answer = Jared.MethodIWantToCall("Jared");
WriteLine(answer);

//Using a delegate, se necesita crear un delegate primero
DelegateWithMatchingSignature d = new(Jared.MethodIWantToCall);
int answer2 = d("Perla");

//Using 3rd example of delegates , assign and trigger
Jared.Shout = Jared_Shout;//Jared es el intermediario para poder utilizar el delegate, en cuanto se ejecuta empieza a estar escuchando automaticamente
//El delegate sabe a quien debe llamar
//Trigger
Jared.Poke();
Jared.Poke();
Jared.Poke();
Jared.Poke();
Jared.Poke();