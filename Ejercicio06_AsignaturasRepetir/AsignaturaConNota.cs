using System;

namespace Ejercicio06_AsignaturasRepetir
{
    public class AsignaturaConNota
    {
        public string Nombre { get; set; }
        public double Nota { get; set; }
        public bool EstaAprobada => Nota >= 5.0;

        public AsignaturaConNota(string nombre, double nota)
        {
            Nombre = nombre;
            Nota = nota;
        }

        public string ObtenerEstado()
        {
            return EstaAprobada ? "APROBADA" : "REPROBADA";
        }

        public override string ToString()
        {
            return $"{Nombre}: {Nota:F1} - {ObtenerEstado()}";
        }
    }
}