namespace P1PracticaArchivosLibUnitTest;

using Microsoft.VisualBasic.FileIO;
using P1PracticaArchivosLib;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using static System.IO.Directory;// crear o eliminar carpetas
using static System.IO.Path;// crear URLS // C://Documentos
using static System.Environment;// OS, Users, permisos

public class UnitTest1
{
    //UnitTest1
    [Fact]
    public void Test1SumaDeDosNumeros()
    {
        // Arrange
        // Definir las rutas de los archivos de entrada y salida
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        // Crear y escribir datos en el archivo de entrada
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("2\r\n+\r\n3\r\nres =");
        textWriter.Close();
        
        // Crear y escribir el resultado esperado en el archivo de salida
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("\r\n\r\n2\r\n+\r\n3\r\nres = 5\r\n\r\n\r\n");
        textWriterExpected.Close();

        // Crear una instancia de P1PracticaArchivos
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        calc.RealizarOperaciones(textFile);
        string contenidoActual = File.ReadAllText(textFile);
        string contenidoEsperado = File.ReadAllText(textFileExpected);

        //Assert
        Assert.Equal(contenidoEsperado, contenidoActual);
    }

    //UnitTest2
    [Fact]
    public void Tes2RestaDeDosNumeros()
    {
        //Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("10\r\n-\r\n8\r\nres =");
        textWriter.Close();
        
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("\r\n\r\n10\r\n-\r\n8\r\nres = 2\r\n\r\n\r\n");
        textWriterExpected.Close();
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        calc.RealizarOperaciones(textFile);
        string contenidoActual = File.ReadAllText(textFile);
        string contenidoEsperado = File.ReadAllText(textFileExpected);

        //Assert
        Assert.Equal(contenidoEsperado, contenidoActual);
    }

    //UnitTest3
    [Fact]
    public void Test3MultiplicacionDeDosNumeros()
    {
        //Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("50\r\n*\r\n1000\r\nres =");
        textWriter.Close();
        
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("\r\n\r\n50\r\n*\r\n1000\r\nres = 50000\r\n\r\n\r\n");
        textWriterExpected.Close();
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        calc.RealizarOperaciones(textFile);
        string contenidoActual = File.ReadAllText(textFile);
        string contenidoEsperado = File.ReadAllText(textFileExpected);

        //Assert
        Assert.Equal(contenidoEsperado, contenidoActual);
    }
    
    //UnitTest4
    [Fact]
    public void Test4DivisionExactaDeDosNumeros()
    {
        //Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("50\r\n/\r\n5\r\nres =");
        textWriter.Close();
        
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("\r\n\r\n50\r\n/\r\n5\r\nres = 10\r\n\r\n\r\n");
        textWriterExpected.Close();
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        calc.RealizarOperaciones(textFile);
        string contenidoActual = File.ReadAllText(textFile);
        string contenidoEsperado = File.ReadAllText(textFileExpected);

        //Assert
        Assert.Equal(contenidoEsperado, contenidoActual);
    }
    
    //UnitTest5
    [Fact]
    public void Test5DivisionImpropiaaDeDosNumeros()
    {
        //Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("1\r\n/\r\n8\r\nres =");
        textWriter.Close();
        
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("\r\n\r\n1\r\n/\r\n8\r\nres = 1/8\r\n\r\n\r\n");
        textWriterExpected.Close();
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        calc.RealizarOperaciones(textFile);
        string contenidoActual = File.ReadAllText(textFile);
        string contenidoEsperado = File.ReadAllText(textFileExpected);

        //Assert
        Assert.Equal(contenidoEsperado, contenidoActual);
    }
    
    //UnitTest6
    [Fact]
    public void Test6DivisionEntreCero()
    {
        //Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("1\r\n/\r\n0\r\nres =");
        textWriter.Close();
        
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("\r\n\r\n1\r\n/\r\n0\r\nres = No se puede dividir entre cero\r\n");
        textWriterExpected.Close();
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        try
        {
            calc.RealizarOperaciones(textFile);
            string contenidoActual = File.ReadAllText(textFile);
            string contenidoEsperado = File.ReadAllText(textFileExpected);
        } 
        catch (DivideByZeroException excepcion)// Cuando en una division se intenta dividir entre cero
        {
            //Assert
            Assert.Equal("Attempted to divide by zero.", excepcion.Message);
        }
    }
    
