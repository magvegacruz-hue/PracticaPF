//apresurar y guiar al equipo
//leer 25 edadeesy realizar lo sgt
// 1. ingresar edades
// 2. mostrar edades
// 3. mostrar mayores de edad
// 4. mostrar menores de edad

int[] A = new int [25];
System.Console.WriteLine("Bienvenido");
System.Console.WriteLine("A continuacion, inserte 25 edades");
for(int i=0; i<A.Length; i++)
{
    System.Console.WriteLine("Edad " + (i+1) + ":");
    A[i]=int.Parse(Console.ReadLine()!);
    if(A[i]>17)
    {
        System.Console.WriteLine("");
    }
}
