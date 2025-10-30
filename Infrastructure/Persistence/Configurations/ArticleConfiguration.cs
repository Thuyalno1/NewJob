using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class ArticleConfiguration : IEntityTypeConfiguration<Article>
    {
        public void Configure(EntityTypeBuilder<Article> builder)
        {
            builder.HasKey(p => p.Id);
            builder.HasIndex(p => p.Ma).IsUnique(true);
            builder.HasIndex(p => p.TrangThai);

            builder.Property(p => p.Ma).IsRequired();
            builder.Property(p => p.TieuDe).HasMaxLength(500);

            builder.HasMany(t => t.ArticleLangueges)
                .WithOne(t => t.Article)
                .HasForeignKey(t => t.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}


