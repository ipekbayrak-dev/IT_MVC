namespace IT_AcademyBlog.Domain.Entities
{
    public class EntityBase
    {
        public Guid Id { get; set; }
        public DateTimeOffset CreatedOn { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public DateTimeOffset? DeletedOn { get; set; }
        public bool IsActive => !DeletedOn.HasValue;
    }
}

