namespace FreightDispatch.Domain.Common;

public abstract class AuditableSoftDeleteEntity
{
    public bool IsDeleted { get; protected set; }
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public string CreatedBy { get; protected set; } = "system";
    public DateTime? UpdatedAt { get; protected set; }
    public string? UpdatedBy { get; protected set; }
    public DateTime? DeletedAt { get; protected set; }

    public void SoftDelete(string user)
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = user;
    }
}
