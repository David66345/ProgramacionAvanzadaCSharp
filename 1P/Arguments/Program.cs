WriteLine($"There are {args.Length} arguments");

foreach(var argument in args){//es para colecciones
    WriteLine(argument);
}

if(args.Length<3){
    WriteLine("You must enter at least 2 colors and size, e.g:");
    WriteLine("dotnet run red yellow 50");
    return;//se sale del bloque actual
}

//first color
ForegroundColor= (ConsoleColor)Enum.Parse(enumType:typeof(ConsoleColor),value:args[0],ignoreCase:true);

//second color
BackgroundColor = (ConsoleColor)Enum.Parse(enumType:typeof(ConsoleColor),value:args[1],ignoreCase:true);

//cursor size
try{
    CursorSize = int.Parse(args[2]);
}
catch (PlatformNotSupportedException){
    WriteLine("The current plataform does not support changing the size of the cursor");
}