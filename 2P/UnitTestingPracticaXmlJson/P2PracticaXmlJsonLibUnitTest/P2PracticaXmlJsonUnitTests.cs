namespace P2PracticaXmlJsonLibUnitTest;

using Microsoft.VisualBasic.FileIO;
using P2PracticaXmlJsonLib;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using static System.IO.Directory;// crear o eliminar carpetas
using static System.IO.Path;// crear URLS // C://Documentos
using static System.Environment;// OS, Users, permisos
using P2AlmacenistaUsuario;
using System.Text;

public class UnitTest1
{
    [Fact]
    public void Test1IniciarSesion()
    {
        // Arrange
        List<Usuario> usuarios = new List<Usuario>();
        Usuario? usuarioAutenticado = new()
        {
            Nombre = "invitado",
            Contrasena = "123456"
        };

        usuarios.Add(usuarioAutenticado);

        // Act
        bool resultado = P2PracticaXmlJson.Login(usuarios, usuarioAutenticado);

        // Assert
        Assert.Equal(true, resultado);
    }
    
    [Fact]
    public void Test2AgregarUsuario()
    {
        // Arrange
        //var miClaseLib = new P2PracticaXmlJson();
        List<Usuario> usuarios = new List<Usuario>();
        List<Usuario> usuariosDesencriptados = new List<Usuario>();

        int id = 1;
        string nombre = "John";
        string apellido = "Doe";
        string contrasena = "password";
        DateTime fechaNacimiento = new DateTime(1990, 01, 01);
        string tipoUsuario = "1";

        // Act
        Usuario resultado = P2PracticaXmlJson.AgregarUsuario(usuarios, usuariosDesencriptados, id, nombre, apellido, contrasena, fechaNacimiento, tipoUsuario);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(id, resultado.Id);
        Assert.Equal(nombre, resultado.Nombre);
        Assert.Equal(apellido, resultado.Apellido);
        Assert.Equal(contrasena, resultado.Contrasena);
        Assert.Equal(fechaNacimiento, resultado.FechaNacimiento);
        Assert.Equal("Almacenista", resultado.TipoUsuario);
    }
    
    [Fact]
    public void Test3AgregarEquipo()
    {
        // Arrange
        //var miClaseLib = new P2PracticaXmlJson();
        List<Equipo> equipos = new List<Equipo>();

        int id = 1; 
        string? modelo = "TBS1052B"; 
        string? descripcion = "Osciloscopio";
        DateTime fechaEntrada = new DateTime(2000, 07, 10);
        string? marca = "Tektronix";
        string? opcionTCategoria = "1"; 
        double precioInicial = 400; 
        double precioActual = 400;

        // Act
        Equipo resultado = P2PracticaXmlJson.AgregarEquipo(equipos, id, modelo, descripcion, fechaEntrada, marca, opcionTCategoria, precioInicial, precioActual);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(id, resultado.Id);
        Assert.Equal(modelo, resultado.Modelo);
        Assert.Equal(descripcion, resultado.Descripcion);
        Assert.Equal(fechaEntrada, resultado.FechaEntrada);
        Assert.Equal(marca, resultado.Marca);
        Assert.Equal("Digital", resultado.Categoria);
        Assert.Equal(precioInicial, resultado.PrecioInicial);
        Assert.Equal(precioActual, resultado.PrecioActual);
    }
    
