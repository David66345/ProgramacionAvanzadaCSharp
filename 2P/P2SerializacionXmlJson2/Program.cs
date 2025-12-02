using P2AlmacenistaUsuario;
using System.Xml.Serialization; //XmlSerializer
using static System.Environment;
using static System.IO.Path;
using static System.IO.Directory;
using System.Security.Cryptography;
// alias
using FastJson = System.Text.Json.JsonSerializer;
using System.Text;
using System.Text.RegularExpressions;

#region Listas
List<Usuario> usuarios = new List<Usuario>();
    List<Usuario> usuariosDesencriptados = new List<Usuario>();
    List<Equipo> equipos = new List<Equipo>();
#endregion

#region Cargar archivos
    CargarUsuariosAsync(usuarios);
    CargarUsuariosDesencriptadosAsync(usuariosDesencriptados);
    CargarEquiposAsync(equipos);
#endregion

#region Login
    WriteLine("Bienvenido al sistema de gestión de equipos.");
    bool autenticado = false;
    Usuario? usuarioAutenticado = null;

    do
    {
        Write("Ingrese su nombre de usuario: ");
        string? nombre = ReadLine();
        Write("Ingrese su contraseña: ");
        string? contrasena = ReadLine();
        usuarioAutenticado = AutenticarUsuario(usuariosDesencriptados, nombre, contrasena);
        if (usuarioAutenticado != null || (nombre == "invitado" && contrasena == "123456"))
        {
            autenticado = true;
            WriteLine("Contrasena correcta");
        }
        else
        {
            WriteLine("Usuario o contraseña incorrectos. Intente nuevamente.");
        }
    } while (!autenticado);
#endregion

#region Menu
    bool salir = false;

    while (!salir)
    {
        WriteLine("\nMenú Principal:");
        WriteLine("1. Agregar usuario");
        WriteLine("2. Agregar un equipo al almacén");
        WriteLine("3. Editar la información de un equipo");
        WriteLine("4. Eliminar un equipo del almacén");
        WriteLine("5. Cambiar contraseña");
        WriteLine("6. Generar un reporte de equipos");
        WriteLine("7. Salir");
        Write("Seleccione una opción: ");
        int opcion;
        if (int.TryParse(ReadLine(), out opcion))
        {
            switch (opcion)
            {
                case 1:
                    AgregarUsuario(usuarios, usuariosDesencriptados);
                    // Actualizar los archivos XML y JSON con la nueva información
                    GuardarUsuarios(usuarios);
                    GuardarUsuariosDesencriptados(usuariosDesencriptados);
                    WriteLine("Usuario agregado correctamente.");
                    break;
                case 2:
                    AgregarEquipo(equipos);
                    // Actualizar los archivos XML y JSON con la nueva información
                    GuardarEquipos(equipos);
                    WriteLine("Equipo agregado correctamente.");
                    break;
                case 3:
                    EditarEquipo(equipos);
                    break;
                case 4:
                    EliminarEquipo(equipos);
                    break;
                case 5:
                    CambiarContrasena(usuarios, usuariosDesencriptados, usuarioAutenticado);
                    CargarUsuariosAsync(usuarios);
                    CargarUsuariosDesencriptadosAsync(usuariosDesencriptados);
                    break;
                case 6:
                    GenerarReporteEquipos(equipos);
                    break;
                case 7:
                    salir = true;
                    break;
                default:
                    WriteLine("Opción no válida. Intente nuevamente.");
                    break;
            }
        }
        else
        {
            WriteLine("Opción no válida. Intente nuevamente.");
        }
    }
#endregion

