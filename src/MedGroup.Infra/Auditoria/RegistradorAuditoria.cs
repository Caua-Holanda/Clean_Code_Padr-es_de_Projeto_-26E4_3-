using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MedGroup.DomainModel.Auditoria;
using MedGroup.DomainModel.Entities;
using MedGroup.DomainModel.Interfaces.Auditoria;

namespace MedGroup.Infra.Auditoria;

public sealed class RegistradorAuditoria
{
    private readonly MedGroupDbContext _contexto;
    private readonly IUsuarioAtual _usuario;

    public RegistradorAuditoria(MedGroupDbContext contexto, IUsuarioAtual usuario)
    {
        _contexto = contexto;
        _usuario = usuario;
    }

    public async Task Preparar(CancellationToken cancelamento)
    {
        _contexto.ChangeTracker.DetectChanges();
        var alterados = _contexto.ChangeTracker.Entries<Contato>().Where(FoiAlterado).ToArray();
        foreach (var entrada in alterados)
            await Registrar(entrada, cancelamento);
    }

    private static bool FoiAlterado(EntityEntry<Contato> entrada) =>
        entrada.State is EntityState.Added or EntityState.Modified or EntityState.Deleted
        || entrada.Reference(contato => contato.NomeCompleto).TargetEntry?.State is
            EntityState.Added or EntityState.Modified or EntityState.Deleted;

    private async Task Registrar(EntityEntry<Contato> entrada, CancellationToken cancelamento)
    {
        var anterior = await _contexto.Contatos.AsNoTracking()
            .SingleOrDefaultAsync(contato => contato.Id == entrada.Entity.Id, cancelamento);
        var posterior = entrada.State == EntityState.Deleted ? null : entrada.Entity;
        var registro = CriarRegistro(anterior, posterior);
        if (registro.DadosAnteriores == registro.DadosPosteriores) return;

        _contexto.Auditoria.Add(registro);
    }

    private RegistroAuditoria CriarRegistro(Contato? anterior, Contato? posterior) => new()
    {
        ContatoId = (posterior ?? anterior)!.Id,
        Usuario = _usuario.Identificador,
        DataHoraUtc = DateTime.UtcNow,
        Operacao = CapturaContato.Operacao(anterior, posterior),
        DadosAnteriores = CapturaContato.Serializar(anterior),
        DadosPosteriores = CapturaContato.Serializar(posterior)
    };
}
