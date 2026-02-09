using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetStarter.Domain.Entities;

namespace NetStarter.Infrastructure.Configurations;

public class ProductTranslationConfiguration : IEntityTypeConfiguration<ProductTranslation>
{
    public void Configure(EntityTypeBuilder<ProductTranslation> builder)
    {
        builder.HasIndex(x => new { x.EntityId, x.LanguageCode }).IsUnique();

        builder.Property(x => x.LanguageCode)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Description)
            .HasMaxLength(5000);

        builder.Property(x => x.DescriptionShort)
            .HasMaxLength(500);

        builder.Property(x => x.Specifications)
            .HasMaxLength(10000);

        builder.Property(x => x.Documentation)
            .HasMaxLength(10000);

        builder.Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(400);

        builder.HasIndex(x => x.Slug);

        builder.Property(x => x.MetaTitle)
            .HasMaxLength(200);

        builder.Property(x => x.MetaDescription)
            .HasMaxLength(500);

        builder.HasOne(x => x.Entity)
            .WithMany(x => x.Translations)
            .HasForeignKey(x => x.EntityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
