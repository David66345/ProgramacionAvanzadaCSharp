using static System.Console;

//Margins
//{index [,alignment] numeric [:format String]}
string strawberryText = "Strawberry";
int strawberryCount = 1234;
string mangoText = "Mango";
int mangoCount = 43000;
//Headers
WriteLine("{0,-10} {1,6}",arg0:"Name",arg1:"Count");
//1st Row
WriteLine("{0,-10} {1,6:N0}",arg0: strawberryText, arg1: strawberryCount);
//2nd Row
WriteLine("{0,-10} {1,6:N0}",arg0: mangoText, arg1: mangoCount);

#region Datos del usuario
    Write("Type your name and press Enter: ");
    string firstName = ReadLine();
    Write("Type your age and press Enter: ");
    string age = ReadLine();
    WriteLine($"You look good to for {age}");
#endregion

#region Infer Types
    // Pros: Puede transferir cualquier tipo de dato
    // Cons: No infiere los metodos y las propiedades
    object objectNumber = 13;
    WriteLine(objectNumber.GetType());

    //Pros: aloja memoria en el CPU, solo accesible, infiere los metodos
    //Cons: No quita o no la desaloja la memoria  
    dynamic nameCaps = "MAURICIOOOOOO";

    //Pros: hasta que sabe el tipo de dato lo aloja en la memoria
    //Cons: tipos muy complejos lo confunden
    var nameLower = "Diego";
#endregion