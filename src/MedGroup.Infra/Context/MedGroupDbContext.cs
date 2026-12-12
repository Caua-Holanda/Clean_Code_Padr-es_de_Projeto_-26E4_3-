using Microsoft.EntityFrameworkCore;
using MedGroup.DomainModel.Auditoria;
using MedGroup.DomainModel.Inteligencia;
using MedGroup.DomainModel.Entities;
using MedGroup.DomainModel.Interfaces.Auditoria;
using MedGroup.Infra.Auditoria;
using MedGroup.Infra.Mappings;

public class MedGroupDbContext : DbContext
{
    private readonly IUsuarioAtual? _usuario;
    public DbSet<Contato> Contatos => Set<Contato>();
    public DbSet<RegistroAnalise> Analises => Set<RegistroAnalise>();
    public DbSet<RegistroAuditoria> Auditoria => Set<RegistroAuditoria>();

    public MedGroupDbContext(DbContextOptions<MedGroupDbContext> options, IUsuarioAtual? usuario = null)
        : base(options) => _usuario = usuario;

    public override async Task<int> SaveChangesAsync(bool aceitar, CancellationToken cancelamento = default)
    {
        if (Database.CurrentTransaction is not null)
            return await SalvarAuditado(aceitar, cancelamento);

        await using var transacao = await Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable, cancelamento);
        var quantidade = await SalvarAuditado(aceitar, cancelamento);
        await transacao.CommitAsync(cancelamento);
        return quantidade;
    }

    private async Task<int> SalvarAuditado(bool aceitar, CancellationToken cancelamento)
    {
        ImpedirAlteracaoDoHistorico();
        var usuario = _usuario ?? throw new InvalidOperationException("Identifique o usuário antes de gravar.");
        await new RegistradorAuditoria(this, usuario).Preparar(cancelamento);
        return await base.SaveChangesAsync(aceitar, cancelamento);
    }

    public override int SaveChanges(bool aceitar) =>
        SaveChangesAsync(aceitar).GetAwaiter().GetResult();

    private void ImpedirAlteracaoDoHistorico()
    {
        var adulteracao = ChangeTracker.Entries<RegistroAuditoria>()
            .Any(entrada => entrada.State is EntityState.Modified or EntityState.Deleted);
        if (adulteracao) throw new InvalidOperationException("O histórico de auditoria não pode ser alterado.");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ContatoMapping());
        modelBuilder.ApplyConfiguration(new AuditoriaMapping());
        modelBuilder.ApplyConfiguration(new AnaliseMapping());
        base.OnModelCreating(modelBuilder);
    }
}
