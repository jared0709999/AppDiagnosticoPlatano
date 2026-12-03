using System.Collections.ObjectModel;
using AgroDiagnosticoPlatano.Helpers;
using AgroDiagnosticoPlatano.Models;
using AgroDiagnosticoPlatano.Services;

namespace AgroDiagnosticoPlatano.ViewModels;

public class ProductoresViewModel
{
    private List<ProductorMuestra> registros = new();
    public ObservableCollection<ProductorMuestra> Productores { get; } = new();
    public int Total => registros.Count;
    private readonly FiltroColeccion<ProductorMuestra> filtro = new();
    public static Task<List<ProductorMuestra>> ConsultarProductoresAsync(CancellationToken ct) => AgroApi.ObtenerAsync<List<ProductorMuestra>>("api/productores", ct);
    public async Task CargarAsync(CancellationToken ct) { registros = await ConsultarProductoresAsync(ct); }
    public void Filtrar(string texto) => filtro.Actualizar(registros, Productores,
        productor => BuscadorTexto.Coincide<ProductorMuestra>(productor, texto));
    public Task GuardarAsync(int id, string nombre, string telefono, string direccion, CancellationToken ct) =>
        AgroApi.GuardarAsync("api/productores", id, new { nombre, telefono, direccion }, ct);
    public Task EliminarAsync(int id, CancellationToken ct) => AgroApi.EliminarAsync("api/productores", id, ct);
}
