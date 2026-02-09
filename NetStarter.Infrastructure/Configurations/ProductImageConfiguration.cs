using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetStarter.Domain.Entities;

namespace NetStarter.Infrastructure.Configurations;

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.HasIndex(x => new { x.ProductId, x.FileEntityId }).IsUnique();

        builder.HasOne(x => x.Product)
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.FileEntity)
            .WithMany()
            .HasForeignKey(x => x.FileEntityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
