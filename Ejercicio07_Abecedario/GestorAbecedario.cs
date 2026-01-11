using System;
using System.Collections.Generic;

namespace Ejercicio07_Abecedario
{
    public class GestorAbecedario
    {
        private List<char> abecedario;
        private List<char> abecedarioModificado;

        public GestorAbecedario()
        {
            abecedario = new List<char>();
            abecedarioModificado = new List<char>();
        }

        public void GenerarAbecedario()
        {
            // Generar letras de la A a la Z
            for (char letra = 'A'; letra <= 'Z'; letra++)
            {
                abecedario.Add(letra);
            }
        }

        public void EliminarMultiplosDeTres()
        {
            abecedarioModificado.Clear();

            // Recorrer el abecedario
            for (int i = 0; i < abecedario.Count; i++)
            {
                // Las posiciones empiezan en 1, no en 0
                int posicion = i + 1;
                
                // Si la posición NO es múltiplo de 3, agregar la letra
                if (posicion % 3 != 0)
                {
                    abecedarioModificado.Add(abecedario[i]);
                }
            }
        }

        public void MostrarAbecedarioOriginal()
        {
            Console.WriteLine("=== ABECEDARIO ORIGINAL ===");
            Console.WriteLine($"Total de letras: {abecedario.Count}\n");
            
            MostrarConPosiciones(abecedario);
        }

        public void MostrarAbecedarioModificado()
        {
            Console.WriteLine("\n=== ABECEDARIO SIN MÚLTIPLOS DE 3 ===");
            Console.WriteLine($"Total de letras: {abecedarioModificado.Count}\n");
            
            Console.WriteLine("Letras que permanecen:");
            Console.WriteLine(string.Join(", ", abecedarioModificado));
        }

        public void MostrarLetrasEliminadas()
        {
            Console.WriteLine("\n=== LETRAS ELIMINADAS ===");
            
            List<string> letrasEliminadas = new List<string>();
            
            for (int i = 0; i < abecedario.Count; i++)
            {
                int posicion = i + 1;
                if (posicion % 3 == 0)
                {
                    letrasEliminadas.Add($"{abecedario[i]} (pos. {posicion})");
                }
            }
            
            Console.WriteLine($"Total eliminadas: {letrasEliminadas.Count}");
            Console.WriteLine(string.Join(", ", letrasEliminadas));
        }

        private void MostrarConPosiciones(List<char> lista)
        {
            for (int i = 0; i < lista.Count; i++)
            {
                int posicion = i + 1;
                string marca = posicion % 3 == 0 ? " ❌" : "";
                Console.Write($"{lista[i]}({posicion}){marca}  ");
                
                // Salto de línea cada 10 letras
                if ((i + 1) % 10 == 0)
                {
                    Console.WriteLine();
                }
            }
            Console.WriteLine();
        }

        public void MostrarEstadisticas()
        {
            int eliminadas = abecedario.Count - abecedarioModificado.Count;
            double porcentaje = (eliminadas * 100.0) / abecedario.Count;

            Console.WriteLine("\n=== ESTADÍSTICAS ===");
            Console.WriteLine($"Letras originales: {abecedario.Count}");
            Console.WriteLine($"Letras restantes: {abecedarioModificado.Count}");
            Console.WriteLine($"Letras eliminadas: {eliminadas}");
            Console.WriteLine($"Porcentaje eliminado: {porcentaje:F1}%");
        }
    }
}