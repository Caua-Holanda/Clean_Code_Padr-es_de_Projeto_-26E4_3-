using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using MedGroup.DomainModel.Inteligencia;
using MedGroup.DomainModel.Interfaces.Integracoes;

namespace MedGroup.Infra.Inteligencia;

public sealed class OpenRouterAdapter : IAssistenteIA
{
    private readonly HttpClient _cliente;
    private readonly OpenRouterOptions _opcoes;

    public OpenRouterAdapter(HttpClient cliente, OpenRouterOptions opcoes)
    {
        _cliente = cliente;
        _opcoes = opcoes;
    }

    public async Task<RespostaIA> Responder(PedidoIA pedido, CancellationToken cancelamento = default)
    {
        using var requisicao = CriarRequisicao(pedido);
        try
        {
            using var resposta = await _cliente.SendAsync(requisicao, cancelamento);
            VerificarStatus(resposta);
            var texto = await resposta.Content.ReadAsStringAsync(cancelamento);
            return LerResposta(texto);
        }
        catch (HttpRequestException)
        {
            throw new IAIndisponivelException("Não foi possível acessar o OpenRouter gratuito.");
        }
        catch (TaskCanceledException) when (!cancelamento.IsCancellationRequested)
        {
            throw new IAIndisponivelException("O modelo gratuito excedeu o tempo de resposta. Tente novamente.", 504);
        }
    }

    private HttpRequestMessage CriarRequisicao(PedidoIA pedido)
    {
        if (string.IsNullOrWhiteSpace(_opcoes.ApiKey))
            throw new IAIndisponivelException("Configure OpenRouter:ApiKey em appsettings.Local.json.");

        var requisicao = new HttpRequestMessage(HttpMethod.Post, "https://openrouter.ai/api/v1/chat/completions");
        requisicao.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _opcoes.ApiKey);
        requisicao.Content = JsonContent.Create(Corpo(pedido));
        return requisicao;
    }

    private static object Corpo(PedidoIA pedido) => new
    {
        model = "openrouter/free",
        provider = new { max_price = new { prompt = 0, completion = 0 } },
        max_tokens = 3000,
        messages = new[] { new { role = "system", content = pedido.Instrucao },
            new { role = "user", content = pedido.Conteudo } },
        response_format = pedido.Json ? new { type = "json_object" } : null
    };

    private static void VerificarStatus(HttpResponseMessage resposta)
    {
        if (resposta.IsSuccessStatusCode) return;
        if ((int)resposta.StatusCode == 429)
            throw new IAIndisponivelException("Limite gratuito atingido. Aguarde e tente novamente.", 429);
        if ((int)resposta.StatusCode is 401 or 403)
            throw new IAIndisponivelException("Chave ou permissão do OpenRouter recusada. Confira a configuração.");

        throw new IAIndisponivelException("Nenhum modelo gratuito atendeu a solicitação. Tente novamente.");
    }

    private static RespostaIA LerResposta(string texto)
    {
        try
        {
            using var documento = JsonDocument.Parse(texto);
            var raiz = documento.RootElement;
            var escolha = raiz.GetProperty("choices")[0];
            if (escolha.TryGetProperty("finish_reason", out var motivo) && motivo.GetString() == "length")
                throw new IAIndisponivelException("A resposta da IA foi truncada. Tente novamente com uma consulta menor.", 502);
            var conteudo = escolha.GetProperty("message").GetProperty("content").GetString();
            if (string.IsNullOrWhiteSpace(conteudo)) throw new JsonException();
            return new RespostaIA(conteudo, raiz.GetProperty("model").GetString() ?? "openrouter/free");
        }
        catch (Exception erro) when (erro is JsonException or KeyNotFoundException or InvalidOperationException or IndexOutOfRangeException)
        {
            throw new IAIndisponivelException("Resposta vazia ou inválida do modelo gratuito.", 502);
        }
    }
}
