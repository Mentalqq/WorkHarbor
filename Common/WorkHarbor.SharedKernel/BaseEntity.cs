namespace WorkHarbor.SharedKernel;

public abstract class BaseEntity
{
    // Sequential (v7) GUID avoids clustered-index fragmentation.
    public Guid Id { get; protected set; } = Guid.CreateVersion7();

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    public DateTime? DeletedAt { get; private set; }

    public byte[]? RowVersion { get; private set; }
}
