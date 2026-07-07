using IT_RepositoryPattern.Models.Abstract;
using IT_RepositoryPattern.Models.Data;
using IT_RepositoryPattern.Models.Entities;

namespace IT_RepositoryPattern.Models.Concrete
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Products = new EfRepository<Product>(_context);
            Orders = new EfRepository<Order>(_context);
        }
        public IRepository<Product> Products { get; }
        public IRepository<Order> Orders { get; }

        public async Task<int> CommitAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public void Dispose()
        {
            _context.DisposeAsync().AsTask().Wait();
        }
}
}
