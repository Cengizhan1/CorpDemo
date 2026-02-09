using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetStarter.Domain.Entities;

namespace NetStarter.Infrastructure.Configurations;

public class GalleryImageConfiguration : IEntityTypeConfiguration<GalleryImage>
{
    public void Configure(EntityTypeBuilder<GalleryImage> builder)
    {
        builder.HasIndex(x => new { x.GalleryId, x.FileEntityId }).IsUnique();

        builder.HasOne(x => x.Gallery)
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.GalleryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.FileEntity)
            .WithMany()
            .HasForeignKey(x => x.FileEntityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
