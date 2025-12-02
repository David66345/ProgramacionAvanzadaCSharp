using P2AlmacenistaUsuario;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using static System.Console;
using static System.Environment;
using static System.IO.Path;
using static System.IO.Directory;
//alias
using FastJson = System.Text.Json.JsonSerializer;

namespace P2PracticaXmlJsonLib
{
    public class P2PracticaXmlJson
    {
        #region Main
        public static void SistemaAlmacenistaUsuarios(List<Usuario> usuarios, List<Usuario> usuariosDesencriptados, List<Equipo> equipos, Usuario usuarioAutenticado)
        {
            CargarUsuariosAsync(usuarios);
            CargarUsuariosDesencriptadosAsync(usuariosDesencriptados);
            CargarEquiposAsync(equipos);
            Login(usuariosDesencriptados, usuarioAutenticado);
        }
        #endregion

        #region Login
        public static bool Login(List<Usuario> usuariosDesencriptados, Usuario? usuarioAutenticado)
        {
            WriteLine("Bienvenido al sistema de gestión de equipos.");
            bool autenticado = false;

            do
            {
                Write("Ingrese su nombre de usuario: ");
                string? nombre = usuarioAutenticado.Nombre;
                Write("Ingrese su contraseña: ");
                string? contrasena = usuarioAutenticado.Contrasena;
                usuarioAutenticado = AutenticarUsuario(usuariosDesencriptados, nombre, contrasena);
                if (usuarioAutenticado != null || (nombre == "invitado" && contrasena == "123456"))
                {
                    autenticado = true;
                    WriteLine("Contrasena correcta");
                    return autenticado;
                }
                else
                {
                    WriteLine("Usuario o contraseña incorrectos. Intente nuevamente.");
                    return autenticado;
                }
            } while (!autenticado);
        }
        #endregion

        #region Menu
        public static void Menu(List<Usuario> usuarios, List<Usuario> usuariosDesencriptados, List<Equipo> equipos, int id, int idEquipo, string nombre, string apellido, string contrasena, DateTime fechaNacimiento, string opcionTipoUsuario,
        string? modelo, string? descripcion, DateTime fechaEntrada, string? marca, string? opcionTCategoria, double precioInicial, double precioActual, int opcionReporte, int? opcion)
        {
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
                if (opcion != null)
                {
                    switch (opcion)
                    {
                        case 1:
                            AgregarUsuario(usuarios, usuariosDesencriptados, id, nombre, apellido, contrasena, fechaNacimiento, opcionTipoUsuario);
                            // Actualizar los archivos XML y JSON con la nueva información
                            GuardarUsuarios(usuarios);
                            GuardarUsuariosDesencriptados(usuariosDesencriptados);
                            WriteLine("Usuario agregado correctamente.");
                            break;
                        case 2:
                            AgregarEquipo(equipos, idEquipo, modelo, descripcion, fechaEntrada, marca, opcionTCategoria, precioInicial, precioActual);
                            // Actualizar los archivos XML y JSON con la nueva información
                            GuardarEquipos(equipos);
                            WriteLine("Equipo agregado correctamente.");
                            break;
                        case 3:
                            EditarEquipo(equipos, idEquipo, modelo, descripcion, fechaEntrada, marca, opcionTCategoria, precioInicial, precioActual);
                            break;
                        case 4:
                            EliminarEquipo(equipos, idEquipo);
                            break;
                        case 5:
                            CambiarContrasena(usuarios, usuariosDesencriptados, id, contrasena);
                            CargarUsuariosAsync(usuarios);
                            CargarUsuariosDesencriptadosAsync(usuariosDesencriptados);
                            break;
                        case 6:
                            GenerarReporteEquipos(equipos, opcionReporte);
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
        }
        #endregion

        
        #region Agregar
        // Métodos para realizar las operaciones requeridas
        public static Usuario AgregarUsuario(List<Usuario> usuarios, List<Usuario> usuariosDesencriptados, int id, string nombre, string apellido, string contrasena, DateTime fechaNacimiento, string opcionTipoUsuario)
        {
            try
            {
                WriteLine("Agregar un nuevo Usuario");

                if(!ExisteUsuarioConId(id, usuarios))
                {
                    WriteLine("Id en uso");
                }

                Write("Primer Nombre (solo se permiten letras): ");

                if(!ValidarPalabra(nombre))
                {
                    WriteLine("Nombre invalido");
                }

                Write("Apellido (solo se permiten letras): ");
                
                if(!ValidarPalabra(apellido))
                {
                    WriteLine("Apellido invalido");
                }

                Write("Contraseña (se permiten letras y números): ");

                WriteLine("Tipos de usuarios:");
                WriteLine("\t1.Almacenista");
                WriteLine("\t2.Docente");
                WriteLine("\t3.Estudiante");
                Write("Elige un tipo de usuario: ");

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
                        break;
                }
                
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
                    FechaNacimiento = fechaNacimiento,
                    TipoUsuario = tipoUsuario
                };

                Usuario nuevoUsuarioDescencriptado = new()
                {
                    Id = id,
                    Nombre = nombre,
                    Apellido = apellido,
                    Contrasena = contrasena,
                    FechaNacimiento = fechaNacimiento,
                    TipoUsuario = tipoUsuario
                };

                // Agregar el nuevo usuario a la lista de usuarios
                usuarios.Add(nuevoUsuario);
                usuariosDesencriptados.Add(nuevoUsuarioDescencriptado);

                ImprimirListaUsuarios(usuariosDesencriptados);
                return nuevoUsuarioDescencriptado;
            }
            catch(FormatException)
            {
                WriteLine("Cometio un error en el formato");
                return null;
            }
            catch(CryptographicException cEx)
            {
                WriteLine($"Surgio un problema al encriptar los datos: {cEx.Message}");
                return null;
            }
            catch(OverflowException oEx)
            {
                WriteLine($"Puso una cantidad demasiado grande {oEx.Message}");
                return null;
            }
            catch(ArgumentOutOfRangeException aOOREx)
            {
                WriteLine($"El formato de fecha es incorrecto {aOOREx}");
                return null;
            }
        }

