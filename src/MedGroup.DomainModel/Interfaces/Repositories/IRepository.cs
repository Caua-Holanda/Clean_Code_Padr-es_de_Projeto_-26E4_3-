namespace MedGroup.DomainModel.Interfaces.Repositories;

public interface IRepository<TEntity> where TEntity : EntityBase
{
    void Create(TEntity entidade);
    Task<TEntity?> Read(Guid id);
    Task<IEnumerable<TEntity>> ReadAll();
    void Update(TEntity entidade);
    Task<bool> Delete(Guid id);
}
