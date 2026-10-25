using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models;

namespace Clase;

public static class DemoClase
{
    public static void Ejecutar()
    {
        Console.WriteLine("==============================");
        Console.WriteLine("PRODUCTOS CREADOS");
        Console.WriteLine("==============================");

        Console.Write("Plato principal -> ");
        PlatoPrincipal platoPrincipal1 = new PlatoPrincipal("Pizza", 12, ["Tomate", "Queso"]);
        platoPrincipal1.MostrarDetalles();

        Console.Write("Bebida -> ");
        Bebida bebida1 = new Bebida("Cocacola", 8.5m, ["Cafeina", "Limón"], false);
        bebida1.MostrarDetalles();

        bebida1.PorcentajeDescuento = 10;

        Console.WriteLine("\n==============================");
        Console.WriteLine("DESCUENTO (IDescontable)");
        Console.WriteLine("==============================");

        Console.Write("Descuento del 10 % en la Cocacola -> ");
        decimal descuento =
            bebida1.CalcularDescuento();

        Console.WriteLine(descuento);

        Console.WriteLine("\n==============================");
        Console.WriteLine("ALÉRGENOS (IConAlergenos)");
        Console.WriteLine("==============================");

        Bebida cerveza =
            new Bebida(
                "Cerveza",
                4m,
                [""],
                true
            );

        cerveza.Alergenos.Add("Gluten");
        cerveza.Alergenos.Add("Sulfitos");
        Console.Write("¿La cerveza contiene Gluten? -> ");
        Console.WriteLine(
              cerveza.ContieneAlergeno("Gluten")
        );

        Console.Write("¿La cerveza contiene Lactosa? -> ");
        Console.WriteLine(
            cerveza.ContieneAlergeno("Lactosa")
        );

        Console.WriteLine("\n==============================");
        Console.WriteLine("OTRO PRODUCTO CREADO");
        Console.WriteLine("==============================");

        Console.Write("Postre -> ");
        Postre postre1 = new Postre("Tarta de queso", 12.45m, ["Leche", "Queso", "Huevos"], 300, false);
        postre1.MostrarDetalles();

        //Producto producto1 = new Producto("Entrante",15m, ["Lechuga, carne"] );//

        Console.WriteLine("\n==============================");
        Console.WriteLine("LISTA DE PRODUCTOS");
        Console.WriteLine("==============================");

        List<Producto> combo = new(); // = [platoPrincipal1, bebida1, postre1];//
        combo.Add(platoPrincipal1);
        combo.Add(bebida1);
        combo.Add(postre1);


        Console.WriteLine(combo);

        foreach (Producto producto in combo)
        {
            Console.WriteLine(producto);
            Console.WriteLine(producto.Nombre + "-" + producto.Precio);
            producto.MostrarDetalles();
        }
        //platoPrincipal1.CalcularPrecio();//

        Console.WriteLine("\n==============================");
        Console.WriteLine("COMBO");
        Console.WriteLine("==============================");

        Combo combo1 = new Combo("menú del dia", platoPrincipal1, bebida1, postre1);
        Console.WriteLine("Precio con variable Combo -> " + combo1.Precio);

        Producto p1 = (Producto)combo1;

        Console.WriteLine("Precio con variable Producto -> " + p1.Precio);

        Console.WriteLine("Resultado de PrecioConDescuento() -> " + combo1.PrecioConDescuento());
        decimal cantidadDescontada = combo1.CalcularDescuento();
        Console.WriteLine("End");

        Console.WriteLine("\n==============================");
        Console.WriteLine("FICHERO pregon.txt");
        Console.WriteLine("==============================");

        string contenido = "No te rayes que son Pilares";
        string contenido1 = "Jajajajajaja";
        string NombreFicheroPregon = "pregon.txt";
        File.WriteAllText(NombreFicheroPregon, contenido + Environment.NewLine);
        File.AppendAllText(NombreFicheroPregon, contenido1);
        string pregon = File.ReadAllText(NombreFicheroPregon);

        try
        {
            string[] lineas = File.ReadAllLines(NombreFicheroPregon);
            foreach (string linea in lineas)
            {
                Console.WriteLine(linea);
            }
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine("Fichero no encontrado");
        }
        catch (IOException)
        {
            Console.WriteLine("Error al leer el fichero");
        }
    }
}