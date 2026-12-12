using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MedGroup.DomainModel.Interfaces.Auditoria;

namespace Tests.MedGroup;

public sealed class BancoAuditoria : IDisposable
{
    private readonly SqliteConnection _conexao = new("Data Source=:memory:");
    public UsuarioTeste Usuario { get; } = new();
    public MedGroupDbContext Contexto { get; }

    public BancoAuditoria()
    {
        _conexao.Open();
        var opcoes = new DbContextOptionsBuilder<MedGroupDbContext>().UseSqlite(_conexao).Options;
        Contexto = new MedGroupDbContext(opcoes, Usuario);
        Contexto.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Contexto.Dispose();
        _conexao.Dispose();
    }

    public sealed class UsuarioTeste : IUsuarioAtual
    {
        public string Identificador { get; set; } = "Ana";
    }
}
