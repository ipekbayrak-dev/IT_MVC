using IT_GenericRepositoryPattern.Paging;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace IT_GenericRepositoryPattern.Models.Common
{
    public interface IRepository<TEntity> : IQuery<TEntity> where TEntity : EntityBase
    {
        Task<TEntity?> GetAsync(
            Expression<Func<TEntity, bool>> predicate,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
            bool withDeleted = false,
            bool enableTracking = false,
            CancellationToken ct = default);
        Task<IEnumerable<TEntity>> GetListAsync(
            Expression<Func<TEntity, bool>>? predicate = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
            bool withDeleted = false,
            bool enableTracking = false,
            CancellationToken ct = default);
        Task<Paginate<TEntity>> GetPaginatedListAsync(
            Expression<Func<TEntity, bool>>? predicate = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
            int index = 0,
            int size = 10,
            bool withDeleted = false,
            bool enableTracking = false,
            CancellationToken ct = default);
        Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>>? predicate = null,
            bool withDeleted = false,
            bool enableTracking = false,
            CancellationToken ct = default);
        Task<TEntity> AddAsync(TEntity entity);
        Task<ICollection<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities);
        Task<TEntity> UpdateAsync(TEntity entity);
        Task<ICollection<TEntity>> UpdateRangeAsync(IEnumerable<TEntity> entities);
        Task<TEntity> DeleteAsync(TEntity entity);
        Task<ICollection<TEntity>> DeleteRangeAsync(IEnumerable<TEntity> entities);
    }
}
