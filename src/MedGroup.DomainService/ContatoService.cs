using MedGroup.DomainModel.Interfaces.UoW;
using MedGroup.DomainModel.Entities;
using MedGroup.DomainModel.Interfaces.Repositories;
using MedGroup.DomainModel.Interfaces.Services;

namespace MedGroup.DomainService;

public sealed class ContatoService : IContatoService
{
    private readonly IContatoRepository _contatos;
    private readonly IUnitOfWork _unitOfWork;

    public ContatoService(IContatoRepository contatos, IUnitOfWork unitOfWork)
    {
        _contatos = contatos;
        _unitOfWork = unitOfWork;
    }

    public async Task<Contato> AdicionarContato(Contato contato)
    {
        _contatos.Create(contato);
        await _unitOfWork.CommitAsync();
        return contato;
    }

    public async Task<Contato> AtualizarContato(Contato contato)
    {
        _contatos.Update(contato);
        await _unitOfWork.CommitAsync();
        return contato;
    }

    public Task<Contato> AtualizarContatoAtivo(Contato contato)
    {
        contato.AlternarStatusAtivo();
        return AtualizarContato(contato);
    }

    public Task<Contato?> ListarContatoId(Guid id) => _contatos.Read(id);

    public async Task<IEnumerable<Contato>> ListarContatos()
    {
        var contatos = await _contatos.ReadAll();
        return contatos.Where(contato => contato.Ativo);
    }

    public async Task<bool> DeletarContato(Guid id)
    {
        var removido = await _contatos.Delete(id);
        if (!removido) return false;

        await _unitOfWork.CommitAsync();
        return true;
    }
}
