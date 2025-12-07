using Anki.Domain.Models.Shared;
using Anki.Domain.Repositories.Shared;
using Microsoft.EntityFrameworkCore;

namespace Anki.Infrastructure.Persistence.Repositories.Shared
{
    public abstract class Repository<TEntity, TPrimaryKey> : IRepository<TEntity, TPrimaryKey>
        where TEntity : Entity<TPrimaryKey>
    {
        protected readonly DbSet<TEntity> _entities;

        public Repository(AppDbContext context)
        {
            _entities = context.Set<TEntity>();
        }

        public async Task<TEntity> CreateAsync(TEntity entity)
        {
            await _entities.AddAsync(entity);
            return entity;
        }

        public async Task<List<TEntity>> GetAllAsync()
        {
            return await _entities.ToListAsync();
        }

        public async Task<TEntity?> GetAsync(TPrimaryKey id)
        {
            return await _entities.FirstOrDefaultAsync(e => e.Id != null && e.Id.Equals(id));
        }

        public TEntity Update(TEntity entity)
        {
            _entities.Update(entity);
            return entity;
        }

        public void Delete(TEntity entity)
        {
            _entities.Remove(entity);
        }
    }
}