#region Agregar
    // Métodos para realizar las operaciones requeridas
    static void AgregarUsuario(List<Usuario> usuarios, List<Usuario> usuariosDesencriptados)
    {
        try
        {
            WriteLine("Agregar un nuevo Usuario");
            int id;
            do
            {
                Write("Id (número único comenzando desde 1): ");
            } while (!int.TryParse(ReadLine(), out id) || ExisteUsuarioConId(id, usuarios));

            Write("Primer Nombre (solo se permiten letras): ");
            string? nombre = ReadLine();

            if(!ValidarPalabra(nombre))
            {
                WriteLine("Nombre invalido");
                return;
            }

            Write("Apellido (solo se permiten letras): ");
            string? apellido = ReadLine();
            
            if(!ValidarPalabra(apellido))
            {
                WriteLine("Apellido invalido");
                return;
            }

            Write("Contraseña (se permiten letras y números): ");
            string? contrasena = ReadLine();

            WriteLine("Fecha de nacimiento (YYYY-MM-DD): ");
            Write("\tAño: ");
            string? anoNacimientoString = ReadLine();
            int anoNacimiento = int.Parse(anoNacimientoString);
            Write("\tMes: ");
            string? mesNacimientoString = ReadLine();
            int mesNacimiento = int.Parse(mesNacimientoString);
            Write("\tDia: ");
            string? diaNacimientoString = ReadLine();
            int diaNacimiento = int.Parse(diaNacimientoString);

            WriteLine("Tipos de usuarios:");
            WriteLine("\t1.Almacenista");
            WriteLine("\t2.Docente");
            WriteLine("\t3.Estudiante");
            Write("Elige un tipo de usuario: ");

            string? opcionTipoUsuario = ReadLine();
            string? tipoUsuario = "";

            switch(opcionTipoUsuario)
            {
                case "1":
                    tipoUsuario = "Almacenista";
                    break;
                case "2":
                    tipoUsuario = "Docente";
                    break;
                case "3":
                    tipoUsuario = "Estudiante";
                    break;
                default:
                    WriteLine("No es una opcion valida");
                    return;
            }
            
            //string contrasenaHash = CalcularSHA1Hash(contrasena);
            string nombreEncriptado = RSAEncryption.Encrypt(nombre);
            string apellidoEncriptado = RSAEncryption.Encrypt(apellido);
            string contrasenaEncriptado = RSAEncryption.Encrypt(contrasena);

            // Crear una instancia de Usuario
            Usuario nuevoUsuario = new()
            {
                Id = id,
                Nombre = nombreEncriptado,
                Apellido = apellidoEncriptado,
                Contrasena = contrasenaEncriptado,
                FechaNacimiento = new(year: anoNacimiento, month: mesNacimiento, day: diaNacimiento),
                TipoUsuario = tipoUsuario
            };

            Usuario nuevoUsuarioDescencriptado = new()
            {
                Id = id,
                Nombre = nombre,
                Apellido = apellido,
                Contrasena = contrasena,
                FechaNacimiento = new(year: anoNacimiento, month: mesNacimiento, day: diaNacimiento),
                TipoUsuario = tipoUsuario
            };

            // Agregar el nuevo usuario a la lista de usuarios
            usuarios.Add(nuevoUsuario);
            usuariosDesencriptados.Add(nuevoUsuarioDescencriptado);

            ImprimirListaUsuarios(usuariosDesencriptados);
        }
        catch(FormatException)
        {
            WriteLine("Cometio un error en el formato");
        }
        catch(CryptographicException cEx)
        {
            WriteLine($"Surgio un problema al encriptar los datos: {cEx.Message}");
        }
        catch(OverflowException oEx)
        {
            WriteLine($"Puso una cantidad demasiado grande {oEx.Message}");
        }
    }

static void AgregarEquipo(List<Equipo> equipos)
    {
        try
        {

            // Implementa la lógica para agregar un usuario aquí
            WriteLine("Agregar un nuevo Equipo");
            int id;
            do
            {
                Write("Id del equipo (número único comenzando desde 1): ");
            } while (!int.TryParse(ReadLine(), out id) || ExisteEquipoConId(id, equipos));

            Write("Modelo del equipo (se permiten letras y numeros): ");
            string? modelo = ReadLine();

            Write("Descripcion del equipo (solo se permiten letras): ");
            string? descripcion = ReadLine();

            if(!ValidarPalabra(descripcion))
            {
                WriteLine("Descripcion invalida");
                return;
            }

            WriteLine("Fecha de entrada del equipo (YYYY-MM-DD): ");
            Write("\tAño: ");
            string? anoEntradaString = ReadLine();
            int anoEntrada = int.Parse(anoEntradaString);
            Write("\tMes: ");
            string? mesEntradaString = ReadLine();
            int mesEntrada = int.Parse(mesEntradaString);
            Write("\tDia: ");
            string? diaEntradaString = ReadLine();
            int diaEntrada = int.Parse(diaEntradaString);
            
            Write("Marca del equipo (se permiten letras y números): ");
            string? marca = ReadLine();

            WriteLine("Categoría del equipo:");
            WriteLine("\t1. Digital");
            WriteLine("\t2. Analogico");
            Write("Elige de que tipo es: ");

            string? opcionTCategoria = ReadLine();
            string? categoria = "";

            switch(opcionTCategoria)
            {
                case "1":
                    categoria = "Digital";
                    break;
                case "2":
                    categoria = "Analogico";
                    break;
                default:
                    WriteLine("No es una opcion valida");
                    return;
            }

            Write("Precio Inicial del equipo: ");
            string? precioInicialString = ReadLine();
            double precioInicial = double.Parse(precioInicialString);
            
            Write("Precio Actual del equipo: ");
            string? precioActualString = ReadLine();
            double precioActual = double.Parse(precioActualString);

            // Crear una instancia de Usuario
            Equipo nuevoEquipo = new()
            {
                Id = id,
                Modelo = modelo,
                Descripcion = descripcion,
                FechaEntrada = new(year: anoEntrada, month: mesEntrada, day: diaEntrada),
                Marca = marca,
                Categoria = categoria,
                PrecioInicial = precioInicial,
                PrecioActual = precioActual
            };


            // Agregar el nuevo usuario a la lista de usuarios
            equipos.Add(nuevoEquipo);

            ImprimirListaEquipos(equipos);
        }
        catch (FormatException)
        {
            WriteLine("Cometio un error en el formato");
        }
        catch(OverflowException oEx)
        {
            WriteLine($"Puso una cantidad demasiado grande {oEx.Message}");
        }
    }
