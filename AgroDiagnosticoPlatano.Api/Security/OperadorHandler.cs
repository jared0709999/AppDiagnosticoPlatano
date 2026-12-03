using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace AgroDiagnosticoPlatano.Api.Security;

// Credencial de operador de alta entropia. No es un sistema multiusuario.
public sealed class OperadorHandler(IOptionsMonitor<AuthenticationSchemeOptions> opciones,
    ILoggerFactory logger, UrlEncoder encoder, IConfiguration config, IWebHostEnvironment entorno)
    : AuthenticationHandler<AuthenticationSchemeOptions>(opciones, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // Regresion anterior: exclusivamente perfil LocalQA y conexiones loopback.
        if (entorno.IsDevelopment() && config.GetValue<bool>("Seguridad:QaLocal") &&
            Context.Connection.RemoteIpAddress is { } ip && IPAddress.IsLoopback(ip))
            return Task.FromResult(Autenticar());

        var encabezado = Request.Headers.Authorization.ToString();
        if (!encabezado.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(AuthenticateResult.NoResult());
        var token = encabezado[7..];
        if (token.Length != 64 || !token.All(Uri.IsHexDigit))
            return Task.FromResult(AuthenticateResult.Fail("Credencial invalida."));
        var esperado = config["Seguridad:HashOperador"];
        if (esperado is null || esperado.Length != 64 || !esperado.All(Uri.IsHexDigit))
            return Task.FromResult(AuthenticateResult.Fail("Credencial no configurada."));
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Task.FromResult(CryptographicOperations.FixedTimeEquals(hash, Convert.FromHexString(esperado))
            ? Autenticar() : AuthenticateResult.Fail("Credencial invalida."));
    }

    private AuthenticateResult Autenticar() => AuthenticateResult.Success(new AuthenticationTicket(
        new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "Operador"),
            new Claim(ClaimTypes.Role, "Operador") }, Scheme.Name)), Scheme.Name));
}
