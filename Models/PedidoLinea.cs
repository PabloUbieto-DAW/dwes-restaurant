namespace Models;

public class PedidoLinea
{
    public Producto Producto { get; set; }
    public int Cantidad { get; set; }

    public PedidoLinea(Producto producto, int cantidad)
    {
        Producto = producto;
        Cantidad = cantidad;
    }

    public decimal CalcularSubtotal()
    {
        return Producto.Precio * Cantidad;
    }

    public void MostrarDetalles()
    {
        Console.WriteLine($"Producto añadido: {Producto.Nombre} x {Cantidad}");
    }
}