#endregion

#region Validaciones de datos: Existe Id y solo letras
    static bool ExisteUsuarioConId(int id, List<Usuario> usuarios)
    {
        // Verifica si ya existe un usuario con el mismo ID en la lista de usuarios
        return usuarios.Any(u => u.Id == id);
    }

    static bool ExisteEquipoConId(int id, List<Equipo> equipos)
    {
        // Verifica si ya existe un usuario con el mismo ID en la lista de usuarios
        return equipos.Any(equipo => equipo.Id == id);
    }

    static bool ValidarPalabra(string palabra)
    {
        // Utilizamos una expresión regular para validar que el nombre contenga solo letras (mayúsculas y minúsculas).
        return Regex.IsMatch(palabra, @"^[a-zA-Z]+$");
    }
#endregion

#region Imprimir Listas
    static void ImprimirListaUsuarios(List<Usuario> usuarios)
    {
        WriteLine("\nLista de Usuarios:");
        ImprimirLineasUsuarios();
        WriteLine($"{"Id",-4} | {"Nombre",-20} | {"Apellido",-20} | {"Contrasena",-15} | {"Fecha Nacimiento",15}{"| Tipo Usuario",24} |");
        ImprimirLineasUsuarios();
        foreach(Usuario u in usuarios)
        {
            WriteLine($"{u.Id, -4} | {u.Nombre,-20} | {u.Apellido,-20} | {u.Contrasena,-15} | {u.FechaNacimiento,15} | {u.TipoUsuario,10}   |");
        }
        ImprimirLineasUsuarios();
    }

    static void ImprimirListaEquipos(List<Equipo> equipos)
    {
        WriteLine("\nLista de Equipos:");
        ImprimirLineasEquipos();
        WriteLine($"{"Id",-4} | {"Modeelo",-20} | {"Descripcion",-20} | {"Fecha Entrada",-15} {"| Marca",17} {"| Categoria",21} {"| Precio Inicial",22} {"| Precio Actual",16} |");
        ImprimirLineasEquipos();
        foreach(Equipo u in equipos)
        {
            WriteLine($"{u.Id, -4} | {u.Modelo,-20} | {u.Descripcion,-20} | {u.FechaEntrada,-15} | {u.Marca,-15} | {u.Categoria,-15} | {u.PrecioInicial,-15} | {u.PrecioActual,-10}    |");
        }
        ImprimirLineasEquipos();
    }

    static void ImprimirLineasUsuarios()
    {
        for(int i = 0; i <= 112; i++)
        {
            Write("-");
        }
        WriteLine();
    }
    
    static void ImprimirLineasEquipos()
    {
        for(int i = 0; i <= 149; i++)
        {
            Write("-");
        }
        WriteLine();
    }
#endregion

