using Microsoft.EntityFrameworkCore;
using MedGroup.DomainModel.Auditoria;
using MedGroup.DomainModel.ValueObjects;
using MedGroup.Infra.Auditoria;
using MedGroup.DomainModel.Exceptions;

namespace Tests.MedGroup;

public sealed class AuditoriaTests
{
    [Fact]
    public async Task CadastroRegistraAutorHorarioEEstadoInicial()
    {
        using var banco = new BancoAuditoria();
        banco.Contexto.Contatos.Add(ContatoTests.Adulto());
        await banco.Contexto.SaveChangesAsync();
        var registro = await banco.Contexto.Auditoria.SingleAsync();
        Assert.Equal("Ana", registro.Usuario);
        Assert.Equal("Cadastro", registro.Operacao);
        Assert.Null(registro.DadosAnteriores);
        Assert.Contains("PrimeiroNome", registro.DadosPosteriores);
        Assert.InRange(registro.DataHoraUtc, DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow);
    }

    [Fact]
    public async Task EdicaoDeNomeRegistraAntesDepoisEOutroUsuario()
    {
        using var banco = new BancoAuditoria();
        var contato = ContatoTests.Adulto();
        banco.Contexto.Add(contato);
        await banco.Contexto.SaveChangesAsync();
        banco.Usuario.Identificador = "Bruno";
        contato.Atualizar(new DadosContato(new NomeCompleto("Novo", "Nome"),
            new DadosPessoais(contato.DataNascimento, contato.Sexo)));
        await banco.Contexto.SaveChangesAsync();
        var registro = await banco.Contexto.Auditoria.OrderBy(item => item.Id).LastAsync();
        Assert.Equal("Bruno", registro.Usuario);
        Assert.Equal("Alteracao", registro.Operacao);
        Assert.Contains("Holanda", registro.DadosAnteriores);
        Assert.Contains("Novo", registro.DadosPosteriores);
    }

    [Fact]
    public async Task AtivacaoDesativacaoEExclusaoPreservamHistorico()
    {
        using var banco = new BancoAuditoria();
        var contato = ContatoTests.Adulto();
        banco.Contexto.Add(contato);
        await banco.Contexto.SaveChangesAsync();
        contato.AlternarStatusAtivo();
        await banco.Contexto.SaveChangesAsync();
        contato.AlternarStatusAtivo();
        await banco.Contexto.SaveChangesAsync();
        banco.Contexto.Remove(contato);
        await banco.Contexto.SaveChangesAsync();
        var registros = await banco.Contexto.Auditoria.OrderBy(item => item.Id).ToListAsync();
        Assert.Equal(new[] { "Cadastro", "Desativacao", "Ativacao", "Exclusao" }, registros.Select(item => item.Operacao));
        Assert.NotNull(registros.Last().DadosAnteriores);
        Assert.Null(registros.Last().DadosPosteriores);
        Assert.Empty(await banco.Contexto.Contatos.ToListAsync());
    }

    [Fact]
    public async Task FalhaNaAuditoriaReverteTambemCadastro()
    {
        using var banco = new BancoAuditoria();
        await banco.Contexto.Database.ExecuteSqlRawAsync(
            "CREATE TRIGGER impedir_auditoria BEFORE INSERT ON Auditoria BEGIN SELECT RAISE(ABORT, 'falha simulada'); END;");
        banco.Contexto.Contatos.Add(ContatoTests.Adulto());
        await Assert.ThrowsAsync<DbUpdateException>(() => banco.Contexto.SaveChangesAsync());
        banco.Contexto.ChangeTracker.Clear();
        Assert.Empty(await banco.Contexto.Contatos.ToListAsync());
        Assert.Empty(await banco.Contexto.Auditoria.ToListAsync());
    }

    [Fact]
    public async Task SemAlteracaoNaoDuplicaHistorico()
    {
        using var banco = new BancoAuditoria();
        banco.Contexto.Contatos.Add(ContatoTests.Adulto());
        await banco.Contexto.SaveChangesAsync();
        await banco.Contexto.SaveChangesAsync();
        Assert.Equal(1, await banco.Contexto.Auditoria.CountAsync());
    }

    [Fact]
    public async Task HistoricoNaoPodeSerExcluidoPeloContexto()
    {
        using var banco = new BancoAuditoria();
        banco.Contexto.Contatos.Add(ContatoTests.Adulto());
        await banco.Contexto.SaveChangesAsync();
        banco.Contexto.Auditoria.Remove(await banco.Contexto.Auditoria.SingleAsync());
        await Assert.ThrowsAsync<InvalidOperationException>(() => banco.Contexto.SaveChangesAsync());
    }

    [Fact]
    public async Task IntervaloIncluiDiaFinalEOrdenaPorDataDescendente()
    {
        using var banco = new BancoAuditoria();
        banco.Contexto.Auditoria.AddRange(Registro("2026-12-01T00:00:00Z"),
            Registro("2026-12-02T23:59:59Z"), Registro("2026-12-03T00:00:00Z"));
        await banco.Contexto.SaveChangesAsync();
        var consulta = new ConsultaAuditoria(banco.Contexto);
        var pagina = await consulta.Consultar(new FiltroAuditoria
            { DataInicio = new DateOnly(2026, 12, 1), DataFim = new DateOnly(2026, 12, 2) });
        Assert.Equal(2, pagina.Total);
        Assert.Equal(2, pagina.Registros[0].DataHoraUtc.Day);
        Assert.Equal(1, pagina.Registros[1].DataHoraUtc.Day);
    }

    [Fact]
    public async Task IntervaloInversoEPaginaInvalidaSaoRejeitados()
    {
        using var banco = new BancoAuditoria();
        var consulta = new ConsultaAuditoria(banco.Contexto);
        await Assert.ThrowsAsync<RegraNegocioException>(() => consulta.Consultar(new FiltroAuditoria
            { DataInicio = new DateOnly(2026, 12, 2), DataFim = new DateOnly(2026, 12, 1) }));
        await Assert.ThrowsAsync<RegraNegocioException>(() => consulta.Consultar(new FiltroAuditoria { Pagina = 0 }));
    }

    private static RegistroAuditoria Registro(string data) => new()
    {
        Usuario = "Ana", Operacao = "Cadastro", ContatoId = Guid.NewGuid(),
        DataHoraUtc = DateTime.Parse(data).ToUniversalTime(), DadosPosteriores = "{}"
    };
}
