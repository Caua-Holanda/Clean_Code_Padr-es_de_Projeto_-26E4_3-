using MedGroup.DomainModel.Entities;

namespace MedGroup.DomainModel.Interfaces.Services;

public interface IContatoService
{
    Task<Contato> AdicionarContato(Contato contato);
    Task<Contato> AtualizarContato(Contato contato);
    Task<Contato> AtualizarContatoAtivo(Contato contato);
    Task<bool> DeletarContato(Guid id);
    Task<Contato?> ListarContatoId(Guid id);
    Task<IEnumerable<Contato>> ListarContatos();
}
