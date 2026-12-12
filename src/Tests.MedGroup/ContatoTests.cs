using MedGroup.DomainModel.Builders;
using MedGroup.DomainModel.Entities;
using MedGroup.DomainModel.Exceptions;
using MedGroup.DomainModel.Validacoes;
using MedGroup.DomainModel.ValueObjects;

namespace Tests.MedGroup;

public sealed class ContatoTests
{
    internal static DadosContato Dados(DateTime nascimento) => new(
        new NomeCompleto("Cauã", "Holanda"), new DadosPessoais(nascimento, 'M'));

    internal static Contato Adulto() => Contato.Criar(Dados(DateTime.Today.AddYears(-25)));

    [Fact]
    public void BuilderConstroiContatoValidoAtivo()
    {
        var dados = Dados(DateTime.Today.AddYears(-18));
        var contato = new ContatoBuilder().ComNome(dados.Nome)
            .ComDadosPessoais(dados.Pessoais).Construir();

        Assert.True(contato.Ativo);
        Assert.NotEqual(Guid.Empty, contato.Id);
        Assert.Equal(dados.Nome, contato.NomeCompleto);
    }

    [Fact]
    public void BuilderRejeitaNomeAusente()
    {
        Assert.Throws<RegraNegocioException>(() => new ContatoBuilder().Construir());
    }

    [Fact]
    public void BuilderRejeitaDadosPessoaisAusentes()
    {
        var builder = new ContatoBuilder().ComNome(new NomeCompleto("Cauã", "Holanda"));
        Assert.Throws<RegraNegocioException>(() => builder.Construir());
    }

    [Theory]
    [InlineData(1, "A data de nascimento não pode ser futura.")]
    [InlineData(-100, "O contato deve ter pelo menos 1 ano.")]
    [InlineData(-3650, "O contato deve ter no mínimo 18 anos.")]
    public void CadeiaRejeitaNascimentoInvalidoNaOrdemCorreta(int dias, string mensagem)
    {
        var erro = Assert.Throws<RegraNegocioException>(() =>
            Contato.Criar(Dados(DateTime.Today.AddDays(dias))));
        Assert.Equal(mensagem, erro.Message);
    }

    [Theory]
    [InlineData("", "Holanda")]
    [InlineData("Cauã", " ")]
    [InlineData("A", "Holanda")]
    public void NomeInvalidoNaoEConstruido(string nome, string sobrenome)
    {
        Assert.Throws<RegraNegocioException>(() => new NomeCompleto(nome, sobrenome));
    }

    [Fact]
    public void NomeExcessivamenteLongoNaoEConstruido()
    {
        Assert.Throws<RegraNegocioException>(() => new NomeCompleto(new string('A', 51), "Holanda"));
    }

    [Fact]
    public void AtualizacaoInvalidaPreservaEstadoAnterior()
    {
        var contato = Adulto();
        var nascimento = contato.DataNascimento;
        Assert.Throws<RegraNegocioException>(() => contato.Atualizar(Dados(DateTime.Today)));
        Assert.Equal(nascimento, contato.DataNascimento);
        Assert.Equal("Cauã", contato.NomeCompleto.PrimeiroNome);
    }

    [Fact]
    public void ContatoInativoNaoPodeSerEditado()
    {
        var contato = Adulto();
        contato.AlternarStatusAtivo();
        Assert.Throws<RegraNegocioException>(() => contato.Atualizar(Dados(DateTime.Today.AddYears(-30))));
    }

    [Fact]
    public void ContatoAtivoPodeSerEditadoPreservandoIdentidade()
    {
        var contato = Adulto();
        var id = contato.Id;
        contato.Atualizar(Dados(DateTime.Today.AddYears(-30)));
        Assert.Equal(id, contato.Id);
        Assert.Equal(DateTime.Today.AddYears(-30), contato.DataNascimento);
    }

    [Fact]
    public void MaioridadeConsideraDiaDoAniversario()
    {
        var hoje = new DateTime(2026, 11, 29);
        var regra = new Maioridade();
        regra.Validar(new DateTime(2008, 11, 29), hoje);
        Assert.Throws<RegraNegocioException>(() => regra.Validar(new DateTime(2008, 11, 30), hoje));
    }

    [Fact]
    public void CadeiaPodeReceberNovaRegraSemAlterarValidadores()
    {
        var fim = new RegraObservadora();
        var cadeia = new DataNaoFutura(new Maioridade(fim));
        cadeia.Validar(new DateTime(2000, 1, 1), new DateTime(2026, 11, 29));
        Assert.True(fim.Executada);
    }

    private sealed class RegraObservadora : RegraNascimento
    {
        public bool Executada { get; private set; }

        protected override void Verificar(DateTime nascimento, DateTime hoje) => Executada = true;
    }
}
