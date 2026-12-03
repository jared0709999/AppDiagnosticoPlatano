using AgroDiagnosticoPlatano.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgroDiagnosticoPlatano.Api.Controllers;

[ApiController]
[Route("api/estado")]
public class EstadoController(AgroDbContext bd) : ControllerBase
{
    [HttpGet]
    public IActionResult Obtener() => Ok(new { estado = "Disponible", version = "0.5.02-local" });

    [HttpGet("bd")]
    public async Task<IActionResult> VerificarBaseDeDatos(CancellationToken cancelacion)
    {
        if (!await bd.Database.CanConnectAsync(cancelacion))
            return StatusCode(503, new { estado = "No disponible", mensaje = "No se pudo conectar a SQL Server." });

        // Comprobar tambien el acceso real a las dos tablas, aunque esten vacias.
        var productores = await bd.Productores.CountAsync(cancelacion);
        var plantaciones = await bd.Plantaciones.CountAsync(cancelacion);
        return Ok(new { estado = "Disponible", baseDeDatos = bd.Database.GetDbConnection().Database,
            productores, plantaciones });
    }
}
