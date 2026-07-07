namespace IT_AcademyBlog.Domain.Entities
{
    public sealed class PostTag : EntityBase
    {
        public Guid PostId { get; set; }
        public Post Post { get; set; } = null!;

        public Guid TagId { get; set; }
        public Tag Tag { get; set; } = null!;
    }
}
