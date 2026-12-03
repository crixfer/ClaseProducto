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
            Console.WriteLine("\nProducto agregado satisfactoriamente");
            return "Producto agregado satisfactoriamente!";
        }
        else
            Console.WriteLine("\nEl código ingresado ya existe.");
            return "El código ingresado ya existe.";
    }

    // METODO BUSCAR POR CODIGO.....................................................

    public static Producto? BuscarPorCodigo(string codigo)
    {

        foreach (Producto item in inventario)
        {
            if (item.Codigo == codigo.ToUpper())
            {
                Console.WriteLine($"Producto: P{item.Codigo} - {item.Nombre} - $RD{item.Precio} - Cantidad: {item.Cantidad}") ;
                return item;
            }
        };

            Console.WriteLine("El producto que busca no existe.");
            return null;
    }


    // METODO LISTAR PRODUCTOS......................................................

    public static void ListarProductos()
    {
        int orden = 1;

        if (inventario.Count == 0) // valida existencia de indices en lista
        {
            Console.WriteLine("El inventario esta vacio");
            return;
        }

        
        foreach (Producto item in inventario) // lista de productos
        {
            Console.WriteLine($"----- Producto numero #{orden} -----");
            item.MostrarInformacion();
            orden++;
        }

        Console.WriteLine("Producto(s) enlistado(s) actualmente.");
    }
};



