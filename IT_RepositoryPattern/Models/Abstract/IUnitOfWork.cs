using IT_RepositoryPattern.Models.Entities;

namespace IT_RepositoryPattern.Models.Abstract
{
    public interface IUnitOfWork
    {
        IRepository<Product> Products { get; }
        IRepository<Order> Orders { get; }
        Task<int> CommitAsync();
    }
}
