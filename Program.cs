// PRODUCTO 1.0
using System.Text.RegularExpressions;

namespace ClaseProducto
{
    class Program
    {
        static void Main(string[] args)
        {

            int opcion;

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
                Console.Clear();
                switch (opcion)
                {
                    case 1: // OPCION 1........................................................................

                        Console.WriteLine("===== REGISTRAR PRODUCTO =====");
                        Console.WriteLine();

                        Console.WriteLine("\nIngrese el nombre del producto que desea registrar");
                        Console.Write("Nombre del producto: ");

                        string nombre = Console.ReadLine()!;

                        Console.WriteLine("\nIngrese el código del producto que desea registrar");
                        Console.Write("Código del producto: ");

                        string codigo;

                        while (true)
                        {
                            codigo = Console.ReadLine()!;

                            if (Regex.IsMatch(codigo, @"^\d{3}$"))
                                break;
                                
                            Console.WriteLine("Código inválido, asegúrese de que el código tenga 3 dígitos!");
                            Console.Write("Código del producto: ");
                        }

                        Console.WriteLine("\nIngrese el precio del producto que desea registrar");
                        Console.Write("Precio del producto: ");
                        
                        decimal precio = Producto.ValidarPrecio(); // valida mientras recibe entrada
                        
                        Console.WriteLine("\nIngrese la cantidad del producto que desea registrar");
                        Console.Write("Cantidad del producto: ");

                        int cantidad = Producto.ValidarCantidad(); // valida mientras recibe entrada

                        Producto nuevoProducto = new Producto(nombre, codigo, precio, cantidad);

                        Inventario.AgregarProducto(nuevoProducto); // metodo agregar producto
                        break;

                    case 2: // OPCION 2......................................................................
                        
                        Console.WriteLine("===== LISTA DE PRODUCTOS EN INVENTARIO =====");
                        Inventario.ListarProductos();
                        break;

                    case 3: // OPCION 3......................................................................
                        
                        Console.WriteLine("===== BUSCAR PRODUCTO POR CÓDIGO =====");
                        Console.WriteLine();
                        Console.WriteLine("Ingrese el código que desea consultar");
                        Console.Write("Codigo: ");
                        string codigoProducto = Console.ReadLine()!;
                        Console.WriteLine();
                        Inventario.BuscarPorCodigo(codigoProducto); // metodo buscar codigo
                        break;

                    case 4: // OPCION 4......................................................................
                        
                        Console.WriteLine("===== ACTUALIZAR PRECIO =====\n");
                        // Aquí pides el código, el nuevo precio y lo actualizar
                        Console.WriteLine("Ingrese el código del producto para actualizar su precio");
                        Console.Write("Codigo: ");
                        string codigoEntrada = Console.ReadLine()!;

                        Producto? productoEncontrado = Inventario.BuscarPorCodigo(codigoEntrada);

                        if (productoEncontrado == null)
                        {
                            Console.WriteLine("No se encontró ningún producto con este código!");
                            break;
                        }

                        Console.WriteLine($"Precio actual: {productoEncontrado.Precio}");
                        Console.Write("Nuevo precio: ");
                        decimal precioNuevo = Producto.ValidarPrecio(); // valida entrada

                        productoEncontrado.ActualizarPrecio(precioNuevo); // actualiza el precio actual
                        Console.WriteLine("\nEl precio ha sido actualizado!");

                        break;

                    case 5: // OPCION 5......................................................................

                        Console.WriteLine("--- AGREGAR EXISTENCIAS ---");
                        // Aquí pides el código y sumas la nueva cantidad al stock
                        break;

                    case 6: // OPCION 6......................................................................

                        Console.WriteLine("--- CONSULTAR VALOR TOTAL ---");
                        // Aquí muestras el valor total de un producto o de todo el inventario
                        break;

                    case 0: // SALIDA........................................................................

                        Console.WriteLine("Saliendo del sistema... ¡Hasta pronto!");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Por favor, intente de nuevo seleccionando una opción del menú.");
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
