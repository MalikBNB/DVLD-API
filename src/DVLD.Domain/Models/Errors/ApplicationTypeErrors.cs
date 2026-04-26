using DVLD.Domain.Common.Results;

namespace DVLD.Domain.Models.Errors;

public static class ApplicationTypeErrors
{
    public static Error IdRequired
        => Error.Validation(
            code: "ApplicationTypeErrors.ApplicationTypeId.Required",
            description: "Application type Id is required.");
    public static Error TitleRequired
        => Error.Validation(
            code: "ApplicationTypeErrors.Title.Required",
            description: "Title is required.");
    public static Error InvalidFees
        => Error.Validation(
            code: "ApplicationTypeErrors.Fees.Invalid",
            description: "Fees are Invalid.");
}