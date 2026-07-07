namespace IT_AcademyBlog.Domain.Entities
{
    public sealed class Comment : EntityBase
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;

        public Guid PostId { get; set; }
        public Post Post { get; set; } = null!;
    }
}
