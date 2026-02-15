namespace NetStarter.Domain.Common;

public abstract class BaseEntity<TKey> : IAuditable
{
    public TKey Id { get; set; } = default!;
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public bool IsDeleted { get; set; }
    public uint RowVersion { get; set; }
}

public abstract class BaseEntity : BaseEntity<Guid> { }
