using System;
using System.Collections.Generic;
using System.Linq;

namespace Ejercicio13_Estadisticas
{
    public class CalculadoraEstadistica
    {
        private List<double> muestra;

        public CalculadoraEstadistica()
        {
            muestra = new List<double>();
        }

        public void CargarMuestra(string numerosString)
        {
            muestra.Clear();
            
            // Separar por comas y convertir a números
            string[] numerosArray = numerosString.Split(',');
            
            foreach (string numeroStr in numerosArray)
            {
                if (double.TryParse(numeroStr.Trim(), out double numero))
                {
                    muestra.Add(numero);
                }
            }
        }

        public double CalcularMedia()
        {
            if (muestra.Count == 0)
                throw new InvalidOperationException("La muestra está vacía");
            
            return muestra.Average();
        }

        public double CalcularDesviacionTipica()
        {
            if (muestra.Count == 0)
                throw new InvalidOperationException("La muestra está vacía");
            
            double media = CalcularMedia();
            
            // Calcular la suma de las diferencias al cuadrado
            double sumaCuadrados = 0;
            foreach (double valor in muestra)
            {
                double diferencia = valor - media;
                sumaCuadrados += diferencia * diferencia;
            }
            
            // Desviación típica (usando n en lugar de n-1 para población)
            double varianza = sumaCuadrados / muestra.Count;
            double desviacionTipica = Math.Sqrt(varianza);
            
            return desviacionTipica;
        }

        public void MostrarEstadisticas()
        {
            Console.WriteLine("\n=== ESTADÍSTICAS DE LA MUESTRA ===");
            Console.WriteLine($"Muestra: {string.Join(", ", muestra)}");
            Console.WriteLine($"Cantidad de datos: {muestra.Count}");
            Console.WriteLine($"\nMedia: {CalcularMedia():F4}");
            Console.WriteLine($"Desviación Típica: {CalcularDesviacionTipica():F4}");
            Console.WriteLine($"Varianza: {Math.Pow(CalcularDesviacionTipica(), 2):F4}");
        }

        public int CantidadDatos()
        {
            return muestra.Count;
        }
    }
}