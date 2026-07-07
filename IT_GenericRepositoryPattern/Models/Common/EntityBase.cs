namespace IT_GenericRepositoryPattern.Models.Common
{
    public class EntityBase : IEntityTimeStamps
    {
        public Guid Id { get; set; }
        public DateTimeOffset CreatedOn { get ; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public DateTimeOffset? DeletedOn { get; set; }
        public bool IsActive => !DeletedOn.HasValue;
    }
}
