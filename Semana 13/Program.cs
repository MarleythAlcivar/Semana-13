using System;
using System.Collections.Generic;

namespace CatalogoRevistas
{
    class Program
    {
        // Catálogo de revistas (lista de strings)
        static List<string> catalogo = new List<string>()
        {
            "National Geographic",
            "Time",
            "Forbes",
            "Scientific American",
            "Vogue",
            "Nature",
            "The Economist",
            "Rolling Stone",
            "Harvard Business Review",
            "Wired"
        };

        static void Main(string[] args)
        {
            Console.WriteLine("=== Bienvenido al Catálogo de Revistas ===");

            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\nSeleccione una opción:");
                Console.WriteLine("1. Buscar una revista");
                Console.WriteLine("2. Mostrar todas las revistas");
                Console.WriteLine("3. Salir");
                Console.Write("Opción: ");
                
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        BuscarRevista();
                        break;
                    case "2":
                        MostrarCatalogo();
                        break;
                    case "3":
                        salir = true;
                        Console.WriteLine("Gracias por usar el catálogo. ¡Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente nuevamente.");
                        break;
                }
            }
        }

        // Método para mostrar todas las revistas del catálogo
        static void MostrarCatalogo()
        {
            Console.WriteLine("\nRevistas disponibles:");
            foreach (var revista in catalogo)
            {
                Console.WriteLine("- " + revista);
            }
        }

        // Método para buscar una revista (interfaz con el usuario)
        static void BuscarRevista()
        {
            Console.Write("\nIngrese el título de la revista que desea buscar: ");
            string titulo = Console.ReadLine();

            // Llamada recursiva a la búsqueda
            bool encontrado = BusquedaRecursiva(catalogo, titulo, 0);

            if (encontrado)
            {
                Console.WriteLine("Resultado: ¡Encontrado!");
            }
            else
            {
                Console.WriteLine("Resultado: No encontrado.");
            }
        }

        // Método recursivo para buscar un título en la lista
        static bool BusquedaRecursiva(List<string> lista, string titulo, int indice)
        {
            // Caso base: se terminó la lista
            if (indice >= lista.Count)
                return false;

            // Caso de éxito: coincidencia encontrada
            if (lista[indice].Equals(titulo, StringComparison.OrdinalIgnoreCase))
                return true;

            // Llamada recursiva al siguiente índice
            return BusquedaRecursiva(lista, titulo, indice + 1);
        }
    }
}