#region Editar Equipos
    static void EditarEquipo(List<Equipo> equipos)
    {
        try
        {

            ImprimirListaEquipos(equipos);
            if(equipos.Count != 0)
            {

                Write("Ingrese el ID del equipo que desea editar: ");
                if (int.TryParse(ReadLine(), out int idEquipo))
                {
                    Equipo? equipoAEditar = equipos.FirstOrDefault(e => e.Id == idEquipo);

                    if (equipoAEditar != null)
                    {
                        WriteLine("Ingrese los nuevos valores para el equipo:");
                        Write("Modelo: ");
                        equipoAEditar.Modelo = ReadLine();

                        Write("Descripción: ");
                        equipoAEditar.Descripcion = ReadLine();

                        WriteLine("Fecha de Entrada (YYYY-MM-DD): ");
                        Write("\tAño: ");
                        string? anoEntradaString = ReadLine();
                        int anoEntrada = int.Parse(anoEntradaString);
                        Write("\tMes: ");
                        string? mesEntradaString = ReadLine();
                        int mesEntrada = int.Parse(mesEntradaString);
                        Write("\tDia: ");
                        string? diaEntradaString = ReadLine();
                        int diaEntrada = int.Parse(diaEntradaString);

                        //DateTime fechaEntrada = new(year: anoEntrada, month: mesEntrada, day: diaEntrada);
                        
                        if (DateTime.TryParse($"{anoEntrada}-{mesEntrada}-{diaEntrada}", out DateTime fechaEntrada))
                        {
                            equipoAEditar.FechaEntrada = fechaEntrada;

                            Write("Marca: ");
                            equipoAEditar.Marca = ReadLine();

                            WriteLine("Categoría (Digitales o Analogicos): ");
                            WriteLine("\t1. Digital");
                            WriteLine("\t2. Analogico");
                            Write("Elige de que tipo es: ");

                            string? opcionTCategoria = ReadLine();
                            string? categoria = "";

                            switch(opcionTCategoria)
                            {
                                case "1":
                                    categoria = "Digital";
                                    break;
                                case "2":
                                    categoria = "Analogico";
                                    break;
                                default:
                                    WriteLine("No es una opcion valida");
                                    break;
                            }

                            equipoAEditar.Categoria = categoria;

                            Write("Precio Inicial: ");
                            if (double.TryParse(ReadLine(), out double precioInicial))
                            {
                                equipoAEditar.PrecioInicial = precioInicial;

                                Write("Precio Actual: ");
                                if (double.TryParse(ReadLine(), out double precioActual))
                                {
                                    equipoAEditar.PrecioActual = precioActual;

                                    WriteLine("Equipo editado con éxito.");
                                    GuardarEquipos(equipos);
                                }
                                else
                                {
                                    WriteLine("Precio Actual no válido. No se pudo editar el equipo.");
                                }
                            }
                            else
                            {
                                WriteLine("Precio Inicial no válido. No se pudo editar el equipo.");
                            }
                        }
                        else
                        {
                            WriteLine("Fecha de Entrada no válida. No se pudo editar el equipo.");
                        }
                    }
                    else
                    {
                        WriteLine("No se encontró un equipo con el ID proporcionado.");
                    }
                }
                else
                {
                    WriteLine("ID no válido. Intente nuevamente.");
                }
            }
            else
            {
                WriteLine("No hay equipos en el almacén para editar.");
            }
        }
        catch(FormatException)
        {
            WriteLine("El formato es incorrecto");
        }
    }

#endregion

#region Eliminar Equipos
    static void EliminarEquipo(List<Equipo> equipos)
    {
        WriteLine("Eliminar un equipo del almacén");
        ImprimirListaEquipos(equipos);

        if(equipos.Count != 0)
        {
            Write("Ingrese el ID del equipo que desea eliminar: ");
            if (int.TryParse(ReadLine(), out int idAEliminar))
            {
                Equipo? equipoAEliminar = equipos.FirstOrDefault(e => e.Id == idAEliminar);
                if (equipoAEliminar != null)
                {
                    equipos.Remove(equipoAEliminar);
                    WriteLine("Equipo eliminado exitosamente.");
                    GuardarEquipos(equipos);
                }
                else
                {
                    WriteLine("No se encontró un equipo con el ID especificado.");
                }
            }
            else
            {
                WriteLine("ID inválido. Intente nuevamente.");
            }
        }
        else
        {
            WriteLine("No hay equipos en el almacén para eliminar.");
        }
    }
#endregion