    //UnitTest7
    [Fact]
    public void Test7DiferentesOperaciones()
    {
        //Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("2\r\n+\r\n3\r\nres =\r\n10\r\n-\r\n8\r\nres =\r\n50\r\n*\r\n1000\r\nres =\r\n50\r\n/\r\n5\r\nres =\r\n1\r\n/\r\n8\r\nres =");
        textWriter.Close();
        
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("\r\n\r\n2\r\n+\r\n3\r\nres = 5\r\n\r\n\r\n\r\n\r\n10\r\n-\r\n8\r\nres = 2\r\n\r\n\r\n\r\n\r\n50\r\n*\r\n1000\r\nres = 50000\r\n\r\n\r\n\r\n\r\n50\r\n/\r\n5\r\nres = 10\r\n\r\n\r\n\r\n\r\n1\r\n/\r\n8\r\nres = 1/8\r\n\r\n\r\n");
        textWriterExpected.Close();
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        calc.RealizarOperaciones(textFile);
        string contenidoActual = File.ReadAllText(textFile);
        string contenidoEsperado = File.ReadAllText(textFileExpected);

        //Assert
        Assert.Equal(contenidoEsperado, contenidoActual);
    }
    
    //UnitTest8
    [Fact]
    public void Test8SumaDeDosFracciones()
    {
        //Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("1/2\r\n+\r\n1/4\r\nres =");
        textWriter.Close();
        
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("\r\n\r\n1/2\r\n+\r\n1/4\r\nres = 3/4\r\n\r\n\r\n\r\n\r\n1\r\n/\r\n4\r\nres = 1/4\r\n\r\n\r\n");
        textWriterExpected.Close();
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        calc.RealizarOperaciones(textFile);
        string contenidoActual = File.ReadAllText(textFile);
        string contenidoEsperado = File.ReadAllText(textFileExpected);

        //Assert
        Assert.Equal(contenidoEsperado, contenidoActual);
    }
    
    //UnitTest9
    [Fact]
    public void Test9RestaDeDosFracciones()
    {
        //Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("4/10\r\n-\r\n2/8\r\nres =");
        textWriter.Close();
        
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("\r\n\r\n4/10\r\n-\r\n2/8\r\nres = 3/20\r\n\r\n\r\n\r\n\r\n2\r\n/\r\n8\r\nres = 1/4\r\n\r\n\r\n");
        textWriterExpected.Close();
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        calc.RealizarOperaciones(textFile);
        string contenidoActual = File.ReadAllText(textFile);
        string contenidoEsperado = File.ReadAllText(textFileExpected);

        //Assert
        Assert.Equal(contenidoEsperado, contenidoActual);
    }
    
    //UnitTest10
    [Fact]
    public void Test10MultiplicacionDeDosFracciones()
    {
        //Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("5/3\r\n*\r\n4/7\r\nres =");
        textWriter.Close();
        
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("\r\n\r\n5/3\r\n*\r\n4/7\r\nres = 20/21\r\n\r\n\r\n\r\n\r\n4\r\n/\r\n7\r\nres = 4/7\r\n\r\n\r\n");
        textWriterExpected.Close();
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        calc.RealizarOperaciones(textFile);
        string contenidoActual = File.ReadAllText(textFile);
        string contenidoEsperado = File.ReadAllText(textFileExpected);

        //Assert
        Assert.Equal(contenidoEsperado, contenidoActual);
    }
    
    //UnitTest11
    [Fact]
    public void Test11DivisionDeDosFracciones()
    {
        //Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("1/4\r\n/\r\n2/3\r\nres =");
        textWriter.Close();
        
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("\r\n\r\n1/4\r\n/\r\n2/3\r\nres = 3/8\r\n\r\n\r\n\r\n\r\n2\r\n/\r\n3\r\nres = 2/3\r\n\r\n\r\n");
        textWriterExpected.Close();
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        calc.RealizarOperaciones(textFile);
        string contenidoActual = File.ReadAllText(textFile);
        string contenidoEsperado = File.ReadAllText(textFileExpected);

        //Assert
        Assert.Equal(contenidoEsperado, contenidoActual);
    }
    
