using static System.Console;
/*Se le proporcionan los encabezados de dos listas vinculadas ordenadas list1y list2.
Combine las dos listas en una lista ordenada . 
La lista debe hacerse empalmando los nodos de las dos primeras listas.
Devuelve el encabezado de la lista enlazada fusionada .
Ejemplo 1:
Entrada: lista1 = [1,2,4], lista2 = [1,3,4]
Salida: [1,1,2,3,4,4]
Restricciones:
El número de nodos en ambas listas está en el rango [0, 50].
-100 <= Node.val <= 100
Ambos list1 y list2 están ordenados en orden no decreciente .*/

void llenado(int[] array,int wawa){
    Random random = new Random();
    for(int i=0;i<wawa;i++){
        array[i] = random.Next(0,50);
    }
}

void imprimir(int[] array,int wawa){
    for(int i=0;i<wawa;i++){
        Write($"{array[i]} ");
    }
    WriteLine();
}

void creciente(int[] array,int burbuja){
    int aux;
    for(int j=0;j<burbuja;j++){//recorre para comprobar que no se pierdan cifras arriva y abajo
        for(int i=0;i<burbuja-1;i++){//recorre el arreglo y verifica
            if(array[i]<array[i+1]){//si la posicion es menor a la siguiente, se mueve el iterador
            }else{//caso contrario y el importante 
            if(array[i]>array[i+1]){//si posicion es mayor a la siguinte
                aux = array[i];//guardamos el elemento en un auxiliar
                array[i] = array[i+1];//le asignamos la siguiente a el elemento en el que estamos 
                array[i+1] = aux;//aux siendo el mayor ahora lo ponemos una posicion arriba de donde estaba 
                }//con esto tendriamos el cambio ya hecho de manera correcta 
            }
        }
    }
}

int x,y;
WriteLine("ingresa el tamaño de la 1er lista: ");
string tamañoX = ReadLine();
x = int.Parse(tamañoX);

WriteLine("ingresa el tamaño de la 2da lista: ");
string tamañoY = ReadLine();
y = int.Parse(tamañoY);
int z=y+x;

int[] list1 = new int[x];
int[] list2 = new int[y];
int[] list3 = new int[z];

llenado(list1,x);
llenado(list2,y);

creciente(list1,x);
creciente(list2,y);

imprimir(list1,x);
imprimir(list2,y);

// Una vez se compruba que los 2 arreglos estan ordenados de forma creciente
// Llenado del 3er arreglo
int j = 0, k = 0, l = 0;// Creación de variables (iteradores) para controlar cada uno de los arreglos
                        // Cada posición de los arreglos está controlada por diferente iterador
while (j < x && k < y) {// Mientras j y k sean menores a X y Y
    if (list1[j] < list2[k]) { // si el elemento del arreglo a es menor al elemento del arreglo list2
        list3[l] = list1[j]; // Asignamos el valor del arreglo a al arreglo list3
        j++; // Incrementamos la posición de list1
        l++; // Incrementamos la posición de list3
    } else {// En caso contrario
        list3[l] = list2[k]; // Asignamos el valor del arreglo list2 al arreglo list3
        k++; // Incrementamos la posición de list2
        l++; // Incrementamos la posición de list3
    }
} // Este proceso terminará hasta la que list1 o list2 lleguen a X y a Y
    // Resto del arreglo
if (j == x) {// Si el arreglo a llegó a su límite
    while (l < z) {// Mientras j(iterador de list3) sea menor a Z
        list3[l] = list2[k];// Asignamos el valor del arreglo list2 (posición controlada por k) en el arreglo
                // list3(posición controlada por l)
        l++; // Incrementamos la posición de list3
        k++; // Incrementamos la posición de list2
    }
}
if (k == y) {
    while (l < z) {
        list3[l] = list1[j];// Asignamos el valor del arreglo list1 (posición controlada por j) en el arreglo
                // list3(posición controlada por l)
        l++; // Incrementamos la posición de list3
        j++; // Incrementamos la posición de list1
    }
}

Write("Array resultante: ");
imprimir(list3,z);