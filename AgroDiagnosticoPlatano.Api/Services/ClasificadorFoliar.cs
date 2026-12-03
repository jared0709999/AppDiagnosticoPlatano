using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace AgroDiagnosticoPlatano.Api.Services;

public sealed class ClasificadorFoliar : IDisposable
{
    private readonly InferenceSession sesion;
    private readonly string[] clases;
    private readonly double umbral;
    private readonly double margen;
    private readonly SemaphoreSlim acceso = new(1, 1);
    public string Version { get; }
    public string Sha256 { get; }

    public ClasificadorFoliar(IWebHostEnvironment entorno)
    {
        var carpeta = Path.Combine(entorno.ContentRootPath, "ModelosIA");
        var ruta = Path.Combine(carpeta, "agro_mobilenetv2.onnx");
        using var contrato = JsonDocument.Parse(File.ReadAllText(Path.Combine(carpeta, "contrato_modelo.json")));
        var datos = contrato.RootElement;
        Version = datos.GetProperty("version").GetString()!;
        clases = datos.GetProperty("classes").EnumerateArray().Select(c => c.GetString()!).ToArray();
        umbral = datos.GetProperty("threshold").GetDouble();
        margen = datos.GetProperty("min_margin").GetDouble();
        Sha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(ruta))).ToLowerInvariant();
        if (!Sha256.Equals(datos.GetProperty("onnx_sha256").GetString(), StringComparison.OrdinalIgnoreCase)
            || !clases.SequenceEqual(new[] { "sana", "sigatoka_negra", "sigatoka_amarilla" })
            || umbral != 0.8 || margen != 0.15)
            throw new InvalidDataException("El modelo no coincide con el contrato aprobado.");
        var entrada = datos.GetProperty("input");
        var salida = datos.GetProperty("output");
        if (entrada.GetProperty("name").GetString() != "imagen" || entrada.GetProperty("normalization").GetString() != "inside model"
            || entrada.GetProperty("layout").GetString() != "NCHW" || entrada.GetProperty("color").GetString() != "RGB"
            || salida.GetProperty("name").GetString() != "probabilidades")
            throw new InvalidDataException("Contrato de entrada o salida incompatible.");
        var nueva = new InferenceSession(ruta);
        try
        {
            if (!nueva.InputMetadata["imagen"].Dimensions.SequenceEqual(new[] { 1, 3, 224, 224 })
                || nueva.InputMetadata["imagen"].ElementType != typeof(float)
                || !nueva.OutputMetadata["probabilidades"].Dimensions.SequenceEqual(new[] { 1, 3 })
                || nueva.OutputMetadata["probabilidades"].ElementType != typeof(float))
                throw new InvalidDataException("Dimensiones o tipos ONNX incompatibles.");
        }
        catch { nueva.Dispose(); throw; }
        sesion = nueva;
    }

    public async Task<ResultadoFoliar> AnalizarAsync(Stream foto, CancellationToken ct)
    {
        await acceso.WaitAsync(ct);
        try
        {
            if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("Backend local Windows requerido.");
            var tensor = Preparar(foto, ct);
            ct.ThrowIfCancellationRequested();
            // El modelo ya contiene la normalizacion y softmax. No repetirlas.
            using var resultados = sesion.Run(new[] { NamedOnnxValue.CreateFromTensor("imagen", tensor) });
            var valores = resultados.Single(r => r.Name == "probabilidades").AsTensor<float>().ToArray();
            ct.ThrowIfCancellationRequested();
            if (valores.Length != clases.Length || valores.Any(v => !float.IsFinite(v) || v < 0 || v > 1)
                || Math.Abs(valores.Sum() - 1) > 0.001)
                throw new InvalidOperationException("Respuesta ONNX invalida.");
            var orden = Enumerable.Range(0, valores.Length).OrderByDescending(i => valores[i]).ToArray();
            double diferencia = (double)valores[orden[0]] - valores[orden[1]];
            bool aceptado = valores[orden[0]] >= umbral && diferencia >= margen;
            return new ResultadoFoliar(Version, aceptado, aceptado ? clases[orden[0]] : "no_concluyente",
                valores[orden[0]], diferencia, clases.Select((c, i) => new PuntajeFoliar(c, valores[i])).ToArray(),
                "experimental_no_validado_en_campo", umbral, margen);
        }
        finally { acceso.Release(); }
    }

    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    private static DenseTensor<float> Preparar(Stream foto, CancellationToken ct)
    {
        using var origen = Image.FromStream(foto, useEmbeddedColorManagement: false, validateImageData: true);
        if (!origen.RawFormat.Equals(ImageFormat.Jpeg) && !origen.RawFormat.Equals(ImageFormat.Png))
            throw new InvalidDataException("Solo se admite JPEG o PNG.");
        if (origen.Width <= 0 || origen.Height <= 0 || (long)origen.Width * origen.Height > 20_000_000)
            throw new InvalidDataException("Imagen demasiado grande (maximo 20 megapixeles).");
        // Orientacion EXIF de camaras y telefonos.
        if (origen.PropertyIdList.Contains(0x0112))
        {
            var orientacion = origen.GetPropertyItem(0x0112)?.Value;
            if (orientacion is { Length: >= 2 })
            {
                int valor = orientacion[0] == 0 ? orientacion[1] : orientacion[0];
                origen.RotateFlip(valor switch
                {
                    2 => RotateFlipType.RotateNoneFlipX, 3 => RotateFlipType.Rotate180FlipNone,
                    4 => RotateFlipType.Rotate180FlipX, 5 => RotateFlipType.Rotate90FlipX,
                    6 => RotateFlipType.Rotate90FlipNone, 7 => RotateFlipType.Rotate270FlipX,
                    8 => RotateFlipType.Rotate270FlipNone, _ => RotateFlipType.RotateNoneFlipNone
                });
            }
        }
        using var imagen = new Bitmap(224, 224, PixelFormat.Format24bppRgb);
        using (var grafico = Graphics.FromImage(imagen))
        {
            grafico.Clear(Color.Black);
            grafico.InterpolationMode = InterpolationMode.HighQualityBilinear;
            grafico.PixelOffsetMode = PixelOffsetMode.Half;
            using var atributos = new ImageAttributes();
            atributos.SetWrapMode(WrapMode.TileFlipXY);
            grafico.DrawImage(origen, new Rectangle(0, 0, 224, 224), 0, 0, origen.Width, origen.Height, GraphicsUnit.Pixel, atributos);
        }
        var tensor = new DenseTensor<float>(new[] { 1, 3, 224, 224 });
        for (int y = 0; y < 224; y++)
        {
            ct.ThrowIfCancellationRequested();
            for (int x = 0; x < 224; x++)
            {
                Color pixel = imagen.GetPixel(x, y);
                tensor[0, 0, y, x] = pixel.R / 255f;
                tensor[0, 1, y, x] = pixel.G / 255f;
                tensor[0, 2, y, x] = pixel.B / 255f;
            }
        }
        return tensor;
    }

    public void Dispose() { sesion.Dispose(); acceso.Dispose(); }
}

public record PuntajeFoliar(string Categoria, double Puntaje);
public record ResultadoFoliar(string VersionModelo, bool Aceptado, string Categoria, double PuntajeMaximo,
    double Margen, PuntajeFoliar[] Puntajes, string EstadoModelo, double Umbral, double MargenMinimo);
