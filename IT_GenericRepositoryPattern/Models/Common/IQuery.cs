namespace IT_GenericRepositoryPattern.Models.Common
{
    public interface IQuery<T> where T : class
    {
        IQueryable<T> Query();
    }
}
