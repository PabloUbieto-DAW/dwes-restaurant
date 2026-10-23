using System.Globalization;
using System.Runtime.CompilerServices;

namespace Utils;

public static class FechaUtils
{
    // public string Format

    public static int ObtenerAñoActual(DateTime fecha)
    {
        return fecha.Year;
    }

    public static string FormatearFechaCompleta(DateTime fecha)
    {
        string fechaFormateada = fecha.ToString("dd/MM/yyyy HH:mm");
        return fechaFormateada;
    }

    public static DateTime DateFormatFechaCompleta(string stringFecha)
    {
        DateTime fecha = DateTime.Parse(stringFecha);
        return fecha;
    }

    public static string DateFormatFechaSimple(DateTime fecha)
    {
        string fechaFormateada = fecha.ToString("dd/MM/yyyy");
        return fechaFormateada;
    }

    public static DateTime DateFormatFechaAPIExterna(string stringFecha)
    {
        //DateTime fecha = DateTime.Parse(stringFecha); //solo funciona con formatos estándar
        string formatoAPIExterna = "yyyyMMdd";
        string[] formatosAPIExterna = ["yyyyMMdd", "ddMMyyyy"];
        bool ok = DateTime.TryParseExact(stringFecha, formatosAPIExterna, CultureInfo.InvariantCulture,
         DateTimeStyles.None, out DateTime fecha);
        if (!ok) throw new FormatException();
        return fecha;
    }

    public static int CalcularDiferenciaDias(DateTime fecha1, DateTime fecha2)
    {
        if (fecha1.CompareTo(fecha2) < 0)
        {
            DateTime cambioFechas = fecha1;
            fecha1 = fecha2;
            fecha2 = cambioFechas;
        }

        TimeSpan duracion = fecha1 - fecha2;
        int dias = duracion.Days;
        return dias;
    }
}

//diferencia de años entre dos fechas