    [Fact]
    public void Test3EditarEquipo()
    {
        // Arrange
        //var miClaseLib = new P2PracticaXmlJson();
        List<Equipo> equipos = new List<Equipo>();

        int id = 1; 
        string? modelo = "TBS1052B"; 
        string? descripcion = "Osciloscopio";
        DateTime fechaEntrada = new DateTime(2000, 07, 10);
        string? marca = "Tektronix";
        string? opcionTCategoria = "1"; 
        double precioInicial = 400; 
        double precioActual = 400;

        int idEditado = 1; 
        string? modeloEditado = "87V"; 
        string? descripcionEditado = "Multimetro Digital";
        DateTime fechaEntradaEditado = new DateTime(2000, 08, 11);
        string? marcaEditado = "Rigol";
        string? opcionTCategoriaEditado = "2"; 
        double precioInicialEditado = 450; 
        double precioActualEditado = 450;

        // Act
        Equipo resultado = P2PracticaXmlJson.AgregarEquipo(equipos, id, modelo, descripcion, fechaEntrada, marca, opcionTCategoria, precioInicial, precioActual);

        equipos.Add(resultado);

        Equipo resultadoEditado = P2PracticaXmlJson.EditarEquipo(equipos, idEditado, modeloEditado, descripcionEditado, fechaEntradaEditado, marcaEditado, opcionTCategoriaEditado, precioInicialEditado, precioActualEditado);

        // Assert
        Assert.NotNull(resultadoEditado);
        Assert.Equal(idEditado, resultadoEditado.Id);
        Assert.Equal(modeloEditado, resultadoEditado.Modelo);
        Assert.Equal(descripcionEditado, resultadoEditado.Descripcion);
        Assert.Equal(fechaEntradaEditado, resultadoEditado.FechaEntrada);
        Assert.Equal(marcaEditado, resultadoEditado.Marca);
        Assert.Equal("Analogico", resultadoEditado.Categoria);
        Assert.Equal(precioInicialEditado, resultadoEditado.PrecioInicial);
        Assert.Equal(precioActualEditado, resultadoEditado.PrecioActual);
    }
    
    [Fact]
    public void Test5EliminarEquipo()
    {
        // Arrange
        //var miClaseLib = new P2PracticaXmlJson();
        List<Equipo> equipos = new List<Equipo>();

        int id = 1; 
        string? modelo = "TBS1052B"; 
        string? descripcion = "Osciloscopio";
        DateTime fechaEntrada = new DateTime(2000, 07, 10);
        string? marca = "Tektronix";
        string? opcionTCategoria = "1"; 
        double precioInicial = 400; 
        double precioActual = 400;

        int idAEliminar = 1; 

        // Act
        Equipo resultado = P2PracticaXmlJson.AgregarEquipo(equipos, id, modelo, descripcion, fechaEntrada, marca, opcionTCategoria, precioInicial, precioActual);

        equipos.Add(resultado);

        Equipo resultadoEliminar = P2PracticaXmlJson.EliminarEquipo(equipos, idAEliminar);

        // Assert
        Assert.NotNull(resultadoEliminar);
        Assert.Equal(idAEliminar, resultadoEliminar.Id);
    }

    [Fact]
    public void Test6AgregarUsuario()
    {
        // Arrange
        //var miClaseLib = new P2PracticaXmlJson();
        List<Usuario> usuarios = new List<Usuario>();
        List<Usuario> usuariosDesencriptados = new List<Usuario>();

        int id = 1;
        string nombre = "David";
        string apellido = "Real";
        string contrasena = "123456";
        DateTime fechaNacimiento = new DateTime(1990, 01, 01);
        string tipoUsuario = "3";

        int idUsuario = 1;
        string? nuevaContrasena = "654321";

        // Act
        Usuario resultado = P2PracticaXmlJson.AgregarUsuario(usuarios, usuariosDesencriptados, id, nombre, apellido, contrasena, fechaNacimiento, tipoUsuario);

        usuarios.Add(resultado);

        Usuario resultadoContrasena = P2PracticaXmlJson.CambiarContrasena(usuarios, usuariosDesencriptados, idUsuario, nuevaContrasena);

        // Assert
        Assert.NotNull(resultadoContrasena);
        Assert.Equal(idUsuario, resultadoContrasena.Id);
        Assert.Equal(nuevaContrasena, resultadoContrasena.Contrasena);
    }

    [Fact]
    public void Test7GenerarReportePorId()
    {
        // Arrange
        List<Equipo> equipos = new List<Equipo>
        {
            new Equipo { Id = 2 },
            new Equipo { Id = 1 },
            new Equipo { Id = 3 }
        };

        int opcionOrdenamiento = 1; // Ordenar por Id

        // Act
        var equiposOrdenados = P2PracticaXmlJson.GenerarReporteEquipos(equipos, opcionOrdenamiento);

        // Assert
        Assert.Equal(3, equiposOrdenados.Count);
        Assert.Equal(3, equiposOrdenados[0].Id);
        Assert.Equal(2, equiposOrdenados[1].Id);
        Assert.Equal(1, equiposOrdenados[2].Id);
    }