#region Cambiar Contraseña
    static void CambiarContrasena(List<Usuario> usuarios, List<Usuario> usuariosDesencriptados, Usuario? usuarioAutenticado)
    {
        if(usuarios.Count() != 0)
        {
            ImprimirListaUsuarios(usuariosDesencriptados);
            Write("Ingrese el ID del usuario al que desea cambiar la contraseña: ");
            if (int.TryParse(ReadLine(), out int idUsuario))
            {
                Usuario? usuario = usuarios.FirstOrDefault(u => u.Id == idUsuario);
                Usuario? usuarioDesencriptado = usuariosDesencriptados.FirstOrDefault(u => u.Id == idUsuario);

                if (usuario != null && usuarioDesencriptado != null)
                {
                    Write("Ingrese la nueva contraseña: ");
                    string? nuevaContrasena = ReadLine();
                    string? contrasenaEncriptado = RSAEncryption.Encrypt(nuevaContrasena);

                    // Actualizar la contraseña del usuario
                    usuario.Contrasena = contrasenaEncriptado;
                    GuardarUsuarios(usuarios);
                    usuarioDesencriptado.Contrasena = nuevaContrasena;
                    GuardarUsuariosDesencriptados(usuariosDesencriptados);

                    WriteLine("Contraseña cambiada exitosamente.");
                }
                else
                {
                    WriteLine("No se encontró un usuario con el ID especificado.");
                }
            }
            else
            {
                WriteLine("ID de usuario no válido.");
            }
        }
        else
        {
            WriteLine("No hay usuarios registrados en el sistema");
        }
    }
#endregion

#region Autenticar Usuarios
// Métodos de ayuda
    static Usuario AutenticarUsuario(List<Usuario> usuarios, string? nombreUsuario, string? contrasena)
    {
        return usuarios.FirstOrDefault(u => u.Nombre == nombreUsuario && u.Contrasena == contrasena);
    }
#endregion

#region Generar Reportes de Equipos
    static void GenerarReporteEquipos(List<Equipo> equipos)
    {
        WriteLine("\nGenerando reporte de equipos...");

        // Solicitar al usuario cómo desea ordenar el informe
        WriteLine("Seleccione cómo desea ordenar el informe:");
        WriteLine("1. Por Id (en orden descendente)");
        WriteLine("2. Por Modelo (alfabéticamente en orden descendente)");
        WriteLine("3. Por Descripción (alfabéticamente en orden descendente)");
        WriteLine("4. Por Fecha de entrada (en orden descendente)");
        WriteLine("5. Por Marca (alfabéticamente en orden descendente)");
        WriteLine("6. Por Categoría (alfabéticamente en orden descendente)");
        WriteLine("7. Por Precio Inicial (en orden descendente)");
        WriteLine("8. Por Precio Actual (en orden descendente)");
        WriteLine("9. Generar informe de equipos digitales");
        WriteLine("10. Generar informe de equipos analógicos");
        WriteLine("11. Volver al menú principal");
        WriteLine("12. Ordenar por defecto");
        Write("Seleccione una opción: ");

        if (int.TryParse(ReadLine(), out int opcionOrdenamiento))
        {
            List<Equipo> equiposOrdenados = new List<Equipo>();

            // Realizar el ordenamiento según la opción seleccionada
            switch (opcionOrdenamiento)
            {
                case 1: // Por Id (en orden descendente)
                    equiposOrdenados = equipos.OrderByDescending(e => e.Id).ToList();
                    break;
                case 2: // Por Modelo (alfabéticamente en orden descendente)
                    equiposOrdenados = equipos.OrderByDescending(e => e.Modelo).ToList();
                    break;
                case 3: // Por Descripción (alfabéticamente en orden descendente)
                    equiposOrdenados = equipos.OrderByDescending(e => e.Descripcion).ToList();
                    break;
                case 4: // Por Fecha de entrada (en orden descendente)
                    equiposOrdenados = equipos.OrderByDescending(e => e.FechaEntrada).ToList();
                    break;
                case 5: // Por Marca (alfabéticamente en orden descendente)
                    equiposOrdenados = equipos.OrderByDescending(e => e.Marca).ToList();
                    break;
                case 6: // Por Categoría (alfabéticamente en orden descendente)
                    equiposOrdenados = equipos.OrderByDescending(e => e.Categoria).ToList();
                    break;
                case 7: // Por Precio Inicial (en orden descendente)
                    equiposOrdenados = equipos.OrderByDescending(e => e.PrecioInicial).ToList();
                    break;
                case 8: // Por Precio Actual (en orden descendente)
                    equiposOrdenados = equipos.OrderByDescending(e => e.PrecioActual).ToList();
                    break;
                case 9:
                    GenerarInformeCategoria("Digital",equipos.Where(e => e.Categoria.Equals("Digital", StringComparison.OrdinalIgnoreCase)).ToList());
                    return;
                case 10:
                    GenerarInformeCategoria("Analogico",equipos.Where(e => e.Categoria.Equals("Analogico", StringComparison.OrdinalIgnoreCase)).ToList());
                    return;
                case 11:
                    return;
                case 12:
                    equiposOrdenados = equipos.OrderByDescending(e => e.FechaEntrada).ToList();
                    break;
                default:
                    WriteLine("Opción no válida. El informe no se generará.");
                    return;
            }

            // Generar archivos XML y JSON para el informe
            GenerarInforme(equiposOrdenados);

            WriteLine("Informe de equipos generado con éxito.");
        }
        else
        {
            WriteLine("Opción no válida. El informe no se generará.");
        }
    }
