using System;//using System.Collections.Generic;

namespace PracticaVuelos // Implementación de una Red Aérea utilizando Grafos
{
    class Program// Punto de entrada del programa
    {
        static void Main(string[] args)// Método principal donde se ejecuta la lógica del programa
        {
            RedAerea miRed = new RedAerea();// Creación de una instancia de la clase RedAerea para gestionar la red de vuelos
            
            // Carga de Base de Datos Ficticia
            miRed.AgregarRuta("Quito", "Guayaquil", 45.50);// Agrega una ruta entre Quito y Guayaquil con un precio de 45.50
            miRed.AgregarRuta("Quito", "Cuenca", 35.00);// Agrega una ruta entre Quito y Cuenca con un precio de 35.00
            miRed.AgregarRuta("Guayaquil", "Galápagos", 120.00);// Agrega una ruta entre Guayaquil y Galápagos con un precio de 120.00
            miRed.AgregarRuta("Cuenca", "Guayaquil", 25.00);// Agrega una ruta entre Cuenca y Guayaquil con un precio de 25.00
            miRed.AgregarRuta("Manta", "Quito", 55.00);// Agrega una ruta entre Manta y Quito con un precio de 55.00

            bool continuar = true;// Variable para controlar el bucle del menú de opciones
            while (continuar)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("   SISTEMA DE VUELOS - PRÁCTICA #04");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Ver Reportería (Toda la Red)");
                Console.WriteLine("2. Buscar Vuelo Directo");
                Console.WriteLine("3. Añadir Nueva Ruta");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();// Lee la opción seleccionada por el usuario

                switch (opcion)// Estructura de control para manejar las diferentes opciones del menú
                {
                    case "1":
                        miRed.MostrarReporteria();// Muestra toda la red de vuelos y sus conexiones
                        break;
                    case "2":
                        Console.Write("Ingrese Ciudad Origen: ");// Solicita al usuario que ingrese la ciudad de origen para buscar vuelos directos
                        string ori = Console.ReadLine();//  Lee la ciudad de origen ingresada por el usuario
                        Console.Write("Ingrese Ciudad Destino: ");// Solicita al usuario que ingrese la ciudad de destino para buscar vuelos directos
                        string des = Console.ReadLine();// Lee la ciudad de destino ingresada por el usuario
                        miRed.ConsultarVuelo(ori, des);// Consulta y muestra el vuelo directo entre la ciudad de origen y destino ingresadas por el usuario
                        break;
                    case "3":
                        Console.Write("Ciudad Origen: ");// Solicita al usuario que ingrese la ciudad de origen para agregar una nueva ruta
                        string o = Console.ReadLine();// Lee la ciudad de origen ingresada por el usuario
                        Console.Write("Ciudad Destino: ");// Solicita al usuario que ingrese la ciudad de destino para agregar una nueva ruta
                        string d = Console.ReadLine();// Lee la ciudad de destino ingresada por el usuario
                        Console.Write("Precio: ");// Solicita al usuario que ingrese el precio para la nueva ruta
                        if (double.TryParse(Console.ReadLine(), out double p))// Intenta convertir el precio ingresado por el usuario a un valor numérico de tipo double
                        {
                            miRed.AgregarRuta(o, d, p);
                            Console.WriteLine("Ruta agregada exitosamente.");// Si la conversión del precio es exitosa, se agrega la nueva ruta a la red aérea y se muestra un mensaje de confirmación
                        }
                        else { Console.WriteLine("Precio no válido."); }// Si la conversión del precio no es exitosa, se muestra un mensaje de error indicando que el precio ingresado no es válido
                        break;
                    case "4":
                        continuar = false;
                        Console.WriteLine("Saliendo del sistema...");// Si el usuario selecciona la opción para salir, se establece la variable continuar en false para terminar el bucle y se muestra un mensaje de despedida
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");// Si el usuario ingresa una opción que no está definida en el menú, se muestra un mensaje de error indicando que la opción no es válida
                        break;
                }
            }
        }
    }
}// Fin del programa principal