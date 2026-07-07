using IT_GenericRepositoryPattern.Paging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace IT_GenericRepositoryPattern.Models.Common
{
    public class EFRepository<TEntity, TContext>(TContext context) : IRepository<TEntity>
        where TEntity : EntityBase
        where TContext : DbContext
    {
        public IQueryable<TEntity> Query() => context.Set<TEntity>();

        public async Task<TEntity> AddAsync(TEntity entity)
        {
            entity.Id = Guid.CreateVersion7(TimeProvider.System.GetUtcNow());
            entity.CreatedOn = TimeProvider.System.GetUtcNow();

            await context.Set<TEntity>().AddAsync(entity);
            await context.SaveChangesAsync();
            return entity;
        }

        public async Task<ICollection<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities)
        {
            var list = entities.ToList();
            var now = TimeProvider.System.GetUtcNow();
            foreach (var entity in list)
            {
                entity.Id = Guid.CreateVersion7(TimeProvider.System.GetUtcNow());
                entity.CreatedOn = now;
            }
            await context.Set<TEntity>().AddRangeAsync(list);
            await context.SaveChangesAsync();
            return list;
        }

        public async Task<TEntity> UpdateAsync(TEntity entity)
        {
            entity.ModifiedOn = TimeProvider.System.GetUtcNow();
            context.Set<TEntity>().Update(entity);
            await context.SaveChangesAsync();
            return entity;
        }

        public async Task<ICollection<TEntity>> UpdateRangeAsync(IEnumerable<TEntity> entities)
        {
            var list = entities.ToList();
            var now = TimeProvider.System.GetUtcNow();
            foreach (var entity in list)
                entity.ModifiedOn = now;
            context.Set<TEntity>().UpdateRange(list);
            await context.SaveChangesAsync();
            return list;
        }

        public async Task<TEntity> DeleteAsync(TEntity entity)
        {
            entity.DeletedOn = TimeProvider.System.GetUtcNow();
            context.Set<TEntity>().Update(entity);
            await context.SaveChangesAsync();
            return entity;
        }

        public async Task<ICollection<TEntity>> DeleteRangeAsync(IEnumerable<TEntity> entities)
        {
            var list = entities.ToList();
            var now = TimeProvider.System.GetUtcNow();
            foreach (var entity in list)
                entity.DeletedOn = now;
            context.Set<TEntity>().UpdateRange(list);
            await context.SaveChangesAsync();
            return list;
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>>? predicate = null, bool withDeleted = false, bool enableTracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = context.Set<TEntity>();
            if (!enableTracking)
                query = query.AsNoTracking();
            if (!withDeleted)
                query = query.Where(e => e.DeletedOn == null);
            if (predicate != null)
                query = query.Where(predicate);
            return await query.AnyAsync(ct);
        }

        public async Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> predicate, Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null, bool withDeleted = false, bool enableTracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = context.Set<TEntity>();
            if (!enableTracking)
                query = query.AsNoTracking();
            if (!withDeleted)
                query = query.Where(e => e.DeletedOn == null);
            if (include != null)
                query = include(query);
            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<TEntity>> GetListAsync(Expression<Func<TEntity, bool>>? predicate = null, Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null, bool withDeleted = false, bool enableTracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = context.Set<TEntity>();
            if (!enableTracking)
                query = query.AsNoTracking();
            if (!withDeleted)
                query = query.Where(e => e.DeletedOn == null);
            if (include != null)
                query = include(query);
            if (predicate != null)
                query = query.Where(predicate);
            if (orderBy != null)
                query = orderBy(query);
            return await query.ToListAsync(ct);
        }

        public async Task<Paginate<TEntity>> GetPaginatedListAsync(Expression<Func<TEntity, bool>>? predicate = null, Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null, int index = 0, int size = 10, bool withDeleted = false, bool enableTracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = context.Set<TEntity>();
            if (!enableTracking)
                query = query.AsNoTracking();
            if (!withDeleted)
                query = query.Where(e => e.DeletedOn == null);
            if (include != null)
                query = include(query);
            if (predicate != null)
                query = query.Where(predicate);
            if (orderBy != null)
                query = orderBy(query);
            return await query.ToPaginateAsync(index, size, ct);
        }
    }
}
