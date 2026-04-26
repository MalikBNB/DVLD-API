using DVLD.Domain.Common.Results;

namespace DVLD.Domain.Models.Errors;

public static class TestAppointmentErrors
{
    public static Error TestAppointmentDateInvalid
        => Error.Validation(
            code: "TestAppointmentErrors.AppointmentDate.Invalid",
            description: "Appointment date is invalid.");
    public static Error LocalLicenseApplicationIdRequired
        => Error.Validation(
            code: "TestAppointmentErrors.LocalLicenseApplicationId.Required",
            description: "Local license application Id is required.");
    public static Error TestTypeIdRequired
        => Error.Validation(
            code: "TestAppointmentErrors.TestTypeId.Required",
            description: "Test type Id is required.");
    public static Error PaidFeesRequired
        => Error.Validation(
            code: "TestAppointmentErrors.PaidFees.Required",
            description: "Paid fees are required.");
    public static Error Readonly => Error.Conflict(
        code: "TestAppointmentErrors.Readonly",
        description: "Test appointment is read-only.");
}