#endregion

#region Cargar archivos
    static async Task CargarUsuariosAsync(List<Usuario> usuarios)
    {
        //De-Serializacion a XML
        XmlSerializer xs = new(type: usuarios.GetType());
        string path = Combine(GetCurrentDirectory(), "UsuariosE.xml");
        using (FileStream xmlLoad = File.Open(path, FileMode.Open))
        {
            //DEserialize
            List<Usuario>? loadPeople = xs.Deserialize(xmlLoad) as List<Usuario>; // as es para el casteo
            if(loadPeople is not null)
            {
                foreach(Usuario u in loadPeople)
                {
                    usuarios.Add(u);
                }
            }
        }

        //De-Serializacion a JSON
        string jsonPath = Combine(GetCurrentDirectory(), "UsuariosE.json");
        using(FileStream jsonLoad = File.Open(jsonPath, FileMode.Open))
        {
            // deserialize the graph object into a LIST<Person>
            // Sincrono: una accion a la vez, se acaba una y sigue la otra, como cuando entra a una función
            // Asincrono: hacer varias acciones a la vez, poner a hacer una tarea mientras se acaba la otra
            // Cuando se utilizan json lo mejor es que se haga en asincrono
            // Primero saca el tipo al cual se desea convertir, y luego se castea
            List<Usuario>? loadedPeople = await FastJson.DeserializeAsync(utf8Json: jsonLoad, returnType: typeof(List<Usuario>)) as List<Usuario>;
            if(loadedPeople is not null)
            {
                foreach(Usuario p in loadedPeople)
                {

                }
            }   
        }
    }
    
    static async Task CargarUsuariosDesencriptadosAsync(List<Usuario> usuarios)
    {
        //De-Serializacion a XML
        XmlSerializer xs = new(type: usuarios.GetType());
        string path = Combine(GetCurrentDirectory(), "UsuariosD.xml");
        using (FileStream xmlLoad = File.Open(path, FileMode.Open))
        {
            //DEserialize
            List<Usuario>? loadPeople = xs.Deserialize(xmlLoad) as List<Usuario>; // as es para el casteo
            if(loadPeople is not null)
            {
                foreach(Usuario u in loadPeople)
                {
                    usuarios.Add(u);
                }
            }
        }

        //De-Serializacion a JSON
        string jsonPath = Combine(GetCurrentDirectory(), "UsuariosD.json");
        using(FileStream jsonLoad = File.Open(jsonPath, FileMode.Open))
        {
            // deserialize the graph object into a LIST<Person>
            // Sincrono: una accion a la vez, se acaba una y sigue la otra, como cuando entra a una función
            // Asincrono: hacer varias acciones a la vez, poner a hacer una tarea mientras se acaba la otra
            // Cuando se utilizan json lo mejor es que se haga en asincrono
            // Primero saca el tipo al cual se desea convertir, y luego se castea
            List<Usuario>? loadedPeople = await FastJson.DeserializeAsync(utf8Json: jsonLoad, returnType: typeof(List<Usuario>)) as List<Usuario>;
            if(loadedPeople is not null)
            {
                foreach(Usuario p in loadedPeople)
                {

                }
            }   
        }
    }

    static async Task CargarEquiposAsync(List<Equipo> equipos)
    {
        //De-Serializacion a XML
        XmlSerializer xs = new(type: equipos.GetType());
        equipos = equipos.OrderByDescending(e => e.FechaEntrada).ToList();
        string path = Combine(GetCurrentDirectory(), "Equipos.xml");
        using (FileStream xmlLoad = File.Open(path, FileMode.Open))
        {
            //DEserialize
            List<Equipo>? loadPeople = xs.Deserialize(xmlLoad) as List<Equipo>; // as es para el casteo
            if(loadPeople is not null)
            {
                foreach(Equipo u in loadPeople)
                {
                    equipos.Add(u);
                }
            }
        }

        //De-Serializacion a JSON
        string jsonPath = Combine(GetCurrentDirectory(), "Equipos.json");
        using(FileStream jsonLoad = File.Open(jsonPath, FileMode.Open))
        {
            List<Equipo>? loadedPeople = await FastJson.DeserializeAsync(utf8Json: jsonLoad, returnType: typeof(List<Equipo>)) as List<Equipo>;
            if(loadedPeople is not null)
            {
                foreach(Equipo p in loadedPeople)
                {

                }
            }   
        }
    }