    //UnitTest12
    [Fact]
    public void Test12OperacionesConFracciones()
    {
        //Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("1/2\r\n+\r\n1/4\r\nres =\r\n4/10\r\n-\r\n2/8\r\nres =\r\n5/3\r\n*\r\n4/7\r\nres =\r\n1/4\r\n/\r\n2/3\r\nres =\r\n");
        textWriter.Close();
        
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("\r\n\r\n1/2\r\n+\r\n1/4\r\nres = 3/4\r\n\r\n\r\n\r\n\r\n1\r\n/\r\n4\r\nres = 1/4\r\n\r\n\r\n\r\n\r\n4/10\r\n-\r\n2/8\r\nres = 3/20\r\n\r\n\r\n\r\n\r\n2\r\n/\r\n8\r\nres = 1/4\r\n\r\n\r\n\r\n\r\n5/3\r\n*\r\n4/7\r\nres = 20/21\r\n\r\n\r\n\r\n\r\n4\r\n/\r\n7\r\nres = 4/7\r\n\r\n\r\n\r\n\r\n1/4\r\n/\r\n2/3\r\nres = 3/8\r\n\r\n\r\n\r\n\r\n2\r\n/\r\n3\r\nres = 2/3\r\n\r\n\r\n");
        textWriterExpected.Close();
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        calc.RealizarOperaciones(textFile);
        string contenidoActual = File.ReadAllText(textFile);
        string contenidoEsperado = File.ReadAllText(textFileExpected);

        //Assert
        Assert.Equal(contenidoEsperado, contenidoActual);
    }

    //UnitTest13
    [Fact]
    public void Test13SumaDeDosFraccionesConUnDenominador0()
    {
        //Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("1/0\r\n+\r\n1/4\r\nres =");
        textWriter.Close();
        
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("\r\n\r\n1/0\r\n+\r\n1/4\r\nres = No se puede dividir entre cero");
        textWriterExpected.Close();
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        try
        {
            calc.RealizarOperaciones(textFile);
            string contenidoActual = File.ReadAllText(textFile);
            string contenidoEsperado = File.ReadAllText(textFileExpected);
        } 
        catch (DivideByZeroException excepcion)
        {
            //Assert
            Assert.Equal("Attempted to divide by zero.", excepcion.Message);
        }
    }
    
    //UnitTest14
    [Fact]
    public void Test14RestaDeDosFraccionesConUnDenominador0()
    {
        //Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("4/10\r\n-\r\n2/0\r\nres =");
        textWriter.Close();
        
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("\r\n\r\n4/10\r\n-\r\n2/0\r\nres = No se puede dividir entre cero");
        textWriterExpected.Close();
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        try
        {
            calc.RealizarOperaciones(textFile);
            string contenidoActual = File.ReadAllText(textFile);
            string contenidoEsperado = File.ReadAllText(textFileExpected);
        } 
        catch (DivideByZeroException excepcion)
        {
            //Assert
            Assert.Equal("Attempted to divide by zero.", excepcion.Message);
        }
    }
    
    //UnitTest15
    [Fact]
    public void Test15MultiplicacionDeDosFraccionesConUnDenominador0()
    {
        //Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("5/0\r\n*\r\n4/7\r\nres =");
        textWriter.Close();
        
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("\r\n\r\n5/0\r\n*\r\n4/7\r\nres = No se puede dividir entre cero");
        textWriterExpected.Close();
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        try
        {
            calc.RealizarOperaciones(textFile);
            string contenidoActual = File.ReadAllText(textFile);
            string contenidoEsperado = File.ReadAllText(textFileExpected);
        } 
        catch (DivideByZeroException excepcion)
        {
            //Assert
            Assert.Equal("Attempted to divide by zero.", excepcion.Message);
        }
    }
    
    //UnitTest16
    [Fact]
    public void Test16DivisionDeDosFraccionesConUnDenominador0()
    {
        //Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("1/0\r\n/\r\n2/3\r\nres =");
        textWriter.Close();
        
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("\r\n\r\n1/0\r\n/\r\n2/3\r\nres = No se puede dividir entre cero");
        textWriterExpected.Close();
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        try
        {
            calc.RealizarOperaciones(textFile);
            string contenidoActual = File.ReadAllText(textFile);
            string contenidoEsperado = File.ReadAllText(textFileExpected);
        } 
        catch (DivideByZeroException excepcion)// Cuando se realiza una operacion invalida, como dividir entre cero
        {
            //Assert
            Assert.Equal("Attempted to divide by zero.", excepcion.Message);
        }
    }
    
