namespace IT_GenericRepositoryPattern.Models.Common
{
    public interface IEntityTimeStamps
    {
        DateTimeOffset CreatedOn { get; set; }
        DateTimeOffset? ModifiedOn { get; set; }
        DateTimeOffset? DeletedOn { get; set; }
    }
}