    [Fact]
    public void Test8AgregarUsuarioArgumentOutOfRangeException()
    {
        try
        {
            // Arrange
            //var miClaseLib = new P2PracticaXmlJson();
            List<Usuario> usuarios = new List<Usuario>();
            List<Usuario> usuariosDesencriptados = new List<Usuario>();

            int id = 1;
            string nombre = "John";
            string apellido = "Doe";
            string contrasena = "password";
            DateTime fechaNacimiento = new DateTime(0000, 00, 00);
            string tipoUsuario = "1";

            // Act
            Usuario resultado = P2PracticaXmlJson.AgregarUsuario(usuarios, usuariosDesencriptados, id, nombre, apellido, contrasena, fechaNacimiento, tipoUsuario);
        }
        catch(ArgumentOutOfRangeException excepcion)
        {
            //Assert
            Assert.Equal("Year, Month, and Day parameters describe an un-representable DateTime.", excepcion.Message);
        }
    }
    
    [Fact]
    public void Test9AgregarUsuarioFormatException()
    {
        try
        {
            // Arrange
            //var miClaseLib = new P2PracticaXmlJson();
            List<Usuario> usuarios = new List<Usuario>();
            List<Usuario> usuariosDesencriptados = new List<Usuario>();

            int id = 1;
            string nombre = "John";
            string apellido = "Doe";
            string contrasena = "password";
            string diaString = "0a";
            int dia = int.Parse(diaString);
            DateTime fechaNacimiento = new DateTime(2005, 01, dia);
            string tipoUsuario = "1";

            // Act
            Usuario resultado = P2PracticaXmlJson.AgregarUsuario(usuarios, usuariosDesencriptados, id, nombre, apellido, contrasena, fechaNacimiento, tipoUsuario);
        }
        catch(FormatException excepcion)
        {
            //Assert
            Assert.Equal("The input string '0a' was not in a correct format.", excepcion.Message);
        }
    }
    
    [Fact]
    public void Test10GenerarReportePorModelo()
    {
        // Arrange
        List<Equipo> equipos = new List<Equipo>
        {
            new Equipo { Id = 2, Modelo = "TBS19", Descripcion = "Osciloscopio", FechaEntrada = new DateTime(1990, 04, 02), Marca = "Tektronix", Categoria = "Digital", PrecioInicial = 800, PrecioActual = 890 },
            new Equipo { Id = 3, Modelo = "87V", Descripcion = "Multimetro Digital", FechaEntrada = new DateTime(2000, 12, 12), Marca = "Rigol", Categoria = "Analogico", PrecioInicial = 450, PrecioActual = 450  },
            new Equipo { Id = 1, Modelo = "DGS100", Descripcion = "Generador de Funciones", FechaEntrada = new DateTime(1999, 05, 22), Marca = "Fluke", Categoria = "Digital", PrecioInicial = 350, PrecioActual = 950  }
        };

        int opcionOrdenamiento = 2; // Ordenar por Id

        // Act
        var equiposOrdenados = P2PracticaXmlJson.GenerarReporteEquipos(equipos, opcionOrdenamiento);

        // Assert
        Assert.Equal(3, equiposOrdenados.Count);
        Assert.Equal(2, equiposOrdenados[0].Id);
        Assert.Equal(1, equiposOrdenados[1].Id);
        Assert.Equal(3, equiposOrdenados[2].Id);
    }
    [Fact]
    public void Test11GenerarReportePorDescripcion()
    {
        // Arrange
        List<Equipo> equipos = new List<Equipo>
        {
            new Equipo { Id = 1, Modelo = "TBS19", Descripcion = "Osciloscopio", FechaEntrada = new DateTime(1990, 04, 02), Marca = "Tektronix", Categoria = "Digital", PrecioInicial = 800, PrecioActual = 890 },
            new Equipo { Id = 2, Modelo = "87V", Descripcion = "Multimetro Digital", FechaEntrada = new DateTime(2000, 12, 12), Marca = "Rigol", Categoria = "Analogico", PrecioInicial = 450, PrecioActual = 450  },
            new Equipo { Id = 3, Modelo = "DGS100", Descripcion = "Generador de Funciones", FechaEntrada = new DateTime(1999, 05, 22), Marca = "Fluke", Categoria = "Digital", PrecioInicial = 350, PrecioActual = 950  }
        };

        int opcionOrdenamiento = 3; // Ordenar por Id

        // Act
        var equiposOrdenados = P2PracticaXmlJson.GenerarReporteEquipos(equipos, opcionOrdenamiento);

        // Assert
        Assert.Equal(3, equiposOrdenados.Count);
        Assert.Equal(1, equiposOrdenados[0].Id);
        Assert.Equal(2, equiposOrdenados[1].Id);
        Assert.Equal(3, equiposOrdenados[2].Id);
    }

