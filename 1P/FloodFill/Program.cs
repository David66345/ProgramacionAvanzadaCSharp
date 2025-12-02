using static System.Console;

/*
int[,] matriz = new int[3,3]
{
    {1,1,1},
    {1,1,0},
    {1,0,0}
};
*/

Random random = new Random();

void imprimir(int[,] matriz, int n, int m){
    for(int i=0;i<n;i++){
        for(int j=0;j<m;j++){
            Write($"{matriz[i,j]} ");
        }
        WriteLine();
    }
}

void llenarMatriz(int[,] matriz, int n, int m)
{
    for(int i = 0; i<n; i++)
    {
        for(int j = 0; j < m; j++)
        {
            matriz[i,j] = random.Next(1,m);
        }
    }
}

WriteLine("Numero de Filas:");
string? nFilas = ReadLine();
int n = int.Parse(nFilas);

WriteLine("Numero de Columnas:");
string? mColumnas = ReadLine();
int m = int.Parse(mColumnas);

int[,] matriz = new int[n,m];

llenarMatriz(matriz, n, m);

imprimir(matriz, n, m);

Write("A que numero quieres cambiar la matriz? ");
int color = Convert.ToInt32(ReadLine());
int centro = matriz[n/n-1,m/m-1];
for(int i=0;i<n;i++){
    for(int j=0;j<m;j++){
        if(matriz[i,j] == centro){
            matriz[i,j] = color;
        } 
    }
}

imprimir(matriz, n, m);