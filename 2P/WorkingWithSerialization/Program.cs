using PA17B.Shared;
using System.Xml.Serialization; //XmlSerializer
using Microsoft.VisualBasic;
using static System.Environment;
using static System.IO.Path;
using static System.IO.Directory;
// alias
using FastJson = System.Text.Json.JsonSerializer;

List<Person> people = new()
{
    new (30000M)
    {
        Name = "Gretta",
        LastName = "Medrano",
        DateOfBirth = new(year: 2005, month: 11, day: 02)
    },

    new(20000M)
    {
        Name = "Jared",
        LastName = "Flores",
        DateOfBirth = new(year: 2001, month: 03, day: 06)
    },

    new(40000M)
    {
        Name = "Denahi",
        LastName = "Lopez",
        DateOfBirth = new(year: 2004, month: 08, day: 08)
    },

    new(8000M)
    {
        Name = "Fernando",
        LastName = "Garcia",
        DateOfBirth = new(year: 2005, month: 10, day: 04),
        Children = new()
        {
            new(0M)
            {
                Name = "Marisol",
                LastName = "Garcia",
                DateOfBirth = new(year: 2023, month: 10, day: 02)
            },

            new(0M)
            {
                Name = "Cesar",
                LastName = "Apolinar",
                DateOfBirth = new(year: 2021, month: 08, day: 20)
            },
        }
    },
};

//Poner informacion en algun tipo de archivo, crea el archivo y lo escribe
XmlSerializer xs = new(type: people.GetType());// Necesita saber de que tipo es lo que va a serializar, NameParamethers
string path = Combine(GetCurrentDirectory(), "people.xml");
// 3 pajaros 1 tiro
// Explicit declaration
using (FileStream stream = File.Create(path))
{
    // serialize, se necesita de un constructor vacio siempre para poder serializar de forma nula
    xs.Serialize(stream, people); // En donde y quien abrio el archivo
}

// No se pueden serializar delegate
//READ
WriteLine($"Written {new FileInfo(path).Length:N0} bytes of XML on {path}");
WriteLine(File.ReadAllText(path));

#region De-serialize
    WriteLine($"Deserialize XML file");
    using (FileStream xmlLoad = File.Open(path, FileMode.Open))
    {
        //DEserialize
        List<Person>? loadPeople = xs.Deserialize(xmlLoad) as List<Person>; // as es para el casteo
        if(loadPeople is not null)
        {
            foreach(Person p in loadPeople)
            {
                WriteLine($"{p.Name} has {p.Children?.Count} children");
            }
        }
    }
#endregion

#region Serialize JSON
    string jsonPath = Combine(CurrentDirectory, "people.json");
    using(StreamWriter jsonStream = File.CreateText(jsonPath))
    {
        // Json object that speak JSON
        Newtonsoft.Json.JsonSerializer jss = new();
        jss.Serialize(jsonStream, people);
    }

    WriteLine($"Written {new FileInfo(jsonPath).Length:N0} bytes of JSON on {jsonPath}");
    WriteLine(File.ReadAllText(jsonPath));
#endregion

#region DeSerialize JSON
    WriteLine("Deserialize JSON");
    using(FileStream jsonLoad = File.Open(jsonPath, FileMode.Open))
    {
        // deserialize the graph object into a LIST<Person>
        // Sincrono: una accion a la vez, se acaba una y sigue la otra, como cuando entra a una función
        // Asincrono: hacer varias acciones a la vez, poner a hacer una tarea mientras se acaba la otra
        // Cuando se utilizan json lo mejor es que se haga en asincrono
        // Primero saca el tipo al cual se desea convertir, y luego se castea
        List<Person>? loadedPeople = await FastJson.DeserializeAsync(utf8Json: jsonLoad, returnType: typeof(List<Person>)) as List<Person>;
        if(loadedPeople is not null)
        {
            foreach(Person p in loadedPeople)
            {
                WriteLine($"{p.Name} has {p.Children?.Count} children ");
            }
        }   
    }

    /*
        async Task<string> ReturnName (string a) // async: solo se puede para metodos. Task<> tipo de dato generico, o se esta ejecutando o esta fallando o se ejecuto
        {
            ...
            return await "A" + "B"; // await: señala que se ha creado una
        }

        Practica:
        Los campos del almacenista:
        ID
        Modelo
        Descripcion
        Año de entrada
        Marca
        Categoria   Digital y Analogico, Uno donde estan los analogicos (ID), uno de los digitales (ID), uno donde todos(acomodado por año de entrada) en orden ascendente
        Precio Inicial
        Precio Actual

        Campos de inicio del almacenista
        ID
        Primer Nombre       Encriptados
        Segundo Nombre      Encriptados
        Password            Encriptados
        Año de Mantenimiento
        Tipo de Usuario

        El encriptado puede ser AES, SDA, MDS, SHA -1...-13...-256, AASH-1
        Se tienen que serializar

        Login
        Agregar usuario, un usuario por default
        Primer Nombre y su Password
        Tiene que poder Agregar, Editar, Eliminar, Cambiar contraseña y Hacer un reporte (solo elegir uno de los campos del almacenista, acomodarlos y generarlo) 

        10 Unit Testing

        Generar Xml y Json, e imprimirlo en la terminal
    */
#endregion