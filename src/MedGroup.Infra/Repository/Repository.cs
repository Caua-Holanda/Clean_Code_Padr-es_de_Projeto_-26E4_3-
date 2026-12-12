using Microsoft.EntityFrameworkCore;
using MedGroup.DomainModel;
using MedGroup.DomainModel.Interfaces.Repositories;

namespace MedGroup.Infra.Repository;

public abstract class Repository<TEntity> : IRepository<TEntity> where TEntity : EntityBase
{
    private readonly DbSet<TEntity> _entidades;

    protected Repository(MedGroupDbContext contexto)
    {
        _entidades = contexto.Set<TEntity>();
    }

    public Task<TEntity?> Read(Guid id) =>
        _entidades.FirstOrDefaultAsync(entidade => entidade.Id == id);

    public async Task<IEnumerable<TEntity>> ReadAll() =>
        await _entidades.AsNoTracking().ToListAsync();

    public void Create(TEntity entidade) => _entidades.Add(entidade);

    public void Update(TEntity entidade)
    {
        if (_entidades.Entry(entidade).State == EntityState.Detached)
            throw new InvalidOperationException("Consulte a entidade antes de atualizar.");
    }

    public async Task<bool> Delete(Guid id)
    {
        var entidade = await _entidades.FindAsync(id);
        if (entidade is null) return false;

        _entidades.Remove(entidade);
        return true;
    }
}
