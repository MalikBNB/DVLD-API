using DVLD.Domain.Common;
using DVLD.Domain.Common.Results;
using DVLD.Domain.Models.Enums;
using DVLD.Domain.Models.Errors;

namespace DVLD.Domain.Models;

public sealed class Application : AuditableEntity
{
    public DateTime ApplicationDate { get; private set; }
    public ApplicationStatus Status { get; private set; }
    public decimal? PaidFees { get; private set; }

    public Guid ApplicantId { get; }
    public Applicant? Applicant { get; set; }

    public Guid ApplicationTypeId { get; }
    public ApplicationType? ApplicationType { get; set; }

    private Application() { }

    public Application(
        Guid id,
        Guid applicationTypeId,
        DateTime applicationDate,
        ApplicationStatus status,
        decimal paidFees) : base(id)
    {
        ApplicationTypeId = applicationTypeId;
        ApplicationDate = applicationDate;
        Status = status;
        PaidFees = paidFees;
    }

    public static Result<Application> Create(
        Guid id,
        Guid applicationTypeId,
        DateTime applicationDate,
        ApplicationStatus status,
        decimal paidFees)
    {
        if (applicationTypeId == Guid.Empty)
            return ApplicationErrors.ApplicationTypeIdRequired;

        if (applicationDate < DateTime.Now)
            return ApplicationErrors.ApplicationDateInvalid;

        if (!Enum.IsDefined(status))
            return ApplicationErrors.ApplicationStatusInvalid;

        if (paidFees <= 0)
            return ApplicationErrors.PaidFeesRequired;

        return new Application(
            id,
            applicationTypeId,
            applicationDate,
            status,
            paidFees);
    }

    public Result<Updated> UpdateStatus(ApplicationStatus newStatus)
    {
        if (!CanTransitionTo(newStatus))
            return ApplicationErrors.InvalidStatusTransition(Status, newStatus);

        Status = newStatus;
        return Result.Updated;
    }

    public bool IsEditable => Status is not (ApplicationStatus.Completed or ApplicationStatus.Cancelled);

    public bool CanTransitionTo(ApplicationStatus newStatus)
    {
        return (Status, newStatus) switch
        {
            (ApplicationStatus.New, ApplicationStatus.Completed) => true,
            (_, ApplicationStatus.Cancelled) when Status != ApplicationStatus.Completed => true,
            _ => false
        };
    }

    public Result<Updated> Cancel()
    {
        if (!CanTransitionTo(ApplicationStatus.Cancelled))
            return ApplicationErrors.InvalidStatusTransition(Status, ApplicationStatus.Cancelled);

        Status = ApplicationStatus.Cancelled;
        return Result.Updated;
    }
}