    //UnitTest17
    [Fact]
    public void Test17FileNotFoundException()
    {
        // Arrange
        string textFile = Path.Combine(GetFolderPath(SpecialFolder.MyDocuments),"Operacion_Actual.txt");
        P1PracticaArchivos calc = new P1PracticaArchivos();

        // Act
        try
        {
            calc.RealizarOperaciones(textFile);
            Assert.True(false, "Se esperaba una FileNotFoundException pero no se lanzó.");
        }
        catch (FileNotFoundException ex)// Cuando se intenta realizar operaciones en un archivo que no existe
        {
            // Assert
            // Verifica si se lanzó la excepción FileNotFoundException y si su mensaje es el esperado
            Assert.Equal("No se encontro el archivo", ex.Message);
        }
    }
    
    //UnitTest18
    [Fact]
    public void Test18UnauthorizedAccessException()
    {
        // Arrange
        string textFile = Path.Combine(GetCurrentDirectory(),"Operacion_Actual.txt");
        P1PracticaArchivos calc = new P1PracticaArchivos();

        // Act
        try
        {
            calc.RealizarOperaciones(textFile);
        }
        catch (UnauthorizedAccessException ex)// Cuando se intenta realizar operaciones en un archivo para el cual el proceso de prueba no tiene permisos de lectura
        {
            //Assert
            // Verifica si se lanzó la excepción UnauthorizedAccessException y si su mensaje es el esperado
            Assert.Equal("Acceso denegado al archivo", ex.Message);
        }
    }
    
    //UnitTest19
    [Fact]
    public void Test19FormatException()
    {
        //Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Calculada.txt");
        
        StreamWriter textWriter = File.CreateText(textFile);
        textWriter.Write("a\r\n+\r\n23\r\nres =");
        textWriter.Close();
        
        StreamWriter textWriterExpected = File.CreateText(textFileExpected);
        textWriterExpected.Write("a\r\n+\r\n23\r\nres = Los datos no pueden contener letras");
        textWriterExpected.Close();
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        try
        {
            calc.RealizarOperaciones(textFile);
            string contenidoActual = File.ReadAllText(textFile);
            string contenidoEsperado = File.ReadAllText(textFileExpected);
        } 
        catch (FormatException excepcion) // Cuando el formato de los datos es incorrecto
        {
            //Assert
            Assert.Equal("Los datos no pueden contener letras", excepcion.Message);
        }
    }

    //UnitTest20
    [Fact]
    public void Test20()
    {
        // Arrange
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Operacion_Actual.txt");
        P1PracticaArchivos calc = new P1PracticaArchivos();

        // Act
        try
        {
            calc.RealizarOperaciones(textFile);   
        }
        catch (IOException  ex)// Cuando se intenta acceder a un archivo que está bloqueado por otro proceso
        {
            // Assert
            // Verifica si se lanzó la excepción IOException y si su mensaje es el esperado
            Assert.Equal("El archivo está bloqueado por otro proceso.", ex.Message);
        }
    }

    [Fact]
    public void Test21Archivo1()
    {
        // Arrange
        // Definir las rutas de los archivos de entrada y salida
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Archivo1.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Archivo1_Esperado.txt");

        // Crear una instancia de P1PracticaArchivos
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        calc.RealizarOperaciones(textFile);
        string contenidoActual = File.ReadAllText(textFile);
        string contenidoEsperado = File.ReadAllText(textFileExpected);

        //Assert
        Assert.Equal(contenidoEsperado, contenidoActual);
    }

    [Fact]
    public void Test22Archivo2()
    {
        // Arrange
        // Definir las rutas de los archivos de entrada y salida
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Archivo2.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Archivo2_Esperado.txt");

        // Crear una instancia de P1PracticaArchivos
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        calc.RealizarOperaciones(textFile);
        string contenidoActual = File.ReadAllText(textFile);
        string contenidoEsperado = File.ReadAllText(textFileExpected);

        //Assert
        Assert.Equal(contenidoEsperado, contenidoActual);
    }

    [Fact]
    public void Test23Archivo3()
    {
        // Arrange
        // Definir las rutas de los archivos de entrada y salida
        string textFile = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Archivo3.txt");
        string textFileExpected = Path.Combine(@"C:/Users/david/PA17BAgo-Dic2023/2P/UnitTestingPracticaArchivos/P1PracticaArchivosLibUnitTest/Archivo3_Esperado.txt");

        // Crear una instancia de P1PracticaArchivos
        P1PracticaArchivos calc = new P1PracticaArchivos();

        //Act
        calc.RealizarOperaciones(textFile);
        string contenidoActual = File.ReadAllText(textFile);
        string contenidoEsperado = File.ReadAllText(textFileExpected);

        //Assert
        Assert.Equal(contenidoEsperado, contenidoActual);
    }
}