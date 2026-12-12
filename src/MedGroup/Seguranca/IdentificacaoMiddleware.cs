using System.Security.Claims;

namespace MedGroup.Seguranca;

public sealed class IdentificacaoMiddleware
{
    private readonly RequestDelegate _proximo;
    private readonly IConfiguration _configuracao;

    public IdentificacaoMiddleware(RequestDelegate proximo, IConfiguration configuracao)
    {
        _proximo = proximo;
        _configuracao = configuracao;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        if (!contexto.Request.Path.StartsWithSegments("/api"))
        {
            await _proximo(contexto);
            return;
        }
        var usuario = BuscarUsuario(contexto.Request.Headers["X-Api-Key"].ToString());
        if (usuario is null)
        {
            contexto.Response.StatusCode = 401;
            await contexto.Response.WriteAsJsonAsync(new { mensagem = "Informe uma chave de usuário válida em Authorize." });
            return;
        }
        contexto.User = new ClaimsPrincipal(new ClaimsIdentity(new[]
            { new Claim(ClaimTypes.NameIdentifier, usuario) }, "ApiKey"));
        await _proximo(contexto);
    }

    private string? BuscarUsuario(string chave)
    {
        if (string.IsNullOrWhiteSpace(chave)) return null;

        return _configuracao.GetSection("Usuarios").GetChildren()
            .FirstOrDefault(usuario => usuario["Chave"] == chave)?["Nome"];
    }
}
