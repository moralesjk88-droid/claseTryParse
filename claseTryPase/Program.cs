// See https://aka.ms/new-console-template for more information
Console.WriteLine("Ingrese edad");
int edad;
if (int.TryParse(Console.ReadLine(), out edad))
{
    Console.WriteLine("Edad valida " + edad);
}
else
{
    Console.WriteLine("ERROR: no es un número entero");
}



