using System.Text.Json.Serialization;
using Utils;

namespace Models;

public class Pedido
{
    public List<PedidoLinea> PedidoLineas { get; set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime FechaEstimadaEntrega { get; set; }
    public DateTime FechaEntrega { get; set; }
    public PedidoEstados Estado { get; private set; } = PedidoEstados.Nuevo;

    public Pedido()
    {
        PedidoLineas = new List<PedidoLinea>();

        FechaCreacion = DateTime.Now;
        FechaEstimadaEntrega = FechaCreacion.AddMinutes(1500);
        Console.WriteLine($"Fecha: {FechaCreacion}");
        Console.WriteLine($"Fecha: {FechaCreacion:dd/MM/yyyy HH:mm}");

        FechaEntrega = new DateTime(2026, 12, 10, 21, 30, 0);
        string fechaEntregaFormateada = FechaUtils.FormatearFechaCompleta(FechaEntrega);

        string fechaFormateada = FechaUtils.FormatearFechaCompleta(FechaCreacion);
        //fechaFOrmateada = "10/12/2026 21:30";
        DateTime fecha = FechaUtils.DateFormatFechaCompleta(fechaFormateada);

        string fechaAPIstring = "10122026"; //"20261210";//"10122026";
        DateTime fechaAPI = FechaUtils.DateFormatFechaAPIExterna(fechaAPIstring);
        int diasllegada = FechaUtils.CalcularDiferenciaDias(FechaCreacion, FechaEstimadaEntrega);
        /*
        FechaUtils fechaUtils = new FechaUtils();
        string fechaFormateada = fechaUtils.FormatearFechaCompleta(FechaCreacion);
         Console.WriteLine($"Fecha: {fechaFormateada}");
*/

        /*
                FechaEntrega = FechaCreacion.AddHours(1);

                if (FechaEntrega > FechaEstimadaEntrega )
                {
                      Console.WriteLine("Pedido con retraso");
                }
                */
    }

    public void AnadirProducto(Producto producto, int cantidad)
    {
        Console.WriteLine($"Parametros de entrada: {producto.Nombre} x {cantidad}");

        PedidoLinea pedidoLinea = new PedidoLinea(producto, cantidad);
        PedidoLineas.Add(pedidoLinea);

        Console.WriteLine($"Producto añadido: {pedidoLinea.Producto.Nombre} x {pedidoLinea.Cantidad}");
        pedidoLinea.MostrarDetalles();
    }

    public void MostrarPedido()
    {
        Console.WriteLine("\n--- Pedido ---");

        foreach (PedidoLinea pedidoLinea in PedidoLineas)
        {
            pedidoLinea.MostrarDetalles();
        }
    }

    /*
        public void MostrarBebidas()
        {
            Console.WriteLine("\n--- Bebidas del pedido ---");

            foreach (Producto producto in productos)
            {
                if (producto is Bebida bebida)
                {
                    bebida.MostrarDetalles();
                    Console.WriteLine($"Alcohólica: {bebida.EsAlcoholica}");
                }
            }
        }
    */
    
    public decimal CalcularTotal()
    {
        decimal total = 0;

        foreach (PedidoLinea pedidoLinea in PedidoLineas)
        {
            total += pedidoLinea.CalcularSubtotal();
        }

        return total;
    }

    public void Preparar()
    {
        //PedidoEstados.EnPreparacion

    }

    public void MarcarComoEnviado()
    {
        if (Estado != PedidoEstados.EnPreparacion)
        {
            throw new InvalidOperationException("El pedido debe estar en preparación");
        }
        Estado = PedidoEstados.Enviado;
    }
}