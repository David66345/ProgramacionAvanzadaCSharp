using static System.IO.Directory;// crear o eliminar carpetas
using static System.IO.Path;// crear URLS // C://Documentos
using static System.Environment;// OS, Users, permisos

#region Knowing directory Stuff
    SectionTitle("Cross Platform Environment");
    WriteLine($"{"Path.PathSeparator",-33} {PathSeparator}");//La ruta donde esta actualmente
    WriteLine($"{"Path.Directory",-33} {DirectorySeparatorChar}");//Directorio en el que se esta actualmente
    WriteLine($"{"Directory.GetCurrentDirectory",-33} {GetCurrentDirectory()}");
    WriteLine($"{"Directory.CurrentDirectory",-33} {CurrentDirectory}");
    WriteLine($"{"Enviroment.SystemDirectory",-33} {SystemDirectory}");//Donde esta el sistema operativo
    WriteLine($"{"Path.GetTempPath",-33} {GetTempPath()}");//Folder temporal para recuperar informacion
    WriteLine($"{"Directory.SpecialFolder",-33} {GetFolderPath(SpecialFolder.System)}");//Donde esta el sistema operativo
    WriteLine($"{"Directory.ApplicationData",-33} {GetFolderPath(SpecialFolder.ApplicationData)}");//Los documentos propios pertenecientes a las aplicaciones instaladas
    WriteLine($"{"Directory.MyDocuments",-33} {GetFolderPath(SpecialFolder.MyDocuments)}");//Documentos propios
#endregion

#region Managin Drives
    SectionTitle("Manage Drives");
    WriteLine($"{"NAME",-30} | {"TYPE",-10} | {"FORMAT",-7} | {"SIZE",18} | {"FREE SPACE",18}");
    foreach(DriveInfo drive in DriveInfo.GetDrives()) //DriveInfo : es para obtener toda la informacion de lo 
    {
        if(drive.IsReady) //Es un booleano que verfica si el procesador esta ocupando atendiendo otra tarea
        {
            WriteLine($"{drive.Name,-30} | {drive.GetType(),-10} | {drive.DriveFormat,-7} | {drive.TotalSize,18} | {drive.TotalFreeSpace,18}");
        }
    }
#endregion

#region Manage Directories
    SectionTitle("Manage Directories");
    string newFolder = Combine(GetFolderPath(SpecialFolder.MyDocuments) , "New Folder");//Crear la URL a seguir
    WriteLine("Working with New Folder");
    WriteLine("Creating New Folder");
    CreateDirectory(newFolder);//Crea la carpeta
    WriteLine($"Does it exist? : {Path.Exists(newFolder)}");
#endregion

#region Managing Files
    SectionTitle("Managing Files");
    string dir = Combine(GetFolderPath(SpecialFolder.MyDocuments), "OutPutFiles");
    CreateDirectory(dir);
    string textFile = Combine(dir, "Dummy.txt");
    string backUpFile = Combine(dir, "Dummy.bak");
    WriteLine($"Working with {textFile}");
    WriteLine($"Does it Exists? : {Path.Exists(textFile)}");

    //Writing on Files
    //StreamWriter
    StreamWriter textWriter = File.CreateText(textFile);// Se enecesita de alguien que escriba
    textWriter.WriteLine("Hello my bro");//Hasta que se da el WriteLine se abre
    textWriter.Close();
    //Una vez que lo creas se tiene que cerrar, sino se puede corromper el archivo
    WriteLine($"Does it Exists? : {Path.Exists(textFile)}");

    //backUp
    // Copia del archivo
    File.Copy(sourceFileName: textFile, destFileName: backUpFile, overwrite: true); // El primero es el origen y el segundo el origen, por ultimo, el overwrite para sobreescribir
    WriteLine($"Does Back Up it Exists? : {Path.Exists(backUpFile)}");
    ReadLine();
    // Cuando se trabaja con archivos, hay que se asegurarse que la terminacion sea la correcta (extencion)

    //File.Delete(textFile);
    //WriteLine($"Does it Exists? : {Path.Exists(textFile)}");

    //READ from file
    WriteLine($"Reading contents from {backUpFile}");
    StreamReader textReader = File.OpenText(backUpFile);//Es utilizado unicamente para leer
    WriteLine(textReader.ReadToEnd());
    textReader.Close();
#endregion