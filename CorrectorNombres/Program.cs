using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ingrese su nombre completo:");
        string nombre = Console.ReadLine();

        string nombreLimpio = nombre.Trim().ToUpper();

        Console.WriteLine($"BIENVENIDO, {nombreLimpio}");

        Console.ReadLine();
    }
}