using MedGroup.DomainModel.Entities;

namespace MedGroup.DomainModel.Interfaces.Integracoes;

public interface IExportadorContato
{
    Task Exportar(Contato contato);
}
