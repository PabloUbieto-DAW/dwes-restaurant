namespace Models;

public class Entrante : Producto
{
    public int NumPersonas { get; set; }
    public bool Temperatura { get; set; }

    public Entrante(string nombre, decimal precio, int numPersonas, bool temperatura, List<string> ingredientes = null) : base(nombre, precio, ingredientes)
    {
        NumPersonas = numPersonas;
        Temperatura = temperatura;
    }

    public string ObtenerDescripcion()
    {
        return $"Nombre: {Nombre}, Precio: {Precio}€, Para {NumPersonas} personas, Se sirve {(Temperatura ? "caliente" : "frío")}";
    }

    public override decimal CalcularPrecio()
    {
        throw new NotImplementedException();
    }
}