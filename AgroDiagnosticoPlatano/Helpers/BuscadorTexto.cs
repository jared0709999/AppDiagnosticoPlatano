using System.Globalization;
using AgroDiagnosticoPlatano.Interfaces;

namespace AgroDiagnosticoPlatano.Helpers;

public static class BuscadorTexto
{
    public static bool Coincide<T>(T registro, string texto, string textoAdicional = "")
        where T : IBuscable
    {
        string datos = registro.ObtenerTextoBusqueda() + " " + textoAdicional;
        var comparador = CultureInfo.GetCultureInfo("es-MX").CompareInfo;
        return comparador.IndexOf(datos, texto.Trim(),
            CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
    }
}