        public static Equipo AgregarEquipo(List<Equipo> equipos, int id, string? modelo, string? descripcion, DateTime fechaEntrada, string? marca, string? opcionTCategoria, double precioInicial, double precioActual)
        {
            try
            {
                WriteLine("Agregar un nuevo Equipo");
                if(!ExisteEquipoConId(id, equipos))
                {
                    WriteLine("Id en uso");
                }

                Write("Modelo del equipo (se permiten letras y numeros): ");

                Write("Descripcion del equipo (solo se permiten letras): ");

                if(!ValidarPalabra(descripcion))
                {
                    WriteLine("Descripcion invalida");
                }

                WriteLine("Fecha de entrada del equipo (YYYY-MM-DD): ");
                
                Write("Marca del equipo (se permiten letras y números): ");

                WriteLine("Categoría del equipo:");
                WriteLine("\t1. Digital");
                WriteLine("\t2. Analogico");
                Write("Elige de que tipo es: ");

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

                Write("Precio Inicial del equipo: ");
                
                Write("Precio Actual del equipo: ");

                // Crear una instancia de Usuario
                Equipo nuevoEquipo = new()
                {
                    Id = id,
                    Modelo = modelo,
                    Descripcion = descripcion,
                    FechaEntrada = fechaEntrada,
                    Marca = marca,
                    Categoria = categoria,
                    PrecioInicial = precioInicial,
                    PrecioActual = precioActual
                };


                // Agregar el nuevo usuario a la lista de usuarios
                equipos.Add(nuevoEquipo);

                ImprimirListaEquipos(equipos);
                return nuevoEquipo;
            }
            catch (FormatException)
            {
                WriteLine("Cometio un error en el formato");
                return null;
            }
            catch(OverflowException oEx)
            {
                WriteLine($"Puso una cantidad demasiado grande {oEx.Message}");
                return null;
            }
        }
        #endregion

        #region Validaciones de datos: Existe Id y solo letras
        public static bool ExisteUsuarioConId(int id, List<Usuario> usuarios)
        {
            // Verifica si ya existe un usuario con el mismo ID en la lista de usuarios
            return usuarios.Any(u => u.Id == id);
        }

        public static bool ExisteEquipoConId(int id, List<Equipo> equipos)
        {
            // Verifica si ya existe un usuario con el mismo ID en la lista de usuarios
            return equipos.Any(equipo => equipo.Id == id);
        }

        public static bool ValidarPalabra(string palabra)
        {
            // Utilizamos una expresión regular para validar que el nombre contenga solo letras (mayúsculas y minúsculas).
            return Regex.IsMatch(palabra, @"^[a-zA-Z]+$");
        }
        #endregion

