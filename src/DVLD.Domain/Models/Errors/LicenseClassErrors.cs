using DVLD.Domain.Common.Results;

namespace DVLD.Domain.Models.Errors;

public static class LicenseClassErrors
{
    public static Error IdRequired
        => Error.Validation(
            code: "LicenseClassErrors.Id.Required",
            description: "Id is required.");
    public static Error FeesRequired
        => Error.Validation(
            code: "LicenseClassErrors.Fees.Required",
            description: "Fees are required.");
    public static Error NameRequired
        => Error.Validation(
            code: "LicenseClassErrors.Name.Required",
            description: "Name is required.");
    public static Error DescriptionRequired
        => Error.Validation(
            code: "LicenseClassErrors.Description.Required",
            description: "Description is required.");
    public static Error MinimumAllowedAgeInvalid
        => Error.Validation(
            code: "LicenseClassErrors.MinimumAllowedAge.Invalid",
            description: "Minimum allowed age is invalid.");
    public static Error DefaultValidityLengthInvalid
        => Error.Validation(
            code: "LicenseClassErrors.DefaultValidityLength.Invalid",
            description: "Validity length is invalid.");
}