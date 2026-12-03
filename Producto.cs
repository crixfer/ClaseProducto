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
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException("Código obligatorio.");
            
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("Nombre obligatorio");

            if (precio < 0 || cantidad < 0)
                throw new ArgumentOutOfRangeException("Precio y cantidad deben ser mayor o igual a 0");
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
                    Console.WriteLine("El valor agregado no es válido, asegúrese de evitar letras y símbolos!");
                }
                else
                {
                    Console.WriteLine("El precio ha sido actualizado.")
                    break;
                }
                Console.Write("Precio: ");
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
                Console.WriteLine("El valor agregado no es válido, asegúrese de evitar letras y símbolos!");
            }
            else
            {
                break;
            }
            Console.Write("Cantidad: ");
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
                throw new ArgumentOutOfRangeException(nameof(nuevoPrecio));

                Precio = nuevoPrecio;
        }
        // METODO ACTUALIZAR CANTIDAD.................................................................

        public void ActualizarCantidad(int nuevaCantidad)
        {
    
            if (nuevaCantidad < 0)
                throw new ArgumentOutOfRangeException(nameof(nuevaCantidad));

                Cantidad = nuevaCantidad;
        }

        // METODO AGREGAR EXISTENCIA..................................................................
        public void AgregarExistencia(int cantidad)
        {
            if (cantidad <= 0)
                throw new ArgumentOutOfRangeException(nameof(cantidad));
            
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
            Console.WriteLine($"Código producto:   P{Codigo}");
            Console.WriteLine($"Nombre producto:   {Nombre}");
            Console.WriteLine($"Precio producto:   $RD{Precio:N2}");
            Console.WriteLine($"Cantidad producto: {Cantidad}");

            Console.WriteLine($"\nTotal a pagar:   $RD{CalcularValorTotal():N2}\n\n");
        }
    }
}