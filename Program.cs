using System;
using System.Collections.Generic;

class Program
{
    static Dictionary<string, string> diccionario = new Dictionary<string, string>()
    {
        {"time", "tiempo"},
        {"person", "persona"},
        {"year", "año"},
        {"day", "día"},
        {"man", "hombre"},
        {"woman", "mujer"},
        {"life", "vida"},
        {"world", "mundo"},
        {"hand", "mano"},
        {"eye", "ojo"}
    };

    static void Main()
    {
        int opcion;

        do
        {
            Console.WriteLine("\n==== MENÚ ====");
            Console.WriteLine("1. Traducir una frase");
            Console.WriteLine("2. Agregar palabras al diccionario");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    TraducirFrase();
                    break;

                case 2:
                    AgregarPalabra();
                    break;

                case 0:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

        } while (opcion != 0);
    }

    static void TraducirFrase()
    {
        Console.Write("Ingrese una frase en inglés: ");
        string frase = Console.ReadLine().ToLower();

        string[] palabras = frase.Split(' ');
        string resultado = "";

        foreach (string palabra in palabras)
        {
            if (diccionario.ContainsKey(palabra))
                resultado += diccionario[palabra] + " ";
            else
                resultado += palabra + " ";
        }

        Console.WriteLine("Traducción: " + resultado);
    }

    static void AgregarPalabra()
    {
        Console.Write("Ingrese palabra en inglés: ");
        string ingles = Console.ReadLine().ToLower();

        Console.Write("Ingrese traducción en español: ");
        string espanol = Console.ReadLine().ToLower();

        if (!diccionario.ContainsKey(ingles))
        {
            diccionario.Add(ingles, espanol);
            Console.WriteLine("Palabra agregada correctamente.");
        }
        else
        {
            Console.WriteLine("La palabra ya existe en el diccionario.");
        }
    }
}