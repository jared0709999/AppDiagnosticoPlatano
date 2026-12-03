using AgroDiagnosticoPlatano.Api.Data;
using AgroDiagnosticoPlatano.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AgroDiagnosticoPlatano.Api.Controllers;

[ApiController]
[Route("api/evidencias")]
public class EvidenciasController(AgroDbContext bd, IConfiguration config, IWebHostEnvironment entorno) : ControllerBase
{
    private const long Maximo = 2 * 1024 * 1024;
    private const long Cuota = 200L * 1024 * 1024;
    private static readonly SemaphoreSlim acceso = new(1);

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int? idPlantacion, CancellationToken ct)
    {
        if (idPlantacion is <= 0) return BadRequest(new { mensaje = "ID invalido." });
        var consulta = bd.Evidencias.AsNoTracking().Where(e => e.RutaImagen.StartsWith("agro-"));
        if (idPlantacion.HasValue) consulta = consulta.Where(e => e.IdPlantacion == idPlantacion.Value);
        return Ok(await consulta.OrderByDescending(e => e.IdImagen).Select(e => new {
            e.IdImagen, e.IdPlantacion, e.FechaCaptura, e.PartePlanta, e.Descripcion }).ToListAsync(ct));
    }

    [HttpPost]
    [RequestSizeLimit(Maximo + 65536)]
    [RequestFormLimits(MultipartBodyLengthLimit = Maximo + 65536)]
    public async Task<IActionResult> Crear([FromForm] int idPlantacion, [FromForm] string parte,
        [FromForm] string? descripcion, [FromForm] IFormFile foto, CancellationToken ct)
    {
        if (idPlantacion <= 0 || parte != "Hoja" ||
            (descripcion?.Length ?? 0) > 255 || foto.Length <= 0 || foto.Length > Maximo)
            return BadRequest(new { mensaje = "Datos invalidos. Foto JPEG/PNG hasta 2 MiB; descripcion hasta 255 caracteres." });
        if (!await bd.Plantaciones.AnyAsync(p => p.IdPlantacion == idPlantacion, ct))
            return BadRequest(new { mensaje = "Plantacion inexistente." });
        var carpeta = Carpeta();
        if (carpeta is null) return StatusCode(503, new { mensaje = "Almacen privado no configurado." });
        await using var entrada = foto.OpenReadStream();
        var cabecera = new byte[8];
        if (await entrada.ReadAtLeastAsync(cabecera, cabecera.Length, false, ct) != cabecera.Length)
            return BadRequest(new { mensaje = "Archivo invalido." });
        var extension = cabecera[0] == 255 && cabecera[1] == 216 && cabecera[2] == 255 ? ".jpg" :
            cabecera.SequenceEqual(new byte[] {137,80,78,71,13,10,26,10}) ? ".png" : null;
        if (extension is null) return BadRequest(new { mensaje = "Solo JPEG o PNG." });
        // Validacion de firma, no decodificacion completa ni analisis antivirus.
        await acceso.WaitAsync(ct);
        try {
            Directory.CreateDirectory(carpeta);
            if (Directory.EnumerateFiles(carpeta, "agro-*").Sum(f => new FileInfo(f).Length) + foto.Length > Cuota)
                return StatusCode(507, new { mensaje = "Cuota de evidencias agotada." });
            var nombre = "agro-" + Guid.NewGuid().ToString("N") + extension;
            var ruta = Path.Combine(carpeta, nombre);
            try {
                await using var salida = new FileStream(ruta, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await salida.WriteAsync(cabecera, ct);
                await entrada.CopyToAsync(salida, ct);
            } catch { System.IO.File.Delete(ruta); throw; }
            var evidencia = new EvidenciaRegistro { IdPlantacion = idPlantacion, RutaImagen = nombre,
                PartePlanta = parte, Descripcion = descripcion?.Trim(), ConjuntoDatos = null };
            bd.Evidencias.Add(evidencia);
            try { await bd.SaveChangesAsync(ct); }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException sql && sql.Number == 547) {
                System.IO.File.Delete(ruta);
                return Conflict(new { mensaje = "La plantacion fue eliminada durante la carga." });
            }
            // Si falla la conexion durante el commit, el archivo se conserva para reconciliacion.
            // Borrarlo automaticamente podria destruir una evidencia cuyo INSERT si se confirmo.
            return StatusCode(201, new { evidencia.IdImagen, evidencia.IdPlantacion,
                evidencia.FechaCaptura, estado = "Evidencia guardada; analisis no ejecutado" });
        } finally { acceso.Release(); }
    }

    [HttpGet("{id:int}/archivo")]
    public async Task<IActionResult> Descargar(int id, CancellationToken ct)
    {
        var evidencia = await bd.Evidencias.AsNoTracking().FirstOrDefaultAsync(e => e.IdImagen == id, ct);
        if (evidencia is null || !NombreValido(evidencia.RutaImagen)) return NotFound();
        var carpeta = Carpeta();
        if (carpeta is null) return StatusCode(503);
        var ruta = Path.Combine(carpeta, evidencia.RutaImagen);
        if (!System.IO.File.Exists(ruta)) return NotFound();
        return PhysicalFile(ruta, "application/octet-stream", evidencia.RutaImagen);
    }

    private static bool NombreValido(string nombre) => System.Text.RegularExpressions.Regex.IsMatch(nombre,
        @"\Aagro-[0-9a-f]{32}\.(jpg|png)\z");

    private string? Carpeta()
    {
        var configurada = config["Evidencias:CarpetaPrivada"];
        if (string.IsNullOrWhiteSpace(configurada) || !Path.IsPathFullyQualified(configurada)) return null;
        var ruta = Path.GetFullPath(configurada).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var raiz = Path.GetFullPath(entorno.ContentRootPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        // Debe estar fuera del directorio del sitio; no se sirven archivos estaticos.
        if (ruta.Equals(raiz, StringComparison.OrdinalIgnoreCase) || ruta.StartsWith(raiz + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) || raiz.StartsWith(ruta + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) return null;
        return ruta;
    }
}
