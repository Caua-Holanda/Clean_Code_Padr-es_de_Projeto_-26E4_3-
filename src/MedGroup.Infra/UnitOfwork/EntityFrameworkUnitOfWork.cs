using MedGroup.DomainModel.Interfaces.UoW;
namespace MedGroup.Infra.UoW
{
    public class EntityFrameworkUnitOfWork : IUnitOfWork
    {
        private readonly MedGroupDbContext _context;

        public EntityFrameworkUnitOfWork(MedGroupDbContext context)
        {
            this._context = context;
        }

        public async Task<int> CommitAsync()
        {
            return await _context.SaveChangesAsync();
        }

      
    }
}
