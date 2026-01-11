using System;

namespace Ejercicio09_ContadorVocales
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("EJERCICIO 9: CONTADOR DE VOCALES\n");

            ContadorVocales contador = new ContadorVocales();

            Console.Write("Ingrese una palabra o frase: ");
            string entrada = Console.ReadLine();

            contador.EstablecerPalabra(entrada);
            contador.MostrarResultados();
            contador.MostrarGrafico();

            // Ejemplos adicionales
            Console.WriteLine("\n\n=== EJEMPLOS ADICIONALES ===");
            string[] ejemplos = { "programación", "murcielago", "aeiou" };
            
            foreach (string ejemplo in ejemplos)
            {
                ContadorVocales c = new ContadorVocales();
                c.EstablecerPalabra(ejemplo);
                c.MostrarResultados();
                Console.WriteLine();
            }

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}