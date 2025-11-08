using System;


namespace EJERCICIO_S12
{
    internal class Libreria
    {
        private string[] nombres;
        private decimal[] precios;

        public Libreria()
        {
            nombres = new string[0];
            precios = new decimal[0];
        }

        public void Registrar()
        {
            Console.WriteLine("\nREGISTRAR LIBRO");
            Console.Write("Ingrese el nombre del libro: ");
            string nombre = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                return;
            }

            if (Array.Exists(nombres, n => n.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine(" Ya existe un libro con ese nombre.");
                return;
            }

            Console.Write("Ingrese el precio del libro: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal precio))
            {
                Console.WriteLine(" Precio inválido. Debe ser numérico.");
                return;
            }

            if (precio < 0)
            {
                Console.WriteLine(" El precio no puede ser negativo.");
                return;
            }

            if (precio > 1000)
            {
                Console.WriteLine(" El precio no puede superar 1000.");
                return;
            }

            
            Array.Resize(ref nombres, nombres.Length + 1);
            Array.Resize(ref precios, precios.Length + 1);

            nombres[nombres.Length - 1] = nombre;
            precios[precios.Length - 1] = precio;

            Console.WriteLine(" Libro registrado correctamente.");
        }

        public void Mostrar()
        {
            Console.WriteLine("\n LISTA DE LIBROS");
            if (nombres.Length == 0)
            {
                Console.WriteLine("No hay libros registrados.");
                return;
            }

            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {nombres[i]} - S/ {precios[i]:0.00}");
            }
        }

        public void Modificar()
        {
            Console.WriteLine("\nMODIFICAR LIBRO");
            Console.Write("Ingrese el nombre del libro que desea modificar: ");
            string nombre = Console.ReadLine()?.Trim();

            int index = Array.FindIndex(nombres, n => n.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (index == -1)
            {
                Console.WriteLine(" El libro no existe.");
                return;
            }

            Console.Write("Nuevo nombre: ");
            string nuevoNombre = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(nuevoNombre))
            {
                Console.WriteLine(" El nombre no puede estar vacío.");
                return;
            }

            if (Array.Exists(nombres, n => n.Equals(nuevoNombre, StringComparison.OrdinalIgnoreCase)) &&
                !nuevoNombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(" Ya existe un libro con ese nombre.");
                return;
            }

            Console.Write("Nuevo precio: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal nuevoPrecio))
            {
                Console.WriteLine(" Precio inválido.");
                return;
            }

            if (nuevoPrecio < 0 || nuevoPrecio > 1000)
            {
                Console.WriteLine(" Precio fuera de rango (0 - 1000).");
                return;
            }

            nombres[index] = nuevoNombre;
            precios[index] = nuevoPrecio;

            Console.WriteLine(" Libro modificado correctamente.");
        }

        public void Eliminar()
        {
            Console.WriteLine("\n ELIMINAR LIBRO");
            Console.Write("Ingrese el nombre del libro a eliminar: ");
            string nombre = Console.ReadLine()?.Trim();

            int index = Array.FindIndex(nombres, n => n.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (index == -1)
            {
                Console.WriteLine(" El libro no existe.");
                return;
            }

            for (int i = index; i < nombres.Length - 1; i++)
            {
                nombres[i] = nombres[i + 1];
                precios[i] = precios[i + 1];
            }

            Array.Resize(ref nombres, nombres.Length - 1);
            Array.Resize(ref precios, precios.Length - 1);

            Console.WriteLine(" Libro eliminado correctamente.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Libreria libreria = new Libreria();
            int opcion;

            do
            {
                Console.WriteLine("\n=== MENÚ LIBRERÍA ===");
                Console.WriteLine("1. Registrar libro");
                Console.WriteLine("2. Mostrar libros");
                Console.WriteLine("3. Modificar libro");
                Console.WriteLine("4. Eliminar libro");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine(" Opción inválida. Intente nuevamente.");
                    continue;
                }

                switch (opcion)
                {
                    case 1: libreria.Registrar(); break;
                    case 2: libreria.Mostrar(); break;
                    case 3: libreria.Modificar(); break;
                    case 4: libreria.Eliminar(); break;
                    case 5: Console.WriteLine(" Saliendo del sistema... ¡Hasta luego!"); break;
                    default: Console.WriteLine(" Opción no válida."); break;
                }

            } while (opcion != 5);
        }
    }
}
