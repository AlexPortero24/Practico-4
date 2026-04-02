using System;
using System.Collections.Generic; // Se activa para permitir el uso de Listas en el resto del proyecto

namespace PracticaVuelos
{
    /// <summary>
    /// Clase que representa un vuelo, actuando como una arista en el grafo de la red aérea.
    /// </summary>
    public class Vuelo
    {
        // Propiedad para almacenar la ciudad de destino del vuelo
        public string Destino { get; set; }
        
        // Propiedad para almacenar el precio del vuelo
        public double Precio { get; set; }

        // Constructor que inicializa las propiedades Destino y Precio al crear una instancia
        public Vuelo(string destino, double precio)
        {
            Destino = destino;
            Precio = precio;
        }

        // Método que devuelve una representación formateada del vuelo para la reportería
        public override string ToString()
        {
            // Facilita la visualización de la información en la consola
            return $" -> Destino: {Destino} | Costo: ${Precio}";
        }
    }
} // Fin del namespace PracticaVuelos