#endregion

#region Guardar Archivos
    static void GuardarUsuarios(List<Usuario> usuarios)
    {
        //Serializacion a XML
        XmlSerializer xs = new(type: usuarios.GetType());
        usuarios = usuarios.OrderByDescending(u => u.Id).ToList();
        // Implementa la lógica para cargar usuarios desde archivos XML y JSON aquí
        string path = Combine(GetCurrentDirectory(), "UsuariosE.xml");

        using (FileStream stream = File.Create(path))
        {
            xs.Serialize(stream,usuarios);
        }

        WriteLine($"Written {new FileInfo(path).Length:N0} bytes of XML on {path}");
        WriteLine(File.ReadAllText(path));
        WriteLine();
        
        //Serializacion a JSON
        string jsonPath = Combine(CurrentDirectory, "UsuariosE.json");
        using(StreamWriter jsonStream = File.CreateText(jsonPath))
        {
            // Json object that speak JSON
            Newtonsoft.Json.JsonSerializer jss = new();
            jss.Serialize(jsonStream, usuarios);
        }

        WriteLine($"Written {new FileInfo(jsonPath).Length:N0} bytes of JSON on {jsonPath}");
        WriteLine(File.ReadAllText(jsonPath));
        WriteLine();
    }
    
    static void GuardarUsuariosDesencriptados(List<Usuario> usuarios)
    {
        //Serializacion a XML
        XmlSerializer xs = new(type: usuarios.GetType());
        usuarios = usuarios.OrderByDescending(u => u.Id).ToList();
        // Implementa la lógica para cargar usuarios desde archivos XML y JSON aquí
        string path = Combine(GetCurrentDirectory(), "UsuariosD.xml");

        using (FileStream stream = File.Create(path))
        {
            xs.Serialize(stream,usuarios);
        }

        WriteLine($"Written {new FileInfo(path).Length:N0} bytes of XML on {path}");
        WriteLine(File.ReadAllText(path));
        WriteLine();
        
        //Serializacion a JSON
        string jsonPath = Combine(CurrentDirectory, "UsuariosD.json");
        using(StreamWriter jsonStream = File.CreateText(jsonPath))
        {
            // Json object that speak JSON
            Newtonsoft.Json.JsonSerializer jss = new();
            jss.Serialize(jsonStream, usuarios);
        }

        WriteLine($"Written {new FileInfo(jsonPath).Length:N0} bytes of JSON on {jsonPath}");
        WriteLine(File.ReadAllText(jsonPath));
        WriteLine();
    }

    static void GuardarEquipos(List<Equipo> equipos)
    {
        //Serializacion a XML
        XmlSerializer xs = new(type: equipos.GetType());
        equipos = equipos.OrderByDescending(e => e.FechaEntrada).ToList();
        // Implementa la lógica para cargar usuarios desde archivos XML y JSON aquí
        string path = Combine(GetCurrentDirectory(), "Equipos.xml");

        using (FileStream stream = File.Create(path))
        {
            xs.Serialize(stream,equipos);
        }

        WriteLine($"Written {new FileInfo(path).Length:N0} bytes of XML on {path}");
        WriteLine(File.ReadAllText(path));
        WriteLine();
        
        //Serializacion a JSON
        string jsonPath = Combine(CurrentDirectory, "Equipos.json");
        using(StreamWriter jsonStream = File.CreateText(jsonPath))
        {
            // Json object that speak JSON
            Newtonsoft.Json.JsonSerializer jss = new();
            jss.Serialize(jsonStream, equipos);
        }

        WriteLine($"Written {new FileInfo(jsonPath).Length:N0} bytes of JSON on {jsonPath}");
        WriteLine(File.ReadAllText(jsonPath));
        WriteLine();
    }
    
    static void GenerarInforme(List<Equipo> equiposOrdenados)
    {
        //Serializacion a XML
        XmlSerializer xs = new(type: equiposOrdenados.GetType());
        // Implementa la lógica para cargar usuarios desde archivos XML y JSON aquí
        string path = Combine(GetCurrentDirectory(), "Reporte.xml");

        using (FileStream stream = File.Create(path))
        {
            xs.Serialize(stream,equiposOrdenados);
        }

        WriteLine($"Written {new FileInfo(path).Length:N0} bytes of XML on {path}");
        WriteLine(File.ReadAllText(path));
        WriteLine();
        
        //Serializacion a JSON
        string jsonPath = Combine(CurrentDirectory, "Reporte.json");
        using(StreamWriter jsonStream = File.CreateText(jsonPath))
        {
            // Json object that speak JSON
            Newtonsoft.Json.JsonSerializer jss = new();
            jss.Serialize(jsonStream, equiposOrdenados);
        }

        WriteLine($"Written {new FileInfo(jsonPath).Length:N0} bytes of JSON on {jsonPath}");
        WriteLine(File.ReadAllText(jsonPath));
        WriteLine();
    }
    
    static void GenerarInformeCategoria (string categoria, List<Equipo> equiposOrdenados)
    {
        //var equiposCategoria = equiposOrdenados.Where(e => e.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase)).ToList();
        if(equiposOrdenados.Count != 0)
        {
            equiposOrdenados = equiposOrdenados.OrderByDescending(e => e.Id).ToList();

            //Serializacion a XML
            XmlSerializer xs = new(type: equiposOrdenados.GetType());
            // Implementa la lógica para cargar usuarios desde archivos XML y JSON aquí
            string path = Combine(GetCurrentDirectory(), $"ReporteEquipos{categoria}.xml");

            using (FileStream stream = File.Create(path))
            {
                xs.Serialize(stream,equiposOrdenados);
            }

            WriteLine($"Written {new FileInfo(path).Length:N0} bytes of XML on {path}");
            WriteLine(File.ReadAllText(path));
            WriteLine();
            
            //Serializacion a JSON
            string jsonPath = Combine(CurrentDirectory, $"ReporteEquipos{categoria}.json");
            using(StreamWriter jsonStream = File.CreateText(jsonPath))
            {
                // Json object that speak JSON
                Newtonsoft.Json.JsonSerializer jss = new();
                jss.Serialize(jsonStream, equiposOrdenados);
            }

            WriteLine($"Written {new FileInfo(jsonPath).Length:N0} bytes of JSON on {jsonPath}");
            WriteLine(File.ReadAllText(jsonPath));
            WriteLine();
        }
        else
        {
            WriteLine($"No se encontraron equipos de la categoría '{categoria}'.");
        }
    }
