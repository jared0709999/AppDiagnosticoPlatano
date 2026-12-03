using System.Net.Http.Json;
using System.Text.Json;
using AgroDiagnosticoPlatano.Models;
using Microsoft.Maui.ApplicationModel;

namespace AgroDiagnosticoPlatano.Services;

public static class AgroApi
{
#if ANDROID
    private const string Direccion = "http://10.0.2.2:5080/";
    private static readonly HttpClient cliente = new(new Xamarin.Android.Net.AndroidMessageHandler
    {
        UseProxy = false,
        AllowAutoRedirect = false
    }) { Timeout = TimeSpan.FromSeconds(20), BaseAddress = new Uri(Direccion) };
#else
    private const string Direccion = "http://127.0.0.1:5080/";
    private static readonly HttpClient cliente = new(new HttpClientHandler
    {
        UseProxy = false,
        AllowAutoRedirect = false
    }) { Timeout = TimeSpan.FromSeconds(20), BaseAddress = new Uri(Direccion) };
#endif

#if ANDROID
    public sealed class PermisoRedLocal : Permissions.BasePlatformPermission
    {
        public override (string androidPermission, bool isRuntime)[] RequiredPermissions =>
            new[] { ("android.permission.ACCESS_LOCAL_NETWORK", true) };
    }

    private static async Task SolicitarRedLocalAsync(CancellationToken ct)
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(37)) return;
        if ((int)Android.App.Application.Context.ApplicationInfo!.TargetSdkVersion < 37) return;

        var estado = await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            var permiso = await Permissions.CheckStatusAsync<PermisoRedLocal>();
            if (permiso != PermissionStatus.Granted)
                permiso = await Permissions.RequestAsync<PermisoRedLocal>();
            return permiso;
        });
        ct.ThrowIfCancellationRequested();
        if (estado != PermissionStatus.Granted)
            throw new InvalidOperationException("Permite el acceso a la red local desde los permisos de Android para consultar los datos.");
    }
#endif

    private static async Task RevisarAsync(HttpResponseMessage respuesta, CancellationToken ct)
    {
        if (respuesta.IsSuccessStatusCode) return;
        string mensaje = (int)respuesta.StatusCode switch {
            401 => "El servicio no corresponde a la version local.",
            409 => "Conflicto: el registro tiene relaciones o cambió en el servidor.",
            404 => "El registro ya no existe.", 400 => "Verifica los datos capturados.",
            413 => "La fotografía supera el límite permitido por el servidor.",
            429 => "Demasiadas solicitudes. Intenta más tarde.",
            507 => "No hay espacio disponible para evidencias.",
            503 => "Servicio o almacenamiento no disponible.",
            _ => $"El servidor respondió HTTP {(int)respuesta.StatusCode}." };
        // Solo mensajes previstos de la API para errores de negocio.
        if ((int)respuesta.StatusCode is 400 or 409 or 503 or 507) {
            try { using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(ct));
                if (json.RootElement.TryGetProperty("mensaje", out var m) && m.ValueKind == JsonValueKind.String)
                    mensaje = m.GetString() ?? mensaje;
            } catch (JsonException) { }
        }
        throw new InvalidOperationException(mensaje);
    }
    private static async Task<HttpResponseMessage> EnviarAsync(HttpMethod metodo, string ruta, HttpContent? contenido, CancellationToken ct)
    {
#if ANDROID
        await SolicitarRedLocalAsync(ct);
#endif
        ct.ThrowIfCancellationRequested();
        using var solicitud = new HttpRequestMessage(metodo, ruta) { Content = contenido };
        // La solicitud se realiza directamente al servicio local, sin proxy.
        HttpResponseMessage respuesta;
        try
        {
            respuesta = await cliente.SendAsync(solicitud, ct);
        }
        catch (HttpRequestException ex)
        {
            System.Diagnostics.Debug.WriteLine($"AgroApi: {ex.GetBaseException().Message}");
            throw new InvalidOperationException("No se pudo acceder a los datos. Comprueba que el servicio local esté iniciado.", ex);
        }
        try { await RevisarAsync(respuesta, ct); return respuesta; }
        catch { respuesta.Dispose(); throw; }
    }
    public static async Task<T> ObtenerAsync<T>(string ruta, CancellationToken ct) where T : class
    {
        using var respuesta = await EnviarAsync(HttpMethod.Get, ruta, null, ct);
        return await respuesta.Content.ReadFromJsonAsync<T>(cancellationToken: ct) ?? throw new InvalidOperationException("Respuesta vacía.");
    }
    public static async Task GuardarAsync(string ruta, int id, object datos, CancellationToken ct)
    {
        using var respuesta = await EnviarAsync(id == 0 ? HttpMethod.Post : HttpMethod.Put, id == 0 ? ruta : $"{ruta}/{id}", JsonContent.Create(datos), ct);
    }
    public static async Task EliminarAsync(string ruta, int id, CancellationToken ct)
    { using var respuesta = await EnviarAsync(HttpMethod.Delete, $"{ruta}/{id}", null, ct); }
    public static async Task<ResultadoFoliarApi> ClasificarAsync(byte[] foto, CancellationToken ct)
    {
        using var formulario = new MultipartFormDataContent();
        bool jpeg = foto.Length >= 3 && foto[0] == 255 && foto[1] == 216 && foto[2] == 255;
        var contenido = new ByteArrayContent(foto);
        contenido.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(jpeg ? "image/jpeg" : "image/png");
        formulario.Add(contenido, "foto", jpeg ? "hoja.jpg" : "hoja.png");
        using var respuesta = await EnviarAsync(HttpMethod.Post, "api/ia/clasificar", formulario, ct);
        return await respuesta.Content.ReadFromJsonAsync<ResultadoFoliarApi>(cancellationToken: ct)
            ?? throw new InvalidOperationException("No se recibió un resultado de análisis.");
    }
    public static async Task<EvidenciaGuardada> EvidenciaAsync(int id, string parte, string descripcion, byte[] foto, CancellationToken ct)
    {
        using var formulario = new MultipartFormDataContent();
        formulario.Add(new StringContent(id.ToString(System.Globalization.CultureInfo.InvariantCulture)), "idPlantacion");
        formulario.Add(new StringContent(parte), "parte");
        formulario.Add(new StringContent(descripcion), "descripcion");
        formulario.Add(new ByteArrayContent(foto), "foto", "evidencia");
        using var respuesta = await EnviarAsync(HttpMethod.Post, "api/evidencias", formulario, ct);
        return await respuesta.Content.ReadFromJsonAsync<EvidenciaGuardada>(cancellationToken: ct) ?? throw new InvalidOperationException("No se recibió confirmación.");
    }
}
