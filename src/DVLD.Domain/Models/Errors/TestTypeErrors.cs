using DVLD.Domain.Common.Results;

namespace DVLD.Domain.Models.Errors;

public static class TestTypeErrors
{
    public static Error TitleRequired
        => Error.Validation(
            code: "TestTypeErrors.Title.Required",
            description: "Title is required.");
    public static Error DescriptionRequired
        => Error.Validation(
            code: "TestTypeErrors.Description.Required",
            description: "Description is required.");
    public static Error PaidFeesRequired
        => Error.Validation(
            code: "TestTypeErrors.PaidFees.Required",
            description: "PaidFees are required.");
}