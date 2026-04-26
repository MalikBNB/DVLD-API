using DVLD.Domain.Common.Results;

namespace DVLD.Domain.Models.Errors;

public static class DetainedLicenseErrors
{
    public static Error IdRequired
        => Error.Validation(
            code: "DetainedLicenseErrors.Id.Required",
            description: "Id is required.");
    public static Error LicenseIdRequired
        => Error.Validation(
        code: "DetainedLicense.LicenseId.Required",
        description: "License Id is required.");
    public static Error AplicationIdRequired
    => Error.Validation(
        code: "DetainedLicense.AplicationIdRequired.Required",
        description: "Application Id is required.");
    public static Error FineFeesRequired
        => Error.Validation(
            code: "DetainedLicenseErrors.FineFees.Required",
            description: "Fine fees are required.");
    public static Error DetainDateInvalid
        => Error.Validation(
            code: "DetainedLicenseErrors.DetainDate.Invalid",
            description: "Detain date is invalid.");
    public static Error ReleaseDateInvalid
        => Error.Validation(
            code: "DetainedLicenseErrors.ReleaseDate.Invalid",
            description: "Release date is invalid.");
    public static Error Readonly => Error.Conflict(
        code: "DetainedLicenseErrors.Readonly",
        description: "Detained license is read-only.");
}