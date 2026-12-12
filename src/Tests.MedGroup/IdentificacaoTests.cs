using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using MedGroup.Seguranca;
using System.Security.Claims;

namespace Tests.MedGroup;

public sealed class IdentificacaoTests
{
    [Fact]
    public async Task ChaveInvalidaImpedeExecucao()
    {
        var contexto = Contexto("invalida");
        var executado = false;
        await new IdentificacaoMiddleware(_ => { executado = true; return Task.CompletedTask; }, Configuracao())
            .InvokeAsync(contexto);
        Assert.Equal(401, contexto.Response.StatusCode);
        Assert.False(executado);
    }

    [Fact]
    public async Task UsuarioVemDaChaveENaoDeCabecalhoForjado()
    {
        var contexto = Contexto("teste-ana");
        contexto.Request.Headers["X-Usuario"] = "Outra pessoa";
        await new IdentificacaoMiddleware(_ => Task.CompletedTask, Configuracao()).InvokeAsync(contexto);
        Assert.Equal("Ana", contexto.User.FindFirstValue(ClaimTypes.NameIdentifier));
        Assert.True(contexto.User.Identity!.IsAuthenticated);
    }

    private static DefaultHttpContext Contexto(string chave)
    {
        var contexto = new DefaultHttpContext();
        contexto.Request.Path = "/api/contatos";
        contexto.Request.Headers["X-Api-Key"] = chave;
        contexto.Response.Body = new MemoryStream();
        return contexto;
    }

    private static IConfiguration Configuracao() => new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
            { ["Usuarios:0:Nome"] = "Ana", ["Usuarios:0:Chave"] = "teste-ana" }).Build();
}