        #region Imprimir Listas
        public static void ImprimirListaUsuarios(List<Usuario> usuarios)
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

        public static void ImprimirListaEquipos(List<Equipo> equipos)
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

        public static void ImprimirLineasUsuarios()
        {
            for(int i = 0; i <= 112; i++)
            {
                Write("-");
            }
            WriteLine();
        }
        
        public static void ImprimirLineasEquipos()
        {
            for(int i = 0; i <= 149; i++)
            {
                Write("-");
            }
            WriteLine();
        }
        #endregion

        #region Editar Equipos
        public static Equipo EditarEquipo(List<Equipo> equipos, int? idEquipo, string? modelo, string? descripcion, DateTime fechaEntrada, string? marca, string? opcionTCategoria, double precioInicial, double precioActual)
        {
            try
            {

                ImprimirListaEquipos(equipos);
                if(equipos.Count != 0)
                {

                    Write("Ingrese el ID del equipo que desea editar: ");
                    if (idEquipo != null)
                    {
                        Equipo? equipoAEditar = equipos.FirstOrDefault(e => e.Id == idEquipo);

                        if (equipoAEditar != null)
                        {
                            WriteLine("Ingrese los nuevos valores para el equipo:");
                            Write("Modelo: ");
                            equipoAEditar.Modelo = modelo;

                            Write("Descripción: ");
                            equipoAEditar.Descripcion = descripcion;
                            
                            if (fechaEntrada != null)
                            {
                                equipoAEditar.FechaEntrada = fechaEntrada;

                                Write("Marca: ");
                                equipoAEditar.Marca = marca;

                                WriteLine("Categoría (Digitales o Analogicos): ");
                                WriteLine("\t1. Digital");
                                WriteLine("\t2. Analogico");
                                Write("Elige de que tipo es: ");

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
                                if (precioInicial != null)
                                {
                                    equipoAEditar.PrecioInicial = precioInicial;

                                    Write("Precio Actual: ");
                                    if (precioActual != null)
                                    {
                                        equipoAEditar.PrecioActual = precioActual;

                                        WriteLine("Equipo editado con éxito.");
                                        GuardarEquipos(equipos);
                                        return equipoAEditar;
                                    }
                                    else
                                    {
                                        WriteLine("Precio Actual no válido. No se pudo editar el equipo.");
                                        return null;
                                    }
                                }
                                else
                                {
                                    WriteLine("Precio Inicial no válido. No se pudo editar el equipo.");
                                    return null;
                                }
                            }
                            else
                            {
                                WriteLine("Fecha de Entrada no válida. No se pudo editar el equipo.");
                                return null;
                            }
                        }
                        else
                        {
                            WriteLine("No se encontró un equipo con el ID proporcionado.");
                            return null;
                        }
                    }
                    else
                    {
                        WriteLine("ID no válido. Intente nuevamente.");
                        return null;
                    }
                }
                else
                {
                    WriteLine("No hay equipos en el almacén para editar.");
                    return null;
                }
            }
            catch(FormatException)
            {
                WriteLine("El formato es incorrecto");
                return null;
            }
        }

        #endregion

        #region Eliminar Equipos
        public static Equipo EliminarEquipo(List<Equipo> equipos, int? idAEliminar)
        {
            WriteLine("Eliminar un equipo del almacén");
            ImprimirListaEquipos(equipos);

            if(equipos.Count != 0)
            {
                Write("Ingrese el ID del equipo que desea eliminar: ");
                if (idAEliminar != null)
                {
                    Equipo? equipoAEliminar = equipos.FirstOrDefault(e => e.Id == idAEliminar);
                    if (equipoAEliminar != null)
                    {
                        equipos.Remove(equipoAEliminar);
                        WriteLine("Equipo eliminado exitosamente.");
                        GuardarEquipos(equipos);
                        return equipoAEliminar;
                    }
                    else
                    {
                        WriteLine("No se encontró un equipo con el ID especificado.");
                        return null;
                    }
                }
                else
                {
                    WriteLine("ID inválido. Intente nuevamente.");
                    return null;
                }
            }
            else
            {
                WriteLine("No hay equipos en el almacén para eliminar.");
                return null;
            }
        }
        #endregion

