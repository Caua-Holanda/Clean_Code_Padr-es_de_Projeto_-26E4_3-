using System.Net;
using System.Text.Json;
using Moq;
using MedGroup.DomainModel.Interfaces.Integracoes;
using MedGroup.DomainModel.Interfaces.Repositories;
using MedGroup.DomainService;
using MedGroup.Infra.Integracoes;

namespace Tests.MedGroup;

public sealed class ExportacaoTests
{
    [Fact]
    public async Task AdapterConverteContratoEEnviaPost()
    {
        using var transporte = new TransporteSimulado(HttpStatusCode.Created);
        using var cliente = new HttpClient(transporte) { BaseAddress = new Uri("https://crm.test/") };
        var contato = ContatoTests.Adulto();
        await new CrmHttpAdapter(cliente).Exportar(contato);
        using var documento = JsonDocument.Parse(transporte.Corpo!);
        Assert.Equal(HttpMethod.Post, transporte.Metodo);
        Assert.Equal("https://crm.test/contacts", transporte.Endereco);
        Assert.Equal(contato.Id, documento.RootElement.GetProperty("externalId").GetGuid());
        Assert.Equal("Cauã Holanda", documento.RootElement.GetProperty("fullName").GetString());
    }

    [Fact]
    public async Task AdapterPropagaFalhaDoCrm()
    {
        using var transporte = new TransporteSimulado(HttpStatusCode.ServiceUnavailable);
        using var cliente = new HttpClient(transporte) { BaseAddress = new Uri("https://crm.test/") };
        await Assert.ThrowsAsync<HttpRequestException>(() =>
            new CrmHttpAdapter(cliente).Exportar(ContatoTests.Adulto()));
    }

    [Fact]
    public async Task AdapterExigeConfiguracaoAntesDeEnviar()
    {
        using var cliente = new HttpClient();
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new CrmHttpAdapter(cliente).Exportar(ContatoTests.Adulto()));
    }

    [Fact]
    public async Task ExportacaoDeContatoAusenteNaoChamaCrm()
    {
        var repositorio = new Mock<IContatoRepository>();
        var exportador = new Mock<IExportadorContato>();
        var servico = new ExportacaoContatoService(repositorio.Object, exportador.Object);
        Assert.False(await servico.Exportar(Guid.NewGuid()));
        exportador.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ServicoUsaExportadorPorAbstracao()
    {
        var contato = ContatoTests.Adulto();
        var repositorio = new Mock<IContatoRepository>();
        repositorio.Setup(repo => repo.Read(contato.Id)).ReturnsAsync(contato);
        var exportador = new Mock<IExportadorContato>();
        var servico = new ExportacaoContatoService(repositorio.Object, exportador.Object);
        Assert.True(await servico.Exportar(contato.Id));
        exportador.Verify(destino => destino.Exportar(contato), Times.Once);
    }

    private sealed class TransporteSimulado : HttpMessageHandler
    {
        private readonly HttpStatusCode _status;
        public string? Corpo { get; private set; }
        public string? Endereco { get; private set; }
        public HttpMethod? Metodo { get; private set; }

        public TransporteSimulado(HttpStatusCode status) => _status = status;

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage requisicao, CancellationToken cancelamento)
        {
            Corpo = await requisicao.Content!.ReadAsStringAsync(cancelamento);
            Endereco = requisicao.RequestUri!.ToString();
            Metodo = requisicao.Method;
            return new HttpResponseMessage(_status);
        }
    }
}
