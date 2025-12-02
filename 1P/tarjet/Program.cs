using static System.Console;
/*Dada una matriz de números enteros nums y un número entero target, 
devuelva índices de los dos números de manera que sumen target .
Puede suponer que cada entrada tendría exactamente una solución 
y no puede utilizar el mismo elemento dos veces. Puede devolver la respuesta en cualquier orden.
Ejemplo 1:
Entrada: nums = [2,7,11,15], destino = 9
Salida: [0,1]
Explicación: Debido a que nums[0] + nums[1] == 9, devolvemos [0, 1].*/

//Pedir datos
WriteLine("¿Cuantos son tus numeros de entrada?");
string? datosEscritos = ReadLine();
int cantidadDatos = int.Parse(datosEscritos);

WriteLine("Destino Esperado: ");
string? destinoEscrito = ReadLine();
int destino = int.Parse(destinoEscrito);

int[] nums = new int[cantidadDatos+1];
Random random = new Random();
int result1,result2;
bool test = false;

for(int i=0;i<cantidadDatos;i++){//lleno el arreglo de numeros random 
    nums[i] = random.Next(1,10);//los numeros random pueden ser entre 1 y 10
    Write($"{nums[i]} ");//imprime el arreglo
}

WriteLine();

//recorre el arreglo buscando que la suma sea la esperada
for(int i=0;i<cantidadDatos;i++){//teniendo en cuenta que va de posicion en posicion
    for(int j=0;j<cantidadDatos;j++){//para buscar todas las posibles soluciones
        if(nums[i] + nums[j] == destino && nums[i]!=0 && nums[j]!=0){//los nums no pueden ser 0 para no sumar con el 0
            result1 = i;
            result2 = j;
            WriteLine($"indices: [{result1},{result2}]");
            test=true;
            nums[i] = 0;//se igualan a cero para que ya no cuenten en la suma
            nums[j] = 0;// y se descarten el la condicion
        }
    }
}

if(test==false){
    WriteLine("No hubo numeros que sumaran el esperado");
}