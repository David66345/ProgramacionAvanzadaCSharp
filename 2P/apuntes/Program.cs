/*
Encapsulacion: quien puede acceder a cuales elementos, private, protected y public.

Composicion: los elementos que componen a un objeto.

Agregacion: la relacion entre las acciones y los objetos

SOLID: 5 reglas para qu e un codigo sea más fácilmente mantenible
    Single Responsability

Herencia: una clase hijo (derivada) hereda de una clase padre (superclase o clase base) 

Abstraccion: define los elementos que contiene un objeto, asi como las acciones que puede realizar dicho objeto
    Funciones Abstractas: no tienen cuepo, se utilizan para polimorfismo, metodos virtuales, se pueden sobreescribir y sobrecargar

    Class FinanceEmployees
    {
        abstract void Pay();
    }

    Son las interfaces

Polimorfismo: la habilidad de una clase derivada de sobrescribir una accion o un metodo de una superclase

    Class Cashier : FinanceEmployees //En vez de duplicar la funcion la sobreescribe para poder utilizarla a su manera 
    {
        override Pay() //Implementar
        {
            ...
        }
    }
*/