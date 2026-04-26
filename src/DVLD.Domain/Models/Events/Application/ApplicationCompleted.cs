using DVLD.Domain.Common;

namespace DVLD.Domain.Models.Events.Application;

public sealed class ApplicationCompleted : DomainEvent
{
    public Guid ApplicationId { get; set; }
}