using System;//using System.Collections.Generic;
using System.Collections.Generic;// Importación de namespaces necesarios para el programa

namespace PracticaVuelos// Implementación de una Red Aérea utilizando Grafos
{
    public class RedAerea// Clase que representa la Red Aérea utilizando un grafo basado en un diccionario de listas de adyacencia
    {
        // Diccionario que actúa como Lista de Adyacencia
        // Clave: Ciudad Origen, Valor: Lista de Vuelos (Aristas)
        private Dictionary<string, List<Vuelo>> grafo;// Estructura de datos para almacenar la red de vuelos

        public RedAerea()// Constructor de la clase RedAerea que inicializa el diccionario del grafo
        {
            grafo = new Dictionary<string, List<Vuelo>>();// Inicialización del diccionario que representará el grafo de la red aérea
        }

        // Método para añadir una ruta (Arista)
        public void AgregarRuta(string origen, string destino, double precio)// Método para agregar una nueva ruta entre dos ciudades con un precio específico
        {
            if (!grafo.ContainsKey(origen))// Verifica si la ciudad de origen ya existe en el diccionario del grafo
            {
                grafo[origen] = new List<Vuelo>();// Si la ciudad de origen no existe, se crea una nueva entrada en el diccionario con una lista vacía de vuelos
            }
            
            // Añadimos el objeto Vuelo a la lista del origen
            grafo[origen].Add(new Vuelo(destino, precio));// Se crea un nuevo objeto Vuelo con el destino y precio especificados y se agrega a la lista de vuelos del origen en el diccionario del grafo

            // Aseguramos que el destino también exista en el diccionario como nodo
            if (!grafo.ContainsKey(destino))
            {
                grafo[destino] = new List<Vuelo>();// Si la ciudad de destino no existe, se crea una nueva entrada en el diccionario con una lista vacía de vuelos para representar el nodo del destino en el grafo
            }
        }

        // Sistema de Reportería: Visualizar toda la red
        public void MostrarReporteria()// Método para mostrar toda la red de vuelos y sus conexiones
        {
            Console.WriteLine("\n--- REPORTE DE RED AÉREA ACTUAL ---");// Encabezado del reporte de la red aérea
            foreach (var nodo in grafo)
            {
                Console.WriteLine($"Origen: {nodo.Key}");// Muestra la ciudad de origen para cada nodo en el grafo
                if (nodo.Value.Count == 0)
                {
                    Console.WriteLine("   (Sin rutas de salida)");// Si no hay rutas de salida desde la ciudad de origen, se muestra un mensaje indicando que no hay rutas disponibles
                }
                foreach (var vuelo in nodo.Value)// Itera a través de la lista de vuelos (aristas) para cada ciudad de origen y muestra el destino y precio de cada vuelo
                {
                    Console.WriteLine(vuelo.ToString());// Muestra la información del vuelo utilizando el método ToString() de la clase Vuelo
                }
            }
        }// Fin del método MostrarReporteria

        // Método para consultar vuelos directos
        public void ConsultarVuelo(string origen, string destino)// Método para consultar y mostrar un vuelo directo entre una ciudad de origen y una ciudad de destino específicas
        {
            if (grafo.ContainsKey(origen))
            {
                var vueloEncontrado = grafo[origen].Find(v => v.Destino.Equals(destino, StringComparison.OrdinalIgnoreCase));// Busca en la lista de vuelos del origen un vuelo que tenga como destino la ciudad especificada, ignorando mayúsculas y minúsculas
                
                if (vueloEncontrado != null)
                {
                    Console.WriteLine($"\n[ÉXITO] Ruta encontrada: {origen} a {vueloEncontrado.Destino} por ${vueloEncontrado.Precio}");
                }
                else
                {
                    Console.WriteLine($"\n[INFO] No existe un vuelo directo de {origen} a {destino}.");// Si no se encuentra un vuelo directo entre el origen y destino especificados, se muestra un mensaje informativo indicando que no existe un vuelo directo
                }
            }
            else
            {
                Console.WriteLine("\n[ERROR] La ciudad de origen no existe en nuestra base de datos.");// Si la ciudad de origen no existe en el diccionario del grafo, se muestra un mensaje de error indicando que la ciudad de origen no está registrada en la base de datos
            }
        }
    }
}// Fin de la clase RedAerea