    [Fact]
    public void Test12GenerarReportePorFechaEntrada()
    {
        // Arrange
        List<Equipo> equipos = new List<Equipo>
        {
            new Equipo { Id = 2, Modelo = "TBS19", Descripcion = "Osciloscopio", FechaEntrada = new DateTime(1990, 04, 02), Marca = "Tektronix", Categoria = "Digital", PrecioInicial = 800, PrecioActual = 890 },
            new Equipo { Id = 3, Modelo = "87V", Descripcion = "Multimetro Digital", FechaEntrada = new DateTime(2000, 12, 12), Marca = "Rigol", Categoria = "Analogico", PrecioInicial = 450, PrecioActual = 450  },
            new Equipo { Id = 1, Modelo = "DGS100", Descripcion = "Generador de Funciones", FechaEntrada = new DateTime(1999, 05, 22), Marca = "Fluke", Categoria = "Digital", PrecioInicial = 350, PrecioActual = 950  }
        };

        int opcionOrdenamiento = 4; // Ordenar por Id

        // Act
        var equiposOrdenados = P2PracticaXmlJson.GenerarReporteEquipos(equipos, opcionOrdenamiento);

        // Assert
        Assert.Equal(3, equiposOrdenados.Count);
        Assert.Equal(3, equiposOrdenados[0].Id);
        Assert.Equal(1, equiposOrdenados[1].Id);
        Assert.Equal(2, equiposOrdenados[2].Id);
    }
    [Fact]
    public void Test13GenerarReportePorMarca()
    {
        // Arrange
        List<Equipo> equipos = new List<Equipo>
        {
            new Equipo { Id = 2, Modelo = "TBS19", Descripcion = "Osciloscopio", FechaEntrada = new DateTime(1990, 04, 02), Marca = "Tektronix", Categoria = "Digital", PrecioInicial = 800, PrecioActual = 890 },
            new Equipo { Id = 3, Modelo = "87V", Descripcion = "Multimetro Digital", FechaEntrada = new DateTime(2000, 12, 12), Marca = "Rigol", Categoria = "Analogico", PrecioInicial = 450, PrecioActual = 450  },
            new Equipo { Id = 1, Modelo = "DGS100", Descripcion = "Generador de Funciones", FechaEntrada = new DateTime(1999, 05, 22), Marca = "Fluke", Categoria = "Digital", PrecioInicial = 350, PrecioActual = 950  }
        };

        int opcionOrdenamiento = 5; // Ordenar por Id

        // Act
        var equiposOrdenados = P2PracticaXmlJson.GenerarReporteEquipos(equipos, opcionOrdenamiento);

        // Assert
        Assert.Equal(3, equiposOrdenados.Count);
        Assert.Equal(2, equiposOrdenados[0].Id);
        Assert.Equal(3, equiposOrdenados[1].Id);
        Assert.Equal(1, equiposOrdenados[2].Id);
    }
    [Fact]
    public void Test14GenerarReportePorCategoria()
    {
        // Arrange
        List<Equipo> equipos = new List<Equipo>
        {
            new Equipo { Id = 2, Modelo = "TBS19", Descripcion = "Osciloscopio", FechaEntrada = new DateTime(1990, 04, 02), Marca = "Tektronix", Categoria = "Digital", PrecioInicial = 800, PrecioActual = 890 },
            new Equipo { Id = 3, Modelo = "87V", Descripcion = "Multimetro Digital", FechaEntrada = new DateTime(2000, 12, 12), Marca = "Rigol", Categoria = "Analogico", PrecioInicial = 450, PrecioActual = 450  },
            new Equipo { Id = 1, Modelo = "DGS100", Descripcion = "Generador de Funciones", FechaEntrada = new DateTime(1999, 05, 22), Marca = "Fluke", Categoria = "Digital", PrecioInicial = 350, PrecioActual = 950  }
        };

        int opcionOrdenamiento = 6; // Ordenar por Id

        // Act
        var equiposOrdenados = P2PracticaXmlJson.GenerarReporteEquipos(equipos, opcionOrdenamiento);

        // Assert
        Assert.Equal(3, equiposOrdenados.Count);
        Assert.Equal(2, equiposOrdenados[0].Id);
        Assert.Equal(1, equiposOrdenados[1].Id);
        Assert.Equal(3, equiposOrdenados[2].Id);
    }
    [Fact]
    public void Test15GenerarReportePorPrecioInicial()
    {
        // Arrange
        List<Equipo> equipos = new List<Equipo>
        {
            new Equipo { Id = 2, Modelo = "TBS19", Descripcion = "Osciloscopio", FechaEntrada = new DateTime(1990, 04, 02), Marca = "Tektronix", Categoria = "Digital", PrecioInicial = 800, PrecioActual = 890 },
            new Equipo { Id = 3, Modelo = "87V", Descripcion = "Multimetro Digital", FechaEntrada = new DateTime(2000, 12, 12), Marca = "Rigol", Categoria = "Analogico", PrecioInicial = 450, PrecioActual = 450  },
            new Equipo { Id = 1, Modelo = "DGS100", Descripcion = "Generador de Funciones", FechaEntrada = new DateTime(1999, 05, 22), Marca = "Fluke", Categoria = "Digital", PrecioInicial = 350, PrecioActual = 950  }
        };

        int opcionOrdenamiento = 7; // Ordenar por Id

        // Act
        var equiposOrdenados = P2PracticaXmlJson.GenerarReporteEquipos(equipos, opcionOrdenamiento);

        // Assert
        Assert.Equal(3, equiposOrdenados.Count);
        Assert.Equal(2, equiposOrdenados[0].Id);
        Assert.Equal(3, equiposOrdenados[1].Id);
        Assert.Equal(1, equiposOrdenados[2].Id);
    }
    [Fact]
    public void Test16GenerarReportePorPrecioActual()
    {
        // Arrange
        List<Equipo> equipos = new List<Equipo>
        {
            new Equipo { Id = 2, Modelo = "TBS19", Descripcion = "Osciloscopio", FechaEntrada = new DateTime(1990, 04, 02), Marca = "Tektronix", Categoria = "Digital", PrecioInicial = 800, PrecioActual = 890 },
            new Equipo { Id = 3, Modelo = "87V", Descripcion = "Multimetro Digital", FechaEntrada = new DateTime(2000, 12, 12), Marca = "Rigol", Categoria = "Analogico", PrecioInicial = 450, PrecioActual = 450  },
            new Equipo { Id = 1, Modelo = "DGS100", Descripcion = "Generador de Funciones", FechaEntrada = new DateTime(1999, 05, 22), Marca = "Fluke", Categoria = "Digital", PrecioInicial = 350, PrecioActual = 950  }
        };

        int opcionOrdenamiento = 8; // Ordenar por Id

        // Act
        var equiposOrdenados = P2PracticaXmlJson.GenerarReporteEquipos(equipos, opcionOrdenamiento);

        // Assert
        Assert.Equal(3, equiposOrdenados.Count);
        Assert.Equal(1, equiposOrdenados[0].Id);
        Assert.Equal(2, equiposOrdenados[1].Id);
        Assert.Equal(3, equiposOrdenados[2].Id);
    }
    [Fact]
    public void Test17GenerarReportePorDigital()
    {
        // Arrange
        List<Equipo> equipos = new List<Equipo>
        {
            new Equipo { Id = 2, Modelo = "TBS19", Descripcion = "Osciloscopio", FechaEntrada = new DateTime(1990, 04, 02), Marca = "Tektronix", Categoria = "Digital", PrecioInicial = 800, PrecioActual = 890 },
            new Equipo { Id = 3, Modelo = "87V", Descripcion = "Multimetro Digital", FechaEntrada = new DateTime(2000, 12, 12), Marca = "Rigol", Categoria = "Analogico", PrecioInicial = 450, PrecioActual = 450  },
            new Equipo { Id = 1, Modelo = "DGS100", Descripcion = "Generador de Funciones", FechaEntrada = new DateTime(1999, 05, 22), Marca = "Fluke", Categoria = "Digital", PrecioInicial = 350, PrecioActual = 950  }
        };

        int opcionOrdenamiento = 9; // Ordenar por Id

        // Act
        var equiposOrdenados = P2PracticaXmlJson.GenerarReporteEquipos(equipos, opcionOrdenamiento);

        // Assert
        Assert.Equal("Digital", equiposOrdenados[1].Categoria);
        Assert.Equal("Digital", equiposOrdenados[2].Categoria);
        //Assert.Equal(3, equiposOrdenados[2].Id);
    }

