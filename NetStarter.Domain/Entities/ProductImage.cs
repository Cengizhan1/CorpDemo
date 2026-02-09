namespace NetStarter.Domain.Entities;

public class ProductImage
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid FileEntityId { get; set; }
    public int DisplayOrder { get; set; }

    public Product Product { get; set; } = default!;
    public FileEntity FileEntity { get; set; } = default!;
}
