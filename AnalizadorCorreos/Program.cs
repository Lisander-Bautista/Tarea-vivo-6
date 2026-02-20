using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ingrese su correo electrónico:");
        string correo = Console.ReadLine();

        string[] partes = correo.Split('@');

        if (partes.Length == 2)
        {
            string dominio = partes[1];
            Console.WriteLine($"El dominio es: {dominio}");
        }
        else
        {
            Console.WriteLine("Correo inválido.");
        }

        Console.ReadLine();
    }
}