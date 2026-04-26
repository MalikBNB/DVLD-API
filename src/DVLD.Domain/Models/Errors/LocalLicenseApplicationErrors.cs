using DVLD.Domain.Common.Results;

namespace DVLD.Domain.Models.Errors;

public static class LocalLicenseApplicationErrors
{
    public static Error LicenseClassIdRequired
    => Error.Validation(
        code: "LocalLicenseApplicationErrors.LicenseClassId.Required",
        description: "License class Id is required.");

    public static Error AplicationIdRequired
    => Error.Validation(
        code: "LocalLicenseApplicationErrors.AplicationIdRequired.Required",
        description: "Application Id is required.");
}