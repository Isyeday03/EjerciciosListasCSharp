using System;
using System.Collections.Generic;
using System.Linq;

namespace Ejercicio04_Loteria
{
    public class LoteriaGanadora
    {
        private List<int> numerosGanadores;
        private const int CANTIDAD_NUMEROS = 6;
        private const int NUMERO_MINIMO = 1;
        private const int NUMERO_MAXIMO = 49;

        public LoteriaGanadora()
        {
            numerosGanadores = new List<int>();
        }

        public void SolicitarNumeros()
        {
            Console.WriteLine($"Ingrese {CANTIDAD_NUMEROS} números ganadores de la lotería primitiva");
            Console.WriteLine($"(Entre {NUMERO_MINIMO} y {NUMERO_MAXIMO}):\n");

            for (int i = 1; i <= CANTIDAD_NUMEROS; i++)
            {
                int numero = SolicitarNumeroValido(i);
                numerosGanadores.Add(numero);
            }
        }

        private int SolicitarNumeroValido(int posicion)
        {
            int numero;
            bool valido;

            do
            {
                Console.Write($"Número {posicion}: ");
                valido = int.TryParse(Console.ReadLine(), out numero);

                if (!valido)
                {
                    Console.WriteLine("Por favor, ingrese un número válido.");
                }
                else if (numero < NUMERO_MINIMO || numero > NUMERO_MAXIMO)
                {
                    Console.WriteLine($"El número debe estar entre {NUMERO_MINIMO} y {NUMERO_MAXIMO}.");
                    valido = false;
                }
                else if (numerosGanadores.Contains(numero))
                {
                    Console.WriteLine("Este número ya fue ingresado. Ingrese otro diferente.");
                    valido = false;
                }

            } while (!valido);

            return numero;
        }

        public void OrdenarNumeros()
        {
            numerosGanadores.Sort();
        }

        public void MostrarNumerosOrdenados()
        {
            Console.WriteLine("\n=== NÚMEROS GANADORES (ORDENADOS) ===");
            Console.WriteLine(string.Join(" - ", numerosGanadores));
        }

        public void MostrarEstadisticas()
        {
            Console.WriteLine("\n=== ESTADÍSTICAS ===");
            Console.WriteLine($"Número más bajo: {numerosGanadores.Min()}");
            Console.WriteLine($"Número más alto: {numerosGanadores.Max()}");
            Console.WriteLine($"Promedio: {numerosGanadores.Average():F2}");
        }
    }
}