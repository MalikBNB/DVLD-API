using DVLD.Domain.Common.Results;
using DVLD.Domain.Models.Enums;

namespace DVLD.Domain.Models.Errors;

public static class ApplicationErrors
{
    public static Error ApplicationIdRequired
        => Error.Validation(
            code: "ApplicationErrors.ApplicationId.Required",
            description: "Application Id is required.");
    public static Error DriverIdRequired
        => Error.Validation(
            code: "ApplicationErrors.DriverId.Required",
            description: "Driver Id is required.");
    public static Error ApplicationTypeIdRequired
        => Error.Validation(
            code: "ApplicationErrors.ApplicationTypeId.Required",
            description: "Application type Id is required.");
    public static Error ApplicationDateInvalid
        => Error.Validation(
            code: "ApplicationErrors.ApplicationDate.Invalid",
            description: "Application date is invalid.");
    public static Error ApplicationStatusInvalid
        => Error.Validation(
            code: "ApplicationErrors.ApplicationStatus.Invalid",
            description: "Application status is invalid.");
    public static Error PaidFeesRequired
        => Error.Validation(
            code: "ApplicationErrors.PaidFees.Required",
            description: "Paid fees is required.");
    public static Error InvalidStatusTransition(ApplicationStatus current, ApplicationStatus next)
        => Error.Conflict(
            code: "ApplicationErrors.InvalidStatusTransition",
            description: $"Application invalid status transition from '{current}' to '{next}'.");
}