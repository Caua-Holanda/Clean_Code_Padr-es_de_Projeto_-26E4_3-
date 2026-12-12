using MedGroup.DomainModel.Auditoria;
using MedGroup.DomainModel.Inteligencia;
using MedGroup.Infra.Inteligencia;

namespace Tests.MedGroup;

public sealed class HistoricoAnalisesTests
{
    [Fact]
    public async Task RelatoriosPersistemEPermitemFiltrarPeriodoEUsuario()
    {
        using var banco = new BancoAuditoria();
        var historico = new HistoricoAnalises(banco.Contexto);
        await historico.Salvar(Registro("2026-12-01T12:00:00Z", "Ana"));
        await historico.Salvar(Registro("2026-12-02T23:59:59Z", "Bruno"));
        await historico.Salvar(Registro("2026-12-03T00:00:00Z", "Bruno"));
        var pagina = await historico.Consultar(new FiltroAuditoria
            { DataInicio = new DateOnly(2026, 12, 2), DataFim = new DateOnly(2026, 12, 2), Usuario = "Bruno" });
        Assert.Equal(1, pagina.Total);
        Assert.Equal(2, Assert.Single(pagina.Registros).DataHoraUtc.Day);
    }

    [Fact]
    public async Task HistoricoRetornaMaisRecentePrimeiroEPagina()
    {
        using var banco = new BancoAuditoria();
        var historico = new HistoricoAnalises(banco.Contexto);
        await historico.Salvar(Registro("2026-12-01T12:00:00Z", "Ana"));
        await historico.Salvar(Registro("2026-12-02T12:00:00Z", "Ana"));
        var pagina = await historico.Consultar(new FiltroAuditoria { TamanhoPagina = 1 });
        Assert.Equal(2, pagina.Total);
        Assert.Equal(2, Assert.Single(pagina.Registros).DataHoraUtc.Day);
    }

    private static RegistroAnalise Registro(string data, string usuario) => new()
    {
        DataHoraUtc = DateTime.Parse(data).ToUniversalTime(), Usuario = usuario,
        Tipo = "Relatorio", Modelo = "modelo:free", Entrada = "Teste", Resultado = "Resultado fictício."
    };
}
