using IT_GenericRepositoryPattern.Models.Common;

namespace IT_GenericRepositoryPattern.Models.Entities
{
    public class Category : EntityBase
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
