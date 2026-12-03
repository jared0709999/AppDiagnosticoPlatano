using AgroDiagnosticoPlatano.Api.Data;
using AgroDiagnosticoPlatano.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AgroDiagnosticoPlatano.Api.Controllers;

[ApiController]
[Route("api/plantaciones")]
public class PlantacionesController(AgroDbContext bd) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken cancelacion)
    {
        var registros = await bd.Plantaciones.AsNoTracking()
            .OrderBy(p => p.IdPlantacion).ToListAsync(cancelacion);
        return Ok(registros);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken cancelacion)
    {
        var plantacion = await bd.Plantaciones.AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPlantacion == id, cancelacion);
        if (plantacion == null)
            return NotFound(new { mensaje = "Plantacion no encontrada." });
        return Ok(plantacion);
    }

    [HttpGet("productor/{id:int}")]
    public async Task<IActionResult> PorProductor(int id, CancellationToken cancelacion)
    {
        if (!await ExisteProductor(id, cancelacion))
            return NotFound(new { mensaje = "Productor no encontrado." });
        var registros = await bd.Plantaciones.AsNoTracking()
            .Where(p => p.IdProductor == id).OrderBy(p => p.IdPlantacion)
            .ToListAsync(cancelacion);
        return Ok(registros);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(PlantacionSolicitud solicitud, CancellationToken cancelacion)
    {
        if (!await ExisteProductor(solicitud.IdProductor, cancelacion))
            return BadRequest(new { mensaje = "El productor seleccionado no existe." });

        var plantacion = new Plantacion();
        CopiarDatos(plantacion, solicitud);
        // EF utiliza el DEFAULT de SQL Server para FechaRegistro.
        bd.Plantaciones.Add(plantacion);
        try
        {
            await bd.SaveChangesAsync(cancelacion);
        }
        catch (DbUpdateException ex) when (EsRestriccion(ex))
        {
            return Conflict(new { mensaje = "La relacion o los datos cambiaron. Verifica el productor y vuelve a consultar." });
        }
        catch (DbUpdateException ex) when (EsDatoInvalido(ex))
        {
            return BadRequest(new { mensaje = "Los datos exceden la longitud o precision admitida por SQL Server." });
        }
        return CreatedAtAction(nameof(Obtener), new { id = plantacion.IdPlantacion }, plantacion);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, PlantacionSolicitud solicitud, CancellationToken cancelacion)
    {
        var plantacion = await bd.Plantaciones.FirstOrDefaultAsync(p => p.IdPlantacion == id, cancelacion);
        if (plantacion == null)
            return NotFound(new { mensaje = "Plantacion no encontrada." });
        if (!await ExisteProductor(solicitud.IdProductor, cancelacion))
            return BadRequest(new { mensaje = "El productor seleccionado no existe." });

        CopiarDatos(plantacion, solicitud);
        try
        {
            await bd.SaveChangesAsync(cancelacion);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { mensaje = "El registro cambio o fue eliminado. Consulta nuevamente." });
        }
        catch (DbUpdateException ex) when (EsRestriccion(ex))
        {
            return Conflict(new { mensaje = "La relacion o los datos cambiaron. Verifica el productor y vuelve a consultar." });
        }
        catch (DbUpdateException ex) when (EsDatoInvalido(ex))
        {
            return BadRequest(new { mensaje = "Los datos exceden la longitud o precision admitida por SQL Server." });
        }
        return Ok(plantacion);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancelacion)
    {
        var plantacion = await bd.Plantaciones.FirstOrDefaultAsync(p => p.IdPlantacion == id, cancelacion);
        if (plantacion == null)
            return NotFound(new { mensaje = "Plantacion no encontrada." });

        // La FK fk_imagen_plantacion impide eliminar si existe una imagen relacionada.
        // SQL Server comprueba la restriccion incluso ante operaciones simultaneas.
        bd.Plantaciones.Remove(plantacion);
        try
        {
            await bd.SaveChangesAsync(cancelacion);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { mensaje = "El registro cambio o fue eliminado. Consulta nuevamente." });
        }
        catch (DbUpdateException ex) when (EsRestriccion(ex))
        {
            return Conflict(new { mensaje = "No puedes eliminar una plantacion con imagenes u otros registros relacionados." });
        }
        return NoContent();
    }

    private Task<bool> ExisteProductor(int id, CancellationToken cancelacion)
    {
        return bd.Productores.AnyAsync(p => p.IdProductor == id, cancelacion);
    }

    private static void CopiarDatos(Plantacion plantacion, PlantacionSolicitud solicitud)
    {
        plantacion.IdProductor = solicitud.IdProductor;
        plantacion.Ubicacion = solicitud.Ubicacion.Trim();
        plantacion.Superficie = solicitud.Superficie;
        // No modificar FechaRegistro ni IdPlantacion.
    }

    private static bool EsRestriccion(DbUpdateException ex)
    {
        return ex.InnerException is SqlException sql && sql.Number == 547;
    }

    private static bool EsDatoInvalido(DbUpdateException ex)
    {
        return ex.InnerException is SqlException sql &&
            (sql.Number == 2628 || sql.Number == 8152 || sql.Number == 8115);
    }
}
