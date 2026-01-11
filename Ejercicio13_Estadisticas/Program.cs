using System;

namespace Ejercicio13_Estadisticas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("EJERCICIO 13: ESTADÍSTICAS DE MUESTRA\n");

            CalculadoraEstadistica calculadora = new CalculadoraEstadistica();

            Console.WriteLine("Ingrese números separados por comas (ejemplo: 5, 10, 15, 20):");
            string entrada = Console.ReadLine();

            calculadora.CargarMuestra(entrada);

            if (calculadora.CantidadDatos() > 0)
            {
                calculadora.MostrarEstadisticas();
            }
            else
            {
                Console.WriteLine("\nNo se ingresaron números válidos.");
            }

            // Ejemplo adicional
            Console.WriteLine("\n\n=== EJEMPLO CON DATOS PREDEFINIDOS ===");
            CalculadoraEstadistica ejemplo = new CalculadoraEstadistica();
            ejemplo.CargarMuestra("10, 20, 30, 40, 50");
            ejemplo.MostrarEstadisticas();

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}