    [Fact]
    public void Test18GenerarReportePorAnalogico()
    {
        // Arrange
        List<Equipo> equipos = new List<Equipo>
        {
            new Equipo { Id = 2, Modelo = "TBS19", Descripcion = "Osciloscopio", FechaEntrada = new DateTime(1990, 04, 02), Marca = "Tektronix", Categoria = "Digital", PrecioInicial = 800, PrecioActual = 890 },
            new Equipo { Id = 3, Modelo = "87V", Descripcion = "Multimetro Digital", FechaEntrada = new DateTime(2000, 12, 12), Marca = "Rigol", Categoria = "Analogico", PrecioInicial = 450, PrecioActual = 450  },
            new Equipo { Id = 1, Modelo = "DGS100", Descripcion = "Generador de Funciones", FechaEntrada = new DateTime(1999, 05, 22), Marca = "Fluke", Categoria = "Digital", PrecioInicial = 350, PrecioActual = 950  }
        };

        int opcionOrdenamiento = 10; // Ordenar por Id

        // Act
        var equiposOrdenados = P2PracticaXmlJson.GenerarReporteEquipos(equipos, opcionOrdenamiento);

        // Assert
        Assert.Equal("Analogico", equiposOrdenados[0].Categoria);
        //Assert.Equal(1, equiposOrdenados[1].Id);
        //Assert.Equal(3, equiposOrdenados[2].Id);
    }

