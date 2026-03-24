using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        HashSet<string> Codigos = new HashSet<string>();

        for (int i = 0; i < 10; i++)
        {
            Console.Write("Ingrese el código del estudiante " + (i + 1) + ": ");
            string Codigo = Console.ReadLine()??"";

            if (Codigos.Add(Codigo))
            {
                Console.WriteLine("Código registrado.");
            }
            else
            {
                Console.WriteLine("Este código ya fue registrado.");
            }
        }

        Console.WriteLine("\nCódigos registrados:");
        foreach (string c in Codigos)
        {
            Console.WriteLine(c);
        }
    }
}