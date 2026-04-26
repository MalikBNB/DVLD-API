using DVLD.Domain.Common;

namespace DVLD.Domain.Models;

public sealed class Country : AuditableEntity
{
    public string? Name { get; private set; }
}