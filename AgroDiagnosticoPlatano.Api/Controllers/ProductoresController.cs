using AgroDiagnosticoPlatano.Api.Data;
using AgroDiagnosticoPlatano.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AgroDiagnosticoPlatano.Api.Controllers;

[ApiController]
[Route("api/productores")]
public class ProductoresController(AgroDbContext bd) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken cancelacion)
    {
        var registros = await bd.Productores.AsNoTracking()
            .OrderBy(p => p.Nombre).ThenBy(p => p.IdProductor).ToListAsync(cancelacion);
        return Ok(registros);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken cancelacion)
    {
        var productor = await bd.Productores.AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdProductor == id, cancelacion);
        if (productor == null)
            return NotFound(new { mensaje = "Productor no encontrado." });
        return Ok(productor);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(ProductorSolicitud solicitud, CancellationToken cancelacion)
    {
        var productor = new Productor();
        CopiarDatos(productor, solicitud);
        bd.Productores.Add(productor);
        try
        {
            await bd.SaveChangesAsync(cancelacion);
        }
        catch (DbUpdateException ex) when (EsLongitudInvalida(ex))
        {
            return BadRequest(new { mensaje = "Los datos exceden la longitud admitida por SQL Server." });
        }
        return CreatedAtAction(nameof(Obtener), new { id = productor.IdProductor }, productor);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ProductorSolicitud solicitud, CancellationToken cancelacion)
    {
        var productor = await bd.Productores.FirstOrDefaultAsync(p => p.IdProductor == id, cancelacion);
        if (productor == null)
            return NotFound(new { mensaje = "Productor no encontrado." });

        CopiarDatos(productor, solicitud);
        try
        {
            await bd.SaveChangesAsync(cancelacion);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { mensaje = "El registro cambio o fue eliminado. Consulta nuevamente." });
        }
        catch (DbUpdateException ex) when (EsLongitudInvalida(ex))
        {
            return BadRequest(new { mensaje = "Los datos exceden la longitud admitida por SQL Server." });
        }
        return Ok(productor);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancelacion)
    {
        var productor = await bd.Productores.FirstOrDefaultAsync(p => p.IdProductor == id, cancelacion);
        if (productor == null)
            return NotFound(new { mensaje = "Productor no encontrado." });

        bool tienePlantaciones = await bd.Plantaciones.AnyAsync(p => p.IdProductor == id, cancelacion);
        if (tienePlantaciones)
            return Conflict(new { mensaje = "No puedes eliminar un productor con plantaciones asociadas." });

        bd.Productores.Remove(productor);
        try
        {
            await bd.SaveChangesAsync(cancelacion);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { mensaje = "El registro cambio o fue eliminado. Consulta nuevamente." });
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql && sql.Number == 547)
        {
            // La FK tambien protege si se crea una plantacion despues del AnyAsync.
            return Conflict(new { mensaje = "No se puede eliminar el productor porque tiene registros relacionados." });
        }
        return NoContent();
    }

    private static void CopiarDatos(Productor productor, ProductorSolicitud solicitud)
    {
        productor.Nombre = solicitud.Nombre.Trim();
        productor.Telefono = NormalizarOpcional(solicitud.Telefono);
        productor.Direccion = NormalizarOpcional(solicitud.Direccion);
    }

    private static string? NormalizarOpcional(string? texto)
    {
        return string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
    }

    private static bool EsLongitudInvalida(DbUpdateException ex)
    {
        return ex.InnerException is SqlException sql && (sql.Number == 2628 || sql.Number == 8152);
    }
}
