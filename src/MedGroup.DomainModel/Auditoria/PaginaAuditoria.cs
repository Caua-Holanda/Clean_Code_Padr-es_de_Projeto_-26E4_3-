namespace MedGroup.DomainModel.Auditoria;

public sealed record PaginaAuditoria(int Total, IReadOnlyList<RegistroAuditoria> Registros);
