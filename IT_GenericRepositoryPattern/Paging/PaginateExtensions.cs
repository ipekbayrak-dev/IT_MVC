using Microsoft.EntityFrameworkCore;

namespace IT_GenericRepositoryPattern.Paging
{
    public static class PaginateExtensions
    {
        public static async Task<Paginate<TEntity>> ToPaginateAsync<TEntity>(
            this IQueryable<TEntity> source,
            int index,
            int size,
            CancellationToken ct = default
        ) where TEntity : class
        {
            int count = await source.CountAsync(ct);
            ICollection<TEntity> items = await source
                .Skip(index * size)
                .Take(size)
                .ToListAsync(ct);

            Paginate<TEntity> paginate = new()
            {
                Index = index,
                Size = size,
                Count = count,
                Items = items,
                Pages = (int)Math.Ceiling(count / (double)size)
            };
            return paginate;
        }
    }
}
