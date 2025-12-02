using static System.Console;

/*Se le proporciona una matriz prices donde prices[i]está el precio de una acción 
determinada en el día.ith
Quiere maximizar sus ganancias eligiendo un solo día para comprar una acción y 
eligiendo un día diferente en el futuro para vender esa acción.
Devuelve el máximo beneficio que puedas obtener de esta transacción . 
Si no puede obtener ningún beneficio, regrese 0.
Ejemplo 1:
Entrada: precios = [7,1,5,3,6,4]
Salida: 5
Explicación: Compre el día 2 (precio = 1) y venda el día 5 (precio = 6), ganancia = 6-1 = 5.
Tenga en cuenta que no está permitido comprar el día 2 y vender el día 1 porque debe comprar antes de vender.
Ejemplo 2:
Entrada: precios = [7,6,4,3,1]
Salida: 0
Explicación: En este caso, no se realizan transacciones y la ganancia máxima = 0.*/

//metodo para imprimir el valor de las acciones en ciertos dias
Random? random = new Random();

void llenarArreglo(int[] price){
    for(int i = 0; i < price.Length; i++)
    {
        price[i] = random.Next(1, 7);
    }
}

void imprimir(int[] s){
    for(int i=0;i<s.Length;i++){
        WriteLine($"valor de acciones en el dia {i+1}: {s[i]} ");
    }
}

int diaComprado,ganancia,venderAcciones;
string compra,venta;

WriteLine("Dias disponibles para comprar acciones: ");
string priceDias = ReadLine();
int priceCantidad = int.Parse(priceDias);

int[] price = new int[priceCantidad];

llenarArreglo(price);
imprimir(price);//se imprimen los dias

//leemos el DIA donde se quiera COMPRAR la accion
WriteLine("Que dia desea comprar acciones? ");
compra = ReadLine();
diaComprado = int.Parse(compra);

//leemos el DIA donde se quiere VENDER la accion
WriteLine("que dia desea vender acciones? ");
venta = ReadLine();
venderAcciones = int.Parse(venta);

//Condicion SI el dia vendido es mayor al comprado es valido 
if(venderAcciones>diaComprado){
    ganancia = price[venderAcciones-1] - price[diaComprado-1];//toma los valores de los dias -1 
    //porque No utilizamos el 0 para que fuese mejor visible
    if(ganancia<0){//condicion en caso de que la ganacia sea menor a cero
        ganancia = 0;
    }
}else{//SI NO es valida la compra
    WriteLine("No puedes vender acciones antes de comprarlas");
    ganancia = 0;
}
WriteLine($"Ganancia obtenida: {ganancia}");//se imprime epicamente