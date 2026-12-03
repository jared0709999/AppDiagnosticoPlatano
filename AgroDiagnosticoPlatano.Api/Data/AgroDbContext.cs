using AgroDiagnosticoPlatano.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AgroDiagnosticoPlatano.Api.Data;

public class AgroDbContext(DbContextOptions<AgroDbContext> opciones) : DbContext(opciones)
{
    public DbSet<Productor> Productores => Set<Productor>();
    public DbSet<Plantacion> Plantaciones => Set<Plantacion>();

    public DbSet<EvidenciaRegistro> Evidencias => Set<EvidenciaRegistro>();

    public DbSet<EvidenciaRegistro> Imagenes => Set<EvidenciaRegistro>();
    public DbSet<DiagnosticoConsulta> Diagnosticos => Set<DiagnosticoConsulta>();
    public DbSet<DetalleConsulta> Detalles => Set<DetalleConsulta>();
    public DbSet<CategoriaConsulta> Categorias => Set<CategoriaConsulta>();

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        var productor = modelo.Entity<Productor>();
        productor.ToTable("Productor", "dbo");
        productor.HasKey(p => p.IdProductor);
        productor.Property(p => p.IdProductor).UseIdentityColumn();
        productor.Property(p => p.Nombre).HasColumnType("varchar(100)").IsRequired();
        productor.Property(p => p.Telefono).HasColumnType("varchar(20)");
        productor.Property(p => p.Direccion).HasColumnType("varchar(150)");

        var plantacion = modelo.Entity<Plantacion>();
        plantacion.ToTable("Plantacion", "dbo");
        plantacion.HasKey(p => p.IdPlantacion);
        plantacion.Property(p => p.IdPlantacion).UseIdentityColumn();
        plantacion.Property(p => p.Ubicacion).HasColumnType("varchar(150)").IsRequired();
        plantacion.Property(p => p.Superficie).HasPrecision(10, 2);
        plantacion.Property(p => p.FechaRegistro).HasColumnType("date")
            .HasDefaultValueSql("CONVERT(date, GETDATE())");
        plantacion.HasOne<Productor>().WithMany().HasForeignKey(p => p.IdProductor)
            .OnDelete(DeleteBehavior.NoAction);
        // ToView permite consultar una tabla existente sin incluirla en migraciones.
        // HasNoKey impide que EF realice seguimiento o escrituras de estas proyecciones.
        var evidencia = modelo.Entity<EvidenciaRegistro>();
        evidencia.ToTable("Imagen", "dbo", t => t.ExcludeFromMigrations());
        evidencia.HasKey(e => e.IdImagen);
        evidencia.Property(e => e.IdImagen).UseIdentityColumn();
        evidencia.Property(e => e.RutaImagen).HasColumnType("varchar(255)").IsRequired();
        evidencia.Property(e => e.FechaCaptura).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");
        evidencia.Property(e => e.PartePlanta).HasColumnType("varchar(30)");
        evidencia.Property(e => e.ConjuntoDatos).HasColumnType("varchar(20)");
        evidencia.Property(e => e.Descripcion).HasColumnType("varchar(255)");

        var diagnostico = modelo.Entity<DiagnosticoConsulta>();
        diagnostico.HasNoKey().ToView("Diagnostico", "dbo");
        diagnostico.Property(d => d.FechaDiagnostico).HasColumnType("datetime");
        diagnostico.Property(d => d.EstadoDiagnostico).HasColumnType("varchar(20)");

        var detalle = modelo.Entity<DetalleConsulta>();
        detalle.HasNoKey().ToView("DiagnosticoDetalle", "dbo");
        detalle.Property(d => d.Confianza).HasPrecision(5, 2);

        var categoria = modelo.Entity<CategoriaConsulta>();
        categoria.HasNoKey().ToView("CategoriaCultivo", "dbo");
        categoria.Property(c => c.Nombre).HasColumnType("varchar(100)");
    }
}
