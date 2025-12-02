namespace CalculatorLibUnitTest;
using CalculatorLib;
using static System.Exception;

public class UnitTest1
{
    //Toda Prueba Unitaria, consta de 3 partes
    /*
        Arrange: Declara todo lo necesario en la funcion
        Act: Donde se va a llamar
        Assert: Verificar que el resultado esperado y el real sean iguales

        Otros tipos de Debuggeo
        Ducking: Cuentale al pato
    */

    [Fact]  //Annotations: debe estar presente antes de cada prueba para que esta se pueda realizar
    public void TestingAdd2And2()
    {
        //Arrange
        double a = 2;
        double b = 2;
        double expected = 4;
        Calculator calc = new();//Se crea un objeto

        //Act
        double actual = calc.Add(a,b);

        //Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void TestingAdd2And3()
    {
        // Arrange
        double a = 2;
        double b = 3;
        double expected = 5;
        Calculator calc = new();//Se crea un objeto

        //Act
        double actual = calc.Add(a,b);

        //Assert
        Assert.Equal(expected, actual);
    }

    //Excepciones para la suma
    [Fact]
    public void TestingAddNumeroConLetra()
    {
        //Arrange
        double a = 2.0;
        double b = double.NaN;//Not-a-Number: es para indicar que un valor no es un numero
        Calculator calc = new(); 

        //Act
        try
        {
            calc.Add(a,b);//Division cuando el numero entre el que se divide no es un numero
        } 
        catch (FormatException excepcion)
        {
            //Assert
            Assert.Equal("El segundo numero a sumar no es un numero", excepcion.Message);
        }

    }

    [Fact]
    public void TestingAddLetraConNumero()
    {
        //Arrange
        double a = double.NaN;//Not-a-Number: es para indicar que un valor no es un numero
        double b = 5.0;
        Calculator calc = new(); 

        //Act
        try
        {
            calc.Add(a,b);//Division cuando el numero entre el que se divide no es un numero
        } 
        catch (ArgumentException excepcion)
        {
            //Assert
            Assert.Equal("El primer numero a sumar no es un numero", excepcion.Message);
        }

    }

    [Fact]
    public void TestingAddOverflowException()
    {
        //Arrange
        double a = double.MaxValue;
        double b = double.MinValue;
        Calculator calc = new(); 

        //Act
        try
        {
            calc.Add(a,b);//Division cuando sucede el desbordamiento
        } 
        catch (OverflowException excepcion)
        {
            //Assert
            Assert.Equal("El resultado es demasiado grande", excepcion.Message);
        }

    }

    [Fact]
    public void TestingAddInvalidOperationException()
    {
        // Arrange
        double a = double.NaN;
        double b = double.NaN;
        Calculator calc = new();
        //calc.Division(a, b); // Realizar una división válida primero

        // Act
        try
        {
            calc.Add(a, b); // Intentar una división cuando el numerador y el denominador es cero
        }
        catch (InvalidOperationException excepcion)
        {
            // Assert
            Assert.Equal("No se puede realizar la operación", excepcion.Message);
        }

    }

    //Excepciones para la division
    [Fact]
    public void TestingDivisionByZero()
    {
        //Arrange
        double a = 2;
        double b = 0;
        Calculator calc = new(); 

        //Act
        try
        {
            calc.Division(a,b);//Division cuando el numero es cero
        } 
        catch (DivideByZeroException excepcion)
        {
            Assert.Equal("No se puede dividir entre cero", excepcion.Message);
        }

        //Assert
    }

    [Fact]
    public void TestingDivisionNumeroConLetra()
    {
        //Arrange
        double a = 2.0;
        double b = double.NaN;//Not-a-Number: es para indicar que un valor no es un numero
        Calculator calc = new(); 

        //Act
        try
        {
            calc.Division(a,b);//Division cuando el numero entre el que se divide no es un numero
        } 
        catch (ArgumentException excepcion)
        {
            //Assert
            Assert.Equal("El denominador debe ser un numero", excepcion.Message);
        }

    }

    [Fact]
    public void TestingDivisionOverflowException()
    {
        //Arrange
        double a = double.MaxValue;
        double b = 0.5;
        Calculator calc = new(); 

        //Act
        try
        {
            calc.Division(a,b);//Division cuando sucede el desbordamiento
        } 
        catch (OverflowException excepcion)
        {
            //Assert
            Assert.Equal("El resultado es demasiado grande", excepcion.Message);
        }

    }

    [Fact]
    public void TestingDivisionInvalidOperationException()
    {
        // Arrange
        double a = double.NaN;
        double b = double.NaN;
        Calculator calc = new();
        //calc.Division(a, b); // Realizar una división válida primero

        // Act
        try
        {
            calc.Division(a, b); // Intentar una división cuando el numerador y el denominador es cero
        }
        catch (InvalidOperationException excepcion)
        {
            // Assert
            Assert.Equal("No se puede realizar la operación", excepcion.Message);
        }

    }
}