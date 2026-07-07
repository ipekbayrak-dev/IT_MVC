using IT_EFConfig.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace IT_EFConfig.Models.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Name).IsRequired().HasMaxLength(256);
            builder.Property(p => p.Description).HasColumnType("ntext");
            builder.Property(p => p.Price).IsRequired().HasColumnType("money");
            builder.HasIndex(p => p.Name).IsUnique();
            builder.HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId);
        }
    }
}
