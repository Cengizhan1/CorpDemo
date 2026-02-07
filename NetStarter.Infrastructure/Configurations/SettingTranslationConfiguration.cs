using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetStarter.Domain.Entities;

namespace NetStarter.Infrastructure.Configurations;

public class SettingTranslationConfiguration : IEntityTypeConfiguration<SettingTranslation>
{
    public void Configure(EntityTypeBuilder<SettingTranslation> builder)
    {
        builder.HasIndex(x => new { x.EntityId, x.LanguageCode }).IsUnique();

        builder.Property(x => x.LanguageCode)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(x => x.Value)
            .IsRequired()
            .HasMaxLength(2000);

        builder.HasOne(x => x.Entity)
            .WithMany(x => x.Translations)
            .HasForeignKey(x => x.EntityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
