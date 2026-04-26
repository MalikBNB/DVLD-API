using DVLD.Domain.Common.Results;

namespace DVLD.Domain.Models.Errors;

public static class LicenseErrors
{
    public static Error IdRequired
        => Error.Validation(
            code: "LicenseErrors.Id.Required",
            description: "Id is required.");
    public static Error LicenseClassIdRequired
        => Error.Validation(
        code: "LicenseErrors.LicenseClassId.Required",
        description: "License class Id is required.");
    public static Error AplicationIdRequired
    => Error.Validation(
        code: "LicenseErrors.AplicationIdRequired.Required",
        description: "Application Id is required.");
    public static Error PaidFeesRequired
        => Error.Validation(
            code: "LicenseErrors.PaidFees.Required",
            description: "Paid fees are required.");
    public static Error IssueDateInvalid
        => Error.Validation(
            code: "LicenseErrors.IssueDate.Invalid",
            description: "Issue date is invalid.");
    public static Error ExpirationDateInvalid
        => Error.Validation(
            code: "LicenseErrors.ExpirationDate.Invalid",
            description: "Expiration date is invalid.");
    public static Error NotesRequired
        => Error.Validation(
            code: "LicenseErrors.Notes.Required",
            description: "Notes is required.");
    public static Error IssueReasonRequired
        => Error.Validation(
            code: "LicenseErrors.IssueReason.Required",
            description: "Issue reason is required.");
}