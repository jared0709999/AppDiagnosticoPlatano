using Microsoft.Maui.ApplicationModel;

namespace AgroDiagnosticoPlatano.Services;

// Una operacion por pantalla. IProgress informa etapas reales, no velocidad de transferencia.
public sealed class OperacionPagina
{
    private int ocupada;
    private CancellationTokenSource? fuente;
    public bool Ocupada => Volatile.Read(ref ocupada) != 0;
    public void Cancelar() => fuente?.Cancel();
    public async Task EjecutarAsync(ContentPage pagina, Func<CancellationToken, IProgress<double>, Task> accion, bool escritura = false)
    {
        if (Interlocked.CompareExchange(ref ocupada, 1, 0) != 0) return;
        using var actual = new CancellationTokenSource();
        fuente = actual;
        var cancelar = new ToolbarItem { Text = "Cancelar carga" };
        cancelar.Clicked += (_, _) => actual.Cancel();
        var avance = new ToolbarItem { Text = "0%", IsEnabled = false };
        IProgress<double> progreso = new Progress<double>(valor => MainThread.BeginInvokeOnMainThread(() => avance.Text = $"{valor:P0}"));
        pagina.ToolbarItems.Add(avance);
        pagina.ToolbarItems.Add(cancelar);
        try { progreso.Report(0); await accion(actual.Token, progreso); progreso.Report(1); }
        catch (OperationCanceledException) { await pagina.DisplayAlertAsync("Operación detenida", escritura ? "No se confirmó el resultado. Consulta nuevamente antes de repetir; la operación pudo guardarse." : "Carga cancelada o tiempo de espera agotado.", "Aceptar"); }
        catch (Exception ex) { await pagina.DisplayAlertAsync("No se completó", ex is InvalidOperationException ? ex.Message : escritura ? "No se confirmó el resultado. Revisa la conexión y consulta antes de repetir." : "No fue posible consultar el servidor. Comprueba que la API local esté ejecutándose en el puerto 5080.", "Aceptar"); }
        finally { pagina.ToolbarItems.Remove(cancelar); pagina.ToolbarItems.Remove(avance); fuente = null; Interlocked.Exchange(ref ocupada, 0); }
    }
}