        #region Cambiar Contraseña
        public static Usuario CambiarContrasena(List<Usuario> usuarios, List<Usuario> usuariosDesencriptados, int? idUsuario, string? contrasena)
        {
            if(usuarios.Count() != 0)
            {
                ImprimirListaUsuarios(usuariosDesencriptados);
                Write("Ingrese el ID del usuario al que desea cambiar la contraseña: ");
                if (idUsuario != null)
                {
                    Usuario? usuario = usuarios.FirstOrDefault(u => u.Id == idUsuario);
                    Usuario? usuarioDesencriptado = usuariosDesencriptados.FirstOrDefault(u => u.Id == idUsuario);

                    if (usuario != null && usuarioDesencriptado != null)
                    {
                        Write("Ingrese la nueva contraseña: ");
                        string? nuevaContrasena = contrasena;
                        string? contrasenaEncriptado = RSAEncryption.Encrypt(nuevaContrasena);

                        // Actualizar la contraseña del usuario
                        usuario.Contrasena = contrasenaEncriptado;
                        GuardarUsuarios(usuarios);
                        usuarioDesencriptado.Contrasena = nuevaContrasena;
                        GuardarUsuariosDesencriptados(usuariosDesencriptados);

                        WriteLine("Contraseña cambiada exitosamente.");
                        return usuarioDesencriptado;
                    }
                    else
                    {
                        WriteLine("No se encontró un usuario con el ID especificado.");
                        return null;
                    }
                }
                else
                {
                    WriteLine("ID de usuario no válido.");
                    return null;
                }
            }
            else
            {
                WriteLine("No hay usuarios registrados en el sistema");
                return null;
            }
        }
        #endregion

        #region Autenticar Usuarios
        // Métodos de ayuda
        public static Usuario AutenticarUsuario(List<Usuario> usuarios, string? nombreUsuario, string? contrasena)
        {
            return usuarios.FirstOrDefault(u => u.Nombre == nombreUsuario && u.Contrasena == contrasena);
        }
        #endregion

        #region Generar Reportes de Equipos
        public static List<Equipo> GenerarReporteEquipos(List<Equipo> equipos, int? opcionOrdenamiento)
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

            if (opcionOrdenamiento != null)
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
                        equiposOrdenados = equipos.OrderByDescending(e => e.Id).ToList();
                        GenerarInformeCategoria("Digital",equipos.Where(e => e.Categoria.Equals("Digital", StringComparison.OrdinalIgnoreCase)).ToList());
                        break;
                    case 10:
                        equiposOrdenados = equipos.OrderByDescending(e => e.Id).ToList();
                        GenerarInformeCategoria("Analogico",equipos.Where(e => e.Categoria.Equals("Analogico", StringComparison.OrdinalIgnoreCase)).ToList());
                        break;
                    case 11:
                        break;
                    case 12:
                        equiposOrdenados = equipos.OrderByDescending(e => e.FechaEntrada).ToList();
                        break;
                    default:
                        WriteLine("Opción no válida. El informe no se generará.");
                        break;
                }

                // Generar archivos XML y JSON para el informe
                GenerarInforme(equiposOrdenados);

                WriteLine("Informe de equipos generado con éxito.");
                return equiposOrdenados;
            }
            else
            {
                WriteLine("Opción no válida. El informe no se generará.");
                return null;
            }
        }
        #endregion

        #region Cargar archivos
        public static async Task CargarUsuariosAsync(List<Usuario> usuarios)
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
                List<Usuario>? loadedPeople = await FastJson.DeserializeAsync(utf8Json: jsonLoad, returnType: typeof(List<Usuario>)) as List<Usuario>;
                if(loadedPeople is not null)
                {
                    foreach(Usuario p in loadedPeople)
                    {

                    }
                }   
            }
        }
        
        public static async Task CargarUsuariosDesencriptadosAsync(List<Usuario> usuarios)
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
                List<Usuario>? loadedPeople = await FastJson.DeserializeAsync(utf8Json: jsonLoad, returnType: typeof(List<Usuario>)) as List<Usuario>;
                if(loadedPeople is not null)
                {
                    foreach(Usuario p in loadedPeople)
                    {

                    }
                }   
            }
        }

        public static async Task CargarEquiposAsync(List<Equipo> equipos)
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
        public static void GuardarUsuarios(List<Usuario> usuarios)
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
        
        public static void GuardarUsuariosDesencriptados(List<Usuario> usuarios)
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

        public static void GuardarEquipos(List<Equipo> equipos)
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
        
        public static void GenerarInforme(List<Equipo> equiposOrdenados)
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
        
        public static void GenerarInformeCategoria (string categoria, List<Equipo> equiposOrdenados)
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
    }
}

