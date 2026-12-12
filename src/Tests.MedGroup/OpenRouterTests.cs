using System.Net;
using System.Text.Json;
using MedGroup.DomainModel.Inteligencia;
using MedGroup.Infra.Inteligencia;

namespace Tests.MedGroup;

public sealed class OpenRouterTests
{
    [Fact]
    public async Task SempreUsaRoteadorGratuitoETetoDePrecoZero()
    {
        using var transporte = new Transporte(HttpStatusCode.OK);
        using var cliente = new HttpClient(transporte);
        var adapter = new OpenRouterAdapter(cliente, new OpenRouterOptions { ApiKey = "chave-de-teste" });
        var resposta = await adapter.Responder(new PedidoIA { Conteudo = "todos", Json = true });
        using var corpo = JsonDocument.Parse(transporte.Corpo!);
        Assert.Equal("openrouter/free", corpo.RootElement.GetProperty("model").GetString());
        Assert.Equal(0, corpo.RootElement.GetProperty("provider").GetProperty("max_price").GetProperty("prompt").GetInt32());
        Assert.False(corpo.RootElement.TryGetProperty("models", out _));
        Assert.Equal("modelo:free", resposta.Modelo);
    }

    [Theory]
    [InlineData(429, 429)]
    [InlineData(401, 503)]
    [InlineData(503, 503)]
    public async Task FalhaExternaEReportadaSemFallbackPago(int status, int esperado)
    {
        using var cliente = new HttpClient(new Transporte((HttpStatusCode)status));
        var adapter = new OpenRouterAdapter(cliente, new OpenRouterOptions { ApiKey = "teste" });
        var erro = await Assert.ThrowsAsync<IAIndisponivelException>(() => adapter.Responder(new PedidoIA()));
        Assert.Equal(esperado, erro.StatusHttp);
    }

    [Fact]
    public async Task ChaveAusenteNaoFazRequisicao()
    {
        using var transporte = new Transporte(HttpStatusCode.OK);
        using var cliente = new HttpClient(transporte);
        await Assert.ThrowsAsync<IAIndisponivelException>(() =>
            new OpenRouterAdapter(cliente, new OpenRouterOptions()).Responder(new PedidoIA()));
        Assert.Null(transporte.Corpo);
    }

    [Fact]
    public async Task RespostaTruncadaNaoEVendidaComoRelatorioCompleto()
    {
        using var transporte = new Transporte(HttpStatusCode.OK)
        {
            Resposta = "{\"model\":\"modelo:free\",\"choices\":[{\"finish_reason\":\"length\",\"message\":{\"content\":\"parcial\"}}]}"
        };
        using var cliente = new HttpClient(transporte);
        var adapter = new OpenRouterAdapter(cliente, new OpenRouterOptions { ApiKey = "teste" });
        var erro = await Assert.ThrowsAsync<IAIndisponivelException>(() => adapter.Responder(new PedidoIA()));
        Assert.Equal(502, erro.StatusHttp);
    }

    private sealed class Transporte : HttpMessageHandler
    {
        private readonly HttpStatusCode _status;
        public string? Corpo { get; private set; }
        public string Resposta { get; set; } = "{\"model\":\"modelo:free\",\"choices\":[{\"message\":{\"content\":\"{}\"}}]}";

        public Transporte(HttpStatusCode status) => _status = status;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage pedido, CancellationToken cancelamento)
        {
            Corpo = await pedido.Content!.ReadAsStringAsync(cancelamento);
            return new HttpResponseMessage(_status)
            {
                Content = new StringContent(Resposta)
            };
        }
    }
}
