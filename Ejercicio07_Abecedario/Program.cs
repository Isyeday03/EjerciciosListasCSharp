using System;

namespace Ejercicio07_Abecedario
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("EJERCICIO 7: ABECEDARIO SIN MÚLTIPLOS DE 3\n");

            GestorAbecedario gestor = new GestorAbecedario();

            // Generar el abecedario completo
            gestor.GenerarAbecedario();

            // Mostrar abecedario original
            gestor.MostrarAbecedarioOriginal();

            // Eliminar múltiplos de 3
            gestor.EliminarMultiplosDeTres();

            // Mostrar resultados
            gestor.MostrarLetrasEliminadas();
            gestor.MostrarAbecedarioModificado();
            gestor.MostrarEstadisticas();

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}