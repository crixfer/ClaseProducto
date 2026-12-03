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
            
            return "Producto agregado satisfactoriamente!";
        }
        else
            return "El código ingresado ya existe.";
    }

    // METODO BUSCAR POR CODIGO.....................................................

    public static string BuscarPorCodigo(string codigo)
    {

        foreach (Producto item in inventario)
        {
            if (item.Codigo == codigo.ToUpper())
            {
                return $"Producto: {item.Codigo} - {item.Nombre} - $RD{item.Precio}";
            }

        };

            return "El producto que busca no existe.";
    }


    // METODO LISTAR PRODUCTOS......................................................

    public static void ListarProductos()
    {
        Console.WriteLine("===== LISTA DE INVENTARIO =====");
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

        Console.WriteLine("Producto enlistado correctamente");
    }

   

};



