using System;

class Program
{

    static void Main(string[] args)
    {
        Console.WriteLine("Ingrese su fecha de nacimiento (formato yyyy-MM-dd)");
        string input = Console.ReadLine();

        try
        {
            DateTime fechaNacimiento = DateTime.Parse(input);
            DateTime fechaActual = DateTime.Now;

            TimeSpan diferencia = fechaActual - fechaNacimiento;

            Console.WriteLine($"Tienes {diferencia.Days} días de vida.");
        }
        catch (FormatException)
        {
            Console.WriteLine("Formato de fecha inválido. Use yyyy-MM-dd.");
        }
        Console.ReadLine();
    }
}
