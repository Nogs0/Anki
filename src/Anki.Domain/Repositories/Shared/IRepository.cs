using Anki.Domain.Models.Shared;

namespace Anki.Domain.Repositories.Shared
{
    public interface IRepository<TEntity, TPrimaryKey>
        where TEntity : Entity<TPrimaryKey>
    {
        Task<TEntity> CreateAsync(TEntity entity);
        Task<TEntity?> GetAsync(TPrimaryKey id);
        Task<List<TEntity>> GetAllAsync();
        TEntity Update(TEntity entity);
        void Delete(TEntity entity);
    }
}
