using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetStarter.Domain.Entities;

namespace NetStarter.Infrastructure.Configurations;

public class GalleryTagConfiguration : IEntityTypeConfiguration<GalleryTag>
{
    public void Configure(EntityTypeBuilder<GalleryTag> builder)
    {
        builder.HasKey(x => new { x.GalleryId, x.TagId });

        builder.HasOne(x => x.Gallery)
            .WithMany(x => x.Tags)
            .HasForeignKey(x => x.GalleryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Tag)
            .WithMany()
            .HasForeignKey(x => x.TagId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
