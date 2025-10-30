using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class ArticleLanguageConfiguration : IEntityTypeConfiguration<ArticleLanguege>
    {
        public void Configure(EntityTypeBuilder<ArticleLanguege> builder)
        {
            builder.HasKey(p => p.Id);
            builder.HasIndex(p => new { p.Ma, p.LanguageKey }).IsUnique(true);
            builder.HasIndex(p => p.TrangThai);

            builder.Property(p => p.Ma).IsRequired();
            builder.Property(p => p.LanguageKey).IsRequired().HasMaxLength(10);
            builder.Property(p => p.TieuDe).HasMaxLength(500);
        }
    }
}


