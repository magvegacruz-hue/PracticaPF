
int[] edades = new int [25];
System.Console.WriteLine("Bienvenido");
System.Console.WriteLine("A continuacion, inserte 25 edades");
for(int i=0; i<edades.Length; i++)
{
    System.Console.Write("Edad " + (i+1) + ": ");
    edades[i]=int.Parse(Console.ReadLine()!);
}
System.Console.WriteLine("Estas son las personas mayores de edad: ");
for(int i=0; i<edades.Length; i++)
{
    if(edades[i]>17)
    {
         System.Console.WriteLine("Persona " + (i+1) +  ", edad:  " + edades[i] );
    }
}
System.Console.WriteLine("Estas son las personas menores de edad: ");
for(int i=0; i<edades.Length; i++)
{
    if(edades[i]<18)
    {
         System.Console.WriteLine("Persona " + (i+1) +  ", edad:  " + edades[i] );
    }
}

