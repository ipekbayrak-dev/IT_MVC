using IT_EFConfig.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace IT_EFConfig.Models.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(128);
            builder.HasIndex(c => c.Name).IsUnique();
        }
    }
}
