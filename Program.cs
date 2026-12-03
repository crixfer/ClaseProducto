// PRODUCTO 1.0
using System.Text.RegularExpressions;

namespace ClaseProducto
{
    class Program
    {
        // VALIDACION DE PRECIO.......................................................................

        public static decimal ValidarPrecio()
        {
            decimal precio;

            while (true)
            {
                if (!decimal.TryParse(Console.ReadLine(), out precio) || precio <= 0)
                {
                    Console.WriteLine("El valor agregado no es válido, asegúrese de evitar letras y símbolos!");
                }
                else
                {
                    break;
                }
            }

            return precio;
        }

        // VALIDACION DE CANTIDAD........................................................................

        public static int ValidarCantidad()
        {
            int cantidad;

            while (true)
            {
                if (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
                {
                    Console.WriteLine("El valor agregado no es válido, asegúrese de evitar letras y símbolos!");
                }
                else
                {
                    break;
                }
            }

            return cantidad;
        }

        static void Main(string[] args)
        {
            int opcion;
            Producto nuevoProducto; // objeto(instancia) de clase Producto
            
            do
            {
                Console.Clear();
                Console.WriteLine("=========================================");
                Console.WriteLine("          GESTIÓN DE INVENTARIO          ");
                Console.WriteLine("=========================================");
                Console.WriteLine("1. Registrar producto");
                Console.WriteLine("2. Listar productos");
                Console.WriteLine("3. Buscar producto por código");
                Console.WriteLine("4. Actualizar precio");
                Console.WriteLine("5. Agregar existencias");
                Console.WriteLine("6. Consultar valor total");
                Console.WriteLine("0. Salir");
                Console.WriteLine("=========================================");
                Console.Write("Seleccione una opción: ");

                // Validamos que el usuario ingrese un número válido
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = -1; // Fuerza a entrar en el 'default' si escribe letras
                }

                Console.WriteLine(); // Salto de línea estético
                
                switch (opcion)
                {
                    case 1:
                        nuevoProducto = new Producto("Product Name", "000", 0.00m, 0); // objeto plantilla
                        Console.WriteLine("--- REGISTRAR PRODUCTO ---");
                        Console.WriteLine();

                        Console.WriteLine("Ingrese el nombre del producto que desea registrar\n");
                        Console.Write("Nombre del producto: ");
                        nuevoProducto.Nombre = Console.ReadLine()!;

                        Console.WriteLine("Ingrese el código del producto que desea registrar\n");
                        Console.Write("Código del producto: ");

                        //considerar un while
                        while (true)
                        {
                            string nuevoCodigo = Console.ReadLine()!;
                            
                            if (!Regex.IsMatch(nuevoCodigo, @"^\d{3}$"))
                            {
                                Console.WriteLine("Código inválido, asegúrese de que el código tenga 3 dígitos!");
                            }
                            else
                            {
                                
                                nuevoProducto.Codigo = nuevoCodigo;
                                break;
                            }
                        }

                        Console.WriteLine("Ingrese el precio del producto que desea registrar\n");
                        Console.Write("Precio del producto: ");

                        nuevoProducto.Precio = Producto.ValidadPrecio();

                        Console.WriteLine("Ingrese la cantidad del producto que desea registrar\n");
                        Console.Write("Cantidad del producto: ");

                        nuevoProducto.Cantidad = Producto.ValidarCantidad();

                        Inventario.AgregarProducto(nuevoProducto); // metodo agregar
                        break;

                    case 2:
                        Console.Clear();
                        Console.WriteLine("--- LISTA DE PRODUCTOS EN INVENTARIO---");
                        Inventario.ListarProductos();
                        break;

                    case 3:
                        Console.Clear();
                        Console.WriteLine("--- BUSCAR PRODUCTO POR CÓDIGO ---");
                        Console.WriteLine();
                        Console.WriteLine("Ingrese el codigo que desea consultar");
                        Console.Write("Codigo: ");
                        string codigoProducto = Console.ReadLine()!; 
                        Console.WriteLine();
                        Inventario.BuscarPorCodigo(codigoProducto); // metodo buscar codigo
                        break;

                    case 4:
                        Console.Clear();
                        Console.WriteLine("--- ACTUALIZAR PRECIO ---\n");
                        // Aquí pides el código, el nuevo precio y lo actualizar
                        Console.WriteLine("Ingrese el codigo del producto para actualizar su precio");
                        Console.Write("Codigo: ");
                       

                        break;

                    case 5:
                        Console.WriteLine("--- AGREGAR EXISTENCIAS ---");
                        // Aquí pides el código y sumas la nueva cantidad al stock
                        break;

                    case 6:
                        Console.WriteLine("--- CONSULTAR VALOR TOTAL ---");
                        // Aquí muestras el valor total de un producto o de todo el inventario
                        break;

                    case 0:
                        Console.WriteLine("Saliendo del sistema. ¡Hasta pronto!");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
                        break;
                }

                // Pausa la pantalla antes de volver a mostrar el menú (excepto al salir)
                if (opcion != 0)
                {
                    Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                    Console.ReadKey();
                }

            } while (opcion != 0);
        }
    }
}
