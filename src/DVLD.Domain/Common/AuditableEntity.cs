namespace DVLD.Domain.Common;

public abstract class AuditableEntity : Entity
{
    public string? CreatedBy { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTimeOffset LastModifiedAtUtc { get; set; }

    protected AuditableEntity() { }

    protected AuditableEntity(Guid id) : base(id) { }
}