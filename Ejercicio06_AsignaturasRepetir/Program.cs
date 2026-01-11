using System;

namespace Ejercicio06_AsignaturasRepetir
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("EJERCICIO 6: ASIGNATURAS A REPETIR\n");

            GestorAsignaturasRepetir gestor = new GestorAsignaturasRepetir();

            string[] asignaturas = { 
                "Matemáticas", 
                "Física", 
                "Química", 
                "Historia", 
                "Lengua" 
            };

            Console.WriteLine("Ingresa tus notas (0-10):\n");
            foreach (string asignatura in asignaturas)
            {
                gestor.AgregarAsignatura(asignatura);
            }

            gestor.ProcesarAsignaturas();
            gestor.MostrarTodasLasAsignaturas();
            gestor.MostrarAsignaturasARepetir();
            gestor.MostrarEstadisticas();

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}