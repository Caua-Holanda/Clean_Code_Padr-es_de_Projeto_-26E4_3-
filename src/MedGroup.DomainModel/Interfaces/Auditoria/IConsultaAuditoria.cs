using MedGroup.DomainModel.Auditoria;

namespace MedGroup.DomainModel.Interfaces.Auditoria;

public interface IConsultaAuditoria
{
    Task<PaginaAuditoria> Consultar(FiltroAuditoria filtro);
}
