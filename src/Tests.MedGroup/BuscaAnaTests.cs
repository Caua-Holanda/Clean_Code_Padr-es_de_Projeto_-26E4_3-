using MedGroup.DomainModel.Entities;
using MedGroup.DomainModel.Inteligencia;
using MedGroup.DomainModel.ValueObjects;
using MedGroup.DomainService.Inteligencia;

namespace Tests.MedGroup;

public sealed class BuscaAnaTests
{
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(null, true)]
    public void AnaInativaRespeitaFaixaEtariaEEstado(bool? ativo, bool esperado)
    {
        var filtro = new FiltroContatoIA { Ativo = ativo, IdadeMinima = 30, IdadeMaxima = 45 };
        var selecao = new FiltroLocalContatos(filtro, new DateTime(2026, 12, 12));
        Assert.Equal(esperado, selecao.Corresponde(AnaInativa()));
    }

    [Fact]
    public void AnaReativadaApareceNaBuscaPorAtivos()
    {
        var ana = AnaInativa();
        ana.AlternarStatusAtivo();
        var filtro = new FiltroContatoIA { Ativo = true, IdadeMinima = 30, IdadeMaxima = 45 };
        Assert.True(new FiltroLocalContatos(filtro, new DateTime(2026, 12, 12)).Corresponde(ana));
        Assert.Contains("apenas ativos", new ResultadoConsulta { FiltroInterpretado = filtro }.Aviso);
    }

    private static Contato AnaInativa()
    {
        var dados = new DadosContato(new NomeCompleto("Ana", "Souza"),
            new DadosPessoais(new DateTime(1990, 5, 15), 'F'));
        var ana = Contato.Criar(dados);
        ana.AlternarStatusAtivo();
        return ana;
    }
}
