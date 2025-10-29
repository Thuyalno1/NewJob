using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
	public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
	{
		public void Configure(EntityTypeBuilder<ProductCategory> builder)
		{
			builder.HasKey(p => p.Id);
			builder.HasIndex(p => p.Ma).IsUnique(true);
			builder.HasIndex(p => p.TrangThai);

			builder.Property(p => p.Ten)
				.IsRequired()
				.HasMaxLength(200);

			//builder.HasMany(t => t.Language).WithOne(t => t.ProductCategory).HasForeignKey(t => t.ProductCategoryId).OnDelete(DeleteBehavior.Cascade);
		}
	}
}
