using MedGroup.DomainModel.Interfaces.Integracoes;
using MedGroup.DomainModel.Interfaces.Repositories;

namespace MedGroup.DomainService;

public sealed class ExportacaoContatoService
{
    private readonly IContatoRepository _contatos;
    private readonly IExportadorContato _exportador;

    public ExportacaoContatoService(IContatoRepository contatos, IExportadorContato exportador)
    {
        _contatos = contatos;
        _exportador = exportador;
    }

    public async Task<bool> Exportar(Guid id)
    {
        var contato = await _contatos.Read(id);
        if (contato is null) return false;

        await _exportador.Exportar(contato);
        return true;
    }
}
