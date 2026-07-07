namespace IT_GenericRepositoryPattern.Paging
{
    public class Paginate<TEntity> where TEntity : class
    {
        public int Index { get; set; }
        public int Size { get; set; }
        public int Count { get; set; }
        public int Pages { get; set; }
        public ICollection<TEntity> Items { get; set; } = [];
        public bool HasPrevious => Index > 0;
        public bool HasNext => Index + 1 < Pages;
    }
}
