using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace ClaseProducto
{
    public class Producto
    {
        // encapsulamiento......................................
        public string Nombre {get; set;} = "";
        public string Codigo {get; private set;} = string.Empty;
        public decimal Precio {get; private set;}
        public int Cantidad {get; private set;}
        // fin encapsulamiento..................................

        // metodo constructor
        public Producto(string nombre, string codigo, decimal precio, int cantidad)
        {
            // validacion en constructor
            if (string.IsNullOrWhiteSpace(Codigo))
                throw new ArgumentException("Código obligatorio.");
            
            if (string.IsNullOrWhiteSpace(Nombre))
                throw new ArgumentException("Nombre obligatorio");

            if (Precio < 0 || Cantidad < 0)
                throw new ArgumentOutOfRangeException("Precio y cantidad deben ser mayor o igual a 0");
            // fin validacion constructor

            Nombre = nombre;
            Codigo = codigo;
            Precio = precio;
            Cantidad = cantidad;

            ActualizarPrecio(Precio);
        }

        // metodos....................................................................................


        // METODO ACTUALIZAR PRECIOS..................................................................

        public void ActualizarPrecio(decimal nuevoPrecio)
        {
            if (nuevoPrecio < 0)
                throw new ArgumentOutOfRangeException(nameof(nuevoPrecio));

                Precio = nuevoPrecio;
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
            Console.WriteLine($"Código producto:   {Codigo}");
            Console.WriteLine($"Nombre producto:   {Nombre}");
            Console.WriteLine($"Precio producto:   $RD{Precio:N2}");
            Console.WriteLine($"Cantidad producto: {Cantidad}");

            Console.WriteLine($"\nTotal a pagar:   $RD{CalcularValorTotal():N2}\n\n");
        }
    }
}