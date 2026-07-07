using IT_GenericRepositoryPattern.Models.Common;
using IT_GenericRepositoryPattern.Models.Contracts;
using IT_GenericRepositoryPattern.Models.Data;
using IT_GenericRepositoryPattern.Models.Entities;

namespace IT_GenericRepositoryPattern.Models.Repositories
{
    public class CategoryRepository(AppDbContext context) : EFRepository<Category, AppDbContext>(context), ICategoryRepository
    {
    }
}
