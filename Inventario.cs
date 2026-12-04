using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Xml.Xsl;
using Microsoft.VisualBasic;

namespace ClaseProducto;


public class Inventario
{
    private static List<Producto> inventario = new List<Producto>();

    // metodos

    // METODO AGREGAR PRODUCTO......................................................

    public static string AgregarProducto(Producto producto)
    {
        if (!inventario.Any(p => p.Codigo == producto.Codigo))
        {
            inventario.Add(producto);
            Console.WriteLine("\nProducto agregado satisfactoriamente!");
            return "Producto agregado satisfactoriamente!";
        }
        else
            Console.WriteLine("\nERROR: El código ingresado ya existe.");
            return "El código ingresado ya existe!";
    }

    // METODO BUSCAR POR CODIGO.....................................................

    public static Producto? BuscarPorCodigo()
    {
        while (true)
        {
            string codigoBuscado = Console.ReadLine()!;

            if (codigoBuscado != "salir")
            {
                foreach (Producto item in inventario)
                {
                    if (item.Codigo == codigoBuscado.ToUpper())
                    {
                        Console.WriteLine($"\nProducto: P{item.Codigo} - {item.Nombre} - $RD{item.Precio} - Cantidad: {item.Cantidad}");
                        return item;
                    }
                };
            }
            else
            {
                return null;
            }
            Console.WriteLine("\nERROR: El código ingresado no existe. Intenta buscando con otro código, o escriba 'salir' para cancelar busqueda.");
            Console.Write("• Código: ");
        }
    }


    // METODO LISTAR PRODUCTOS......................................................

    public static void ListarProductos()
    {
        int orden = 1;

        if (inventario.Count == 0) // valida existencia de indices en lista
        {
            Console.WriteLine("El inventario esta vacio!");
            return;
        }

        
        foreach (Producto item in inventario) // lista de productos
        {
            Console.WriteLine($"\n----- Producto número #{orden} -----");
            item.MostrarInformacion();
            orden++;
        }

        Console.WriteLine("\n• Producto(s) enlistado(s) actualmente.");
    }
};



