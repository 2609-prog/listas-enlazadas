using System;
using System.Collections.Generic; // Permite usar LinkedList

namespace Estacionamiento
{
    // Clase que representa un vehículo
    class Vehiculo
    {
        // Se inicializan con "" para evitar valores NULL
        public string Placa { get; set; } = "";
        public string Marca { get; set; } = "";
        public string Modelo { get; set; } = "";
        public int Año { get; set; }
        public decimal Precio { get; set; }

        // Muestra los datos del vehículo en formato legible
        public override string ToString()
        {
            return $"Placa: {Placa}, Marca: {Marca}, Modelo: {Modelo}, Año: {Año}, Precio: {Precio:C}";
        }
    }

    class Program
    {
        // Lista enlazada para almacenar los vehículos
        static LinkedList<Vehiculo> estacionamiento = new LinkedList<Vehiculo>();

        static void Main(string[] args)
        {
            bool salir = false; // Control del menú

            // Menú principal
            while (!salir)
            {
                Console.WriteLine("\n--- MENÚ DEL ESTACIONAMIENTO ---");
                Console.WriteLine("1. Agregar vehículo");
                Console.WriteLine("2. Buscar vehículo por placa");
                Console.WriteLine("3. Ver vehículos por año");
                Console.WriteLine("4. Ver todos los vehículos");
                Console.WriteLine("5. Eliminar vehículo");
                Console.WriteLine("6. Salir");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine() ?? "";

                switch (opcion)
                {
                    case "1":
                        AgregarVehiculo();
                        break;
                    case "2":
                        BuscarVehiculo();
                        break;
                    case "3":
                        VerVehiculosPorAño();
                        break;
                    case "4":
                        VerTodos();
                        break;
                    case "5":
                        EliminarVehiculo();
                        break;
                    case "6":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }

        // Agregar un vehículo
        static void AgregarVehiculo()
        {
            Vehiculo v = new Vehiculo();

            Console.Write("Ingrese la placa: ");
            v.Placa = Console.ReadLine() ?? "";

            Console.Write("Ingrese la marca: ");
            v.Marca = Console.ReadLine() ?? "";

            Console.Write("Ingrese el modelo: ");
            v.Modelo = Console.ReadLine() ?? "";

            // Conversión segura de año
            Console.Write("Ingrese el año: ");
            int.TryParse(Console.ReadLine(), out int año);
            v.Año = año;

            // Conversión segura de precio
            Console.Write("Ingrese el precio: ");
            decimal.TryParse(Console.ReadLine(), out decimal precio);
            v.Precio = precio;

            // Se agrega al final de la lista enlazada
            estacionamiento.AddLast(v);

            Console.WriteLine("Vehículo agregado correctamente.");
        }

        // Buscar vehículo por placa
        static void BuscarVehiculo()
        {
            Console.Write("Ingrese la placa a buscar: ");
            string placa = Console.ReadLine() ?? "";

            foreach (var v in estacionamiento)
            {
                if (v.Placa.Equals(placa, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Vehículo encontrado:");
                    Console.WriteLine(v);
                    return;
                }
            }

            Console.WriteLine("Vehículo no encontrado.");
        }

        // Ver vehículos por año
        static void VerVehiculosPorAño()
        {
            Console.Write("Ingrese el año: ");
            int.TryParse(Console.ReadLine(), out int año);

            bool encontrado = false;

            foreach (var v in estacionamiento)
            {
                if (v.Año == año)
                {
                    Console.WriteLine(v);
                    encontrado = true;
                }
            }

            if (!encontrado)
                Console.WriteLine("No hay vehículos de ese año.");
        }

        // Ver todos los vehículos
        static void VerTodos()
        {
            if (estacionamiento.Count == 0)
            {
                Console.WriteLine("No hay vehículos registrados.");
                return;
            }

            Console.WriteLine("\n--- VEHÍCULOS REGISTRADOS ---");
            foreach (var v in estacionamiento)
            {
                Console.WriteLine(v);
            }
        }

        // Eliminar vehículo por placa
        static void EliminarVehiculo()
        {
            Console.Write("Ingrese la placa a eliminar: ");
            string placa = Console.ReadLine() ?? "";

            var nodo = estacionamiento.First;

            while (nodo != null)
            {
                if (nodo.Value.Placa.Equals(placa, StringComparison.OrdinalIgnoreCase))
                {
                    estacionamiento.Remove(nodo);
                    Console.WriteLine("Vehículo eliminado.");
                    return;
                }
                nodo = nodo.Next;
            }

            Console.WriteLine("Vehículo no encontrado.");
        }
    }
}

