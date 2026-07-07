namespace IT_AcademyBlog.Domain.Entities
{
    public sealed class Category : EntityBase
    {
        public string Name { get; set; } = string.Empty;

        public ICollection<Post> Posts { get; set; } = [];
    }
}
