using MedGroup.DomainModel.Entities;
using MedGroup.DomainModel.Interfaces.Repositories;

namespace MedGroup.Infra.Repository;

public sealed class ContatoRepository : Repository<Contato>, IContatoRepository
{
    public ContatoRepository(MedGroupDbContext contexto) : base(contexto) { }
}
