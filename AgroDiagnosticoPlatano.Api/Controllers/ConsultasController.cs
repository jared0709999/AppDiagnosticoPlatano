using AgroDiagnosticoPlatano.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgroDiagnosticoPlatano.Api.Controllers;

[ApiController]
[Route("api/consultas")]
public class ConsultasController(AgroDbContext bd) : ControllerBase
{
    [HttpGet("productores-plantaciones")]
    public async Task<IActionResult> ProductoresPlantaciones(
        [FromQuery] int? idProductor, [FromQuery] int? idPlantacion,
        CancellationToken cancelacion)
    {
        if (idProductor is <= 0 || idPlantacion is <= 0)
            return BadRequest(new { mensaje = "Los identificadores deben ser positivos." });

        var consulta = from p in bd.Productores.AsNoTracking()
                       join pl in bd.Plantaciones.AsNoTracking()
                           on p.IdProductor equals pl.IdProductor
                       select new
                       {
                           p.IdProductor,
                           NombreProductor = p.Nombre,
                           pl.IdPlantacion,
                           pl.Ubicacion,
                           pl.Superficie,
                           pl.FechaRegistro
                       };
        if (idProductor.HasValue)
            consulta = consulta.Where(r => r.IdProductor == idProductor.Value);
        if (idPlantacion.HasValue)
            consulta = consulta.Where(r => r.IdPlantacion == idPlantacion.Value);

        return Ok(await consulta.OrderBy(r => r.IdProductor)
            .ThenBy(r => r.IdPlantacion).ToListAsync(cancelacion));
    }

    [HttpGet("diagnosticos-plantaciones")]
    public async Task<IActionResult> DiagnosticosPlantaciones(
        [FromQuery] int? idProductor, [FromQuery] int? idPlantacion,
        CancellationToken cancelacion)
    {
        if (idProductor is <= 0 || idPlantacion is <= 0)
            return BadRequest(new { mensaje = "Los identificadores deben ser positivos." });

        var principales = from dt in bd.Detalles
                          join c in bd.Categorias on dt.IdCategoria equals c.IdCategoria
                          where dt.EsPrediccionPrincipal
                          select new
                          {
                              dt.IdDiagnostico,
                              IdCategoria = (int?)dt.IdCategoria,
                              Afeccion = (string?)c.Nombre,
                              Confianza = (decimal?)dt.Confianza
                          };

        var consulta = from p in bd.Productores.AsNoTracking()
                       join pl in bd.Plantaciones.AsNoTracking()
                           on p.IdProductor equals pl.IdProductor
                       join i in bd.Imagenes on pl.IdPlantacion equals i.IdPlantacion
                       join d in bd.Diagnosticos on i.IdImagen equals d.IdImagen
                       join principal in principales on d.IdDiagnostico equals principal.IdDiagnostico into resultados
                       from resultado in resultados.DefaultIfEmpty()
                       select new
                       {
                           p.IdProductor,
                           NombreProductor = p.Nombre,
                           pl.IdPlantacion,
                           pl.Ubicacion,
                           i.IdImagen,
                           i.PartePlanta,
                           d.IdDiagnostico,
                           d.IdModelo,
                           d.FechaDiagnostico,
                           d.EstadoDiagnostico,
                           resultado.IdCategoria,
                           resultado.Afeccion,
                           resultado.Confianza
                       };
        if (idProductor.HasValue)
            consulta = consulta.Where(r => r.IdProductor == idProductor.Value);
        if (idPlantacion.HasValue)
            consulta = consulta.Where(r => r.IdPlantacion == idPlantacion.Value);

        return Ok(await consulta.OrderByDescending(r => r.FechaDiagnostico)
            .ThenByDescending(r => r.IdDiagnostico).ToListAsync(cancelacion));
    }

    [HttpGet("resumen")]
    public async Task<IActionResult> Resumen(CancellationToken cancelacion)
    {
        
        var grupos = await bd.Productores.AsNoTracking()
            .OrderBy(p => p.IdProductor)
            .Select(p => new
            {
                p.IdProductor,
                p.Nombre,
                Cantidad = bd.Plantaciones.Count(pl => pl.IdProductor == p.IdProductor),
                Superficie = bd.Plantaciones.Where(pl => pl.IdProductor == p.IdProductor)
                    .Sum(pl => (decimal?)pl.Superficie) ?? 0m
            }).ToListAsync(cancelacion);

        var superficieTotal = grupos.Sum(g => g.Superficie);
  
        var totalDiagnosticos = await bd.Diagnosticos.CountAsync(cancelacion);
        return Ok(new
        {
            TotalProductores = grupos.Count,
            TotalPlantaciones = grupos.Sum(g => g.Cantidad),
            TotalAsociados = grupos.Count(g => g.Cantidad > 0),
            TotalDiagnosticos = totalDiagnosticos,
            SuperficieTotal = superficieTotal,
            Superficies = grupos.Select(g => new
            {
                g.IdProductor,
                g.Nombre,
                g.Cantidad,
                g.Superficie,
                Proporcion = superficieTotal > 0 ? g.Superficie / superficieTotal : 0m
            })
        });
    }
}
