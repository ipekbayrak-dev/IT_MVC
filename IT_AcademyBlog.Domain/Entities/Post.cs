namespace IT_AcademyBlog.Domain.Entities
{
    public sealed class Post : EntityBase
    {
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;

        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<PostTag> PostTags { get; set; } = [];
        public ICollection<Comment> Comments { get; set; } = [];
    }
}
