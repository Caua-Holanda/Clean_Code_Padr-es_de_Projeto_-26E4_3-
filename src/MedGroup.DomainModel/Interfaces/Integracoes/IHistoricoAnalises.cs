using MedGroup.DomainModel.Auditoria;
using MedGroup.DomainModel.Inteligencia;

namespace MedGroup.DomainModel.Interfaces.Integracoes;

public interface IHistoricoAnalises
{
    Task Salvar(RegistroAnalise registro);
    Task<PaginaAnalises> Consultar(FiltroAuditoria filtro);
}
