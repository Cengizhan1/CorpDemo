namespace NetStarter.Domain.Entities;

public class ProductTag
{
    public Guid ProductId { get; set; }
    public Guid TagId { get; set; }

    public Product Product { get; set; } = default!;
    public Tag Tag { get; set; } = default!;
}