#endregion

#region Encriptacion

    public class RSAEncryption
    {
        private static RSACryptoServiceProvider rsaProvider = new RSACryptoServiceProvider();

        public static string Encrypt(string plainText)
        {
            // Obtén la clave pública
            RSAParameters publicKey = rsaProvider.ExportParameters(false);

            // Convierte el texto en bytes
            byte[] dataToEncrypt = System.Text.Encoding.UTF8.GetBytes(plainText);

            // Cifra los datos
            byte[] encryptedData = rsaProvider.Encrypt(dataToEncrypt, false);

            // Convierte los datos cifrados a una cadena base64 para almacenarlos en archivos
            string encryptedText = Convert.ToBase64String(encryptedData);

            return encryptedText;
        }

        public static string Decrypt(string encryptedText)
        {
            // Convierte la cadena base64 de nuevo a bytes
            byte[] encryptedData = Convert.FromBase64String(encryptedText);

            // Descifra los datos utilizando la clave privada
            byte[] decryptedData = rsaProvider.Decrypt(encryptedData, false);

            // Convierte los datos descifrados de nuevo a texto
            string decryptedText = System.Text.Encoding.UTF8.GetString(decryptedData);

            return decryptedText;
        }
    }

#endregion

#region Clase Equipos
    public class Equipo
    {
        public Equipo()
        {

        }

        [XmlAttribute("Id")]
        public int Id { get; set; }
        [XmlAttribute("Modelo")]
        public string? Modelo { get; set; }
        [XmlAttribute("Descripcion")]
        public string? Descripcion { get; set; }
        [XmlAttribute("FechaEntrada")]
        public DateTime FechaEntrada { get; set; }
        [XmlAttribute("Marca")]
        public string? Marca { get; set; }
        [XmlAttribute("Categoria")]
        public string? Categoria { get; set; }
        [XmlAttribute("PrecioInicial")]
        public double PrecioInicial { get; set; }
        [XmlAttribute("PrecioActual")]
        public double PrecioActual { get; set; }
    }
#endregion