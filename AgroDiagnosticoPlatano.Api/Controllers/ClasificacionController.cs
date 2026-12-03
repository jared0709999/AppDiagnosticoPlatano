using AgroDiagnosticoPlatano.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AgroDiagnosticoPlatano.Api.Controllers;

[ApiController]
[Route("api/ia")]
public class ClasificacionController(IServiceProvider servicios, ILogger<ClasificacionController> logger) : ControllerBase
{
    private const long Maximo = 2 * 1024 * 1024;

    [HttpGet("estado")]
    public IActionResult Estado()
    {
        try
        {
            var modelo = servicios.GetRequiredService<ClasificadorFoliar>();
            return Ok(new { estado = "Disponible", version = modelo.Version, sha256 = modelo.Sha256, validacion = "Experimental" });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "No se pudo cargar el modelo ONNX");
            return StatusCode(503, new { mensaje = "Modelo no disponible. Revisa la terminal de la API." });
        }
    }

    [HttpPost("clasificar")]
    [RequestSizeLimit(Maximo + 65536)]
    [RequestFormLimits(MultipartBodyLengthLimit = Maximo + 65536)]
    public async Task<IActionResult> Clasificar([FromForm] IFormFile? foto, CancellationToken ct)
    {
        if (foto is null || foto.Length < 8 || foto.Length > Maximo)
            return BadRequest(new { mensaje = "Envía una foto JPEG o PNG de hasta 2 MiB." });
        ClasificadorFoliar modelo;
        try { modelo = servicios.GetRequiredService<ClasificadorFoliar>(); }
        catch (Exception ex)
        {
            logger.LogError(ex, "No se pudo cargar el modelo ONNX");
            return StatusCode(503, new { mensaje = "Modelo no disponible." });
        }
        await using var archivo = new MemoryStream();
        await foto.CopyToAsync(archivo, ct);
        archivo.Position = 0;
        var firma = new byte[8];
        await archivo.ReadExactlyAsync(firma, ct);
        bool jpeg = firma[0] == 255 && firma[1] == 216 && firma[2] == 255;
        bool png = firma.SequenceEqual(new byte[] { 137,80,78,71,13,10,26,10 });
        if (!jpeg && !png) return BadRequest(new { mensaje = "Solo JPEG o PNG." });
        archivo.Position = 0;
        try { return Ok(await modelo.AnalizarAsync(archivo, ct)); }
        catch (InvalidDataException ex) { return BadRequest(new { mensaje = ex.Message }); }
        catch (ArgumentException) { return BadRequest(new { mensaje = "No se pudo decodificar la imagen." }); }
        catch (System.Runtime.InteropServices.ExternalException) { return BadRequest(new { mensaje = "Imagen ilegible." }); }
    }
}
