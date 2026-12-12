using System.Text.Json;
using MedGroup.DomainModel.Inteligencia;
using MedGroup.DomainModel.Interfaces.Integracoes;
using MedGroup.DomainModel.Interfaces.Repositories;

namespace MedGroup.DomainService.Inteligencia;

public sealed class AnaliseContatosService
{
    private readonly IContatoRepository _contatos;
    private readonly IAssistenteIA _assistente;

    public AnaliseContatosService(IContatoRepository contatos, IAssistenteIA assistente)
    {
        _contatos = contatos;
        _assistente = assistente;
    }

    public async Task<IndicadoresContatos> Indicadores()
    {
        var contatos = (await _contatos.ReadAll()).ToArray();
        return EstatisticasContatos.Calcular(contatos, DateTime.UtcNow);
    }

    public async Task<RegistroAnalise> GerarRelatorio(string usuario)
    {
        var indicadores = JsonSerializer.Serialize(await Indicadores());
        var resposta = await _assistente.Responder(new PedidoIA
        {
            Instrucao = "Escreva em português um relatório gerencial breve, com no máximo 350 palavras, com seções Padrões, Indicadores, "
                + "Recomendações e Limitações. Use somente os agregados recebidos. Não invente tendências "
                + "temporais, causas ou atributos individuais. Diferencie fatos de hipóteses. "
                + "Se a base estiver vazia diga que não há dados. Sugira ações administrativas verificáveis. "
                + "Não recomende ativar ou desativar indivíduos com base somente nos agregados.",
            Conteudo = indicadores
        });
        return new RegistroAnalise
        {
            Usuario = usuario, DataHoraUtc = DateTime.UtcNow, Tipo = "Relatorio",
            Modelo = resposta.Modelo, Entrada = "Análise da base atual", Resultado = resposta.Conteudo,
            IndicadoresJson = indicadores
        };
    }
}
