using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace ClaseProducto
{
    public class Producto
    {
        // encapsulamiento......................................
        public string Nombre {get; set;} = "";
        public string Codigo {get; private set;} = "";
        public decimal Precio {get; private set;}
        public int Cantidad {get; private set;}
        // fin encapsulamiento..................................

        // metodo constructor
        public Producto(string nombre, string codigo, decimal precio, int cantidad)
        {
            // validacion en constructor
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("Nombre obligatorio!");
            
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException("Código obligatorio!");

            if (precio < 0 || cantidad < 0)
                throw new ArgumentOutOfRangeException("Precio y cantidad deben ser mayor o igual a 0!");
            // fin validacion constructor

            Nombre = nombre;
            
            ActualizarCodigo(codigo);
            ActualizarPrecio(precio);
            ActualizarCantidad(cantidad);
        }

        // metodos....................................................................................

        // VALIDACION DE PRECIO.......................................................................

        public static decimal ValidarPrecio()
        {
        decimal valor;

        while (true)
        {

            if (!decimal.TryParse(Console.ReadLine(), out valor) || valor <= 0)
            {
                Console.WriteLine("\nERROR: El valor agregado no es válido, asegúrese de evitar letras y símbolos!");
            }
            else
            {
                break;
            }

            Console.Write("• Nuevo producto: ");
        }

        return valor;
        }
        // VALIDACION DE CANTIDAD........................................................................

        public static int ValidarCantidad()
        {
        int valor;

        while (true)
        {

            if (!int.TryParse(Console.ReadLine(), out valor) || valor <= 0)
            {
                Console.WriteLine("\nERROR: El valor agregado no es válido, asegúrese de evitar letras y símbolos!");
            }
            else
            {
                break;
            }

            Console.Write("• Cantidad del producto: ");
        }

        return valor;
        }
    
        // METODO ACTUALIZAR CODIGO...................................................................
        public void ActualizarCodigo(string nuevoCodigo)
        {
            Codigo = nuevoCodigo;
        }

        // METODO ACTUALIZAR PRECIOS..................................................................

        public void ActualizarPrecio(decimal nuevoPrecio)
        {
    
            if (nuevoPrecio <= 0)
                throw new ArgumentOutOfRangeException(nameof(nuevoPrecio), "El precio debe ser mayor a 0!");

            Precio = nuevoPrecio;
        }
        // METODO ACTUALIZAR CANTIDAD.................................................................

        public void ActualizarCantidad(int nuevaCantidad)
        {
    
            if (nuevaCantidad < 0)
                throw new ArgumentOutOfRangeException(nameof(nuevaCantidad), "La cantidad no debe ser un número negativo!");

            Cantidad = nuevaCantidad;
        }

        // METODO AGREGAR EXISTENCIA..................................................................
        public void AgregarExistencia(int cantidad)
        {
            if (cantidad <= 0)
                throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe ser mayor a 0!");
            
            Cantidad = cantidad;
        }
        
        // METODO CALCULAR VALOR TOTAL................................................................

        public decimal CalcularValorTotal()
        {
            return Precio * Cantidad;
        }

        // METODO MOSTRAR INFORMACION DEL PRODUCTO....................................................
        public void MostrarInformacion()
        {
            Console.WriteLine($"\nCódigo producto:   P{Codigo}");
            Console.WriteLine($"Nombre producto:   {Nombre}");
            Console.WriteLine($"Precio producto:   $RD{Precio:N2}");
            Console.WriteLine($"Cantidad producto: {Cantidad}");
        }
    }
}