
using DVLD.Domain.Common.Results;

namespace DVLD.Domain.Models.Errors;

public static class DriverErrors
{
    public static Error DriverNoRequired
        => Error.Validation(
            code: "Driver.DriverNo.Required",
            description: "Driver number is required.");
    public static Error DriverNoExists
        => Error.Conflict(
            code: "Driver.DriverNo.Exists",
            description: "Driver number already exists.");
}