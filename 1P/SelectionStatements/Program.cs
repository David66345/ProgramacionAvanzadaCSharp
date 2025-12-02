/*
if(expression){
    here if true
}else if (expression){

}else{
    if no one was true
}
*/

using System.IO.Compression;

string password = "GossipGirl";
if(password.Length < 10)
{
    WriteLine("Your password is too short. Use at least 10 chracters");
}
else
{
    WriteLine("You password is strong");
}

//pattern matching with if
object o = "3";//infiere el tipo de dato
int j = 4;
//is, izquierda-varaiable previamente declarada | derecha-con lo que se quiere comparar
if(o is int i/*reference out*/)//checar que la variable sea entero
{
    WriteLine($"i * j = {i} * {j}");
}
else
{
    WriteLine("o is not correct type of data");
}

int number = Random.Shared.Next(1,7);
WriteLine($"My random number is {number}");
switch(number)
{
    case 1:
        WriteLine("One");
        break;
    case 2:
        WriteLine("Two");
        goto case 1;
    case 3:
    case 4:
        WriteLine("Three or Four");
        goto case 2;
    case 5:
        goto A_Label;
    dafault:
        WriteLine("Default");
        break;
}

WriteLine("After the switch");
A_Label:
WriteLine("After A_Label");

//pattern match switch
Animal?[] animals = new Animal[]//Se puede duardar porque hereda
{
    new Cat {
        Name = "Pancha",
        Born = new(year: 2001, month: 1, day: 21),
        IsDomestic = true,
        IsPoisonous = false,
        Legs = 4
    }, //Declaracion explicita, es un arreglo, se separa por comas

    new Pig{
        Name = "Oreo",
        Born = new(year: 2012, month: 4, day:23),
        IsDomestic = true,
        Legs = 4
    },

    new Dog{
        Name = "Pato",
        Born = new(year: 1999, month: 4, day:12),
        IsDomestic = true,
        Legs = 3
    }//Tenemos una coleccion de animales
};

foreach(Animal? animal in animals)
{
    //pattern matching 
    string message = String.Empty;
    #region Old Switch
    switch(animal)
    {
        case Cat fourLegCat when fourLegCat.Legs == 4://se pueden hacer estas condiciones cuando se crean 
            message = $"The cat named {fourLegCat.Name} has four legs.";
            break;
        case Pig oreo when oreo.Name == "oreo"://como hay validaciones generales, no llega a el
            message = $"The pig is named {oreo.Name} and is CUTE AF";
            break;
        case Dog pato when pato.Age == 10 && pato.Legs == 3:
            message = $"You should say goodbye to {pato.Name}";
            break;
        case Cat cat when cat.IsPoisonous://valor por default de falso
            message = $"Do not bother that michi";
            break;
        case null:
            message = "Do not have info of that animal";
            break;
    }    
    #endregion

    #region Simplified switch
        message = animal switch
        {
            //lamda, evalua una validacion sin necesidad de volver a declarar una varaiable, lo llama para poder ejecutarlo
            Cat threeLegedCat when threeLegedCat.Legs == 3 => $"The cat {threeLegedCat.Name} has three legs.",//, is case
            Pig chanchito when chanchito.IsDomestic => $"You have a wild boar there mate",
            null => "That animal is null",
            _ => "I couldn't find that aimal"//_ is default
        };
    #endregion
    WriteLine(message);
}







