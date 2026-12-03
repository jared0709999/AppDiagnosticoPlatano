using AgroDiagnosticoPlatano.Api.Data;
using AgroDiagnosticoPlatano.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Net;

var builder = WebApplication.CreateBuilder(args);
// Servicio académico: únicamente se ejecuta en la computadora del alumno.
if (!builder.Environment.IsDevelopment())
    throw new InvalidOperationException("Ejecuta con el perfil Local. No publiques esta version.");

var cadena = builder.Configuration.GetConnectionString("AgroDiagnostico")
    ?? throw new InvalidOperationException("Falta la conexion local.");
var conexion = new SqlConnectionStringBuilder(cadena);
if (!conexion.DataSource.Equals(@"(localdb)\MSSQLLocalDB", StringComparison.OrdinalIgnoreCase)
    || !conexion.InitialCatalog.Equals("BdDiagnosticoPlatano", StringComparison.OrdinalIgnoreCase)
    || !conexion.IntegratedSecurity || !string.IsNullOrEmpty(conexion.AttachDBFilename))
    throw new InvalidOperationException("Esta version solo admite la base LocalDB indicada.");

// Escuchar solo en loopback, nunca en toda la red.
builder.WebHost.ConfigureKestrel(o => o.Listen(IPAddress.Loopback, 5080));
builder.Services.AddControllers();
builder.Services.AddSingleton<ClasificadorFoliar>();
builder.Services.AddProblemDetails();
builder.Services.AddDbContext<AgroDbContext>(o => o.UseSqlServer(cadena));

// Fotos fuera de la carpeta del proyecto y del repositorio.
builder.Configuration["Evidencias:CarpetaPrivada"] = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "AgroDiagnosticoLocal", "Evidencias");

var app = builder.Build();
app.UseExceptionHandler();
app.Use(async (contexto, siguiente) => {
    if (contexto.Connection.RemoteIpAddress is not { } ip || !IPAddress.IsLoopback(ip)) {
        contexto.Response.StatusCode = 403;
        return;
    }
    await siguiente();
});
app.MapControllers();
app.Run();
