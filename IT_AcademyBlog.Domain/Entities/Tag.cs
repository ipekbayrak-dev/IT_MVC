namespace IT_AcademyBlog.Domain.Entities
{
    public sealed class Tag : EntityBase
    {
        public string Name { get; set; } = string.Empty;

        public ICollection<PostTag> PostTags { get; set; } = [];
    }
}
