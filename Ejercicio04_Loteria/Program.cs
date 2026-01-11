using System;

namespace Ejercicio04_Loteria
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("EJERCICIO 4: LOTERÍA PRIMITIVA\n");

            LoteriaGanadora loteria = new LoteriaGanadora();

            // Solicitar números
            loteria.SolicitarNumeros();

            // Ordenar y mostrar
            loteria.OrdenarNumeros();
            loteria.MostrarNumerosOrdenados();
            loteria.MostrarEstadisticas();

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}