    /*
    [Fact]
    public void Test8MenuIntegration()
    {
        // Arrange
        List<Usuario> usuarios = new List<Usuario>();
        List<Usuario> usuariosDesencriptados = new List<Usuario>(); 
        List<Equipo> equipos = new List<Equipo>();
        int id = 1;
        int idEquipo = 1;
        string nombre = "Kaleb";
        string apellido = "Haro"; 
        string contrasena = "12345";
        DateTime fechaNacimiento = new DateTime(2005,04,11);
        string opcionTipoUsuario = "3";
        string? modelo = "TBS1052B"; 
        string? descripcion = "Osciloscopio";
        DateTime fechaEntrada = new DateTime(2000, 07, 10);
        string? marca = "Tektronix";
        string? opcionTCategoria = "1"; 
        double precioInicial = 400; 
        double precioActual = 400;
        int opcionReporte = 1;
        int opcion = 1;

        // Ejecutar el menú
        P2PracticaXmlJson.Menu(usuarios, usuariosDesencriptados, equipos, id, idEquipo, nombre, apellido, contrasena, fechaNacimiento, opcionTipoUsuario,
        modelo, descripcion, fechaEntrada, marca, opcionTCategoria, precioInicial, precioActual, opcionReporte, opcion);

        // Verificar la salida
        // Verificar que un usuario se ha agregado correctamente
        //Assert.Single(usuarios); // Debería haber un usuario en la lista
        Usuario nuevoUsuario = usuarios[0];
        Assert.Equal(id, nuevoUsuario.Id);
        Assert.Equal(nombre, nuevoUsuario.Nombre);
        Assert.Equal(apellido, nuevoUsuario.Apellido);
        Assert.Equal(contrasena, nuevoUsuario.Contrasena);
        Assert.Equal(fechaNacimiento, nuevoUsuario.FechaNacimiento);
        Assert.Equal(opcionTipoUsuario, nuevoUsuario.TipoUsuario);
    }*/

}