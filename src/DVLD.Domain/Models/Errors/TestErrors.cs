using DVLD.Domain.Common.Results;

namespace DVLD.Domain.Models.Errors;

public static class TestErrors
{
    public static Error AppointmentIdRequired
        => Error.Validation(
            code: "TestErrors.AppointmentId.Required",
            description: "Appointment Id is required.");
    public static Error ResultRequired
        => Error.Validation(
            code: "TestErrors.Result.Required",
            description: "Test result is required.");
    public static Error NotesRequired
        => Error.Validation(
            code: "TestErrors.Notes.Required",
            description: "Notes are required.");
}