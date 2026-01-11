using System;
using System.Collections.Generic;
using System.Linq;

namespace Ejercicio06_AsignaturasRepetir
{
    public class GestorAsignaturasRepetir
    {
        private List<AsignaturaConNota> todasLasAsignaturas;
        private List<AsignaturaConNota> asignaturasRepetir;

        public GestorAsignaturasRepetir()
        {
            todasLasAsignaturas = new List<AsignaturaConNota>();
            asignaturasRepetir = new List<AsignaturaConNota>();
        }

        public void AgregarAsignatura(string nombre)
        {
            Console.Write($"¿Qué nota has sacado en {nombre}? ");
            
            double nota;
            while (!double.TryParse(Console.ReadLine(), out nota) || nota < 0 || nota > 10)
            {
                Console.Write("Ingresa una nota válida (0-10): ");
            }

            todasLasAsignaturas.Add(new AsignaturaConNota(nombre, nota));
        }

        public void ProcesarAsignaturas()
        {
            asignaturasRepetir = todasLasAsignaturas
                .Where(a => !a.EstaAprobada)
                .ToList();
        }

        public void MostrarTodasLasAsignaturas()
        {
            Console.WriteLine("\n=== TODAS LAS ASIGNATURAS ===");
            foreach (var asignatura in todasLasAsignaturas)
            {
                string simbolo = asignatura.EstaAprobada ? "✓" : "✗";
                Console.WriteLine($"{simbolo} {asignatura}");
            }
        }

        public void MostrarAsignaturasARepetir()
        {
            Console.WriteLine("\n=== ASIGNATURAS QUE DEBES REPETIR ===");
            
            if (asignaturasRepetir.Count == 0)
            {
                Console.WriteLine("¡FELICIDADES! Has aprobado todas las asignaturas.");
            }
            else
            {
                Console.WriteLine($"Tienes {asignaturasRepetir.Count} asignatura(s) que repetir:\n");
                
                foreach (var asignatura in asignaturasRepetir)
                {
                    Console.WriteLine($"  • {asignatura.Nombre} (Nota: {asignatura.Nota:F1})");
                }
            }
        }

        public void MostrarEstadisticas()
        {
            int aprobadas = todasLasAsignaturas.Count(a => a.EstaAprobada);
            int reprobadas = todasLasAsignaturas.Count(a => !a.EstaAprobada);
            double promedio = todasLasAsignaturas.Average(a => a.Nota);

            Console.WriteLine("\n=== ESTADÍSTICAS ===");
            Console.WriteLine($"Total de asignaturas: {todasLasAsignaturas.Count}");
            Console.WriteLine($"Asignaturas aprobadas: {aprobadas}");
            Console.WriteLine($"Asignaturas reprobadas: {reprobadas}");
            Console.WriteLine($"Promedio general: {promedio:F2}");
            Console.WriteLine($"Porcentaje de aprobación: {(aprobadas * 100.0 / todasLasAsignaturas.Count):F1}%");
        }
    }
}