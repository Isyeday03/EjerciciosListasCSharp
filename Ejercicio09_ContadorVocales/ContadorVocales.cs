using System;
using System.Collections.Generic;
using System.Linq;

namespace Ejercicio09_ContadorVocales
{
    public class ContadorVocales
    {
        private string palabra;
        private Dictionary<char, int> conteoVocales;
        private static readonly char[] VOCALES = { 'a', 'e', 'i', 'o', 'u' };

        public ContadorVocales()
        {
            palabra = string.Empty;
            conteoVocales = new Dictionary<char, int>();
            InicializarConteo();
        }

        private void InicializarConteo()
        {
            foreach (char vocal in VOCALES)
            {
                conteoVocales[vocal] = 0;
            }
        }

        public void EstablecerPalabra(string palabraEntrada)
        {
            palabra = palabraEntrada;
            InicializarConteo();
            ContarVocales();
        }

        private void ContarVocales()
        {
            // Convertir palabra a minúsculas para contar
            string palabraMinuscula = palabra.ToLower();

            foreach (char caracter in palabraMinuscula)
            {
                if (conteoVocales.ContainsKey(caracter))
                {
                    conteoVocales[caracter]++;
                }
            }
        }

        public void MostrarResultados()
        {
            Console.WriteLine($"\n=== ANÁLISIS DE LA PALABRA: '{palabra}' ===");
            Console.WriteLine($"Longitud: {palabra.Length} caracteres\n");

            Console.WriteLine("Conteo de vocales:");
            int totalVocales = 0;

            foreach (var kvp in conteoVocales.OrderBy(x => x.Key))
            {
                Console.WriteLine($"  {kvp.Key.ToString().ToUpper()}: {kvp.Value} vez/veces");
                totalVocales += kvp.Value;
            }

            Console.WriteLine($"\nTotal de vocales: {totalVocales}");
            Console.WriteLine($"Total de consonantes: {palabra.Length - totalVocales}");
            
            MostrarVocalMasFrecuente();
        }

        private void MostrarVocalMasFrecuente()
        {
            var vocalMaxima = conteoVocales.OrderByDescending(x => x.Value).First();
            
            if (vocalMaxima.Value > 0)
            {
                Console.WriteLine($"\nVocal más frecuente: '{vocalMaxima.Key}' ({vocalMaxima.Value} veces)");
            }
        }

        public Dictionary<char, int> ObtenerConteo()
        {
            return new Dictionary<char, int>(conteoVocales);
        }

        public void MostrarGrafico()
        {
            Console.WriteLine("\n=== GRÁFICO DE VOCALES ===");
            foreach (var kvp in conteoVocales.OrderBy(x => x.Key))
            {
                Console.Write($"{kvp.Key.ToString().ToUpper()}: ");
                Console.WriteLine(new string('█', kvp.Value));
            }
        }
    }
}