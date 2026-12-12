namespace MedGroup.DomainModel.Auditoria;

public sealed class RegistroAuditoria
{
    public long Id { get; init; }
    public Guid ContatoId { get; init; }
    public string Usuario { get; init; } = string.Empty;
    public DateTime DataHoraUtc { get; init; }
    public string Operacao { get; init; } = string.Empty;
    public string? DadosAnteriores { get; init; }
    public string? DadosPosteriores { get; init; }
}
