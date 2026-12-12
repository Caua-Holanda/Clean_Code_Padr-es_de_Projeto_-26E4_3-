using System.Text.Json;
using Moq;
using MedGroup.DomainModel.Entities;
using MedGroup.DomainModel.Exceptions;
using MedGroup.DomainModel.Inteligencia;
using MedGroup.DomainModel.Interfaces.Integracoes;
using MedGroup.DomainModel.Interfaces.Repositories;
using MedGroup.DomainService.Inteligencia;

namespace Tests.MedGroup;

public sealed class InteligenciaTests
{
    [Fact]
    public void IndicadoresContamBaseRealETratamBaseVazia()
    {
        var ativo = ContatoTests.Adulto();
        var inativo = ContatoTests.Adulto();
        inativo.AlternarStatusAtivo();
        var dados = EstatisticasContatos.Calcular(new[] { ativo, inativo }, DateTime.Today);
        Assert.Equal(2, dados.Total);
        Assert.Equal(1, dados.Ativos);
        Assert.Equal(1, dados.Inativos);
        Assert.Equal(25, dados.IdadeMedia);
        Assert.Null(EstatisticasContatos.Calcular(Array.Empty<Contato>(), DateTime.Today).IdadeMedia);
    }

    [Fact]
    public async Task ConsultaRetornaSomenteContatosReaisQueAtendemAoFiltro()
    {
        var ativo = ContatoTests.Adulto();
        var inativo = ContatoTests.Adulto();
        inativo.AlternarStatusAtivo();
        var repositorio = new Mock<IContatoRepository>();
        repositorio.Setup(repo => repo.ReadAll()).ReturnsAsync(new[] { ativo, inativo });
        var ia = Assistente("{\"Ativo\":true,\"IdadeMinima\":20,\"IdadeMaxima\":30}");
        var servico = new ConsultaNaturalService(repositorio.Object, new InterpretadorConsulta(ia.Object));
        var resultado = await servico.Consultar(new ConsultaNatural { Pergunta = "ativos de 20 a 30 anos" });
        Assert.Equal(1, resultado.Total);
        Assert.Equal(ativo.Id, Assert.Single(resultado.Contatos).Id);
        Assert.True(resultado.FiltroInterpretado.Ativo);
    }

    [Theory]
    [InlineData("{\"sql\":\"DELETE FROM Contato\"}")]
    [InlineData("texto inventado")]
    public void RespostaDaIaNaoPodeExecutarSqlOuCamposDesconhecidos(string conteudo)
    {
        Assert.Throws<IAIndisponivelException>(() => InterpretadorConsulta.Ler(conteudo));
    }

    [Fact]
    public void ConsultaNaoSuportadaNaoViraBuscaSemFiltros()
    {
        var filtro = new FiltroContatoIA { NaoSuportado = "Não há informação de cidade." };
        Assert.Throws<RegraNegocioException>(() => filtro.Validar());
        Assert.Throws<RegraNegocioException>(() => new FiltroContatoIA().Validar());
        Assert.Throws<RegraNegocioException>(() => new FiltroContatoIA { Nome = " " }.Validar());
    }

    [Fact]
    public async Task RelatorioEnviaSomenteAgregadosAoModelo()
    {
        var repositorio = new Mock<IContatoRepository>();
        repositorio.Setup(repo => repo.ReadAll()).ReturnsAsync(new[] { ContatoTests.Adulto() });
        var ia = Assistente("Relatório baseado nos indicadores fornecidos.");
        var relatorio = await new AnaliseContatosService(repositorio.Object, ia.Object).GerarRelatorio("Ana");
        ia.Verify(modelo => modelo.Responder(It.Is<PedidoIA>(pedido =>
            !pedido.Conteudo.Contains("Holanda") && pedido.Conteudo.Contains("Total")), It.IsAny<CancellationToken>()));
        Assert.Equal("Ana", relatorio.Usuario);
        Assert.Equal("Relatorio", relatorio.Tipo);
        Assert.Equal(1, JsonDocument.Parse(relatorio.IndicadoresJson!).RootElement.GetProperty("Total").GetInt32());
    }

    [Fact]
    public void ConsultaVaziaOuPaginacaoInvalidaSaoRejeitadas()
    {
        Assert.Throws<RegraNegocioException>(() => new ConsultaNatural().Validar());
        Assert.Throws<RegraNegocioException>(() => new ConsultaNatural
            { Pergunta = "todos", TamanhoPagina = 201 }.Validar());
    }

    private static Mock<IAssistenteIA> Assistente(string resposta)
    {
        var mock = new Mock<IAssistenteIA>();
        mock.Setup(ia => ia.Responder(It.IsAny<PedidoIA>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RespostaIA(resposta, "modelo:free"));
        return mock;
    }
}
